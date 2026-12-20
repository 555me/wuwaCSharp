using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using UnrealEngine;

namespace CSharpScript.Game.Module.SeamlessTravel;

public class SeamlessTravelScreenEffect
{
	private SeamlessTravelContext? Context;

	private string? EffectPath;

	private EffectScreenPlayData_C? EffectData;

	private BP_ScreenEffectSystem_C? EffectSystemInst;

	private bool IsInitInternal;

	private float EffectStartTimeMs;

	private float EffectEndTimeMs;

	public bool IsInit => IsInitInternal;

	public void Init(SeamlessTravelContext config, Action<bool> callback)
	{
		Context = config;
		if (IsInit)
		{
			callback(obj: true);
			return;
		}
		EffectPath = Context.EffectPath;
		LoadEffectAsset((bool result) =>
		{
			IsInitInternal = true;
			callback(result);
		});
	}

	private void LoadEffectAsset(Action<bool> callback)
	{
		int? num = EffectPath?.Length;
		if ((!num.HasValue || num.GetValueOrDefault() == 0) ? true : false)
		{
			callback(obj: true);
			return;
		}
		ResourceSystem.Instance.LoadAsync<EffectScreenPlayData_C>(EffectPath, (Action<EffectScreenPlayData_C, string>)((EffectScreenPlayData_C? effectData, string path) =>
		{
			if (effectData == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("path", path);
				buffer[1] = ("ActorName", Global.BaseCharacter);
				instance.Error((ELogModule)212, (ELogAuthor)40, "[SeamlessTravelScreenEffect] 加载DA失败", (ReadOnlySpan<(string, object)>)buffer);
				callback(obj: false);
			}
			else
			{
				EffectData = effectData;
				EffectSystemInst = ScreenEffectSystem.GetInstance();
				float num2 = Math.Max(Context.EffectExpandTime, EffectData.Start);
				SeamlessTravelContext? context = Context;
				float num3 = ((context != null && context.FinishParams?.NotStopScreenEffect == true) ? Context.EffectCollapseTime : Math.Max(Context.EffectCollapseTime, EffectData.End));
				EffectStartTimeMs = num2 * 1000f;
				EffectEndTimeMs = num3 * 1000f;
				callback(obj: true);
			}
		}), (EResourceLoadPriority)102, "SeamlessTravel.ScreenEffect");
	}

	public void Tick(float delta)
	{
	}

	public void Destroy()
	{
		SeamlessTravelContext? context = Context;
		if (context == null || context.FinishParams?.NotStopScreenEffect != true)
		{
			BP_ScreenEffectSystem_C? effectSystemInst = EffectSystemInst;
			if (effectSystemInst != null && ((UnrealObject)effectSystemInst).IsValid())
			{
				EffectScreenPlayData_C? effectData = EffectData;
				if (effectData != null && ((UnrealObject)effectData).IsValid())
				{
					EffectSystemInst.DestroyScreenEffect(EffectData);
				}
			}
		}
		EffectSystemInst = null;
		EffectData = null;
	}

	public void AppearEffect(Action<bool> callback)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		if (!IsInit)
		{
			callback(obj: false);
			return;
		}
		BP_ScreenEffectSystem_C? effectSystemInst = EffectSystemInst;
		if (effectSystemInst != null && ((UnrealObject)effectSystemInst).IsValid())
		{
			EffectScreenPlayData_C? effectData = EffectData;
			if (effectData != null && ((UnrealObject)effectData).IsValid())
			{
				SetNeedRenderKuroToonDepth();
				ScreenEffectModel.Instance?.PlayScreenEffect(EffectPath);
				if (EffectStartTimeMs < 20f)
				{
					callback?.Invoke(obj: true);
					return;
				}
				TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					callback?.Invoke(obj: true);
				}), EffectStartTimeMs, (Stat)null, (string)null, true, 1f);
				return;
			}
		}
		callback(obj: false);
	}

	public void DisappearEffect(Action<bool> callback)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		if (!IsInit)
		{
			callback(obj: false);
			return;
		}
		BP_ScreenEffectSystem_C? effectSystemInst = EffectSystemInst;
		if (effectSystemInst != null && ((UnrealObject)effectSystemInst).IsValid())
		{
			EffectScreenPlayData_C? effectData = EffectData;
			if (effectData != null && ((UnrealObject)effectData).IsValid())
			{
				SeamlessTravelContext? context = Context;
				if (context != null && context.FinishParams?.NotStopScreenEffect == true)
				{
					EffectSystemInst.SetEffectExtraState(EffectData, Context.FinishParams.ScreenEffectExtraState);
				}
				else
				{
					ScreenEffectModel.Instance?.EndScreenEffectByPath(EffectPath);
				}
				if (EffectEndTimeMs < 20f)
				{
					UnsetNeedRenderKuroToonDepth();
					callback?.Invoke(obj: true);
					return;
				}
				TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					UnsetNeedRenderKuroToonDepth();
					callback?.Invoke(obj: true);
				}), EffectEndTimeMs, (Stat)null, (string)null, true, 1f);
				return;
			}
		}
		callback(obj: false);
	}

	public List<AActor> GetSeamlessTravelActors(ref List<AActor> arr)
	{
		BP_ScreenEffectSystem_C? effectSystemInst = EffectSystemInst;
		if (effectSystemInst != null && ((UnrealObject)effectSystemInst).IsValid())
		{
			arr.Add((AActor)(object)EffectSystemInst);
			AUIContainerActor ScreenEffectGeneralRoot = null;
			EffectSystemInst?.GetScreenEffectGeneralRoot(ref ScreenEffectGeneralRoot);
			AUIContainerActor val = ScreenEffectGeneralRoot;
			if (((UnrealObject)val).IsValid())
			{
				arr.Add((AActor)(object)val);
			}
		}
		return arr;
	}

	public static void SetNeedRenderKuroToonDepth()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.kuro.NeedRenderKuroToonDepth 1", (APlayerController)null);
	}

	public static void UnsetNeedRenderKuroToonDepth()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.kuro.NeedRenderKuroToonDepth 0", (APlayerController)null);
	}
}
