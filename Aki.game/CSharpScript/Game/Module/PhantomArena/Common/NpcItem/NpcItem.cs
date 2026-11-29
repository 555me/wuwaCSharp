using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.NpcItem;

public class NpcItem : GridProxyAbstract<GymChallengeData>
{
	private static class EComponents
	{
		public const int ToggleNpc = 0;

		public const int TextureBgBlue = 1;

		public const int TextureBgRed = 2;

		public const int TextureMain = 3;

		public const int TextName = 4;

		public const int TextureTitle = 5;

		public const int TextureMask = 6;

		public const int PanelLock = 7;

		public const int PanelLine = 8;

		public const int PanelFinish = 9;
	}

	public GymChallengeData? ChallengeData;

	public Action<GymChallengeData, int, EToggleState>? CallbackOnClick;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUITexture)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnUndeterminedClicked);
	}

	public override void Refresh(GymChallengeData data, bool isSelected, int gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ChallengeData = data;
		EChallengeState challengeStateById = PhantomArenaModel.Instance.GetChallengeStateById(data.Id);
		bool flag = challengeStateById == EChallengeState.Lock;
		bool uIActive = challengeStateById == EChallengeState.Finish;
		PhantomBattleChallenge phantomBattleChallengeConfig = PhantomArenaConfig.Instance.GetPhantomBattleChallengeConfig(data.Id);
		SetSelected(isSelected);
		((UUIItem)GetTexture(5)).SetUIActive(data.IsLast);
		((UUIItem)GetTexture(2)).SetUIActive(data.IsLast);
		((UUIItem)GetTexture(1)).SetUIActive(!data.IsLast);
		GetItem(7).SetUIActive(flag && data.IsLast);
		GetItem(8).SetUIActive(!data.IsLast);
		GetItem(9).SetUIActive(uIActive);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(4), phantomBattleChallengeConfig.NpcName);
		TrySetTextureByPath(phantomBattleChallengeConfig.NpcIcon, GetTexture(3));
	}

	public void SetSelected(bool isSelected)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = PhantomArenaModel.Instance.IsChallengeLock(ChallengeData?.Id ?? 0);
		EToggleState val = (EToggleState)((!flag & isSelected) ? 1 : 0);
		EToggleState val2 = (EToggleState)(flag ? 2 : ((int)val));
		GetExtendToggle(0).SetToggleState(val2, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(isSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(isSelected: false);
	}

	private void OnUndeterminedClicked()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (CallbackOnClick != null && ChallengeData != null)
		{
			EToggleState toggleState = GetExtendToggle(0).GetToggleState();
			CallbackOnClick(ChallengeData, GridIndex, toggleState);
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (CallbackOnClick != null && ChallengeData != null)
		{
			EToggleState toggleState2 = GetExtendToggle(0).GetToggleState();
			CallbackOnClick(ChallengeData, GridIndex, toggleState2);
		}
	}
}
