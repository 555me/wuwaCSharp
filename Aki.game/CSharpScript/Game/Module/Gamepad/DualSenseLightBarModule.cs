using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Gamepad;

public class DualSenseLightBarModule
{
	private readonly SortedDictionary<int, string> ActiveEffects = new SortedDictionary<int, string>();

	public bool Set(string id)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigDualSenseLightBarById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)283, (ELogAuthor)82, "DualSenseLightBar 配置不存在, Set 被拒", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
			return false;
		}
		DualSenseLightBar value = config.Value;
		int priority = value.Priority;
		if (ActiveEffects.TryGetValue(priority, out string value2) && value2 != id)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Old", value2);
			buffer[1] = ("New", id);
			buffer[2] = ("Priority", priority);
			instance.Info((ELogModule)283, (ELogAuthor)82, "同优先级灯效互相替换", (ReadOnlySpan<(string, object)>)buffer);
		}
		ActiveEffects[priority] = id;
		(int, string)? top = GetTop();
		if (top.HasValue && top.GetValueOrDefault().Item2 == id)
		{
			ApplyConfig(value);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("Id", id);
			buffer2[1] = ("Priority", priority);
			buffer2[2] = ("CurrentTop", top?.Item2 ?? "");
			instance2.Info((ELogModule)283, (ELogAuthor)82, "低优先级灯效记住排队, 暂不显示", (ReadOnlySpan<(string, object)>)buffer2);
		}
		return true;
	}

	public bool Remove(string id)
	{
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		int? num = null;
		foreach (KeyValuePair<int, string> activeEffect in ActiveEffects)
		{
			if (activeEffect.Value == id)
			{
				num = activeEffect.Key;
				break;
			}
		}
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			(int, string)? top = GetTop();
			bool num2 = top.HasValue && top.GetValueOrDefault().Item2 == id;
			ActiveEffects.Remove(valueOrDefault);
			if (!num2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Id", id);
				buffer[1] = ("Priority", valueOrDefault);
				instance.Info((ELogModule)283, (ELogAuthor)82, "移除非顶层灯效, 显示不变", (ReadOnlySpan<(string, object)>)buffer);
				return true;
			}
			(int, string)? top2 = GetTop();
			if (top2.HasValue)
			{
				(int, string) valueOrDefault2 = top2.GetValueOrDefault();
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("Removed", id);
				buffer2[1] = ("Restore", valueOrDefault2.Item2);
				buffer2[2] = ("Priority", valueOrDefault2.Item1);
				instance2.Info((ELogModule)283, (ELogAuthor)82, "顶层灯效移除, 恢复次高优先级", (ReadOnlySpan<(string, object)>)buffer2);
				Nullable config = ConfigDualSenseLightBarById.GetConfig(valueOrDefault2.Item2, true);
				if (config.HasValue)
				{
					ApplyConfig(config.Value);
				}
				else
				{
					Log.Instance.Error((ELogModule)283, (ELogAuthor)82, "恢复灯效时配置不存在, 清灯", new ReadOnlySpan<(string, object)>(("Id", (object)valueOrDefault2.Item2)));
					ClearDevice();
				}
			}
			else
			{
				Log.Instance.Info((ELogModule)283, (ELogAuthor)82, "顶层灯效移除, 栈空清灯", new ReadOnlySpan<(string, object)>(("Removed", (object)id)));
				ClearDevice();
			}
			return true;
		}
		Log.Instance.Info((ELogModule)283, (ELogAuthor)82, "移除的灯效不在栈中", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		return false;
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
		foreach (KeyValuePair<int, string> activeEffect in ActiveEffects)
		{
			result = (activeEffect.Key, activeEffect.Value);
		}
		return result;
	}

	private static void ApplyConfig(DualSenseLightBar cfg)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		APlayerController val = ResolvePlayerController();
		if (val == null)
		{
			Log.Instance.Info((ELogModule)283, (ELogAuthor)82, "PlayerController 无效, 灯效只记账未下发", new ReadOnlySpan<(string, object)>(("Id", (object)cfg.Id)));
			return;
		}
		bool flag = cfg.WaveType == 2;
		float onDuration = cfg.OnDuration;
		float num = ((cfg.WaveType == 0) ? 0f : cfg.OffDuration);
		TArray<FColor> val2 = new TArray<FColor>();
		for (int i = 0; i < cfg.ColorsLength; i++)
		{
			Nullable val3 = cfg.Colors(i);
			if (val3.HasValue)
			{
				Color valueOrDefault = val3.GetValueOrDefault();
				val2.Add(new FColor(ToByte(valueOrDefault.R), ToByte(valueOrDefault.G), ToByte(valueOrDefault.B), byte.MaxValue));
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("Id", cfg.Id);
		buffer[1] = ("WaveType", cfg.WaveType);
		buffer[2] = ("OnSec", onDuration);
		buffer[3] = ("OffSec", num);
		buffer[4] = ("ColorNum", val2.Num());
		buffer[5] = ("Priority", cfg.Priority);
		instance.Info((ELogModule)283, (ELogAuthor)82, "应用 DualSenseLightBar 灯带效果", (ReadOnlySpan<(string, object)>)buffer);
		UTriggerEffectBPLibrary.SetLightEffectColorCycle(val, ref val2, flag, onDuration, num, 1f);
		static byte ToByte(float v)
		{
			return (byte)Math.Clamp((int)MathF.Round(v * 255f), 0, 255);
		}
	}

	private static void ClearDevice()
	{
		APlayerController? val = ResolvePlayerController();
		if (val == null)
		{
			Log.Instance.Info((ELogModule)283, (ELogAuthor)82, "PlayerController 无效, 停轮转但清灯包未下发", default(ReadOnlySpan<(string, object)>));
		}
		UTriggerEffectBPLibrary.ClearLightEffectColorCycle(val);
	}

	private static APlayerController? ResolvePlayerController()
	{
		if (Global.CharacterController != null)
		{
			return (APlayerController?)(object)Global.CharacterController;
		}
		if (GlobalData.World == null)
		{
			return null;
		}
		return UGameplayStatics.GetPlayerController((UObject)(object)GlobalData.World, 0);
	}
}
