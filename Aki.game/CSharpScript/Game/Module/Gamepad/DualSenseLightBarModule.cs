using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Gamepad;

public class DualSenseLightBarModule
{
	private readonly Dictionary<string, (int Priority, long Seq)> ActiveEffects = new Dictionary<string, (int, long)>();

	private long seqCounter;

	public bool Set(string id)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigDualSenseLightBarById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)286, (ELogAuthor)82, "DualSenseLightBar 配置不存在, Set 被拒", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
			return false;
		}
		DualSenseLightBar value = config.Value;
		int priority = value.Priority;
		ActiveEffects[id] = (priority, ++seqCounter);
		(int, string)? top = GetTop();
		if (top.HasValue && top.GetValueOrDefault().Item2 == id)
		{
			ApplyConfig(value);
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Id", id);
			buffer[1] = ("Priority", priority);
			buffer[2] = ("CurrentTop", top?.Item2 ?? "");
			instance.Info((ELogModule)286, (ELogAuthor)82, "低优先级灯效记住排队, 暂不显示", (ReadOnlySpan<(string, object)>)buffer);
		}
		return true;
	}

	public bool Remove(string id)
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		if (!ActiveEffects.TryGetValue(id, out (int, long) value))
		{
			return false;
		}
		(int, string)? top = GetTop();
		bool num = top.HasValue && top.GetValueOrDefault().Item2 == id;
		ActiveEffects.Remove(id);
		if (!num)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", id);
			buffer[1] = ("Priority", value.Item1);
			instance.Info((ELogModule)286, (ELogAuthor)82, "移除非显示条灯效, 显示不变", (ReadOnlySpan<(string, object)>)buffer);
			return true;
		}
		(int, string)? top2 = GetTop();
		if (top2.HasValue)
		{
			(int, string) valueOrDefault = top2.GetValueOrDefault();
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("Removed", id);
			buffer2[1] = ("Restore", valueOrDefault.Item2);
			buffer2[2] = ("Priority", valueOrDefault.Item1);
			instance2.Info((ELogModule)286, (ELogAuthor)82, "显示条灯效移除, 重新仲裁恢复", (ReadOnlySpan<(string, object)>)buffer2);
			Nullable config = ConfigDualSenseLightBarById.GetConfig(valueOrDefault.Item2, true);
			if (config.HasValue)
			{
				ApplyConfig(config.Value);
			}
			else
			{
				Log.Instance.Error((ELogModule)286, (ELogAuthor)82, "恢复灯效时配置不存在, 清灯", new ReadOnlySpan<(string, object)>(("Id", (object)valueOrDefault.Item2)));
				ClearDevice();
			}
		}
		else
		{
			Log.Instance.Info((ELogModule)286, (ELogAuthor)82, "显示条灯效移除, 栈空清灯", new ReadOnlySpan<(string, object)>(("Removed", (object)id)));
			ClearDevice();
		}
		return true;
	}

	public void ClearAll(bool clearDevice = true)
	{
		ActiveEffects.Clear();
		if (clearDevice)
		{
			ClearDevice();
		}
	}

	public string GetCurrentId()
	{
		(int, string)? top = GetTop();
		if (!top.HasValue)
		{
			return "";
		}
		return top.GetValueOrDefault().Item2;
	}

	private (int Priority, string Id)? GetTop()
	{
		(int, string)? result = null;
		long num = long.MinValue;
		foreach (KeyValuePair<string, (int, long)> activeEffect in ActiveEffects)
		{
			if (result.HasValue)
			{
				(int, string) valueOrDefault = result.GetValueOrDefault();
				if (activeEffect.Value.Item1 <= valueOrDefault.Item1 && (activeEffect.Value.Item1 != valueOrDefault.Item1 || activeEffect.Value.Item2 <= num))
				{
					continue;
				}
			}
			result = (activeEffect.Value.Item1, activeEffect.Key);
			num = activeEffect.Value.Item2;
		}
		return result;
	}

	private static void ApplyConfig(DualSenseLightBar cfg)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = cfg.WaveType == 2;
		float onDuration = cfg.OnDuration;
		float num = ((cfg.WaveType == 0) ? 0f : cfg.OffDuration);
		TArray<FColor> val = new TArray<FColor>();
		for (int i = 0; i < cfg.ColorsLength; i++)
		{
			Nullable val2 = cfg.Colors(i);
			if (val2.HasValue)
			{
				Color valueOrDefault = val2.GetValueOrDefault();
				val.Add(new FColor(ToByte(valueOrDefault.R), ToByte(valueOrDefault.G), ToByte(valueOrDefault.B), byte.MaxValue));
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("Id", cfg.Id);
		buffer[1] = ("WaveType", cfg.WaveType);
		buffer[2] = ("OnSec", onDuration);
		buffer[3] = ("OffSec", num);
		buffer[4] = ("ColorNum", val.Num());
		buffer[5] = ("Priority", cfg.Priority);
		instance.Info((ELogModule)286, (ELogAuthor)82, "应用 DualSenseLightBar 灯带效果", (ReadOnlySpan<(string, object)>)buffer);
		UTriggerEffectBPLibrary.SetLightEffectColorCycleDefaultController(ref val, flag, onDuration, num, 1f);
		static byte ToByte(float v)
		{
			return (byte)Math.Clamp((int)MathF.Round(v * 255f), 0, 255);
		}
	}

	private static void ClearDevice()
	{
		UTriggerEffectBPLibrary.ClearLightEffectColorCycleDefaultController();
	}
}
