using UnrealEngine;

public class MechaDiyPresetSimpleView : MechaDiyPresetViewBase
{
	protected override void InitView()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		CustomPresetTab.SetUiActive(visibility: false);
		RecommendedPresetTab.SetUiActive(visibility: false);
		SinglePresetTab.SetUiActive(visibility: true);
		SinglePresetTab.Refresh(EMechaDiyPresetMode.Custom, isSelected: true);
		GetItem(13).SetUIActive(true);
		GetItem(14).SetUIActive(false);
		((ULGUIBehaviour)GetButton(19)).RootUIComp.Get().SetUIActive(false);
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
