using System;
using CSharpScript.Game.Ui;

public class MechaSkillDescriptionViewData : UiViewData
{
	public int ModelId;

	public int SkillId;

	public bool IsTrial;

	public Action? OnCloseRequested;

	public Action<bool>? OnNextLevelExpandedChanged;

	public Action? OnBackClosed;

	public MechaSkillDescriptionViewData(int modelId, int skillId, bool isTrial, Action? onCloseRequested = null)
	{
		ModelId = modelId;
		SkillId = skillId;
		IsTrial = isTrial;
		OnCloseRequested = onCloseRequested;
	}
}
