using System;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;

namespace Aki.Game.LevelGamePlay.SceneInteractHook;

internal static class HookInteractionTypeTraits
{
	public static EHookInteractorForm GetRequiredForm(ESceneInteractType interactType)
	{
		switch (interactType)
		{
		case ESceneInteractType.FixedHook:
		case ESceneInteractType.MechaPreInteractTransform:
			return EHookInteractorForm.Character;
		case ESceneInteractType.MechaFixedHook:
		case ESceneInteractType.MechaBurrowHook:
		case ESceneInteractType.MechaRangedCollect:
			return EHookInteractorForm.Mecha;
		default:
			throw new ArgumentOutOfRangeException("interactType", interactType, null);
		}
	}

	public static ESceneInteractPointType GetPointType(ESceneInteractType interactType)
	{
		switch (interactType)
		{
		case ESceneInteractType.FixedHook:
		case ESceneInteractType.MechaPreInteractTransform:
		case ESceneInteractType.MechaFixedHook:
		case ESceneInteractType.MechaBurrowHook:
			return ESceneInteractPointType.FixedHook;
		case ESceneInteractType.MechaRangedCollect:
			return ESceneInteractPointType.MechaRangedCollect;
		default:
			throw new ArgumentOutOfRangeException("interactType", interactType, null);
		}
	}

	public static ESceneInteractSearchStrategyType GetSearchStrategyType(ESceneInteractType interactType)
	{
		switch (interactType)
		{
		case ESceneInteractType.FixedHook:
		case ESceneInteractType.MechaPreInteractTransform:
			return ESceneInteractSearchStrategyType.CharacterHook;
		case ESceneInteractType.MechaFixedHook:
		case ESceneInteractType.MechaBurrowHook:
			return ESceneInteractSearchStrategyType.MechaHook;
		case ESceneInteractType.MechaRangedCollect:
			return ESceneInteractSearchStrategyType.MechaRangedCollect;
		default:
			throw new ArgumentOutOfRangeException("interactType", interactType, null);
		}
	}
}
