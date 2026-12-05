using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRoguePanelFetter : UiPanelBase
{
	protected LevelSequencePlayer? LevelSequencePlayerInstance;

	protected GenericLayout<FetterItem, IRogueBattleRoleBondUpdateInfo>? FetterLayout;

	public Func<bool>? CheckCanOpenMenu;

	private bool VisibleState = true;

	private const int FETTER_DISPLAY_NUM = 5;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnBtnFetterClick)),
			(3, new Action<EToggleState>(OnTogFoldClick))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayerInstance = new LevelSequencePlayer(RootItem);
		LevelSequencePlayerInstance.BindSequenceCloseEvent(OnCloseEvent);
		FetterLayout = new GenericLayout<FetterItem, IRogueBattleRoleBondUpdateInfo>((UUILayoutBase)(object)GetVerticalLayout(0), OnCreateItem);
		RefreshTxt();
	}

	protected override void OnBeforeShow()
	{
		RefreshFetter();
	}

	public void RefreshFetter()
	{
		List<RoleBondInfo> allOwnedRoleBondData = RogueBattleModel.Instance.GetAllOwnedRoleBondData();
		List<IRogueBattleRoleBondUpdateInfo> list = new List<IRogueBattleRoleBondUpdateInfo>();
		foreach (RoleBondInfo item2 in allOwnedRoleBondData)
		{
			RogueBattleRoleBondUpdateInfo item = new RogueBattleRoleBondUpdateInfo
			{
				NewRoleBondInfo = item2,
				OldRoleBondInfo = item2,
				AddStar = 0
			};
			list.Add(item);
		}
		list.Sort(RogueBattleDefine.SortRogueBattleRoleBondUpdateInfo);
		List<IRogueBattleRoleBondUpdateInfo> data = ((list.Count > 5) ? list.GetRange(0, 5) : list);
		FetterLayout.RefreshByData(data);
	}

	private FetterItem OnCreateItem()
	{
		return new FetterItem
		{
			OpenMenuFunc = OnFetterItemClick
		};
	}

	private void OnBtnFetterClick()
	{
		if (CheckCanOpenMenu == null || CheckCanOpenMenu())
		{
			MapRogueController.Instance.OpenRogueFetterView();
		}
	}

	private void OnCloseEvent(string sequenceName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (sequenceName == "Close")
		{
			((ULGUIBehaviour)GetVerticalLayout(0)).RootUIComp.Get().SetUIActive(VisibleState);
			((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(VisibleState);
		}
	}

	private void OnTogFoldClick(EToggleState state)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		VisibleState = !VisibleState;
		RefreshTxt();
		((ULGUIBehaviour)GetVerticalLayout(0)).RootUIComp.Get().SetUIActive(true);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(true);
		if (VisibleState)
		{
			LevelSequencePlayerInstance.PlayOrReplaySequenceByName("Start");
		}
		else
		{
			LevelSequencePlayerInstance.PlayOrReplaySequenceByName("Close");
		}
	}

	private void OnFetterItemClick(IRogueBattleRoleBondUpdateInfo fetterData)
	{
		if (fetterData.NewRoleBondInfo.ConfigId != 0 && (CheckCanOpenMenu == null || CheckCanOpenMenu()))
		{
			MapRogueController.Instance.OpenRogueFetterView(fetterData.NewRoleBondInfo.ConfigId);
		}
	}

	private void RefreshTxt()
	{
		string textStringId = (VisibleState ? "RogueRes_BondMain_Open" : "RogueRes_BondMain_Close");
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId);
	}

	public void SetToggleVisible(bool bVisible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetExtendToggle(3)).RootUIComp.Get().SetUIActive(bVisible);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		UUIItem val = FetterLayout?.GetGridByDisplayIndex(0);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
