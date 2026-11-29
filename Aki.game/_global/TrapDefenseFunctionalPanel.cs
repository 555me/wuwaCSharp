using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TrapDefenseFunctionalPanel : BattleChildViewPanel
{
	private static class EComponentDefine
	{
		public const int BuffDetailBtn = 0;

		public const int MonsterTipsBtn = 1;

		public const int ExitBtn = 2;

		public const int TipsItem = 3;

		public const int Tips = 4;
	}

	protected UiSequencePlayer Sequence;

	protected UUIItem TipsItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnBuffDetailBtnClicked)),
			(1, new Action(OnMonsterTipsBtnClicked)),
			(2, new Action(OnExitBtnClicked))
		};
	}

	private void OnBuffDetailBtnClicked()
	{
		TrapDefenseModel.Instance.OpenViewBdSum();
	}

	private void OnMonsterTipsBtnClicked()
	{
		TrapDefenseModel.Instance.OpenViewMonster(null, ETrapDefenseMonsterTabType.MonsterWave);
	}

	private void OnExitBtnClicked()
	{
		TrapDefenseController.Instance.OpenPauseView();
	}

	public override void InitializeTemp()
	{
		TipsItem = GetItem(3);
		TipsItem.SetUIActive(false);
		Sequence = new UiSequencePlayer(TipsItem);
		Sequence.BindOnEndSequenceEvent(OnEndSequenceEvent);
		UpdateBdSumState();
	}

	private void OnEndSequenceEvent(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			TipsItem.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
	}

	public void SetTips(string tips)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(4), tips);
		TipsItem.SetUIActive(true);
		Sequence.PlaySequencePurely("Start");
	}

	public void HideTips()
	{
		Sequence.StopSequenceByKey("Start", needEvent: false, toLastFrame: true);
		Sequence.PlaySequencePurely("Close");
	}

	public void UpdateBdSumState()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		bool curInstIsRogue = TrapDefenseModel.Instance.GetCurInstIsRogue();
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(curInstIsRogue);
		}
	}
}
