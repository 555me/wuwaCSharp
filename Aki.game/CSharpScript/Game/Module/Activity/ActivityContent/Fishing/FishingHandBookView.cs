using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingHandBookView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int ItemLoopScrollView = 1;

		public const int ItemLoopScrollItem = 2;

		public const int CollectCountText = 3;

		public const int EmptyItem = 4;

		public const int FilterSortItem = 5;

		public const int ShapePanelItem = 6;

		public const int ItemStateText = 7;

		public const int ItemDesText = 8;

		public const int VariationItem = 9;

		public const int VariationPanelItem = 10;

		public const int NumberAndNameText = 11;

		public const int AreaItem = 12;

		public const int PositionText = 13;

		public const int TagLayout = 14;

		public const int DesVerticalLayout = 15;

		public const int TraceBtn = 16;

		public const int LockItem = 17;

		public const int LockText = 18;

		public const int NotEmptyItem = 19;

		public const int VariationText = 20;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingHandBookView CS_0024_003C_003E8__locals29 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUILoopScrollViewComponent? loopScrollViewComponent;
				AActor owner;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals29.CaptionItem = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals29.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0096;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0135;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0135:
					val.GetResult();
					loopScrollViewComponent = CS_0024_003C_003E8__locals29.GetLoopScrollViewComponent(1);
					owner = ((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(2)).GetOwner();
					CS_0024_003C_003E8__locals29.HandBookLoopScrollView = new LoopScrollView<FishingHandBookItem, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals29.InitLoopScrollItem);
					CS_0024_003C_003E8__locals29.TagItemLayout = new GenericLayout<FishingHandBookTagItem, int>((UUILayoutBase)(object)CS_0024_003C_003E8__locals29.GetHorizontalLayout(14), CS_0024_003C_003E8__locals29.InitTagLayoutItem);
					CS_0024_003C_003E8__locals29.DesLayout = new GenericLayout<FishingHandBookDesItem, IFishingHandBookDesData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals29.GetVerticalLayout(15), CS_0024_003C_003E8__locals29.InitDesLayoutItem);
					CS_0024_003C_003E8__locals29.RelationItem = new FishingHandBookItem();
					val2 = CS_0024_003C_003E8__locals29.RelationItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(9)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					break;
					IL_0096:
					val.GetResult();
					CS_0024_003C_003E8__locals29.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals29.CloseMe();
					});
					CS_0024_003C_003E8__locals29.CaptionItem.SetHelpBtnActive(state: false);
					CS_0024_003C_003E8__locals29.FishingShapePanel = new FishingQuestShapePanel();
					val2 = CS_0024_003C_003E8__locals29.FishingShapePanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0135;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals29.RelationItem.OnClickToggleCallBack = CS_0024_003C_003E8__locals29.OnClickRelationItem;
				CS_0024_003C_003E8__locals29.FilterSortBtn = new FilterSortEntrance<IFishingHandBookItemData>(CS_0024_003C_003E8__locals29.GetItem(5), CS_0024_003C_003E8__locals29.OnFilterUpdate);
				CS_0024_003C_003E8__locals29.LevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals29.RootItem);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private int ItemId;

	private List<IFishingHandBookItemData> ItemDataList = new List<IFishingHandBookItemData>();

	private PopupCaptionItem? CaptionItem;

	private FishingQuestShapePanel? FishingShapePanel;

	private LoopScrollView<FishingHandBookItem, int>? HandBookLoopScrollView;

	private GenericLayout<FishingHandBookTagItem, int>? TagItemLayout;

	private GenericLayout<FishingHandBookDesItem, IFishingHandBookDesData>? DesLayout;

	private UUIExtendToggle? CurrentToggle;

	private FishingHandBookItem? RelationItem;

	private FilterSortEntrance<IFishingHandBookItemData>? FilterSortBtn;

	private int RelationItemId;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (14, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (16, new Action(OnClickTraceBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		List<IFishingHandBookItemData> fishingItemList = FishingModel.Instance.GetFishingItemList();
		FilterSortBtn?.UpdateData(EFilterSortGroupId.FishingItem, fishingItemList);
		GetText(3).SetText($"{FishingModel.Instance.UnLockFishingItemCount}/{FishingModel.Instance.AllFishingItemCount}", true);
	}

	private void RefreshView(int itemId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		ItemId = itemId;
		Nullable fishingItemConfig = FishingConfig.Instance.GetFishingItemConfig(itemId);
		FishingItem value = fishingItemConfig.Value;
		if (value.TechLength > 0)
		{
			GenericLayout<FishingHandBookTagItem, int>? tagItemLayout = TagItemLayout;
			if (tagItemLayout != null)
			{
				value = fishingItemConfig.Value;
				tagItemLayout.RefreshByData(value.Tech());
			}
			GetItem(12).SetUIActive(true);
		}
		else
		{
			GetItem(12).SetUIActive(false);
		}
		RelationItemId = 0;
		value = fishingItemConfig.Value;
		if (value.Relation > 0)
		{
			value = fishingItemConfig.Value;
			RelationItemId = value.Relation;
			LguiUtil.Instance.SetLocalTextNew(GetText(20), "FishingRelationText");
			RelationItem?.Refresh(RelationItemId, isSelected: false, 0);
		}
		else
		{
			value = fishingItemConfig.Value;
			if (value.ChildRelation > 0)
			{
				value = fishingItemConfig.Value;
				RelationItemId = value.ChildRelation;
				LguiUtil.Instance.SetLocalTextNew(GetText(20), "FishingChildRelationText");
				RelationItem?.Refresh(RelationItemId, isSelected: false, 0);
			}
		}
		GetItem(10).SetUIActive(RelationItemId > 0);
		bool flag = !FishingModel.Instance.FishingItemHandBookDataMap.TryGetValue(itemId, out IFishingHandBook _);
		string localTextNew;
		if (!flag)
		{
			value = fishingItemConfig.Value;
			localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
		}
		else
		{
			localTextNew = ConfigMultiTextLang.GetLocalTextNew("FishingLockItemName", (string)null);
		}
		string text = localTextNew;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text2 = GetText(11);
		object[] array = new object[2];
		value = fishingItemConfig.Value;
		array[0] = value.IllustratedNum.ToString();
		array[1] = text;
		instance.SetLocalTextNew(text2, "Fishing_ArchiveTitle", new _003C_003Ez__ReadOnlyArray<object>(array));
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text3 = GetText(8);
		string textStringId;
		if (!flag)
		{
			value = fishingItemConfig.Value;
			textStringId = value.Desc;
		}
		else
		{
			textStringId = "FishingLockItemName";
		}
		instance2.SetLocalTextNew(text3, textStringId);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), flag ? "FishingItemLockState" : "FishingItemUnlockState");
		FishingShapePanel?.RefreshPanel(itemId, !flag);
		RefreshDesLayout(itemId);
		bool flag2 = FishingModel.Instance.FishingItemHandBookUnlockTraceList.Contains(ItemId);
		UUIButtonComponent button = GetButton(16);
		if (!flag)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			((UUISelectableComponent)button).SetSelfInteractive(true);
			GetItem(17).SetUIActive(false);
		}
		else if (flag2)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			((UUISelectableComponent)button).SetSelfInteractive(true);
			GetItem(17).SetUIActive(false);
		}
		else
		{
			value = fishingItemConfig.Value;
			if (value.DetectionUnlockCondition > 0)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
				GetItem(17).SetUIActive(true);
				ConditionConfig instance3 = ConditionConfig.Instance;
				value = fishingItemConfig.Value;
				Nullable conditionGroupConfig = instance3.GetConditionGroupConfig(value.DetectionUnlockCondition);
				LguiUtil instance4 = LguiUtil.Instance;
				UUIText? text4 = GetText(18);
				ConditionGroup value3 = conditionGroupConfig.Value;
				instance4.SetLocalTextNew(text4, value3.HintText);
			}
			else
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
				((UUISelectableComponent)button).SetSelfInteractive(false);
				((UUISelectableComponent)button).SetCanClickWhenDisable(true);
				GetItem(17).SetUIActive(false);
			}
		}
		ReadItemNewFlag();
	}

	private void RefreshDesLayout(int itemId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		Nullable fishingItemConfig = FishingConfig.Instance.GetFishingItemConfig(itemId);
		List<IFishingHandBookDesData> list = new List<IFishingHandBookDesData>();
		FishingItem value = fishingItemConfig.Value;
		if (value.AreaLength > 0)
		{
			value = fishingItemConfig.Value;
			int areaId = value.Area(0);
			Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
			AreaConfig instance = AreaConfig.Instance;
			Area value2 = areaInfo.Value;
			string areaLocalName = instance.GetAreaLocalName(value2.Title);
			FishingHandBookDesData item = new FishingHandBookDesData
			{
				DesText = "Fishing_Area",
				DataText = areaLocalName
			};
			list.Add(item);
		}
		value = fishingItemConfig.Value;
		if (value.Time > 0)
		{
			Dictionary<int, string>? fishingItemTimeText = FishingDefine.fishingItemTimeText;
			value = fishingItemConfig.Value;
			string dataText = ConfigMultiTextLang.GetLocalTextNew(fishingItemTimeText[value.Time], (string)null) ?? "";
			FishingHandBookDesData item2 = new FishingHandBookDesData
			{
				DesText = "Fishing_Time",
				DataText = dataText
			};
			list.Add(item2);
		}
		value = fishingItemConfig.Value;
		if (value.SizeWeightLength > 0)
		{
			IFishingHandBook fishingHandBook = (FishingModel.Instance.FishingItemHandBookDataMap.TryGetValue(itemId, out IFishingHandBook value3) ? value3 : null);
			if (fishingHandBook == null)
			{
				string dataText2 = ConfigMultiTextLang.GetLocalTextNew("FishingLockItemName", (string)null) ?? "";
				FishingHandBookDesData item3 = new FishingHandBookDesData
				{
					DesText = "Fishing_MinSize",
					DataText = dataText2
				};
				FishingHandBookDesData item4 = new FishingHandBookDesData
				{
					DesText = "Fishing_MaxSize",
					DataText = dataText2
				};
				list.Add(item3);
				list.Add(item4);
			}
			else
			{
				string text = ConfigMultiTextLang.GetLocalTextNew("Fishing_SizeDes", (string)null) ?? "";
				int minSize = fishingHandBook.MinSize;
				List<EFishingSize> sizeIsGoldSize = FishingModel.Instance.GetSizeIsGoldSize(itemId);
				bool value4 = sizeIsGoldSize.Contains(EFishingSize.Silver);
				FishingHandBookDesData item5 = new FishingHandBookDesData
				{
					DesText = "Fishing_MinSize",
					DataText = minSize + text,
					IsSliver = value4
				};
				int maxSize = fishingHandBook.MaxSize;
				bool value5 = sizeIsGoldSize.Contains(EFishingSize.Golden);
				FishingHandBookDesData item6 = new FishingHandBookDesData
				{
					DesText = "Fishing_MaxSize",
					DataText = maxSize + text,
					IsGolden = value5
				};
				list.Add(item5);
				list.Add(item6);
			}
		}
		value = fishingItemConfig.Value;
		if (value.Reputation > 0)
		{
			FishingHandBookDesData fishingHandBookDesData = new FishingHandBookDesData
			{
				DesText = "Fishing_AddCount"
			};
			value = fishingItemConfig.Value;
			fishingHandBookDesData.DataText = "+" + value.Reputation;
			FishingHandBookDesData item7 = fishingHandBookDesData;
			list.Add(item7);
		}
		((ULGUIBehaviour)GetVerticalLayout(15)).RootUIComp.Get().SetUIActive(list.Count > 0);
		DesLayout?.RefreshByData(list);
	}

	private FishingHandBookItem InitLoopScrollItem()
	{
		return new FishingHandBookItem
		{
			OnClickToggleCallBack = OnClickHandBookItem
		};
	}

	private FishingHandBookTagItem InitTagLayoutItem()
	{
		return new FishingHandBookTagItem();
	}

	private FishingHandBookDesItem InitDesLayoutItem()
	{
		return new FishingHandBookDesItem();
	}

	private void OnClickTraceBtn()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (!FishingModel.Instance.FishingItemHandBookDataMap.TryGetValue(ItemId, out IFishingHandBook _) && !FishingModel.Instance.FishingItemHandBookUnlockTraceList.Contains(ItemId))
		{
			if (RelationItemId > 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_VariationItemCannotTrace");
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_NormalItemCannotTrace");
			}
			return;
		}
		FishingItem value2 = FishingConfig.Instance.GetFishingItemConfig(ItemId).Value;
		int[] array = value2.Tech();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == 6)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_CageDetect");
				return;
			}
		}
		value2 = FishingConfig.Instance.GetFishingItemConfig(ItemId).Value;
		int relation = value2.Relation;
		int item = ((relation > 0) ? relation : ItemId);
		FishingQuestModel.Instance.TraceItem(item);
	}

	private void OnClickHandBookItem(int itemId, UUIExtendToggle toggle, int index)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentToggle = CurrentToggle;
		if (currentToggle != null)
		{
			currentToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentToggle = toggle;
		RefreshView(itemId);
		HandBookLoopScrollView.SelectGridProxy(index);
		LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
	}

	private void OnClickRelationItem(int itemId, UUIExtendToggle toggle, int _)
	{
		int num = 0;
		using (List<IFishingHandBookItemData>.Enumerator enumerator = ItemDataList.GetEnumerator())
		{
			while (enumerator.MoveNext() && enumerator.Current.Id != itemId)
			{
				num++;
			}
		}
		HandBookLoopScrollView.ScrollToGridIndex(num);
		HandBookLoopScrollView.SelectGridProxy(num, fireEvent: true);
	}

	private void OnFilterUpdate(List<IFishingHandBookItemData> list, bool isOutSideChange, EFilterSortType sortType)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		List<int> filteredArr = new List<int>();
		ItemDataList = list;
		foreach (IFishingHandBookItemData item in list)
		{
			filteredArr.Add(item.Id);
		}
		if (filteredArr.Count > 0)
		{
			HandBookLoopScrollView?.RefreshByData(filteredArr, keepContentPosition: false, () =>
			{
				HandBookLoopScrollView?.SelectGridProxy(0, fireEvent: true);
				RefreshView(filteredArr[0]);
			});
			GetItem(4).SetUIActive(false);
			((ULGUIBehaviour)GetLoopScrollViewComponent(1)).RootUIComp.Get().SetUIActive(true);
			GetItem(19).SetUIActive(true);
		}
		else
		{
			GetItem(4).SetUIActive(true);
			((ULGUIBehaviour)GetLoopScrollViewComponent(1)).RootUIComp.Get().SetUIActive(false);
			GetItem(19).SetUIActive(false);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "FishingHandBookItem")
		{
			if (configParams.Length != 2)
			{
				return null;
			}
			if (int.TryParse(configParams[1], out var result) && result >= 0 && result < ItemDataList.Count)
			{
				UUIItem val = HandBookLoopScrollView?.GetGridByDisplayIndex(result);
				if (val == null)
				{
					return null;
				}
				return new UUIItem[2] { val, val };
			}
		}
		return null;
	}

	private void ReadItemNewFlag()
	{
		if (FishingModel.Instance.FishingItemHandBookDataMap.TryGetValue(ItemId, out IFishingHandBook _))
		{
			NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.FishingHandBookItemRecord, ItemId);
			NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.FishingHandBookItemRecord);
		}
	}
}
