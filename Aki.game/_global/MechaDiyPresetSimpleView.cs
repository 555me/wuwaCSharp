using UnrealEngine;

public class MechaDiyPresetSimpleView : MechaDiyPresetViewBase
{
	protected override void InitView()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		GetItem(13).SetUIActive(true);
		GetItem(14).SetUIActive(false);
		((ULGUIBehaviour)GetButton(19)).RootUIComp.Get().SetUIActive(false);
	}

	protected override void OnAfterShow()
	{
		CustomPresetTab.SetUiActive(visibility: false);
		RecommendedPresetTab.SetUiActive(visibility: false);
		SinglePresetTab.SetUiActive(visibility: true);
		SinglePresetTab.Refresh(EMechaDiyPresetMode.Custom, isSelected: true);
	}

	protected override EMechaDiyPresetActionButtonState GetActionButtonState(bool hasPreset)
	{
		if (CustomSelection == EMechaDiyCustomPresetSelection.SavedPreset)
		{
			if (!hasPreset)
			{
				return EMechaDiyPresetActionButtonState.Hidden;
			}
			return EMechaDiyPresetActionButtonState.NotApplicable;
		}
		return base.GetActionButtonState(hasPreset);
	}
}
