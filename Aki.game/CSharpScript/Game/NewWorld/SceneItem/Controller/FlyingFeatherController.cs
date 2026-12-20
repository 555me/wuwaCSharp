using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Effect.BluePrint.BP_FX_Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game.NewWorld.SceneItem.SpecificScanEffect;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Controller;

[TickController(0)]
public class FlyingFeatherController : ControllerBase
{
	private const string SCAN_EFFECT_CLASS_PATH = "/Game/Aki/Effect/BluePrint/BP_FX_Common/BP_Fx_Scanning_2_7.BP_Fx_Scanning_2_7_C";

	private int Uid = -1;

	private readonly Dictionary<int, SpecificScanEffectData> FlyingFeatherScanEffectMap = new Dictionary<int, SpecificScanEffectData>();

	private static FlyingFeatherController? _Instance;

	public static FlyingFeatherController Instance => _Instance;

	protected override void OnTick(float delta)
	{
		if (FlyingFeatherScanEffectMap.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (var (item, specificScanEffectData2) in FlyingFeatherScanEffectMap)
		{
			if (!specificScanEffectData2.Update(delta))
			{
				list.Add(item);
			}
		}
		foreach (int item2 in list)
		{
			StopFlyingFeatherScanEffect(item2);
		}
	}

	public int StartFlyingFeatherScanEffect(FTransformDouble transform)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)122, (ELogAuthor)32, "[FlyingFeatherController] StartChargeSlashScanEffect", default(ReadOnlySpan<(string, object)>));
		Uid++;
		ResourceSystem.Instance.LoadAsync<UClass>("/Game/Aki/Effect/BluePrint/BP_FX_Common/BP_Fx_Scanning_2_7.BP_Fx_Scanning_2_7_C", (Action<UClass, string>)((UClass? result, string _) =>
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			if (result == null)
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "加载飞雷神扫描特效失败", new ReadOnlySpan<(string, object)>(("path", (object)"/Game/Aki/Effect/BluePrint/BP_FX_Common/BP_Fx_Scanning_2_7.BP_Fx_Scanning_2_7_C")));
			}
			else
			{
				BP_Fx_Scanning_2_7_C bP_Fx_Scanning_2_7_C = ActorSystem.Instance.Spawn<BP_Fx_Scanning_2_7_C>(result.ClassStackOnlyPtr, transform, (AActor)null);
				if (bP_Fx_Scanning_2_7_C != null)
				{
					bP_Fx_Scanning_2_7_C.StartScanEffect();
					FlyingFeatherScanEffectMap.Add(Uid, new SpecificScanEffectData(Uid, OneOf<BP_DistortionWave_C, BP_Fx_Scanning_2_7_C>.op_Implicit(bP_Fx_Scanning_2_7_C), transform.GetLocation(), (ESpecificScanType)2));
				}
			}
		}), 100, "js_undefined");
		return Uid;
	}

	public void StopFlyingFeatherScanEffect(int id)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		SpecificScanEffectData valueOrDefault = FlyingFeatherScanEffectMap.GetValueOrDefault(id);
		if (valueOrDefault == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)32, "[StopFlyingFeatherScanEffect] data is null", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return;
		}
		ActorSystem.Instance.Put("StopChargeSlashScanEffect", (AActor)(object)valueOrDefault.EffectActor?.AsT2, (TClearFunction)null);
		FlyingFeatherScanEffectMap.Remove(id);
	}

	public void StopAllFlyingFeatherScanEffect()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (_, specificScanEffectData2) in FlyingFeatherScanEffectMap)
		{
			ActorSystem.Instance.Put("StopAllFlyingFeatherScanEffect", (AActor)(object)specificScanEffectData2.EffectActor?.AsT2, (TClearFunction)null);
		}
		FlyingFeatherScanEffectMap.Clear();
	}

	public static FlyingFeatherController GetOrCreateInstance()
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
		_Instance = new FlyingFeatherController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FlyingFeatherController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
