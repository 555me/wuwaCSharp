using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class BuildingItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int Texture = 0;

		public const int TipsSprite = 1;

		public const int LockTipsSprite = 2;

		public const int StateSprite = 3;

		public const int CanLevelUpItem = 4;

		public const int RedDotItem = 5;

		public const int InteractiveBtn = 6;

		public const int TipsItem = 7;

		public const int Name = 8;

		public const int NameItem = 9;
	}

	private LevelSequencePlayer SequencePlayer;

	public int BuildingId { get; }

	public BuildingItem(int buildingId)
	{
		BuildingId = buildingId;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISpriteTransition)),
			(2, typeof(UUISpriteTransition)),
			(3, typeof(UUISpriteTransition)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action(OpenBuildingTips)) };
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(HideBuildingTips);
	}

	protected override void OnBeforeShow()
	{
		AddEventListener();
		Refresh();
	}

	protected override void OnBeforeHide()
	{
		RemoveEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MoonChasingRefreshBuildingRedDot, (Action)RefreshRedDot);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MoonChasingRefreshBuildingRedDot, (Action)RefreshRedDot);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer.Clear();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		UUIItem rootComponent = ((ULGUIBehaviour)GetButton(6)).GetRootComponent();
		if (rootComponent == null)
		{
			return null;
		}
		return new UUIItem[2] { rootComponent, rootComponent };
	}

	private void OpenBuildingTips()
	{
		MoonChasingController.Instance.OpenBuildingTipsInfoView(BuildingId);
	}

	private void HideBuildingTips(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			bool isBuild = MoonChasingBuildingModel.Instance.GetBuildingDataById(BuildingId).IsBuild;
			SetTipsActive(value: false);
			GetItem(9).SetUIActive(isBuild);
			((UUIItem)GetTexture(0)).SetUIActive(isBuild);
		}
	}

	public void SetTipsActive(bool value)
	{
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(value);
		}
	}

	public void SetExhibitionMode(bool bHide)
	{
		bool isBuild = MoonChasingBuildingModel.Instance.GetBuildingDataById(BuildingId).IsBuild;
		SetTipsActive(!bHide);
		((UUIItem)GetTexture(0)).SetUIActive(!bHide || isBuild);
		GetItem(9).SetUIActive(!bHide);
	}

	public void SetBuildingItemActive(bool value)
	{
		bool isBuild = MoonChasingBuildingModel.Instance.GetBuildingDataById(BuildingId).IsBuild;
		RefreshRedDot();
		if (value)
		{
			string sequenceName = (isBuild ? "Close" : "Close01");
			SequencePlayer.StopSequenceByKey(sequenceName);
			SetTipsActive(value: true);
			((UUIItem)GetTexture(0)).SetUIActive(true);
			GetItem(9).SetUIActive(true);
			string sequenceName2 = (isBuild ? "Start" : "Start01");
			SequencePlayer.PlayLevelSequenceByName(sequenceName2);
		}
		else
		{
			string sequenceName3 = (isBuild ? "Close" : "Close01");
			SequencePlayer.PlayLevelSequenceByName(sequenceName3);
		}
		SetInteractive(value);
	}

	public void SetInteractive(bool value)
	{
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(value);
		}
	}

	private void SetBuildingTexture()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(BuildingId);
		Building buildingById = BuildingConfig.Instance.GetBuildingById(BuildingId);
		if (buildingDataById.IsUnlock)
		{
			if (!buildingDataById.IsBuild)
			{
				string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_BuildItemBUnlock");
				SetTextureByPath(resourcePath, GetTexture(0));
			}
			else
			{
				SetTextureByPath(buildingById.BuildingTexture, GetTexture(0));
			}
		}
	}

	private void SetStateSprite()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(BuildingId);
		string text = null;
		if (buildingDataById.IsMax)
		{
			text = UiResourceConfig.Instance.GetResourcePath("SP_TogPointMaxNor");
		}
		else if (buildingDataById.IsUnlock)
		{
			text = ((buildingDataById.Level != 0) ? UiResourceConfig.Instance.GetResourcePath("SP_TogPointNor") : UiResourceConfig.Instance.GetResourcePath("SP_TogPointUnLock"));
		}
		else
		{
			text = UiResourceConfig.Instance.GetResourcePath("SP_TogPointNorLock");
		}
		UUISpriteTransition uiSpriteTransition = GetUiSpriteTransition(3);
		UniTaskExtensions.Forget(SetSpriteTransitionByPath(text, uiSpriteTransition, (EUISelectableSelectionState)0));
	}

	private void SetTipsSprite()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(BuildingId);
		Building buildingById = BuildingConfig.Instance.GetBuildingById(BuildingId);
		UUISpriteTransition uiSpriteTransition = GetUiSpriteTransition(1);
		((ULGUIBehaviour)uiSpriteTransition).RootUIComp.Get().SetUIActive(buildingDataById.IsUnlock);
		Nullable val = null;
		if (buildingDataById.IsMax)
		{
			val = FColor.FromHex("#ecb138");
		}
		else if (buildingDataById.IsUnlock)
		{
			val = ((buildingDataById.Level != 0) ? new Nullable(FColor.FromHex("#b49570")) : new Nullable(FColor.FromHex("#595854")));
		}
		else
		{
			val = FColor.FromHex("#ffffff");
		}
		UniTaskExtensions.Forget(SetSpriteTransitionByPath(buildingById.TipsSprite, uiSpriteTransition, (EUISelectableSelectionState)5));
		uiSpriteTransition.TransitionInfo.NormalTransition.Color = val.Value;
	}

	private void SetLockTipsSprite()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(BuildingId);
		((ULGUIBehaviour)GetUiSpriteTransition(2)).RootUIComp.Get().SetUIActive(!buildingDataById.IsUnlock);
	}

	private void SetLevelUpItem()
	{
		BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(BuildingId);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(buildingDataById.IsAvailableLevelUp);
		}
	}

	private void SetRedDot()
	{
		BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(BuildingId);
		bool uIActive = MoonChasingBuildingModel.Instance.CheckBuildingRedDotState(buildingDataById);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshRedDot()
	{
		SetRedDot();
	}

	private void SetName()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Building buildingById = BuildingConfig.Instance.GetBuildingById(BuildingId);
		UUIText text = GetText(8);
		LguiUtil.Instance.SetLocalTextNew(text, buildingById.Name);
	}

	public void Refresh()
	{
		SetBuildingTexture();
		SetTipsSprite();
		SetLockTipsSprite();
		SetStateSprite();
		SetLevelUpItem();
		SetRedDot();
		SetName();
	}
}
