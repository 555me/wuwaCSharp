using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BuildingLevelUpView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private static class EComponentDefine
	{
		public const int Slider = 0;

		public const int ProgressText = 1;

		public const int FinishItem = 2;

		public const int FinishText = 3;

		public const int RewardTips = 4;

		public const int UnlockBtn = 5;

		public const int CloseBtn = 6;

		public const int Texture = 7;

		public const int BuildSuccessTexture = 8;

		public const int BuildSuccessDialog = 9;

		public const int BuildFrameTexture = 10;

		public const int LevelUpFrameBgTexture = 11;

		public const int LevelUpFrameTexture = 12;

		public const int BuildingItem = 13;
	}

	private UUISliderComponent Slider;

	private UiSequencePlayer? BuildingSequencePlayer;

	private bool IsPlayingBuildingSequence;

	private readonly BuildingLevelUpViewController Vc = new BuildingLevelUpViewController();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISliderComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUITexture)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action(Vc.CloseSelf)) };
	}

	protected override void OnStart()
	{
		Vc.RegisterView(this);
		Vc.Start();
		Slider = GetSlider(0);
		BuildingSequencePlayer = new UiSequencePlayer(GetItem(13));
		SetFillAmount(0f);
	}

	protected override void OnTick(float delta)
	{
		Vc.Tick(delta);
	}

	public void InitUnlock(int buildingId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Building buildingById = BuildingConfig.Instance.GetBuildingById(buildingId);
		EntrustRole entrustRoleById = BusinessConfig.Instance.GetEntrustRoleById(buildingById.AssociateRole);
		UUISliderComponent? slider = GetSlider(0);
		if (slider != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)slider).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(true);
			}
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			UUIItem rootComponent2 = ((ULGUIBehaviour)button).GetRootComponent();
			if (rootComponent2 != null)
			{
				rootComponent2.SetUIActive(false);
			}
		}
		UUIButtonComponent? button2 = GetButton(5);
		if (button2 != null)
		{
			button2.OnPointDownCallBack.Bind((Action)Vc.UnlockPress);
		}
		if (button2 != null)
		{
			button2.OnPointUpCallBack.Bind((Action)Vc.UnlockRelease);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Moonfiesta_StartBuild");
		LguiUtil.Instance.SetLocalTextNew(GetText(9), entrustRoleById.BuildSuccessDialog);
		SetTextureByPath(entrustRoleById.SmallHeadIcon, GetTexture(8));
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = GetItem(12);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
	}

	public void ShowUnlock()
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)button).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(false);
			}
		}
	}

	public void FinishUnlock(int buildingId)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(buildingId);
		UUISliderComponent? slider = GetSlider(0);
		if (slider != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)slider).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(false);
			}
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			UUIItem rootComponent2 = ((ULGUIBehaviour)button).GetRootComponent();
			if (rootComponent2 != null)
			{
				rootComponent2.SetUIActive(true);
			}
		}
		Building buildingById = BuildingConfig.Instance.GetBuildingById(buildingId);
		SetTextureByPath(buildingById.BuildingTexture, GetTexture(7));
		string levelUpIncreaseDesc = buildingDataById.GetLevelUpIncreaseDesc();
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(levelUpIncreaseDesc, true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "Moonfiesta_BuildingTips_Built");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Moonfiesta_ClickContinue");
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		UUIItem? item4 = GetItem(12);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
	}

	public void InitLevelUp(int buildingId)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		UUISliderComponent? slider = GetSlider(0);
		if (slider != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)slider).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(false);
			}
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			UUIItem rootComponent2 = ((ULGUIBehaviour)button).GetRootComponent();
			if (rootComponent2 != null)
			{
				rootComponent2.SetUIActive(false);
			}
		}
		UUIButtonComponent? button2 = GetButton(6);
		if (button2 != null)
		{
			UUIItem rootComponent3 = ((ULGUIBehaviour)button2).GetRootComponent();
			if (rootComponent3 != null)
			{
				rootComponent3.SetUIActive(false);
			}
		}
		Building buildingById = BuildingConfig.Instance.GetBuildingById(buildingId);
		SetTextureByPath(buildingById.BuildingTexture, GetTexture(7));
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		UUIItem? item4 = GetItem(12);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
	}

	public void ShowLevelUp()
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	public void FinishLevelUp(int buildingId)
	{
		BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(buildingId);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)button).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(true);
			}
		}
		string levelUpIncreaseDesc = buildingDataById.GetLevelUpIncreaseDesc();
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(levelUpIncreaseDesc, true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "Moonfiesta_BuildingTips_Built");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Moonfiesta_ClickContinue");
	}

	public void SetFillAmount(float fillAmount)
	{
		Slider.SetValue(fillAmount, true);
	}

	public void PlayBuildingLoopSequence(bool isPlay)
	{
		if (IsPlayingBuildingSequence != isPlay)
		{
			IsPlayingBuildingSequence = isPlay;
			if (isPlay)
			{
				BuildingSequencePlayer.PlaySequence("Loop");
			}
			else
			{
				BuildingSequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
			}
		}
	}
}
