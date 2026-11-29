using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class PhotographOptionSetup : PhotographSetupBase
{
	private enum EChildType
	{
		OptionNameText,
		OptionButton,
		RedDot
	}

	private int CurrentOptionIndex;

	private bool CurrentOptionState;

	private LevelSequencePlayer? ToggleLevelSequencePlayer;

	private Action<int>? OnIndexChanged;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickedButton)) };
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer = new LevelSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(1)).RootUIComp));
		ToggleLevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
		ToggleLevelSequencePlayer = null;
	}

	protected override void OnBeforeShow()
	{
		ToggleLevelSequencePlayer?.PlayLevelSequenceByName("Start02");
	}

	public override void Initialize(EPhotoSetupValueType setupValueType)
	{
		SetupValueType = setupValueType;
		Refresh();
		SetEnable(bEnable: true);
		RefreshRedDot();
	}

	public override void InitializeById(int setupId)
	{
		base.InitializeById(setupId);
		SetEnable(bEnable: true);
		RefreshRedDot();
	}

	private void RefreshRedDot()
	{
		UUIItem item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(IsPhotoSetupRedDotVisible());
		}
	}

	private void InitToggle(int optionIndex)
	{
		CurrentOptionIndex = optionIndex;
		SetOptionStateByIndex(CurrentOptionIndex);
		ExecuteOption();
	}

	public override void Refresh()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (SetupConfig.HasValue)
		{
			PhotoSetup value = SetupConfig.Value;
			if (value.Type == 0)
			{
				InitToggle((int)PhotographModel.Instance.GetPhotographOption(SetupValueType).GetValueOrDefault());
				value = SetupConfig.Value;
				string name = value.Name;
				UUIText text = GetText(0);
				LguiUtil.Instance.SetLocalTextNew(text, name);
			}
		}
	}

	public override void SetEnable(bool bEnable)
	{
		float alpha = (bEnable ? 1f : 0.5f);
		RootItem.SetAlpha(alpha);
		((ULGUIBehaviour)GetButton(1)).SetEnable(bEnable);
	}

	public void BindOnIndexChanged(Action<int> onIndexChanged)
	{
		OnIndexChanged = onIndexChanged;
	}

	private void OnClickedButton()
	{
		SetToggleState(!CurrentOptionState);
		SetOptionIndexByState(CurrentOptionState);
		ExecuteOption();
		if (OnIndexChanged != null)
		{
			OnIndexChanged(CurrentOptionIndex);
		}
		MarkPhotoSetupRedDotAsRead(() =>
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		});
	}

	private void SetOptionStateByIndex(int index)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhotoSetup value = SetupConfig.Value;
		int num = value.Options().Length - 1;
		SetToggleState(index == num, needAnim: false);
	}

	private void SetOptionIndexByState(bool state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhotoSetup value = SetupConfig.Value;
		int num = value.Options().Length - 1;
		CurrentOptionIndex = (state ? num : 0);
	}

	private void SetToggleState(bool state, bool needAnim = true)
	{
		CurrentOptionState = state;
		string sequenceName = (state ? "ClickL" : "ClickR");
		LevelSequencePlayer?.PlayLevelSequenceByName(sequenceName);
		if (!needAnim)
		{
			LevelSequencePlayer?.StopSequenceByKey(sequenceName, needEvent: false, toLastFrame: true);
		}
	}

	private void ExecuteOption()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhotographController instance = PhotographController.Instance;
		PhotoSetup value = SetupConfig.Value;
		instance.SetPhotographOption((EPhotoSetupValueType)value.ValueType, CurrentOptionIndex);
	}
}
