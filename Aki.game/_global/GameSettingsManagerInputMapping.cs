using System;
using System.Collections.Generic;

internal static class GameSettingsManagerInputMapping
{
	internal static bool ReApplyForInputMapping(this GameSettingsManager settings, EFunction id, EGameSettingsApplyReason reason)
	{
		if (settings.IsFloatSetting(id))
		{
			return settings.ReApply(id, reason, isLog: false);
		}
		int currentValueForInputMapping = GetCurrentValueForInputMapping(settings, id);
		return ApplyValueForInputMapping(settings, id, currentValueForInputMapping, reason);
	}

	private static int GetCurrentValueForInputMapping(GameSettingsManager settings, EFunction id)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		int? currentValue = settings.GetCurrentValue(id, isLog: false);
		if (currentValue.HasValue)
		{
			return currentValue.Value;
		}
		currentValue = settings.GetInitValue(id, isLog: false)?.Match<int>((Func<int, int>)((int i) => i), (Func<float, int>)((float f) => (int)f), (Func<double, int>)((double d) => (int)d));
		if (currentValue.HasValue)
		{
			return currentValue.Value;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("functionId", (int)id);
		buffer[1] = ("defaultValue", 0);
		instance.Warn((ELogModule)250, (ELogAuthor)65, "【GetCurrentValueSafely】当前选项不能正确获取数据来源, 使用【缺省值】", (ReadOnlySpan<(string, object)>)buffer);
		return 0;
	}

	private static bool ApplyValueForInputMapping(GameSettingsManager settings, EFunction id, int value, EGameSettingsApplyReason reason)
	{
		if (!settings.IsValid(id))
		{
			Log.Instance.Warn((ELogModule)250, (ELogAuthor)65, "在【应用】一个不符合条件的值", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return false;
		}
		Func<int, EGameSettingsApplyReason, bool> applyCallback = GameSettingsDefine.function2GameSettings.GetValueOrDefault(id).ApplyCallback;
		if (applyCallback == null)
		{
			Log.Instance.Info((ELogModule)250, (ELogAuthor)65, "[ApplyValue]该设置项不必应用", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return true;
		}
		return applyCallback(value, reason);
	}
}
