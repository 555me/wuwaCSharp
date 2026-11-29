using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhotoFilterToggleItem : UiPanelBase
{
	private enum EChildType
	{
		OptionNameText,
		OptionButton
	}

	private bool CurrentOptionState = true;

	private Action<bool, bool>? SetSubOptionVisible;

	private Action? DeselectOnFilterItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickedButton)) };
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer = new LevelSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(1)).RootUIComp));
	}

	protected override void OnBeforeShow()
	{
		CurrentOptionState = PhotographModel.Instance.GetFilterToggleState();
		ExecuteOption(isByClickToggle: false);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
	}

	public void Initialize()
	{
		string textStringId = "CameraFlitercontroller";
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, textStringId);
	}

	public void BindSetSubOptionVisible(Action<bool, bool> setSubOptionVisible)
	{
		SetSubOptionVisible = setSubOptionVisible;
	}

	public void BindDeselectOnFilterItem(Action deselectOnFilterItem)
	{
		DeselectOnFilterItem = deselectOnFilterItem;
	}

	private void OnClickedButton()
	{
		CurrentOptionState = !CurrentOptionState;
		PhotographModel.Instance.SetFilterToggleState(CurrentOptionState);
		ExecuteOption();
	}

	private void SetToggleState(bool state, bool needAnim = true)
	{
		string sequenceName = (state ? "ClickL" : "ClickR");
		LevelSequencePlayer?.PlayLevelSequenceByName(sequenceName);
		if (!needAnim)
		{
			LevelSequencePlayer?.StopSequenceByKey(sequenceName, needEvent: false, toLastFrame: true);
		}
	}

	private void ExecuteOption(bool isByClickToggle = true)
	{
		SetToggleState(CurrentOptionState, needAnim: false);
		if (SetSubOptionVisible != null)
		{
			SetSubOptionVisible(CurrentOptionState, isByClickToggle);
		}
		if (!CurrentOptionState && DeselectOnFilterItem != null)
		{
			DeselectOnFilterItem();
		}
	}
}
