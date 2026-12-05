using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Effect.BluePrint.BP_FX_Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game.LevelGamePlay.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.Scan;

[TickController(0)]
public class ScanController : ControllerBase
{
	private readonly Dictionary<int, ScanData> ScanDataCache = new Dictionary<int, ScanData>();

	private readonly Stat SpawnStat = Stat.Create("ScanController.StartScan", "", "");

	private readonly Stat TickStat = Stat.Create("ScanController.Tick", "", "");

	private static ScanController? _Instance;

	public static ScanController Instance => _Instance;

	public void StartScan()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		ScanData scanData = new ScanData((LevelGamePlayConfig.Instance?.ScanMaxDistance ?? 0) * 100, (LevelGamePlayConfig.Instance?.ScanShowInteractionEffectMaxDistance ?? 0) * 100);
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			Log.Instance.Warn((ELogModule)107, (ELogAuthor)32, "ScanController.StartScan:当前编队实体为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		WorldEntity? entity = getCurrentEntity.Entity;
		BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		if (baseActorComponent == null)
		{
			Log.Instance.Warn((ELogModule)107, (ELogAuthor)32, "ScanController.StartScan:当前角色组件为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AActor val = ActorSystem.Instance.Spawn(BP_Fx_Scanning_C.StaticClass(), baseActorComponent.ActorTransform, baseActorComponent.Owner);
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)107, (ELogAuthor)32, "ScanController.StartScan:扫描特效Actor为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		val.D_K2_SetActorLocation(baseActorComponent.ActorLocation, false, ref WorldGlobal.SweepHitResult, false);
		scanData.ScanningEffectActor = val as BP_Fx_Scanning_C;
		scanData.ScanningEffectActor.StartScanEffect();
		scanData.FindNearbyEntities();
		ScanDataCache[scanData.Id] = scanData;
	}

	private bool ScanEffectTick(float delta, int id)
	{
		if (!ScanDataCache.TryGetValue(id, out ScanData value))
		{
			return false;
		}
		if (!value.UpdateScanRadius((float)((double)delta * TimeUtil.Instance.Millisecond * (double)CharacterModel.Instance.InverseSelfCenteredTimeDilation)))
		{
			return true;
		}
		if (value.IsScanComplete())
		{
			EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			if (getCurrentEntity == null)
			{
				return false;
			}
			TsGameplayBlueprintFunctionLibrary.SendScanSkillUseLogData(getCurrentEntity.Id, value.HasTarget);
			value.EndScan();
			return false;
		}
		value.ProcessNearbyEntities();
		return true;
	}

	protected override void OnTick(float delta)
	{
		List<int> list = new List<int>();
		foreach (ScanData value in ScanDataCache.Values)
		{
			if (!ScanEffectTick(delta, value.Id))
			{
				list.Add(value.Id);
			}
		}
		foreach (int item in list)
		{
			ScanDataCache.Remove(item);
		}
	}

	public static ScanController GetOrCreateInstance()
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
		_Instance = new ScanController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ScanController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
