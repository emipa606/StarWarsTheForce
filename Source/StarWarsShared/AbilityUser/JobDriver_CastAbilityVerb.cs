using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace StarWarsShared.AbilityUser;

// Based off JobDriver_Wait.
public class JobDriver_CastAbilityVerb : JobDriver
{
    public AbilityContext Context => job.count == 1 ? AbilityContext.Player : AbilityContext.AI;
    public Verb_UseAbility Verb => pawn.CurJob.verbToUse as Verb_UseAbility;

    public override bool TryMakePreToilReservations(bool errorOnFailed)
    {
        return true;
    }

    protected override IEnumerable<Toil> MakeNewToils()
    {
        yield return Toils_Misc.ThrowColonistAttackingMote(TargetIndex.A);

        if (TargetA.HasThing)
        {
            // !GetActor().IsFighting() || - removed from below "If" by xen for melee casting fix - replaced with range check - !pawn.Position.InHorDistOf(TargetA.Cell, pawn.CurJob.verbToUse.verbProps.range)

            if (!pawn.Position.InHorDistOf(TargetA.Cell, pawn.CurJob.verbToUse.verbProps.range) ||
                !Verb.UseAbilityProps.canCastInMelee)
            {
                var getInRangeToil = Toils_Combat.GotoCastPosition(TargetIndex.A, TargetIndex.B);
                yield return getInRangeToil;
            }
        }

        if (Context == AbilityContext.Player)
        {
            Find.Targeter.targetingSource = Verb;
        }

        yield return Toils_Combat.CastVerb(TargetIndex.A, TargetIndex.B, false);
        yield return new Toil
        {
            initAction = () =>
            {
                if (Verb.UseAbilityProps.isViolent)
                {
                    CheckForAutoAttack(pawn);
                }
            },
            defaultCompleteMode = ToilCompleteMode.Instant
        };

        yield return new Toil
        {
            initAction = Verb.Ability.PostAbilityAttempt,
            defaultCompleteMode = ToilCompleteMode.Instant
        };
    }

    //from the JobDriver_Wait in Vanilla RimWorld
    //Updated 10/9/2022
    public static void CheckForAutoAttack(Pawn searcher)
    {
        if (searcher.Downed)
        {
            return;
        }

        if (searcher.stances.FullBodyBusy)
        {
            return;
        }

        if (searcher.IsCarryingPawn())
        {
            return;
        }

        //this.collideWithPawns = false;
        var flag = searcher.story == null || !searcher.WorkTagIsDisabled(WorkTags.Violent);
        var flag2 = searcher.RaceProps.ToolUser && searcher.Faction == Faction.OfPlayer &&
                    !searcher.WorkTagIsDisabled(WorkTags.Firefighting);
        if (!flag && !flag2)
        {
            return;
        }

        Fire fire = null;
        for (var i = 0; i < 9; i++)
        {
            var c = searcher.Position + GenAdj.AdjacentCellsAndInside[i];
            if (!c.InBounds(searcher.Map))
            {
                continue;
            }

            var thingList = c.GetThingList(searcher.MapHeld);
            foreach (var t in thingList)
            {
                if (flag)
                {
                    if (t is Pawn { Downed: false } pawn &&
                        searcher.HostileTo(pawn) &&
                        !searcher.ThreatDisabledBecauseNonAggressiveRoamer(pawn) &&
                        GenHostility.IsActiveThreatTo(pawn, searcher.Faction))
                    {
                        searcher.meleeVerbs.TryMeleeAttack(pawn);
                        //this.collideWithPawns = true;
                        return;
                    }
                }

                if (!flag2)
                {
                    continue;
                }

                if (t is Fire fire2 &&
                    (fire == null || fire2.fireSize < fire.fireSize || i == 8)
                    && (fire2.parent == null || fire2.parent != searcher))
                {
                    fire = fire2;
                }
            }
        }

        if (fire != null && (!searcher.InMentalState || searcher.MentalState.def.allowBeatfire))
        {
            searcher.natives.TryBeatFire(fire);
            return;
        }

        if (!flag || searcher.Faction == null ||
            searcher.drafter is { FireAtWill: false })
        {
            return;
        }

        var allowManualCastWeapons = !searcher.IsColonist;
        var verb = searcher.TryGetAttackVerb(null, allowManualCastWeapons);
        if (verb == null || verb.verbProps.IsMeleeAttack)
        {
            return;
        }

        var targetScanFlags = TargetScanFlags.NeedLOSToPawns | TargetScanFlags.NeedLOSToNonPawns |
                              TargetScanFlags.NeedThreat;
        if (verb.IsIncendiary_Ranged())
        {
            targetScanFlags |= TargetScanFlags.NeedNonBurning;
        }

        var thing = (Thing)AttackTargetFinder.BestShootTargetFromCurrentPosition(searcher, targetScanFlags,
            null,
            verb.verbProps.minRange, verb.verbProps.range);
        if (thing != null)
        {
            searcher.TryStartAttack(thing);
            //this.collideWithPawns = true;
        }
    }
}