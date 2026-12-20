using System;
using Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public class ConsciousnessManifestSessionRegistry : IStaticVariableResetter
{
	private static ConsciousnessManifestComponent? ActiveComponent;

	private static ConsciousnessManifestComponent? PendingComponent;

	static ConsciousnessManifestSessionRegistry()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ActiveComponent = null;
		PendingComponent = null;
	}

	public static void ResetStaticDefaultValue()
	{
		ActiveComponent = null;
		PendingComponent = null;
	}

	public static bool TryReserve(ConsciousnessManifestComponent component)
	{
		if (ActiveComponent != null || (PendingComponent != null && PendingComponent != component))
		{
			return false;
		}
		PendingComponent = component;
		return true;
	}

	public static void ReleaseReservation(ConsciousnessManifestComponent component)
	{
		if (PendingComponent == component)
		{
			PendingComponent = null;
		}
	}

	public static void SetActive(ConsciousnessManifestComponent component)
	{
		ReleaseReservation(component);
		ActiveComponent = component;
	}

	public static void Clear(ConsciousnessManifestComponent component)
	{
		if (ActiveComponent == component)
		{
			ActiveComponent = null;
		}
		ReleaseReservation(component);
	}

	public static void ForgetTarget(string targetKey)
	{
		ConsciousnessManifestComponent? activeComponent = ActiveComponent;
		if (activeComponent != null && activeComponent.Context.RevealedTargetKeys.Remove(targetKey))
		{
			ActiveComponent.Context.RevealVersion++;
		}
		ActiveComponent?.Context.ManifestStateTargetKeys.Remove(targetKey);
	}

	public static ConsciousnessManifestContext? GetActiveContext()
	{
		ConsciousnessManifestComponent? activeComponent = ActiveComponent;
		if (activeComponent == null || !activeComponent.Context.IsActive)
		{
			return null;
		}
		return ActiveComponent.Context;
	}

	public static bool TryAcceptRevealedTarget(ConsciousnessRevealEntry entry)
	{
		ConsciousnessManifestContext activeContext = GetActiveContext();
		PDA_ConsciousnessManifestProfile_C pDA_ConsciousnessManifestProfile_C = activeContext?.ActiveProfile;
		if (pDA_ConsciousnessManifestProfile_C == null || entry.Type == EConsciousnessRevealType.JellyfishBarrier || !PlayerManifestScanFieldAbility.MatchesSpecificScanType(entry, pDA_ConsciousnessManifestProfile_C) || !PlayerManifestScanFieldAbility.MatchesMode(entry.Type, activeContext.Mode) || !ConsciousnessRevealBoundsUtils.IsInRange(activeContext, entry))
		{
			return false;
		}
		if (activeContext.RevealedTargetKeys.Add(entry.TargetKey))
		{
			activeContext.RevealVersion++;
			if (entry.Source != EConsciousnessRevealSource.EntityScan)
			{
				entry.OnEnterRange?.Invoke(pDA_ConsciousnessManifestProfile_C.SpecificScanType);
			}
		}
		return true;
	}
}
