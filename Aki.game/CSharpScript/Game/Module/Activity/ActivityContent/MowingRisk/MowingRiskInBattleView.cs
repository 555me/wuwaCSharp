using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingRiskInBattleView : BattleVisibleChildView
{
	private static class EComponent
	{
		public const int Button = 0;

		public const int LevelText = 1;

		public const int ProgressSprite = 2;
	}

	private static class EVisibleReason
	{
		public const int Default = 1;
	}

	private UiSequencePlayer? Player;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.MiniMap);
		SetVisible(1, bVisible: false);
		AddEventListeners();
	}

	public override void Reset()
	{
		base.Reset();
		RemoveEventListeners();
	}

	protected override void OnStart()
	{
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		Player = new UiSequencePlayer(GetRootItem());
		Player.LiteJumpToEnd("Start");
	}

	protected override void OnBeforeDestroy()
	{
		Player?.LiteExit();
		Player = null;
	}

	private void OnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.MowingBuffView, EMowingBuffViewUsage.InBattle);
	}

	private void OnInputBuffAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification _)
	{
		if (actionType == InputDistributeDefine.EActionType.Release && ActivityMowingRiskController.Instance.CheckInInstanceDungeon())
		{
			UiManager.Instance.OpenView(EUiViewName.MowingBuffView, EMowingBuffViewUsage.InBattle);
		}
	}

	private void AddEventListeners()
	{
		EventSystem.Instance.Add<IMowingRiskInBattleRootData>(EEventName.MowingRiskInBattleRootUpdate, HandleMowingRiskInBattleRootUpdate);
		EventSystem.Instance.Add(EEventName.MowingRiskOnNeedPlayLevelUpSequence, (Action)HandleMowingRiskOnNeedPlayLevelUpSequence);
		InputDistributeController.Instance.BindAction("割草BUFF信息", OnInputBuffAction);
		InputDistributeController.Instance.BindAction("割草BUFF信息PC触摸板", OnInputBuffAction);
	}

	private void RemoveEventListeners()
	{
		EventSystem.Instance.Remove(EEventName.MowingRiskInBattleRootUpdate, (Delegate)new Action<IMowingRiskInBattleRootData>(HandleMowingRiskInBattleRootUpdate));
		EventSystem.Instance.Remove(EEventName.MowingRiskOnNeedPlayLevelUpSequence, (Action)HandleMowingRiskOnNeedPlayLevelUpSequence);
		InputDistributeController.Instance.UnBindAction("割草BUFF信息", OnInputBuffAction);
		InputDistributeController.Instance.UnBindAction("割草BUFF信息PC触摸板", OnInputBuffAction);
	}

	public void CustomSetActive(bool active)
	{
		SetVisible(1, active);
	}

	public void RefreshByCustomData(IMowingRiskInBattleRootData data)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(data.LevelText, true);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			sprite.SetFillAmount(data.ProgressPercentage);
		}
	}

	private void HandleMowingRiskInBattleRootUpdate(IMowingRiskInBattleRootData data)
	{
		RefreshByCustomData(data);
	}

	private void HandleMowingRiskOnNeedPlayLevelUpSequence()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Player?.LitePlayAsync("Start");
	}
}
