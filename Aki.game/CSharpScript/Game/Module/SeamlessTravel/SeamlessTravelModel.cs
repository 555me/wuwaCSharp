using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.SeamlessTravel;

[Model(0)]
public class SeamlessTravelModel : ModelBase
{
	private bool IsSeamlessTravelInternal;

	public bool InSeamlessTraveling;

	public bool HasPreEnableSeamlessTravel;

	public TimerHandle? SeamlessEndHandle;

	public SeamlessTravelContext? Config;

	public APlayerController? SeamlessTravelController;

	public AController? SeamlessTravelDefaultController;

	public List<AController> SeamlessTravelTeamDefaultController = new List<AController>();

	public EntityHandle? SeamlessTravelPlayerEntityHandle;

	public List<EntityHandle> SeamlessTravelPlayerTeamHandles = new List<EntityHandle>();

	public ACameraActor? SeamlessTravelCamera;

	public SeamlessTravelScreenEffect? SeamlessTravelScreenEffect;

	public bool UseTreadmill;

	public SeamlessTravelTreadmill? SeamlessTravelTreadmill;

	public bool UseKeepKite;

	public SeamlessTravelKeepKite? SeamlessTravelKeepKite;

	public bool UseKeepMovementMode;

	public SeamlessTravelKeepMovementMode? SeamlessTravelKeepMovementMode;

	public SeamlessTravelPostProcess? SeamlessTravelPostProcess;

	public SeamlessTravelSceneEffect? SeamlessTravelSceneEffect;

	private readonly List<AActor> SeamlessTravelActorList = new List<AActor>();

	public List<string> SeamlessTravelInputDistributeTags = new List<string>();

	public GameModePromise? MeshAssetLoadedPromise;

	public GameModePromise? ScreenEffectStartedPromise;

	public GameModePromise? ScreenEffectEndedPromise;

	public GameModePromise? TransitionFloorLoadedPromise;

	public GameModePromise? EnterTransitionMapPromise;

	public GameModePromise? EnterDestinationMapPromise;

	public GameModePromise? TransitionFloorUnloadedPromise;

	public GameModePromise? EffectAssetLoadedPromise;

	public GameModePromise? KiteInitPromise;

	public GameModePromise? PostProcessAssetLoadedPromise;

	public GameModePromise? PostProcessBlendedInPromise;

	public GameModePromise? PostProcessBlendedOutPromise;

	public GameModePromise? SceneEffectAssetLoadedPromise;

	public GameModePromise? SceneEffectStartedPromise;

	public GameModePromise? SceneEffectEndedPromise;

	private static SeamlessTravelModel? _Instance;

	public bool IsSeamlessTravel
	{
		get
		{
			return IsSeamlessTravelInternal;
		}
		set
		{
			if (InSeamlessTraveling)
			{
				Log.Instance.Error((ELogModule)209, (ELogAuthor)30, "无缝加载中，禁止修改是否无缝加载", default(ReadOnlySpan<(string, object)>));
			}
			IsSeamlessTravelInternal = value;
		}
	}

	public static SeamlessTravelModel Instance => _Instance;

	protected override bool OnClear()
	{
		ClearSeamlessTravelActor();
		return true;
	}

	public bool AddSeamlessTravelActor(AActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)209, (ELogAuthor)30, "[AddSeamlessTravelActor] Actor Invalid", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SeamlessTravelActorList.Add(actor);
		UKuroStaticLibrary.SetActorPermanent(actor, true, true);
		return true;
	}

	public bool RemoveSeamlessTravelActor(AActor actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)209, (ELogAuthor)30, "[RemoveSeamlessTravelActor] Actor Invalid", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int num = SeamlessTravelActorList.IndexOf(actor);
		if (num >= 0)
		{
			SeamlessTravelActorList.RemoveAt(num);
		}
		UKuroStaticLibrary.SetActorPermanent(actor, false, true);
		return true;
	}

	public bool IsSeamlessTravelActor(AActor actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)209, (ELogAuthor)30, "[IsSeamlessTravelActor] Actor Invalid", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return SeamlessTravelActorList.IndexOf(actor) >= 0;
	}

	public EntityHandle? GetSeamlessTravelRoleEntityHandle(long creatureDataId)
	{
		foreach (EntityHandle seamlessTravelPlayerTeamHandle in SeamlessTravelPlayerTeamHandles)
		{
			if (((Entity)seamlessTravelPlayerTeamHandle.Entity).GetComponent<CreatureDataComponent>().GetCreatureDataId() == creatureDataId)
			{
				return seamlessTravelPlayerTeamHandle;
			}
		}
		return null;
	}

	public void CreatePromise()
	{
		MeshAssetLoadedPromise = new GameModePromise();
		ScreenEffectStartedPromise = new GameModePromise();
		ScreenEffectEndedPromise = new GameModePromise();
		EnterTransitionMapPromise = new GameModePromise();
		EnterDestinationMapPromise = new GameModePromise();
		TransitionFloorLoadedPromise = new GameModePromise();
		TransitionFloorUnloadedPromise = new GameModePromise();
		KiteInitPromise = new GameModePromise();
		EffectAssetLoadedPromise = new GameModePromise();
		PostProcessAssetLoadedPromise = new GameModePromise();
		PostProcessBlendedInPromise = new GameModePromise();
		PostProcessBlendedOutPromise = new GameModePromise();
		SceneEffectAssetLoadedPromise = new GameModePromise();
		SceneEffectStartedPromise = new GameModePromise();
		SceneEffectEndedPromise = new GameModePromise();
	}

	public void ClearPromise()
	{
		MeshAssetLoadedPromise = null;
		ScreenEffectStartedPromise = null;
		ScreenEffectEndedPromise = null;
		EnterTransitionMapPromise = null;
		EnterDestinationMapPromise = null;
		TransitionFloorLoadedPromise = null;
		TransitionFloorUnloadedPromise = null;
		KiteInitPromise = null;
		EffectAssetLoadedPromise = null;
		PostProcessAssetLoadedPromise = null;
		PostProcessBlendedInPromise = null;
		PostProcessBlendedOutPromise = null;
		SceneEffectAssetLoadedPromise = null;
		SceneEffectStartedPromise = null;
		SceneEffectEndedPromise = null;
	}

	public void ClearSeamlessTravelActor()
	{
		foreach (AActor seamlessTravelActor in SeamlessTravelActorList)
		{
			if (((UnrealObject)seamlessTravelActor).IsValid())
			{
				UKuroStaticLibrary.SetActorPermanent(seamlessTravelActor, false, false);
			}
		}
		SeamlessTravelActorList.Clear();
	}

	public bool GetIsKeepingCurrentMovementMode()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		if (IsSeamlessTravel)
		{
			SeamlessTravelKeepMovementMode? seamlessTravelKeepMovementMode = SeamlessTravelKeepMovementMode;
			if (seamlessTravelKeepMovementMode != null && seamlessTravelKeepMovementMode.IsActive)
			{
				UCharacterMovementComponent? obj = Global.BaseCharacter?.CharacterActorComponent?.MoveComp?.CharacterMovement;
				Nullable val = ((obj != null) ? new Nullable(obj.MovementMode) : ((Nullable)null));
				byte? b = ((obj != null) ? new byte?(obj.CustomMovementMode) : ((byte?)null));
				if (!val.HasValue || !b.HasValue)
				{
					return false;
				}
				Nullable targetMovementMode = SeamlessTravelKeepMovementMode.TargetMovementMode;
				Nullable val2 = (targetMovementMode.HasValue ? new Nullable(TEnumAsByte<EMovementMode>.op_Implicit(targetMovementMode.GetValueOrDefault())) : ((Nullable)null));
				Nullable val3 = val;
				if (val2.HasValue == val3.HasValue && (!val2.HasValue || val2.GetValueOrDefault() == val3.GetValueOrDefault()))
				{
					return SeamlessTravelKeepMovementMode.TargetCustomMode == b;
				}
				return false;
			}
		}
		return false;
	}

	public static SeamlessTravelModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new SeamlessTravelModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SeamlessTravelModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
