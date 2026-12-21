using System;
using CSharpScript.Game.Ui;

public class MechaSkillDescriptionViewData : UiViewData
{
	public int ModelId;

	public int SkillId;

	public bool UpgradeEntranceEnabled;

	public EMechaSystemMode SystemMode;

	public Action? OnCloseRequested;

	public Action<bool>? OnNextLevelExpandedChanged;

	public Action? OnBackClosed;

	public MechaSkillDescriptionViewData(int modelId, int skillId, bool upgradeEntranceEnabled, EMechaSystemMode systemMode, Action? onCloseRequested = null)
	{
		ModelId = modelId;
		SkillId = skillId;
		UpgradeEntranceEnabled = upgradeEntranceEnabled;
		SystemMode = systemMode;
		OnCloseRequested = onCloseRequested;
	}
}
