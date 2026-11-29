using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RecallQuest.Views;

public class RecallFunctionView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class ICalculateData
	{
		public int TotalGridNumber;

		public float OffsetWidth;

		public int HorizontalGridNum;

		public int VerticalGridNum;
	}

	private class ERecallFunctionComponent
	{
		public const int CaptionItem = 0;

		public const int AreaTexture = 1;

		public const int QuestText = 2;

		public const int QuestStateText = 3;

		public const int ChapterText = 4;

		public const int SmallChapterText = 5;

		public const int DragPanel = 6;

		public const int DragContentItem = 7;

		public const int LeftButton = 8;

		public const int RightButton = 9;

		public const int PageDotLayout = 10;

		public const int PageDotItem = 11;

		public const int QuitButton = 12;

		public const int TaskButton = 13;

		public const int GridItem = 14;

		public const int GridInsideLayout = 15;

		public const int BgTexture = 16;
	}

	private const int DRAG_PANEL_HEIGHT_ITEM_THRESHOLD = 8;

	private const float DRAG_PANEL_HEIGHT_SMALL = 595f;

	private const float DRAG_PANEL_HEIGHT_LARGE = 740f;

	private PopupCaptionItem? CaptionItem;

	private NoCircleAttachView<List<int>, RecallFunctionAttachGrid>? NoCircleExhibitionView;

	private FunctionTabLayout? TabLayout;

	private UUIItem? LeftButtonItem;

	private UUIItem? RightButtonItem;

	private readonly Dictionary<int, RecallFunctionAttachGrid> FunctionGridMap = new Dictionary<int, RecallFunctionAttachGrid>();

	private List<List<int>> DataList = new List<List<int>>();

	private ICalculateData CalculateData;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIGridLayout));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(MoveToLeft));
		num++;
		span2[num] = (9, new Action(MoveToRight));
		num++;
		span2[num] = (12, new Action(OnClickLeaveButton));
		BtnBindInfo = list2;
	}

	private void InitCaption()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCaptionClose);
	}

	private void OnCaptionClose()
	{
		CloseMe();
	}

	protected override void OnStart()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		InitCaption();
		LeftButtonItem = ((ULGUIBehaviour)GetButton(8)).RootUIComp.Get();
		RightButtonItem = ((ULGUIBehaviour)GetButton(9)).RootUIComp.Get();
		TabLayout = new FunctionTabLayout(GetItem(10));
		NoCircleExhibitionView = new NoCircleAttachView<List<int>, RecallFunctionAttachGrid>(((UActorComponent)GetItem(6)).GetOwner());
		UUIItem item = GetItem(7);
		item.SetUIActive(false);
		CalculateData = CalculateGridNum();
		ReSizeDragContentSize(0);
		NoCircleExhibitionView.CreateItems(((UActorComponent)item).GetOwner(), 0f, InitFunctionGrid);
		NoCircleExhibitionView.SetDragBeginCallback(HideTurnPageBtn);
		NoCircleExhibitionView.SetMoveMultiFactor(50f);
		NoCircleExhibitionView.SetPageLimitState(state: true);
		RefreshFunctionGrid();
		int currentSelectIndex = NoCircleExhibitionView.GetCurrentSelectIndex();
		TabLayout.SetToggleSelectByIndex(currentSelectIndex);
		RefreshTurnPageBtn(currentSelectIndex);
		RefreshBgTexture();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.FunctionGridSelected, OnFunctionGridSelected);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.FunctionGridSelected, (Delegate)new Action<int>(OnFunctionGridSelected));
	}

	private void OnFunctionGridSelected(int index)
	{
		TabLayout.SetToggleSelectByIndex(index);
		RefreshTurnPageBtn(index);
		ReSizeDragContentSize(index);
	}

	private void RefreshTurnPageBtn(int index)
	{
		int dataLength = NoCircleExhibitionView.GetDataLength();
		LeftButtonItem.SetUIActive(index > 0);
		RightButtonItem.SetUIActive(index < dataLength - 1);
	}

	private void HideTurnPageBtn()
	{
		LeftButtonItem.SetUIActive(false);
		RightButtonItem.SetUIActive(false);
	}

	private void MoveToLeft()
	{
		if (!NoCircleExhibitionView.MovingState() && NoCircleExhibitionView.GetCurrentSelectIndex() > 0)
		{
			int showItemIndex = NoCircleExhibitionView.GetCurrentSelectIndex() - 1;
			NoCircleExhibitionView.AttachToIndex(showItemIndex);
		}
	}

	private void MoveToRight()
	{
		if (!NoCircleExhibitionView.MovingState() && NoCircleExhibitionView.GetCurrentSelectIndex() < NoCircleExhibitionView.GetDataLength())
		{
			int showItemIndex = NoCircleExhibitionView.GetCurrentSelectIndex() + 1;
			NoCircleExhibitionView.AttachToIndex(showItemIndex);
		}
	}

	private void ReSizeDragContentSize(int index)
	{
		float height = ((GetShowFunctionIdListLength() > 8) ? 740f : 595f);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetHeight(height);
		}
	}

	private int GetShowFunctionIdListLength()
	{
		return RecallQuestModel.Instance.GetCurrentRecallFunctionIds().Count;
	}

	private void SetPanelTabItemStretchRight(float offsetValue)
	{
		UUIItem? item = GetItem(6);
		float stretchRight = item.GetStretchRight();
		item.SetStretchRight(stretchRight + offsetValue);
	}

	private void RefreshFunctionGrid()
	{
		CalculateData = CalculateGridNum();
		SetPanelTabItemStretchRight(CalculateData.OffsetWidth);
		List<int> currentRecallFunctionIds = RecallQuestModel.Instance.GetCurrentRecallFunctionIds();
		int count = currentRecallFunctionIds.Count;
		int num = Math.Max(1, CalculateData.TotalGridNumber);
		DataList = new List<List<int>>();
		if (count == 0)
		{
			DataList.Add(new List<int>());
		}
		else
		{
			int i;
			for (i = 0; i + num < count; i += num)
			{
				DataList.Add(currentRecallFunctionIds.GetRange(i, num));
			}
			DataList.Add(currentRecallFunctionIds.GetRange(i, count - i));
		}
		int count2 = DataList.Count;
		TabLayout.RefreshTab(count2);
		NoCircleExhibitionView.SetBoundDistance(0f);
		NoCircleExhibitionView.ReloadView(count2, DataList.ToArray());
		ReSizeDragContentSize(NoCircleExhibitionView.GetCurrentSelectIndex());
	}

	private RecallFunctionAttachGrid InitFunctionGrid(AActor actor, int index, int showNum)
	{
		RecallFunctionAttachGrid recallFunctionAttachGrid = new RecallFunctionAttachGrid(actor);
		recallFunctionAttachGrid.SetNeedAnim(index == 0);
		FunctionGridMap[index] = recallFunctionAttachGrid;
		return recallFunctionAttachGrid;
	}

	private ICalculateData CalculateGridNum()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(7);
		UUIGridLayout? gridLayout = GetGridLayout(15);
		FVector2D cellSize = gridLayout.GetCellSize();
		FVector2D spacing = gridLayout.GetSpacing();
		FMargin padding = gridLayout.GetPadding();
		float width = item.GetWidth();
		float height = item.GetHeight();
		float num = width - padding.Left - padding.Right;
		int num2 = (int)Math.Floor((num + spacing.X) / (cellSize.X + spacing.X));
		float num3 = ((num2 > 0) ? ((float)num2 * cellSize.X + (float)(num2 - 1) * spacing.X) : 0f);
		float num4 = num - num3;
		int val = (int)Math.Floor((height - padding.Top - padding.Bottom + spacing.Y) / (cellSize.Y + spacing.Y));
		float offsetWidth = ((num4 >= cellSize.X) ? (num4 - cellSize.X) : (num4 + spacing.X));
		int num5 = Math.Max(1, num2);
		int num6 = Math.Max(1, val);
		return new ICalculateData
		{
			TotalGridNumber = num5 * num6,
			OffsetWidth = offsetWidth,
			HorizontalGridNum = num5,
			VerticalGridNum = num6
		};
	}

	protected override void OnBeforeShow()
	{
		Nullable currentRecallQuestConfig = RecallQuestModel.Instance.GetCurrentRecallQuestConfig();
		RefreshChapterInfo(currentRecallQuestConfig);
		RefreshAreaInfo(currentRecallQuestConfig);
		RefreshQuestInfo(currentRecallQuestConfig);
	}

	protected override void OnBeforeDestroy()
	{
		foreach (RecallFunctionAttachGrid item in NoCircleExhibitionView.GetItems())
		{
			AddChild(item);
		}
		TabLayout.Destroy();
	}

	private void RefreshChapterInfo(Nullable config)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(4);
			RecallConfig value = config.Value;
			instance.SetLocalTextNew(text, value.ChapterName);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(5);
			value = config.Value;
			instance2.SetLocalTextNew(text2, value.SmallChapterName);
		}
	}

	private void RefreshAreaInfo(Nullable config)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (config.HasValue)
		{
			RecallConfig value = config.Value;
			string areaTexture = value.AreaTexture;
			SetTextureByPath(areaTexture, GetTexture(1));
		}
	}

	private void RefreshQuestInfo(Nullable config)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			RecallConfig value = config.Value;
			instance.SetLocalTextNew(text, value.QuestName);
		}
	}

	private void OnClickLeaveButton()
	{
		InstanceDungeonController.Instance.OnClickInstanceDungeonExitButton();
	}

	private void RefreshBgTexture()
	{
		string bgTexturePath = RecallQuestModel.Instance.GetBgTexturePath();
		SetTextureByPath(bgTexturePath, GetTexture(16));
	}
}
