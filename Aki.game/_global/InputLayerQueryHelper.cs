using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;
using UnrealEngine;

public class InputLayerQueryHelper : IStaticVariableResetter
{
	private class ActionConfigCache<T> where T : struct
	{
		public readonly Dictionary<CSharpScript.Game.Input.EInputAction, T?> Configs = new Dictionary<CSharpScript.Game.Input.EInputAction, T?>();
	}

	private class MoveAxisToButtonConfigCache
	{
		public bool HasValue;

		public SInputActive? Config;
	}

	private static ConditionalWeakTable<BP_InputBase_C, ActionConfigCache<SInputHoldConfig>>? HoldConfigCache;

	private static ConditionalWeakTable<BP_InputBase_C, ActionConfigCache<SInputCaches>>? CacheConfigCache;

	private static ConditionalWeakTable<BP_InputBase_C, MoveAxisToButtonConfigCache>? MoveAxisToButtonConfigCaches;

	static InputLayerQueryHelper()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		HoldConfigCache = new ConditionalWeakTable<BP_InputBase_C, ActionConfigCache<SInputHoldConfig>>();
		CacheConfigCache = new ConditionalWeakTable<BP_InputBase_C, ActionConfigCache<SInputCaches>>();
		MoveAxisToButtonConfigCaches = new ConditionalWeakTable<BP_InputBase_C, MoveAxisToButtonConfigCache>();
	}

	public static void ResetStaticDefaultValue()
	{
		HoldConfigCache = null;
		CacheConfigCache = null;
		MoveAxisToButtonConfigCaches = null;
	}

	public static InputLayerQueryResult<T>? FindLayerResult<T>(List<InputLayer> inputLayers, Func<InputLayer, T> query, Func<T, bool> isValid)
	{
		foreach (InputLayer inputLayer in inputLayers)
		{
			T val = query(inputLayer);
			if (isValid(val))
			{
				return new InputLayerQueryResult<T>
				{
					Layer = inputLayer,
					Result = val
				};
			}
		}
		return null;
	}

	public static BP_InputBase_C? GetFirstBpInputComp(int unitId)
	{
		List<InputLayer> inputLayers = InputController.Instance.GetInputLayers(unitId);
		if (inputLayers == null)
		{
			return null;
		}
		return FindLayerResult(inputLayers, (InputLayer layer) => layer.GetBpInputComp(), (BP_InputBase_C bpInputComp) => bpInputComp != null)?.Result;
	}

	public static SInputHoldConfig? GetHoldConfig(int unitId, CSharpScript.Game.Input.EInputAction action)
	{
		List<InputLayer> inputLayers = InputController.Instance.GetInputLayers(unitId);
		if (inputLayers == null)
		{
			return null;
		}
		return FindLayerResult(inputLayers, (InputLayer layer) =>
		{
			BP_InputBase_C bpInputComp = layer.GetBpInputComp(action, EInputState.Hold);
			return (bpInputComp == null) ? ((SInputHoldConfig?)null) : GetCachedConfig(GetHoldConfigCache(), bpInputComp, action, (BP_InputBase_C inputComp) =>
			{
				SInputHoldConfig unrealHoldConfig = inputComp.GetUnrealHoldConfig((byte)action);
				SInputHoldConfig? result = (layer.IsCheckHoldConfigTime(action) ? ((unrealHoldConfig.触发时间 == 0f) ? ((SInputHoldConfig?)null) : new SInputHoldConfig?(unrealHoldConfig)) : new SInputHoldConfig?(unrealHoldConfig));
				return result;
			});
		}, (SInputHoldConfig? config) => config.HasValue)?.Result;
	}

	public static SInputCaches? GetCacheConfig(int unitId, CSharpScript.Game.Input.EInputAction action)
	{
		List<InputLayer> inputLayers = InputController.Instance.GetInputLayers(unitId);
		if (inputLayers == null)
		{
			return null;
		}
		return FindLayerResult(inputLayers, (InputLayer layer) =>
		{
			BP_InputBase_C bpInputComp = layer.GetBpInputComp();
			return (bpInputComp == null) ? ((SInputCaches?)null) : GetCachedConfig(GetCacheConfigCache(), bpInputComp, action, (BP_InputBase_C inputComp) =>
			{
				SInputCaches unrealCacheConfig = inputComp.GetUnrealCacheConfig((byte)action);
				return (unrealCacheConfig.按下 == 0f && unrealCacheConfig.抬起 == 0f && unrealCacheConfig.长按 == 0f) ? ((SInputCaches?)null) : new SInputCaches?(unrealCacheConfig);
			});
		}, (SInputCaches? config) => config.HasValue)?.Result;
	}

	public static SInputActive? GetMoveAxisToButtonConfig(int unitId)
	{
		List<InputLayer> inputLayers = InputController.Instance.GetInputLayers(unitId);
		if (inputLayers == null)
		{
			return null;
		}
		return FindLayerResult(inputLayers, (InputLayer layer) =>
		{
			BP_InputBase_C bpInputComp = layer.GetBpInputComp();
			return (bpInputComp == null) ? null : GetMoveAxisToButtonConfigByBp(bpInputComp);
		}, (SInputActive config) => (UnrealScriptStructProxy)(object)config != (UnrealScriptStructProxy)null)?.Result;
	}

	private static T? GetCachedConfig<T>(ConditionalWeakTable<BP_InputBase_C, ActionConfigCache<T>> cache, BP_InputBase_C bpInputComp, CSharpScript.Game.Input.EInputAction action, Func<BP_InputBase_C, T?> getter) where T : struct
	{
		ActionConfigCache<T> value = cache.GetValue(bpInputComp, (BP_InputBase_C _) => new ActionConfigCache<T>());
		if (!value.Configs.ContainsKey(action))
		{
			value.Configs[action] = getter(bpInputComp);
		}
		return value.Configs[action];
	}

	private static SInputActive? GetMoveAxisToButtonConfigByBp(BP_InputBase_C bpInputComp)
	{
		MoveAxisToButtonConfigCache value = GetMoveAxisToButtonConfigCaches().GetValue(bpInputComp, (BP_InputBase_C _) => new MoveAxisToButtonConfigCache());
		if (!value.HasValue)
		{
			SInputActive 激活移动输入映射按键事件 = bpInputComp.激活移动输入映射按键事件;
			TArray<SInputActiveCondition> val = 激活移动输入映射按键事件?.InputActiveConditionGroup;
			value.Config = ((val != null && val.Num() > 0) ? 激活移动输入映射按键事件 : null);
			value.HasValue = true;
		}
		return value.Config;
	}

	private static ConditionalWeakTable<BP_InputBase_C, ActionConfigCache<SInputHoldConfig>> GetHoldConfigCache()
	{
		if (HoldConfigCache == null)
		{
			HoldConfigCache = new ConditionalWeakTable<BP_InputBase_C, ActionConfigCache<SInputHoldConfig>>();
		}
		return HoldConfigCache;
	}

	private static ConditionalWeakTable<BP_InputBase_C, ActionConfigCache<SInputCaches>> GetCacheConfigCache()
	{
		if (CacheConfigCache == null)
		{
			CacheConfigCache = new ConditionalWeakTable<BP_InputBase_C, ActionConfigCache<SInputCaches>>();
		}
		return CacheConfigCache;
	}

	private static ConditionalWeakTable<BP_InputBase_C, MoveAxisToButtonConfigCache> GetMoveAxisToButtonConfigCaches()
	{
		if (MoveAxisToButtonConfigCaches == null)
		{
			MoveAxisToButtonConfigCaches = new ConditionalWeakTable<BP_InputBase_C, MoveAxisToButtonConfigCache>();
		}
		return MoveAxisToButtonConfigCaches;
	}
}
