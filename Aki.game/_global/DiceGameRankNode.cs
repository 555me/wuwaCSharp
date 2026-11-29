using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

internal sealed class DiceGameRankNode : AutoAttachItem<DiceGameRankNodeData>
{
	private class EComponents
	{
		public const int Button = 0;

		public const int CardContentRoot = 1;

		public const int ProgressFillRoot = 2;

		public const int ProgressBarSprite = 3;

		public const int SelectedNodeTexture = 4;

		public const int UnselectedNodeTexture = 5;

		public const int RankNameText = 6;

		public const int RankPanelRoot = 7;

		public const int SelectedNodeCompletedSprite = 8;

		public const int SelectionIndicatorSprite = 9;

		public const int UnselectedNodeCompletedSprite = 10;

		public const int ProgressBarBackgroundSprite = 11;

		public const int CardScaleRoot = 12;

		public const int NodeRoot = 13;
	}

	internal Action<DiceGameRankNode>? OnClick;

	internal Action<int>? OnSelected;

	private UUIItem? CardScaleRoot;

	private LevelSequencePlayer? CardSequence;

	private bool WasSelected;

	private bool HasEnteredView;

	private DiceGameEntryRankPanel? RankPanel;

	private int ActivityId;

	private int RankLevel;

	private int CurrentRank;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(Click));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		CardScaleRoot = GetItem(12);
		CardSequence = new LevelSequencePlayer(GetRootItem());
		CardSequence.BindSequenceCloseEvent(OnCardSequenceEnded);
		ConfigureProgressSegment();
		RankPanel = new DiceGameEntryRankPanel();
		RankPanel.CreateThenShowByActor(((UActorComponent)GetItem(7)).GetOwner());
	}

	protected override void OnBeforeHide()
	{
		StopCardSequences();
	}

	internal void StopCardSequences()
	{
		HasEnteredView = false;
		CardSequence?.StopPlayingSequence(needEvent: false, toLastFrame: false);
	}

	protected override void OnBeforeDestroy()
	{
		CardSequence?.Clear();
		CardSequence = null;
		CardScaleRoot = null;
		RankPanel?.Destroy();
		RankPanel = null;
	}

	protected override void OnRefreshItem(DiceGameRankNodeData data)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ActivityId = data.ActivityId;
		DiceGameRank rank = data.Rank;
		RankLevel = rank.RankLevel;
		CurrentRank = data.CurrentRank;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(6);
		rank = data.Rank;
		instance.SetLocalTextNew(text, rank.RankName);
		RankPanel?.Refresh(ActivityId, RankLevel, useSmallIcon: false, showStars: true, showRankEffect: true);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UpdateCurrentRank(CurrentRank);
		RefreshCardScale();
	}

	internal void PlayEntranceSequence()
	{
		if (RankLevel > 0 && CardSequence != null)
		{
			HasEnteredView = true;
			CardSequence.StopPlayingSequence(needEvent: false, toLastFrame: false);
			CardSequence.PlayLevelSequenceByName("Start");
			if (SelectState)
			{
				CardSequence.PlayLevelSequenceByName("Sle");
			}
		}
	}

	private void OnCardSequenceEnded(string _)
	{
		if (!IsDestroyOrDestroying)
		{
			UpdateCurrentRank(CurrentRank);
		}
	}

	private void PlaySelectionSequence(string sequenceName)
	{
		if (HasEnteredView)
		{
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null && rootItem.IsUIActiveInHierarchy() && CardSequence != null)
			{
				string sequenceName2 = ((sequenceName == "Sle") ? "UnSle" : "Sle");
				CardSequence.StopSequenceByKey(sequenceName2);
				CardSequence.PlayOrReplaySequenceByName(sequenceName);
			}
		}
	}

	private void ConfigureProgressSegment()
	{
		UUIItem item = GetItem(2);
		UUIItem item2 = GetItem(13);
		UUISprite sprite = GetSprite(3);
		if (item == null || item2 == null || sprite == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("FillRoot", item != null);
			buffer[1] = ("NodeRoot", item2 != null);
			buffer[2] = ("Fill", sprite != null);
			instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGameRankNode] 进度段组件缺失", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		float num = ((SourceView != null) ? (SourceView.GetItemSize() + SourceView.GetGap()) : GetRootItem().GetWidth());
		if (RankLevel == 1 && SourceView != null)
		{
			num = Math.Max(num, SourceView.GetViewSize());
		}
		item.SetWidth(num);
		item.SetAnchorOffsetX(item2.GetAnchorOffsetX() + DiceGameRankData.GetFilledSegmentOffset(num));
		((UUIItem)sprite).SetWidth(num);
		UUISprite? sprite2 = GetSprite(11);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetWidth(num);
		}
	}

	internal void UpdateCurrentRank(int currentRank)
	{
		ConfigureProgressSegment();
		CurrentRank = currentRank;
		bool uIActive = RankLevel > 0 && RankLevel <= CurrentRank;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(uIActive);
		}
		UUISprite? sprite2 = GetSprite(8);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(uIActive);
		}
		UUISprite? sprite3 = GetSprite(10);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(uIActive);
		}
		RefreshSelection();
	}

	private void Click()
	{
		OnClick?.Invoke(this);
	}

	public override void OnSelect()
	{
		RefreshSelection();
		RefreshCardScale();
		if (!WasSelected)
		{
			WasSelected = true;
			PlaySelectionSequence("Sle");
		}
		if (RankLevel > 0)
		{
			OnSelected?.Invoke(RankLevel);
		}
	}

	protected override void OnUnSelect()
	{
		RefreshSelection();
		RefreshCardScale();
		if (WasSelected)
		{
			WasSelected = false;
			PlaySelectionSequence("UnSle");
		}
	}

	protected override void OnMoveItem()
	{
		RefreshCardScale();
	}

	private void RefreshSelection()
	{
		UUITexture? texture = GetTexture(4);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(SelectState);
		}
		UUITexture? texture2 = GetTexture(5);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!SelectState);
		}
		UUISprite? sprite = GetSprite(9);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(SelectState);
		}
	}

	private void RefreshCardScale()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (CardScaleRoot != null && SourceView != null)
		{
			float cardScale = DiceGameRankData.GetCardScale(GetCurrentPosition(), SourceView.GetItemSize() + SourceView.GetGap());
			CardScaleRoot.SetUIItemScale(new FVector(cardScale, cardScale, 1f));
		}
	}

	public DiceGameRankNode()
		: base((AActor?)null)
	{
	}
}
