using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Effect.BluePrint.BP_FX_Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.SpecificScanEffect;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Controller;

[TickController(0)]
public class ChargeSlashGameplayController : ControllerBase
{
	private const float SMALLEST_RANDOM_TIME = 0.02f;

	private const string SCAN_EFFECT_CLASS_PATH = "/Game/Aki/Effect/BluePrint/BP_FX_Common/BP_DistortionWave.BP_DistortionWave_C";

	private readonly Dictionary<int, TimerHandle> TimerHandlesMap = new Dictionary<int, TimerHandle>();

	private int Uid = -1;

	private readonly Dictionary<int, SpecificScanEffectData> ChargeSlashScanEffectMap = new Dictionary<int, SpecificScanEffectData>();

	private static ChargeSlashGameplayController? _Instance;

	public static ChargeSlashGameplayController Instance => _Instance;

	public void StartChargeSlash(GrapplingHookPointComponent targetHook)
	{
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected Obj, but got Unknown
		Log.Instance.Info((ELogModule)276, (ELogAuthor)32, "[ChargeSlashGameplayController] StartChargeSlash", default(ReadOnlySpan<(string, object)>));
		IHookInteractType? hookInteractConfig = targetHook.GetHookInteractConfig();
		IChargeSlashHook val = (IChargeSlashHook)(object)((hookInteractConfig is IChargeSlashHook) ? hookInteractConfig : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)276, (ELogAuthor)32, "[StartChargeSlash] interactConfig is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		float num = val.MaxRandomDelayTime ?? 1f;
		foreach (int id in val.TargetEntityIds)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(id);
			if (entityByPbDataId?.Entity == null)
			{
				Log.Instance.Error((ELogModule)276, (ELogAuthor)32, "[StartChargeSlash] cannont find entity", new ReadOnlySpan<(string, object)>(("pbDataId", (object)id)));
				continue;
			}
			if (!entityByPbDataId.IsInit || !((Entity)entityByPbDataId.Entity).IsInit)
			{
				Log.Instance.Error((ELogModule)276, (ELogAuthor)32, "[StartChargeSlash] entity is not init", new ReadOnlySpan<(string, object)>(("pbDataId", (object)id)));
				continue;
			}
			SceneItemCurveControlComponent curveControlComp = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemCurveControlComponent>();
			if (curveControlComp == null)
			{
				Log.Instance.Error((ELogModule)276, (ELogAuthor)32, "[StartChargeSlash] Entity has no curveControlComp", new ReadOnlySpan<(string, object)>(("pbDataId", (object)id)));
				continue;
			}
			float randomTime = Math.Max(Random.Shared.NextSingle() * num, 0.02f);
			TimerHandle val2 = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				TimerHandlesMap.Remove(id);
				SceneItemStartPerformance(curveControlComp, randomTime);
			}), randomTime * 1000f, (Stat)null, (string)null, true, 1f);
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)276, (ELogAuthor)32, "[StartChargeSlash] timerHandle is null", new ReadOnlySpan<(string, object)>(("pbDataId", (object)id)));
			}
			else
			{
				TimerHandlesMap[id] = val2;
			}
		}
	}

	public void StopChargeSlash(GrapplingHookPointComponent targetHook)
	{
		Log.Instance.Info((ELogModule)276, (ELogAuthor)32, "[ChargeSlashGameplayController] StopChargeSlash", default(ReadOnlySpan<(string, object)>));
		IHookInteractType? hookInteractConfig = targetHook.GetHookInteractConfig();
		IChargeSlashHook val = (IChargeSlashHook)(object)((hookInteractConfig is IChargeSlashHook) ? hookInteractConfig : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)276, (ELogAuthor)32, "[StopChargeSlash] interactConfig is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (int targetEntityId in val.TargetEntityIds)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(targetEntityId);
			if (entityByPbDataId?.Entity == null)
			{
				Log.Instance.Error((ELogModule)276, (ELogAuthor)32, "[StopChargeSlash] cannont find entity", new ReadOnlySpan<(string, object)>(("pbDataId", (object)targetEntityId)));
				continue;
			}
			if (!entityByPbDataId.IsInit || !((Entity)entityByPbDataId.Entity).IsInit)
			{
				Log.Instance.Error((ELogModule)276, (ELogAuthor)32, "[StopChargeSlash] entity is not init", new ReadOnlySpan<(string, object)>(("pbDataId", (object)targetEntityId)));
				continue;
			}
			SceneItemCurveControlComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemCurveControlComponent>();
			if (component == null)
			{
				Log.Instance.Error((ELogModule)276, (ELogAuthor)32, "[StopChargeSlash] Entity has no curveControlComp", new ReadOnlySpan<(string, object)>(("pbDataId", (object)targetEntityId)));
			}
			else if (TimerHandlesMap.ContainsKey(targetEntityId))
			{
				TimerSystem.Instance.Remove(TimerHandlesMap[targetEntityId]);
				TimerHandlesMap.Remove(targetEntityId);
			}
			else
			{
				component.StopPerformance();
			}
		}
	}

	private void SceneItemStartPerformance(SceneItemCurveControlComponent curveControlComp, float delayTime)
	{
		curveControlComp.StartPerformance(delayTime);
	}

	private void ClearTimerHandles()
	{
		foreach (TimerHandle value in TimerHandlesMap.Values)
		{
			TimerSystem.Instance.Remove(value);
		}
		TimerHandlesMap.Clear();
	}

	protected override bool OnLeaveLevel()
	{
		ClearTimerHandles();
		return true;
	}

	protected override bool OnClear()
	{
		ClearTimerHandles();
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (ChargeSlashScanEffectMap.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, SpecificScanEffectData> item in ChargeSlashScanEffectMap)
		{
			if (!item.Value.Update(delta))
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			StopChargeSlashScanEffect(item2);
		}
	}

	public int StartChargeSlashScanEffect(FTransformDouble transform)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)276, (ELogAuthor)32, "[ChargeSlashGameplayController] StartChargeSlashScanEffect", default(ReadOnlySpan<(string, object)>));
		Uid++;
		ResourceSystem.Instance.LoadAsync<UClass>("/Game/Aki/Effect/BluePrint/BP_FX_Common/BP_DistortionWave.BP_DistortionWave_C", (Action<UClass, string>)((UClass? result, string _) =>
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			if (result == null)
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "加载ChargeSlash扫描特效失败", new ReadOnlySpan<(string, object)>(("path", (object)"/Game/Aki/Effect/BluePrint/BP_FX_Common/BP_DistortionWave.BP_DistortionWave_C")));
			}
			else
			{
				BP_DistortionWave_C bP_DistortionWave_C = ActorSystem.Instance.Spawn(result.ClassStackOnlyPtr, transform, (AActor)null) as BP_DistortionWave_C;
				bP_DistortionWave_C.StartScanEffect();
				ChargeSlashScanEffectMap.Add(Uid, new SpecificScanEffectData(Uid, OneOf<BP_DistortionWave_C, BP_Fx_Scanning_2_7_C>.op_Implicit(bP_DistortionWave_C), transform.GetLocation(), (ESpecificScanType)1));
			}
		}), 100, "js_undefined");
		return Uid;
	}

	public void StopChargeSlashScanEffect(int id)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (ChargeSlashScanEffectMap.TryGetValue(id, out SpecificScanEffectData value))
		{
			ActorSystem.Instance.Put("StopChargeSlashScanEffect", (AActor)(object)value.EffectActor?.AsT1, (TClearFunction)null);
			ChargeSlashScanEffectMap.Remove(id);
		}
		else
		{
			Log.Instance.Error((ELogModule)276, (ELogAuthor)32, "[StopChargeSlashScanEffect] data is null", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
	}

	public void StopAllChargeSlashScanEffect()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		foreach (SpecificScanEffectData value in ChargeSlashScanEffectMap.Values)
		{
			ActorSystem.Instance.Put("StopAllChargeSlashScanEffect", (AActor)(object)value.EffectActor?.AsT1, (TClearFunction)null);
		}
		ChargeSlashScanEffectMap.Clear();
	}

	public static ChargeSlashGameplayController GetOrCreateInstance()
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
		_Instance = new ChargeSlashGameplayController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ChargeSlashGameplayController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
