using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class QuestReviewNodeNormalItem : QuestReviewNodeItemBase
{
	private class ENodeNormalComponentDefine
	{
		public const int TextureQuest = 0;

		public const int SpriteLineHorizontalSolid = 1;

		public const int SpriteLineVerticalSolid = 2;

		public const int TextDesc = 3;

		public const int SpriteStartPoint = 4;

		public const int SpriteEndPoint = 5;

		public const int SpriteLineRoundSolid = 6;

		public const int SpriteDescLabel = 7;

		public const int ItemLineDotted = 8;

		public const int ItemLineSolid = 9;

		public const int SpriteLineHorizontalDotted = 10;

		public const int SpriteLineRoundDotted = 11;

		public const int SpriteLineVerticalDotted = 12;

		public const int ToggleNode = 13;

		public const int TextureSeq = 14;
	}

	private QuestReviewNodeData Data;

	private UUIItem RedDot;

	private UUISprite SpriteLineVertical
	{
		get
		{
			if (Data.LineType == EQuestReviewNodeLineType.Solid)
			{
				return GetSprite(2);
			}
			return GetSprite(12);
		}
	}

	private UUISprite SpriteLineHorizontal
	{
		get
		{
			if (Data.LineType == EQuestReviewNodeLineType.Solid)
			{
				return GetSprite(1);
			}
			return GetSprite(10);
		}
	}

	private UUISprite SpriteLineRound
	{
		get
		{
			if (Data.LineType == EQuestReviewNodeLineType.Solid)
			{
				return GetSprite(6);
			}
			return GetSprite(11);
		}
	}

	public QuestReviewNodeNormalItem(UUIItem redDot)
	{
		RedDot = redDot;
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (14, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (13, new Action<EToggleState>(OnToggleNodeClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<int>(EEventName.OnOpenQuestReviewDetail, OnOpenQuestReviewDetail);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnOpenQuestReviewDetail, (Delegate)new Action<int>(OnOpenQuestReviewDetail));
	}

	public override void Refresh(IQuestReviewNodeParam param)
	{
		Data = param.Data;
		GetRootItem().SetAlpha(1f);
		((UUIItem)SpriteLineHorizontal).SetAlpha(0.5f);
		((UUIItem)SpriteLineVertical).SetAlpha(0.5f);
		SetTextureByPath(Data.ImageSmall, GetTexture(0));
		SetTextureByPath(Data.ImageSmall, GetTexture(14));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), Data.TitleId);
		GetItem(8).SetUIActive(Data.LineType == EQuestReviewNodeLineType.Dotted);
		GetItem(9).SetUIActive(Data.LineType == EQuestReviewNodeLineType.Solid);
		int num = (Data.IsBranching ? 320 : 50);
		((UUIItem)SpriteLineVertical).SetHeight((float)num);
		((UUIItem)SpriteLineVertical).SetUIActive(Data.IsBranching);
		((UUIItem)GetSprite(4)).SetUIActive(!param.IsLastSlotEmpty);
		SetSpriteByPath(param.RoundIcon, GetSprite(4), setSize: false);
		RefreshLineColor(param);
		QuestReviewLineData questReviewLineDataById = QuestReviewModel.Instance.GetQuestReviewLineDataById(param.LineId);
		RedDot.SetUIActive(param.Data.HasRedDot && !questReviewLineDataById.IsDestroy);
	}

	public void SetToggleInteractive(bool interactive)
	{
		((UUISelectableComponent)GetExtendToggle(13)).SetSelfInteractive(interactive);
	}

	private void RefreshLineColor(IQuestReviewNodeParam param)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)SpriteLineVertical).SetColor(FColor.FromHex(param.LineColorHex));
		((UUIItem)SpriteLineHorizontal).SetColor(FColor.FromHex(param.LineColorHex));
		((UUIItem)SpriteLineRound).SetColor(FColor.FromHex(param.LineColorHex));
	}

	private void OnToggleNodeClick(EToggleState toggleState)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		QuestReviewController.Instance.OpenQuestNodeDetail(Data.Id);
		GetExtendToggle(13).SetToggleState((EToggleState)0, false, false, false);
		Data.HasRedDot = false;
		RedDot.SetUIActive(false);
	}

	private void OnOpenQuestReviewDetail(int nodeId)
	{
		QuestReviewNodeData data = Data;
		if (data != null && data.Id == nodeId)
		{
			RedDot.SetUIActive(false);
		}
	}
}
