using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.Module.Plot;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

public sealed class PlayerManifestStateGuardAbility : PlayerManifestAbilityBase
{
	public PlayerManifestStateGuardAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override void OnActivated(Entity entity)
	{
		EventSystem.Instance.Add<long, long?, long?>(EEventName.OnMechaChangeDriver, OnMechaChangeDriver);
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)OnForceExit);
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, OnPlotStart);
		EventSystem.Instance.AddWithTarget(entity, EEventName.CharOnRoleDeadTargetSelf, OnForceExit);
	}

	private void OnMechaChangeDriver(long mechaCreatureId, long? currentDriver, long? lastDriver)
	{
		ConsciousnessManifestComponent? component = Component;
		if (((component == null) ? ((long?)null) : ((EntityComponent)component).Entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId()) == mechaCreatureId && (!currentDriver.HasValue || currentDriver.GetValueOrDefault() <= 0))
		{
			Component?.RequestExit(EConsciousnessManifestExitReason.LeaveMecha);
		}
	}

	private void OnTeleportStart(bool _)
	{
		Component?.RequestExit(EConsciousnessManifestExitReason.InvalidState);
	}

	private void OnForceExit()
	{
		Component?.RequestExit(EConsciousnessManifestExitReason.InvalidState);
	}

	private void OnPlotStart(PlotInfo plotInfo)
	{
		EPlotLevel plotLevel = plotInfo.PlotLevel;
		if ((uint)(plotLevel - 2) > 3u)
		{
			Component?.RequestExit(EConsciousnessManifestExitReason.InvalidState);
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		EventSystem.Instance.Remove<long, long?, long?>(EEventName.OnMechaChangeDriver, OnMechaChangeDriver);
		EventSystem.Instance.Remove<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Remove(EEventName.BeforeLoadMap, (Action)OnForceExit);
		EventSystem.Instance.Remove<PlotInfo>(EEventName.PlotNetworkStart, OnPlotStart);
		EventSystem.Instance.RemoveWithTarget(entity, EEventName.CharOnRoleDeadTargetSelf, OnForceExit);
	}
}
