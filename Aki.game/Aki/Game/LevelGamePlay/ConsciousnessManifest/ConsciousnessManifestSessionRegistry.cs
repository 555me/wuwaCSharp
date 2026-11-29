using System;
using Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public class ConsciousnessManifestSessionRegistry : IStaticVariableResetter
{
	private static ConsciousnessManifestComponent? _activeComponent;

	private static ConsciousnessManifestComponent? _pendingComponent;

	static ConsciousnessManifestSessionRegistry()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_activeComponent = null;
		_pendingComponent = null;
	}

	public static void ResetStaticDefaultValue()
	{
		_activeComponent = null;
		_pendingComponent = null;
	}

	public static bool TryReserve(ConsciousnessManifestComponent component)
	{
		if (_activeComponent != null || (_pendingComponent != null && _pendingComponent != component))
		{
			return false;
		}
		_pendingComponent = component;
		return true;
	}

	public static void ReleaseReservation(ConsciousnessManifestComponent component)
	{
		if (_pendingComponent == component)
		{
			_pendingComponent = null;
		}
	}

	public static void SetActive(ConsciousnessManifestComponent component)
	{
		ReleaseReservation(component);
		_activeComponent = component;
	}

	public static void Clear(ConsciousnessManifestComponent component)
	{
		if (_activeComponent == component)
		{
			_activeComponent = null;
		}
		ReleaseReservation(component);
	}

	public static void ForgetTarget(string targetKey)
	{
		_activeComponent?.Context.RevealedTargetKeys.Remove(targetKey);
		_activeComponent?.Context.ManifestStateTargetKeys.Remove(targetKey);
	}

	public static ConsciousnessManifestContext? GetActiveContext()
	{
		ConsciousnessManifestComponent? activeComponent = _activeComponent;
		if (activeComponent == null || !activeComponent.Context.IsActive)
		{
			return null;
		}
		return _activeComponent.Context;
	}

	public static bool TryAcceptRevealedTarget(ConsciousnessRevealEntry entry)
	{
		ConsciousnessManifestContext activeContext = GetActiveContext();
		PDA_ConsciousnessManifestProfile_C pDA_ConsciousnessManifestProfile_C = activeContext?.ActiveProfile;
		if (pDA_ConsciousnessManifestProfile_C == null || entry.Type == EConsciousnessRevealType.JellyfishBarrier || !PlayerManifestScanFieldAbility.MatchesSpecificScanType(entry, pDA_ConsciousnessManifestProfile_C) || !PlayerManifestScanFieldAbility.MatchesMode(entry.Type, activeContext.Mode) || !ConsciousnessRevealBoundsUtils.IsInRange(activeContext, entry))
		{
			return false;
		}
		if (activeContext.RevealedTargetKeys.Add(entry.TargetKey) && entry.Source != EConsciousnessRevealSource.EntityScan)
		{
			entry.OnEnterRange?.Invoke(pDA_ConsciousnessManifestProfile_C.SpecificScanType);
		}
		return true;
	}
}
