using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhantomBattleFettersObtainView : UiViewBase
{
	private enum EFettersObtainDefine
	{
		ObtainScroll,
		ConfirmButton
	}

	private Nullable FetterData;

	private GenericScrollView<PhantomFettersObtainItem>? FettersObtainScroll;

	public PhantomBattleFettersObtainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClose)) };
	}

	private ILayoutItem<PhantomFettersObtainItem> InitFettersItem(object data, UUIItem item, int index)
	{
		PhantomFettersObtainItem phantomFettersObtainItem = new PhantomFettersObtainItem(item);
		phantomFettersObtainItem.Init();
		phantomFettersObtainItem.Update((IFettersObtainData)data);
		phantomFettersObtainItem.BindOnItemButtonClickedCallback(OnOpenTrackView);
		return new LayoutItem<PhantomFettersObtainItem>
		{
			Key = index,
			Value = phantomFettersObtainItem
		};
	}

	protected override void OnStart()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetter fatterData = (PhantomFetter)OpenParam;
		FettersObtainScroll = new GenericScrollView<PhantomFettersObtainItem>(GetScrollViewWithScrollbar(0), InitFettersItem);
		ShowFettersObtainView(fatterData);
	}

	public void ShowFettersObtainView(PhantomFetter fatterData)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SetActive(visibility: true);
		FetterData = fatterData;
	}

	protected override void OnBeforeDestroy()
	{
		FettersObtainScroll.ClearChildren();
	}

	private void OnOpenTrackView(int id)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		AdventureGuideController instance = AdventureGuideController.Instance;
		EUiTabViewName monsterDetectView = EUiTabViewName.MonsterDetectView;
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(id);
		int? param;
		if (!calabashDevelopRewardByMonsterId.HasValue)
		{
			param = null;
		}
		else
		{
			CalabashDevelopReward valueOrDefault = calabashDevelopRewardByMonsterId.GetValueOrDefault();
			param = valueOrDefault.MonsterProbeId;
		}
		instance.JumpToTargetView(monsterDetectView, param);
	}

	private void OnClose()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleModel.Instance.CurrentSelectedFetter = FetterData.Value;
		CloseMe();
		EventSystem.Instance.Emit(EEventName.VisionFilterMonster);
		int? battleTeamFirstRoleId = RoleModel.Instance.GetBattleTeamFirstRoleId();
		if (battleTeamFirstRoleId.HasValue && !UiManager.Instance.IsViewShow(EUiViewName.VisionEquipmentView))
		{
			if (UiManager.Instance.IsViewShow(EUiViewName.PhantomBattleFettersView))
			{
				PhantomUtil.CloseAndOpenVisionEquipmentView(EUiViewName.PhantomBattleFettersView, battleTeamFirstRoleId.Value);
			}
			else
			{
				PhantomUtil.OpenVisionEquipmentView(battleTeamFirstRoleId.Value);
			}
		}
	}
}
