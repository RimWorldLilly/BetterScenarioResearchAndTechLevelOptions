using System;
using System.Linq;
using RimWorld;
using Verse;

namespace ScenarioFactionTechLevel;

public class ScenPart_SetTechLevel : ScenPart
{
    private TechLevel techLevel = TechLevel.Neolithic;

    private static GameComponent_ScenarioFactionTechLevel GameComponentScenarioFactionTechLevel =>
        Current.Game.GetComponent<GameComponent_ScenarioFactionTechLevel>();

    public override void PostGameStart()
    {
        if (techLevel == TechLevel.Undefined)
        {
            return;
        }

        var playerFaction = Find.FactionManager?.OfPlayer;
        if (playerFaction?.def == null)
        {
            Log.Error("[ScenarioFactionTechLevel] Could not set the player faction tech level because the player faction is unavailable.");
            return;
        }

        playerFaction.def.techLevel = techLevel;

        var gameComponent = Current.Game?.GetComponent<GameComponent_ScenarioFactionTechLevel>();
        if (gameComponent != null)
        {
            gameComponent.SetTechLevel(techLevel);
        }
        else
        {
            Log.Warning("[ScenarioFactionTechLevel] The game component was unavailable while applying the starting tech level. The faction tech level was still updated.");
        }

        var researchManager = Find.ResearchManager;
        if (researchManager == null)
        {
            Log.Error("[ScenarioFactionTechLevel] Could not complete starting research because the research manager is unavailable.");
            return;
        }

        foreach (var researchProjectDef in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
        {
            if (researchProjectDef == null || researchProjectDef.tab == ResearchTabDefOf.Anomaly)
            {
                continue;
            }

            if (ModsConfig.AnomalyActive && researchProjectDef.knowledgeCost > 0)
            {
                continue;
            }

            if (techLevel != TechLevel.Archotech && (int)researchProjectDef.techLevel >= (int)techLevel)
            {
                continue;
            }

            if (researchProjectDef.IsFinished)
            {
                continue;
            }

            try
            {
                // Match vanilla ScenPart_StartingResearch: do not show a completion dialog or letter during game initialization.
                researchManager.FinishProject(researchProjectDef, false, null, false);
            }
            catch (Exception exception)
            {
                Log.Error($"[ScenarioFactionTechLevel] Failed to complete starting research '{researchProjectDef.defName}' for tech level '{techLevel}'. Continuing with the remaining projects. {exception}");
            }
        }
    }

    public override void DoEditInterface(Listing_ScenEdit listing)
    {
        var buttonRect = listing.GetScenPartRect(this, RowHeight);
        var unlockedTech =
            Utility.TechLevelUnlocks.Where(pair => pair.Key <= techLevel && pair.Key != TechLevel.Undefined);
        TooltipHandler.TipRegion(buttonRect,
            "ScenarioFactionTechLevel.TechTooltip".Translate(unlockedTech.SelectMany(pair => pair.Value).OrderBy(x => x)
                .ToCommaList()));
        if (!Widgets.ButtonText(buttonRect, techLevel.ToString()))
        {
            return;
        }

        FloatMenuUtility.MakeMenu(from TechLevel x in Enum.GetValues(typeof(TechLevel))
            where x != TechLevel.Undefined
            select x, d => d.ToString(), d => delegate { techLevel = d; });
    }

    public override string Summary(Scenario scen)
    {
        return "ScenarioFactionTechLevel.ScenPart_SetTechLevel".Translate(techLevel.ToString());
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref techLevel, "techLevel");
        if (Scribe.mode == LoadSaveMode.PostLoadInit && techLevel == TechLevel.Undefined)
        {
            techLevel = TechLevel.Neolithic;
        }
    }
}