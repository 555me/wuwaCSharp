using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.KuroSimpleCombat;

public class KscEnv : Singleton
{
	public bool Started;

	private float? WorldKillZ;

	private TArray<FKSC_Segment>? ObstacleSegments;

	private UKSC_World? KscWorldInternal;

	private int KscWorldHandleInternal;

	private static KscEnv? _instance;

	public UKSC_World? KscWorld => KscWorldInternal;

	public int KscWorldHandle => KscWorldHandleInternal;

	public UKuroSimpleCombatSubsystem? KscSubsystem
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			UGameInstanceSubsystem gameInstanceSubsystem = USubsystemBlueprintLibrary.GetGameInstanceSubsystem((UObject)(object)GlobalData.GameInstance, TSubclassOf<UGameInstanceSubsystem>.op_Implicit(UKuroSimpleCombatSubsystem.StaticClass()));
			return (UKuroSimpleCombatSubsystem?)(object)((gameInstanceSubsystem is UKuroSimpleCombatSubsystem) ? gameInstanceSubsystem : null);
		}
	}

	public static KscEnv Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new KscEnv();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Start(UClass? worldClass = null)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (Started)
		{
			return;
		}
		Started = true;
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscWorld, "KscEnv启动", default(ReadOnlySpan<(string, object)>));
		UKuroSimpleCombatSubsystem? kscSubsystem = KscSubsystem;
		if (((kscSubsystem != null) ? kscSubsystem.GetKSCWorld() : null) == null)
		{
			UKuroSimpleCombatSubsystem? kscSubsystem2 = KscSubsystem;
			if (kscSubsystem2 != null)
			{
				kscSubsystem2.CreateWorld(TSubclassOf<UKSC_World>.op_Implicit(worldClass));
			}
			KscUtil.SetKscWorldHandle(++KscWorldHandleInternal);
			UKuroSimpleCombatSubsystem? kscSubsystem3 = KscSubsystem;
			KscWorldInternal = ((kscSubsystem3 != null) ? kscSubsystem3.GetKSCWorld() : null);
			SetupBounds();
		}
		else
		{
			UKuroSimpleCombatSubsystem? kscSubsystem4 = KscSubsystem;
			KscWorldInternal = ((kscSubsystem4 != null) ? kscSubsystem4.GetKSCWorld() : null);
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "bullet.kfc.enable 1", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "ksc.entity.kfc.enable 1", (APlayerController)null);
		OnStart();
		if (WorldKillZ.HasValue)
		{
			UKSC_World? kscWorld = KscWorld;
			if (kscWorld != null)
			{
				kscWorld.SetWorldAttr((EKSC_WorldAttrType)1, (int)WorldKillZ.Value);
			}
			WorldKillZ = null;
		}
		if (ObstacleSegments != null)
		{
			UKSC_World? kscWorld2 = KscWorld;
			if (kscWorld2 != null)
			{
				kscWorld2.SetObstacleSegments(ObstacleSegments);
			}
			ObstacleSegments = null;
		}
	}

	private void SetupBounds()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		if (KscWorldInternal == null)
		{
			KscLog.Info(KscLog.EModule.Load, (ELogAuthor)21, (UObject?)(object)KscWorldInternal, "KscWorld 为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int curLevelId = SurvivorsRogueModel.Instance.CurLevelId;
		if (curLevelId == 0)
		{
			KscLog.Info(KscLog.EModule.Load, (ELogAuthor)21, (UObject?)(object)KscWorldInternal, "不在幸存者关卡内", ("LevelId", (object)curLevelId));
			KscWorldInternal.SetWorldBounds((UKSC_DA_WorldBounds)null);
			return;
		}
		Nullable survivorsLevel = SurvivorsRogueConfig.Instance.GetSurvivorsLevel(curLevelId);
		if (!survivorsLevel.HasValue)
		{
			KscLog.Error(KscLog.EModule.Load, (ELogAuthor)21, (UObject?)(object)KscWorldInternal, "找不到对应的关卡配置", ("LevelId", (object)curLevelId));
			KscWorldInternal.SetWorldBounds((UKSC_DA_WorldBounds)null);
			return;
		}
		SurvivorsLevel value = survivorsLevel.Value;
		if (string.IsNullOrEmpty(value.BoundsPath))
		{
			KscLog.Info(KscLog.EModule.Load, (ELogAuthor)21, (UObject?)(object)KscWorldInternal, "BoundsPath 为空", ("LevelId", (object)curLevelId));
			KscWorldInternal.SetWorldBounds((UKSC_DA_WorldBounds)null);
			return;
		}
		ResourceSystem instance = ResourceSystem.Instance;
		value = survivorsLevel.Value;
		UKSC_DA_WorldBounds val = instance.Load<UKSC_DA_WorldBounds>(value.BoundsPath, "js_undefined");
		if (val == null || !((UnrealObject)val).IsValid())
		{
			UKSC_World? kscWorldInternal = KscWorldInternal;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			value = survivorsLevel.Value;
			reference = ("Path", value.BoundsPath);
			buffer[1] = ("LevelId", curLevelId);
			KscLog.Error(KscLog.EModule.Load, (ELogAuthor)21, (UObject?)(object)kscWorldInternal, "加载不到对应的DA", buffer);
			KscWorldInternal.SetWorldBounds((UKSC_DA_WorldBounds)null);
		}
		else
		{
			KscWorldInternal.SetWorldBounds(val);
		}
	}

	private void OnStart()
	{
		UKSC_World? kscWorld = KscWorld;
		if (kscWorld != null)
		{
			FOnKSCBatchRemoveAfter val = DelegateUtils.ToManualReleaseDelegate<FOnKSCBatchRemoveAfter>((Delegate)new _003C_003EA_007B00000003_007D<TArray<FKSC_RemoveContext>>(BatchRemove));
			kscWorld.AssignBatchRemoveDelegate(ref val);
		}
		UKSC_World? kscWorld2 = KscWorld;
		if (kscWorld2 != null)
		{
			FOnKSCLandFireSpawn val2 = DelegateUtils.ToManualReleaseDelegate<FOnKSCLandFireSpawn>((Delegate)new _003C_003EA_007B00000003_007D<TArray<FKSC_LandFireContext>>(LandFireSpawn));
			kscWorld2.AssignLandFireSpawnDelegate(ref val2);
		}
	}

	public void BatchRemove(in TArray<FKSC_RemoveContext> contexts)
	{
		if (Started)
		{
			KuroSimpleCombatController.Instance.BatchRemove(contexts);
		}
	}

	public void LandFireSpawn(in TArray<FKSC_LandFireContext> contexts)
	{
		if (Started)
		{
			KuroSimpleCombatController.Instance.LandFireSpawn(contexts);
		}
	}

	public void Stop()
	{
		if (Started)
		{
			Started = false;
			KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscWorld, "KscEnv停止", default(ReadOnlySpan<(string, object)>));
			OnStop();
			UKuroSimpleCombatSubsystem? kscSubsystem = KscSubsystem;
			if (kscSubsystem != null)
			{
				kscSubsystem.DestroyWorld();
			}
			KscUtil.SetKscWorldHandle(++KscWorldHandleInternal);
			KscWorldInternal = null;
		}
	}

	private void OnStop()
	{
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new _003C_003EA_007B00000003_007D<TArray<FKSC_RemoveContext>>(BatchRemove));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new _003C_003EA_007B00000003_007D<TArray<FKSC_LandFireContext>>(LandFireSpawn));
	}

	public void CacheWorldKillZ(float killZ)
	{
		WorldKillZ = killZ;
	}

	public void CacheObstacleSegments(TArray<FKSC_Segment> inObstacleSegments)
	{
		ObstacleSegments = inObstacleSegments;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		KscEnv? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static KscEnv()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
