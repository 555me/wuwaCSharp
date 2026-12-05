using System;

public class GameSettings : IGameSettings
{
	public EFunction GameSettingId { get; set; }

	public EGameSettingsValueType ValueType { get; set; }

	public object GetCallbackOrGlobalKey { get; set; }

	public Func<int, EGameSettingsApplyReason, bool>? ApplyCallback { get; set; }

	public Func<float, EGameSettingsApplyReason, bool>? ApplyCallbackFloat { get; set; }

	public Action<int, EGameSettingsApplyReason>? HandleDoneCallback { get; set; }

	public Action<float, EGameSettingsApplyReason>? HandleDoneCallbackFloat { get; set; }

	public Func<string> DumpCallback { get; set; }
}
