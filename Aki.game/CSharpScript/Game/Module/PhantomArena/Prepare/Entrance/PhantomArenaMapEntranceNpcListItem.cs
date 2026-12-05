using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

internal class PhantomArenaMapEntranceNpcListItem : GridProxyAbstract<int>
{
	private static class EComponents
	{
		public const int Toggle = 0;

		public const int TexNPC = 1;

		public const int PnlNor = 2;

		public const int TextNameNor = 3;

		public const int TextNum = 4;

		public const int PnlDone = 5;

		public const int TextNameDone = 6;

		public const int PnlLock = 7;

		public const int TextNameLock = 8;
	}

	private int ChallengeId;

	private UUIItem? CurrentStateUi;

	public Action<int>? SelectCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickItem)) };
	}

	private void OnClickItem(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GetExtendToggle(0).GetToggleState() != 0)
		{
			SelectCallBack?.Invoke(ChallengeId);
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
		}
	}

	protected override void OnStart()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)(() => GridIndex != ScrollViewDelegate?.GetSelectedGridIndex()));
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
		GetItem(2).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		GetItem(7).SetUIActive(false);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ChallengeId = data;
		EChallengeState permanentChallengeStateById = PhantomArenaModel.Instance.GetPermanentChallengeStateById(data);
		PhantomBattleChallenge phantomBattleChallengeConfig = PhantomArenaConfig.Instance.GetPhantomBattleChallengeConfig(data);
		PhantomBattleChallengeInfo? permanentChallengeData = PhantomArenaModel.Instance.GetPermanentChallengeData(data);
		bool flag = ((permanentChallengeData != null) ? permanentChallengeData.FinishConditions : null) == null || PhantomArenaModel.Instance.GetPermanentChallengeData(data).IsUncover;
		string textStringId = (flag ? phantomBattleChallengeConfig.NpcName : EPhantomArenaTextId.TextMysteryNpcName.ToString());
		UUIItem? currentStateUi = CurrentStateUi;
		if (currentStateUi != null)
		{
			currentStateUi.SetUIActive(false);
		}
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(phantomBattleChallengeConfig.NpcNumber, true);
		}
		switch (permanentChallengeStateById)
		{
		case EChallengeState.Lock:
			CurrentStateUi = GetItem(7);
			LguiUtil.Instance.TrySetLocalTextNew(GetText(8), textStringId);
			break;
		case EChallengeState.Pending:
			CurrentStateUi = GetItem(2);
			LguiUtil.Instance.TrySetLocalTextNew(GetText(3), textStringId);
			break;
		case EChallengeState.Finish:
			CurrentStateUi = GetItem(5);
			LguiUtil.Instance.TrySetLocalTextNew(GetText(6), textStringId);
			break;
		}
		UUIItem? currentStateUi2 = CurrentStateUi;
		if (currentStateUi2 != null)
		{
			currentStateUi2.SetUIActive(true);
		}
		if (flag)
		{
			TrySetTextureByPath(phantomBattleChallengeConfig.NpcMapHead, GetTexture(1));
			return;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("MysteryNpcHead");
		TrySetTextureByPath(resourcePath, GetTexture(1));
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, fireEvent, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, fireEvent, false, false);
		}
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}
}
