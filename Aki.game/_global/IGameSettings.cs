using System;

public interface IGameSettings
{
	EFunction GameSettingId { get; }

	EGameSettingsValueType ValueType { get; }

	object GetCallbackOrGlobalKey { get; }

	Func<int, EGameSettingsApplyReason, bool>? ApplyCallback { get; }

	Func<float, EGameSettingsApplyReason, bool>? ApplyCallbackFloat { get; }

	Action<int, EGameSettingsApplyReason>? HandleDoneCallback { get; }

	Action<float, EGameSettingsApplyReason>? HandleDoneCallbackFloat { get; }

	Func<string> DumpCallback { get; }
}
