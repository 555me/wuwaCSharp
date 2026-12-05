using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeBossChallengeDebuffItem : GridProxyAbstract<RoguelikeBossChallengeBuffData>
{
	private class EComponents
	{
		public const int SprBuffIcon = 0;

		public const int TexBuffIcon = 1;

		public const int TxtBuffName = 2;

		public const int TxtDesc = 3;

		public const int PnlNewTips = 4;

		public const int BtnDetail = 5;

		public const int ItemActive = 6;
	}

	protected RoguelikeBossChallengeBuffData? CurrentData;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnBtnDetailClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(RoguelikeBossChallengeBuffData data, bool isSelected, int gridIndex)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		Nullable val = RoguelikeConfig.Instance?.GetRogueTowerBuffConfig(data.Id);
		if (val.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			RogueTowerBuff value = val.Value;
			instance.SetLocalTextNew(text, value.Name);
			RefreshDesc(val.Value);
			value = val.Value;
			SetTextureByPath(value.Icon, GetTexture(1));
			GetItem(4).SetUIActive(data.IsNew);
			GetItem(6).SetUIActive(data.IsActive);
		}
	}

	public void SetNewTipsVisible(bool visible)
	{
		GetItem(4).SetUIActive(visible);
	}

	public bool IsCurrentBossBuff(int bossId)
	{
		RoguelikeBossChallengeBuffData? currentData = CurrentData;
		if (currentData == null)
		{
			return false;
		}
		return currentData.BossId == bossId;
	}

	public void PlayStartSequence()
	{
		SequencePlayer?.PlayOrReplaySequenceByName("Start");
	}

	public UUIButtonComponent? GetDetailBtn()
	{
		return GetButton(5);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		CurrentData = null;
	}

	private void RefreshDesc(RogueTowerBuff cfg)
	{
		RoguelikeBossChallengeBuffData? currentData = CurrentData;
		int num;
		string text;
		if (currentData == null)
		{
			num = 1;
		}
		else
		{
			num = (int)currentData.DescMode;
			if (num == 0)
			{
				text = cfg.BriefDesc;
				goto IL_0025;
			}
		}
		text = cfg.Describe;
		goto IL_0025;
		IL_0025:
		string textStringId = text;
		string[] args = ((num == 0) ? cfg.BriefDescParam() : cfg.DescParam());
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textStringId, args);
	}

	private void OnBtnDetailClick()
	{
		if (CurrentData != null)
		{
			UiManager.Instance.OpenView(EUiViewName.RoguelikeBossChallengeBuffDetailView, new int[2] { CurrentData.BossId, CurrentData.Id });
		}
	}
}
