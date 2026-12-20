using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScheduleView : UiViewBase
{
	private class EComponents
	{
		public const int UiItemSolarSchoolCaption = 0;

		public const int TexHead = 1;

		public const int PnlList = 2;

		public const int PnlItem = 3;

		public const int BtnRefresh = 4;

		public const int BtnUse = 5;

		public const int BtnSave = 6;

		public const int BtnCurGroupClass = 7;

		public const int SprFrameCurL = 8;

		public const int PnlListClass = 9;

		public const int BtnCurGroupListAfterSchool = 10;

		public const int SprFrameCurR = 11;

		public const int PnlListAfterSchool = 12;

		public const int PnlExamItem1 = 13;

		public const int PnlExamItem2 = 14;

		public const int PnlExamItem3 = 15;

		public const int PnlExamItem4 = 16;

		public const int PnlExamItem5 = 17;

		public const int BtnPre = 18;

		public const int BtnNext = 19;

		public const int TxtTimePeriod = 20;

		public const int PnlCenterUi = 21;

		public const int TxtTitleC = 22;

		public const int PnlTxt = 23;

		public const int TexIconType = 24;

		public const int TxtClassTime = 25;

		public const int PnlConsumList = 26;

		public const int ConsumItemTemplate = 27;

		public const int PnlTimes = 28;

		public const int TxtTimes = 29;

		public const int PnlEnd = 30;

		public const int TxtEnd = 31;

		public const int TxtDesc = 32;

		public const int PnlTabList = 33;

		public const int TogtItemTemplate = 34;

		public const int BehaviorLoopView = 35;

		public const int BehaviorItemTemplate = 36;

		public const int UiItemEmpty = 37;

		public const int PnlBtnSetDisColor = 38;

		public const int TxtDate = 39;

		public const int TxtWeek = 40;

		public const int ArtTxtDate = 41;

		public const int ArtTxtDate01 = 42;

		public const int ArtTxtDate02 = 43;

		public const int ArtTxtDate03 = 44;

		public const int ArtTxtDate04 = 45;

		public const int ArtTxtDate05 = 46;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateSpecialDayItemsAsync_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolScheduleView _003C_003E4__this;

		private int _003CweekdayIndex_003E5__2;

		private SolarSchoolScheduleSpecialDayItem _003Citem_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolScheduleView solarSchoolScheduleView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003CweekdayIndex_003E5__2 = 0;
					goto IL_00ea;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00be;
				IL_00d8:
				_003CweekdayIndex_003E5__2++;
				goto IL_00ea;
				IL_00be:
				val.GetResult();
				_003Citem_003E5__3.SetUiActive(visibility: false);
				_003Citem_003E5__3 = null;
				goto IL_00d8;
				IL_00ea:
				if (_003CweekdayIndex_003E5__2 < 5)
				{
					UUIItem item = solarSchoolScheduleView.GetItem(solarSchoolScheduleView.GetSpecialDayItemComponent(_003CweekdayIndex_003E5__2 + 1));
					if (item != null)
					{
						_003Citem_003E5__3 = new SolarSchoolScheduleSpecialDayItem();
						solarSchoolScheduleView.SpecialDayItems[_003CweekdayIndex_003E5__2] = _003Citem_003E5__3;
						UniTask val2 = _003Citem_003E5__3.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSpecialDayItemsAsync_003Ed__43>(ref val, ref this);
							return;
						}
						goto IL_00be;
					}
					goto IL_00d8;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolScheduleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolScheduleView solarSchoolScheduleView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					solarSchoolScheduleView.Caption = new SolarSchoolCaptionItem();
					solarSchoolScheduleView.Caption.SetNavCallbacks(null, solarSchoolScheduleView.CloseSelf);
					val2 = solarSchoolScheduleView.Caption.CreateThenShowByActorAsync(((UActorComponent)solarSchoolScheduleView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_00b2;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b2;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0156;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e9;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0156:
					val.GetResult();
					solarSchoolScheduleView.SaveBtn.SetClickCallback(solarSchoolScheduleView.OnClickSave);
					solarSchoolScheduleView.UseLastWeekBtn = new SolarSchoolBtnItem();
					val2 = solarSchoolScheduleView.UseLastWeekBtn.CreateThenShowByActorAsync(((UActorComponent)solarSchoolScheduleView.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_01e9;
					IL_00b2:
					val.GetResult();
					solarSchoolScheduleView.Caption.SetCloseVisible(visible: true);
					solarSchoolScheduleView.Caption.SetTipCostVisible(visible: true);
					solarSchoolScheduleView.Caption.SetHelpGroupId(700);
					solarSchoolScheduleView.SaveBtn = new SolarSchoolBtnItem();
					val2 = solarSchoolScheduleView.SaveBtn.CreateThenShowByActorAsync(((UActorComponent)solarSchoolScheduleView.GetItem(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0156;
					IL_01e9:
					val.GetResult();
					solarSchoolScheduleView.UseLastWeekBtn.SetClickCallback(solarSchoolScheduleView.OnClickUseLastWeek);
					solarSchoolScheduleView.CreateGroupLayouts();
					solarSchoolScheduleView.CreateTabLayout();
					solarSchoolScheduleView.CreateAttrLayout();
					solarSchoolScheduleView.CreateConsumeLayout();
					solarSchoolScheduleView.CreateBehaviorScroll();
					val2 = solarSchoolScheduleView.CreateSpecialDayItemsAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__29>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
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

	private readonly GenericLayout<SolarSchoolScheduleGroupItem, SolarSchoolScheduleGroupData>?[] GroupLayouts = new GenericLayout<SolarSchoolScheduleGroupItem, SolarSchoolScheduleGroupData>[2];

	private GenericLayout<SolarSchoolScheduleTabItem, SolarSchoolScheduleTabItemData>? TabLayout;

	private GenericLayout<SolarSchoolAttrBriefItem, ESolarSchoolSecondAttr>? AttrLayout;

	private readonly HashSet<ESolarSchoolSecondAttr> IncreasedAttrs = new HashSet<ESolarSchoolSecondAttr>();

	private GenericLayout<SolarSchoolAttrDeltaItem, SolarSchoolAttrDeltaItemData>? ConsumeLayout;

	private LoopScrollView<SolarSchoolScheduleBehaviorItem, SolarSchoolScheduleBehaviorData>? BehaviorScroll;

	private SolarSchoolCaptionItem? Caption;

	private SolarSchoolBtnItem? SaveBtn;

	private SolarSchoolBtnItem? UseLastWeekBtn;

	private bool IsSaveBtnInStartState;

	private const string NoticeCloseSequence = "NoticeClose";

	private const string NoticeLoopSequence = "NoticeLoop";

	private ESolarSchoolTimeSlot PreviewSlot;

	private int PreviewWeekdayMask;

	private bool ScheduleAnimationsEnabled;

	private int BehaviorRefreshVersion;

	private readonly Dictionary<(ESolarSchoolTimeSlot Slot, int Weekday), SolarSchoolScheduleCellData> PreviousCells = new Dictionary<(ESolarSchoolTimeSlot, int), SolarSchoolScheduleCellData>();

	private readonly SolarSchoolScheduleSpecialDayItem?[] SpecialDayItems = new SolarSchoolScheduleSpecialDayItem[5];

	private SolarSchoolScheduleBoard TempData = new SolarSchoolScheduleBoard();

	private int WeekOffset;

	private int CurrentTabIndex;

	private readonly List<SolarSchoolScheduleBehaviorData> SelectTabBehaviors = new List<SolarSchoolScheduleBehaviorData>();

	private SolarSchoolScheduleBehaviorData? SelectedBehavior;

	private readonly ESolarSchoolTimeSlot[] ColumnSlots = new ESolarSchoolTimeSlot[2]
	{
		ESolarSchoolTimeSlot.Day,
		ESolarSchoolTimeSlot.Dusk
	};

	private bool IsCurrentWeek => WeekOffset == 0;

	public SolarSchoolScheduleView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 47;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (20, typeof(UUIText));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIText));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUITexture));
		num2++;
		span[num2] = (25, typeof(UUIText));
		num2++;
		span[num2] = (26, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIText));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIText));
		num2++;
		span[num2] = (32, typeof(UUIText));
		num2++;
		span[num2] = (33, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (36, typeof(UUIItem));
		num2++;
		span[num2] = (37, typeof(UUIItem));
		num2++;
		span[num2] = (38, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (39, typeof(UUIText));
		num2++;
		span[num2] = (40, typeof(UUIText));
		num2++;
		span[num2] = (41, typeof(UUIArtText));
		num2++;
		span[num2] = (42, typeof(UUIArtText));
		num2++;
		span[num2] = (43, typeof(UUIArtText));
		num2++;
		span[num2] = (44, typeof(UUIArtText));
		num2++;
		span[num2] = (45, typeof(UUIArtText));
		num2++;
		span[num2] = (46, typeof(UUIArtText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickReset));
		num++;
		span2[num] = (18, new Action(OnClickPreWeek));
		num++;
		span2[num] = (19, new Action(OnClickNextWeek));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__29))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		ResetScheduleAnimations();
		ScheduleAnimationsEnabled = true;
		ResetPreviewNotice();
		PreviousCells.Clear();
		TempData = SolarSchoolGamePlayModel.Instance.ScheduleData.CreateDraft();
		WeekOffset = 0;
		SelectedBehavior = null;
		TrimFatigueOverflow();
		IncreasedAttrs.Clear();
		RefreshAttrs();
		RefreshTabs();
		RefreshWeekNav();
		RefreshCurrentDate();
		InitSaveBtnState();
		RefreshLeftColumns(playAllItems: true, resetItemState: true);
		int index = FindFirstNonEmptyTabIndex();
		SelectTab(index, playListAnimation: true);
		int id = ((SolarSchoolGamePlayModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? 101 : 102);
		Nullable role = SolarSchoolConfig.Instance.GetRole(id);
		if (role.HasValue)
		{
			SolarSchoolRole value = role.Value;
			SetTextureByPath(value.HeadIcon, GetTexture(1));
		}
	}

	protected override void OnBeforeHide()
	{
		ResetPreviewNotice();
		ResetScheduleAnimations();
	}

	private void ResetScheduleAnimations()
	{
		ScheduleAnimationsEnabled = false;
		BehaviorRefreshVersion++;
		UiViewSequence?.StopSequenceByKey("Switch");
		UUIInturnAnimController? behaviorAnimationController = GetBehaviorAnimationController();
		if (behaviorAnimationController != null)
		{
			behaviorAnimationController.Stop();
		}
		if (BehaviorScroll != null)
		{
			for (int i = 0; i < BehaviorScroll.GetDisplayGridNum(); i++)
			{
				UUIItem? gridByDisplayIndex = BehaviorScroll.GetGridByDisplayIndex(i);
				AActor obj = ((gridByDisplayIndex != null) ? ((UActorComponent)gridByDisplayIndex).GetOwner() : null);
				AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
				if (obj2 != null)
				{
					((AUIBaseActor)obj2).StopSequenceByKey("Start");
				}
				if (gridByDisplayIndex != null)
				{
					gridByDisplayIndex.SetAlpha(1f);
				}
			}
		}
		GenericLayout<SolarSchoolScheduleGroupItem, SolarSchoolScheduleGroupData>[] groupLayouts = GroupLayouts;
		for (int j = 0; j < groupLayouts.Length; j++)
		{
			List<SolarSchoolScheduleGroupItem> list = groupLayouts[j]?.GetLayoutItemList();
			if (list == null)
			{
				continue;
			}
			foreach (SolarSchoolScheduleGroupItem item in list)
			{
				item.ResetAnimations();
			}
		}
	}

	private int FindFirstNonEmptyTabIndex()
	{
		int count = GetTabCategories().Count;
		for (int i = 0; i < count; i++)
		{
			if (GetTabBehaviorIds(i).Count > 0)
			{
				return i;
			}
		}
		return 0;
	}

	private void CreateGroupLayouts()
	{
		CreateGroupLayout(0, 9, 7);
		CreateGroupLayout(1, 12, 10);
	}

	private void CreateGroupLayout(int columnIndex, int layoutComponent, int templateComponent)
	{
		UUIVerticalLayout verticalLayout = GetVerticalLayout(layoutComponent);
		UUIItem? item = GetItem(templateComponent);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (verticalLayout != null && val != null)
		{
			GroupLayouts[columnIndex] = new GenericLayout<SolarSchoolScheduleGroupItem, SolarSchoolScheduleGroupData>((UUILayoutBase)(object)verticalLayout, CreateGroupItem, val);
		}
	}

	private SolarSchoolScheduleGroupItem CreateGroupItem()
	{
		return new SolarSchoolScheduleGroupItem
		{
			DeleteCallback = OnClickDeleteGroup,
			CanPlayAnimations = () => ScheduleAnimationsEnabled
		};
	}

	private void CreateTabLayout()
	{
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(33);
		UUIItem? item = GetItem(34);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (horizontalLayout != null && val != null)
		{
			TabLayout = new GenericLayout<SolarSchoolScheduleTabItem, SolarSchoolScheduleTabItemData>((UUILayoutBase)(object)horizontalLayout, CreateTabItem, val);
		}
	}

	private SolarSchoolScheduleTabItem CreateTabItem()
	{
		return new SolarSchoolScheduleTabItem
		{
			ClickCallback = OnClickTab
		};
	}

	private void CreateAttrLayout()
	{
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(2);
		UUIItem? item = GetItem(3);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (horizontalLayout == null || val == null)
		{
			return;
		}
		AttrLayout = new GenericLayout<SolarSchoolAttrBriefItem, ESolarSchoolSecondAttr>((UUILayoutBase)(object)horizontalLayout, () => new SolarSchoolAttrBriefItem
		{
			IsAttrIncreased = (ESolarSchoolSecondAttr attr) => IncreasedAttrs.Contains(attr)
		}, val);
	}

	private void CreateConsumeLayout()
	{
		UUIVerticalLayout verticalLayout = GetVerticalLayout(26);
		UUIItem? item = GetItem(27);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (verticalLayout != null && val != null)
		{
			ConsumeLayout = new GenericLayout<SolarSchoolAttrDeltaItem, SolarSchoolAttrDeltaItemData>((UUILayoutBase)(object)verticalLayout, () => new SolarSchoolAttrDeltaItem(), val);
		}
	}

	private void CreateBehaviorScroll()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(35);
		UUIItem? item = GetItem(36);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (loopScrollViewComponent != null && val != null)
		{
			BehaviorScroll = new LoopScrollView<SolarSchoolScheduleBehaviorItem, SolarSchoolScheduleBehaviorData>(loopScrollViewComponent, val, CreateBehaviorItem);
		}
	}

	private SolarSchoolScheduleBehaviorItem CreateBehaviorItem()
	{
		return new SolarSchoolScheduleBehaviorItem
		{
			SelectCallback = OnClickBehavior,
			AddCallback = OnClickAddBehavior
		};
	}

	[AsyncStateMachine(typeof(_003CCreateSpecialDayItemsAsync_003Ed__43))]
	private UniTask CreateSpecialDayItemsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSpecialDayItemsAsync_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSpecialDayItemsAsync_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int GetSpecialDayItemComponent(int weekday)
	{
		return weekday switch
		{
			1 => 13, 
			2 => 14, 
			3 => 15, 
			4 => 16, 
			_ => 17, 
		};
	}

	private void RefreshAttrs()
	{
		List<ESolarSchoolSecondAttr> list = new List<ESolarSchoolSecondAttr> { ESolarSchoolSecondAttr.Popularity };
		list.AddRange(SolarSchoolDefine.AttrsShowList);
		AttrLayout?.RefreshByData(list);
	}

	private IReadOnlyList<SolarSchoolBehaviorCategory> GetTabCategories()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolBehaviorCategory> behaviorCategoryListOrdered = SolarSchoolConfig.Instance.GetBehaviorCategoryListOrdered(SolarSchoolGamePlayModel.Instance.ActivityId);
		if (SolarSchoolSpecialBehaviorCenter.Instance.IsUnlocked())
		{
			return behaviorCategoryListOrdered;
		}
		List<SolarSchoolBehaviorCategory> list = new List<SolarSchoolBehaviorCategory>();
		foreach (SolarSchoolBehaviorCategory item in behaviorCategoryListOrdered)
		{
			SolarSchoolBehaviorCategory current = item;
			if (current.Id != 5)
			{
				list.Add(current);
			}
		}
		return list;
	}

	private void RefreshTabs()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolScheduleTabItemData> list = new List<SolarSchoolScheduleTabItemData>();
		IReadOnlyList<SolarSchoolBehaviorCategory> tabCategories = GetTabCategories();
		for (int i = 0; i < tabCategories.Count; i++)
		{
			SolarSchoolScheduleTabItemData solarSchoolScheduleTabItemData = new SolarSchoolScheduleTabItemData
			{
				TabIndex = i
			};
			SolarSchoolBehaviorCategory val = tabCategories[i];
			solarSchoolScheduleTabItemData.IconPath = val.Icon;
			val = tabCategories[i];
			solarSchoolScheduleTabItemData.IsSpecialCategory = val.Id == 5;
			list.Add(solarSchoolScheduleTabItemData);
		}
		TabLayout?.RefreshByData(list);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2 || !int.TryParse(configParams[1], out var result) || result <= 0)
		{
			return null;
		}
		int num = result - 1;
		UUIItem val;
		switch (configParams[0])
		{
		case "ScheduleTab":
			val = TabLayout?.GetLayoutItemByIndex(num)?.GetGuideToggleItem();
			break;
		case "ScheduleBehavior":
			if (BehaviorScroll == null || num >= SelectTabBehaviors.Count)
			{
				return null;
			}
			BehaviorScroll.ScrollToGridIndex(num, playGridAnim: false);
			val = BehaviorScroll.UnsafeGetGridProxy(num)?.GetGuideBehaviorItem();
			break;
		case "ScheduleGroup":
		{
			if (configParams.Length < 3 || num >= ColumnSlots.Length || !int.TryParse(configParams[2], out var result2) || result2 <= 0)
			{
				return null;
			}
			val = GroupLayouts[num]?.GetLayoutItemByIndex(result2 - 1)?.GetGuideGroupItem();
			break;
		}
		default:
			return null;
		}
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	private void OnClickTab(SolarSchoolScheduleTabItemData data)
	{
		int tabIndex = data.TabIndex;
		if (tabIndex >= 0 && tabIndex < GetTabCategories().Count && tabIndex != CurrentTabIndex)
		{
			SelectTab(tabIndex, playListAnimation: true);
			PlayOrReplaySequence("Switch");
		}
	}

	private void SelectTab(int index, bool playListAnimation = false)
	{
		CurrentTabIndex = index;
		TabLayout?.SelectGridProxy(index);
		BuildBehaviorList(index, playListAnimation);
		SelectFirstBehavior();
	}

	private void SelectFirstBehavior()
	{
		if (SelectTabBehaviors.Count <= 0)
		{
			SelectedBehavior = null;
			BehaviorScroll?.DeselectCurrentGridProxy();
			RefreshPreviewOnly();
			RefreshDetail(null);
		}
		else
		{
			BehaviorScroll?.SelectGridProxy(0);
			OnSelectBehavior(SelectTabBehaviors[0]);
		}
	}

	private void BuildBehaviorList(int tabIndex, bool playListAnimation)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		SelectTabBehaviors.Clear();
		IReadOnlyList<SolarSchoolBehaviorCategory> tabCategories = GetTabCategories();
		string bgNmlPath = string.Empty;
		string bgHoldPath = string.Empty;
		if (tabIndex >= 0 && tabIndex < tabCategories.Count)
		{
			SolarSchoolBehaviorCategory val = tabCategories[tabIndex];
			bgNmlPath = val.BgNmlPath ?? string.Empty;
			val = tabCategories[tabIndex];
			bgHoldPath = val.BgHoldPath ?? string.Empty;
		}
		foreach (int tabBehaviorId in GetTabBehaviorIds(tabIndex))
		{
			Nullable currentLevelRow = SolarSchoolGamePlayModel.Instance.PlayerData.GetCurrentLevelRow(tabBehaviorId);
			if (currentLevelRow.HasValue)
			{
				SolarSchoolScheduleBehaviorData solarSchoolScheduleBehaviorData = new SolarSchoolScheduleBehaviorData
				{
					BehaviorId = tabBehaviorId
				};
				SolarSchoolBehavior value = currentLevelRow.Value;
				solarSchoolScheduleBehaviorData.BehaviorType = (ESolarSchoolBehaviorType)value.BehaviorType;
				solarSchoolScheduleBehaviorData.AvailableSlots = SolarSchoolUtils.GetAvailableSlots(currentLevelRow.Value);
				value = currentLevelRow.Value;
				solarSchoolScheduleBehaviorData.StarLevel = value.StarLevel;
				value = currentLevelRow.Value;
				solarSchoolScheduleBehaviorData.Level = value.Level;
				value = currentLevelRow.Value;
				solarSchoolScheduleBehaviorData.Name = SolarSchoolUtils.GetTextWithPlaceholder(value.Name);
				value = currentLevelRow.Value;
				solarSchoolScheduleBehaviorData.Desc = SolarSchoolUtils.GetTextWithPlaceholder(value.DescText);
				value = currentLevelRow.Value;
				solarSchoolScheduleBehaviorData.IconPath = value.BehaviourIcon ?? string.Empty;
				solarSchoolScheduleBehaviorData.BgNmlPath = bgNmlPath;
				solarSchoolScheduleBehaviorData.BgHoldPath = bgHoldPath;
				SolarSchoolScheduleBehaviorData solarSchoolScheduleBehaviorData2 = solarSchoolScheduleBehaviorData;
				solarSchoolScheduleBehaviorData2.IsAddEnabled = CanAddByFatigue(solarSchoolScheduleBehaviorData2);
				SelectTabBehaviors.Add(solarSchoolScheduleBehaviorData2);
			}
		}
		int refreshVersion = ++BehaviorRefreshVersion;
		UUIInturnAnimController? behaviorAnimationController = GetBehaviorAnimationController();
		if (behaviorAnimationController != null)
		{
			behaviorAnimationController.Stop();
		}
		BehaviorScroll?.RefreshByData(SelectTabBehaviors.ToArray(), keepContentPosition: false, () =>
		{
			if (ScheduleAnimationsEnabled && refreshVersion == BehaviorRefreshVersion)
			{
				if (SelectTabBehaviors.Count > 0 && SelectedBehavior == SelectTabBehaviors[0])
				{
					BehaviorScroll?.SelectGridProxy(0);
				}
				if (playListAnimation)
				{
					UUIInturnAnimController? behaviorAnimationController2 = GetBehaviorAnimationController();
					if (behaviorAnimationController2 != null)
					{
						behaviorAnimationController2.Play("", -1, true);
					}
				}
			}
		});
		UUIItem? item = GetItem(37);
		if (item != null)
		{
			item.SetUIActive(SelectTabBehaviors.Count == 0);
		}
	}

	private IReadOnlyList<int> GetTabBehaviorIds(int tabIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolBehaviorCategory> tabCategories = GetTabCategories();
		if (tabIndex < 0 || tabIndex >= tabCategories.Count)
		{
			return Array.Empty<int>();
		}
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		SolarSchoolBehaviorCategory val = tabCategories[tabIndex];
		return instance.GetScheduleAvailableBehaviorsByCategory((ESolarSchoolBehaviorCategory)val.Id);
	}

	private UUIInturnAnimController? GetBehaviorAnimationController()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(35);
		object obj;
		if (scrollViewWithScrollbar == null)
		{
			obj = null;
		}
		else
		{
			AUIBaseActor val = ((UUIScrollViewComponent)scrollViewWithScrollbar).Content.Get();
			obj = ((val != null) ? ((AActor)val).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		}
		return (UUIInturnAnimController?)((obj is UUIInturnAnimController) ? obj : null);
	}

	private void OnClickBehavior(SolarSchoolScheduleBehaviorData data)
	{
		bool flag = SelectedBehavior?.BehaviorId != data.BehaviorId;
		OnSelectBehavior(data);
		if (flag)
		{
			PlayOrReplaySequence("Switch");
		}
	}

	private void OnSelectBehavior(SolarSchoolScheduleBehaviorData data)
	{
		SelectedBehavior = data;
		RefreshPreviewOnly();
		RefreshDetail(data);
	}

	private void OnClickAddBehavior(SolarSchoolScheduleBehaviorData data)
	{
		if (!IsCurrentWeek)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_Schedule_OnlyCurrentWeek");
			return;
		}
		if (!CanAddByFatigue(data))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_Tired_2");
			return;
		}
		bool flag;
		if (data.BehaviorType == ESolarSchoolBehaviorType.Special)
		{
			if (!TryGetSpecialPlacement(data, out ESolarSchoolTimeSlot slot, out int[] weekdays))
			{
				return;
			}
			flag = TempData.SetSpecialBehavior(data.BehaviorId, slot, weekdays);
			if (!flag)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_Schedule_SlotFull");
				return;
			}
		}
		else
		{
			if (!TryFindNextEmptyCell(data, out var weekday, out var slot2))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_Schedule_SlotFull");
				return;
			}
			flag = TempData.SetNormalBehavior(weekday, slot2, data.BehaviorId);
		}
		if (flag)
		{
			TrimFatigueOverflow();
			RefreshLeftColumns();
		}
	}

	private bool TryGetSpecialSlot(SolarSchoolScheduleBehaviorData data, out ESolarSchoolTimeSlot slot)
	{
		slot = ESolarSchoolTimeSlot.None;
		if (data.AvailableSlots.Length != 1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("behaviorId", data.BehaviorId);
			buffer[1] = ("slotCount", data.AvailableSlots.Length);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 特批行为的 AvailableTimeSlot 必须且只能配一个时段", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		slot = data.AvailableSlots[0];
		return true;
	}

	private bool TryGetSpecialPlacement(SolarSchoolScheduleBehaviorData data, out ESolarSchoolTimeSlot slot, out int[] weekdays)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		weekdays = Array.Empty<int>();
		if (!TryGetSpecialSlot(data, out slot))
		{
			return false;
		}
		Nullable currentLevelRow = SolarSchoolGamePlayModel.Instance.PlayerData.GetCurrentLevelRow(data.BehaviorId);
		object obj;
		if (!currentLevelRow.HasValue)
		{
			obj = null;
		}
		else
		{
			SolarSchoolBehavior valueOrDefault = currentLevelRow.GetValueOrDefault();
			obj = valueOrDefault.GetOccupyDayOfWeekArray();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		weekdays = (int[])obj;
		if (weekdays.Length == 0)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 特批行为未配 OccupyDayOfWeek", new ReadOnlySpan<(string, object)>(("behaviorId", (object)data.BehaviorId)));
			return false;
		}
		return true;
	}

	private bool TryFindNextEmptyCell(SolarSchoolScheduleBehaviorData data, out int weekday, out ESolarSchoolTimeSlot slot)
	{
		ESolarSchoolTimeSlot[] columnSlots = ColumnSlots;
		foreach (ESolarSchoolTimeSlot eSolarSchoolTimeSlot in columnSlots)
		{
			if (CanPlaceInColumn(data, eSolarSchoolTimeSlot))
			{
				int num = FindNextEmptyWeekday(eSolarSchoolTimeSlot);
				if (num > 0)
				{
					weekday = num;
					slot = eSolarSchoolTimeSlot;
					return true;
				}
			}
		}
		weekday = 0;
		slot = ESolarSchoolTimeSlot.None;
		return false;
	}

	private bool CanPlaceInColumn(SolarSchoolScheduleBehaviorData data, ESolarSchoolTimeSlot columnSlot)
	{
		ESolarSchoolTimeSlot[] availableSlots = data.AvailableSlots;
		for (int i = 0; i < availableSlots.Length; i++)
		{
			if (availableSlots[i] == columnSlot)
			{
				return true;
			}
		}
		return false;
	}

	private int FindNextEmptyWeekday(ESolarSchoolTimeSlot slot)
	{
		SolarSchoolScheduleData scheduleData = SolarSchoolGamePlayModel.Instance.ScheduleData;
		for (int i = 1; i <= 5; i++)
		{
			if (scheduleData.IsNormalDay(WeekOffset, i) && TempData.IsSlotAtOrAfterNow(i, slot) && TempData.GetScheduledBehaviorId(i, slot) == 0)
			{
				return i;
			}
		}
		return 0;
	}

	private HashSet<int> ComputeHighlightWeekdays(SolarSchoolScheduleBehaviorData behaviorData, out ESolarSchoolTimeSlot highlightSlot)
	{
		HashSet<int> hashSet = new HashSet<int>();
		highlightSlot = ESolarSchoolTimeSlot.None;
		int weekday;
		if (behaviorData.BehaviorType == ESolarSchoolBehaviorType.Special)
		{
			if (!TryGetSpecialPlacement(behaviorData, out highlightSlot, out int[] weekdays) || !TempData.CanSetSpecialBehavior(behaviorData.BehaviorId, highlightSlot, weekdays, out var _))
			{
				highlightSlot = ESolarSchoolTimeSlot.None;
				return hashSet;
			}
			int[] array = weekdays;
			foreach (int item in array)
			{
				hashSet.Add(item);
			}
		}
		else if (TryFindNextEmptyCell(behaviorData, out weekday, out highlightSlot))
		{
			hashSet.Add(weekday);
		}
		return hashSet;
	}

	private bool CanAddByFatigue(SolarSchoolScheduleBehaviorData data)
	{
		if (data.BehaviorType == ESolarSchoolBehaviorType.Special)
		{
			if (TryGetSpecialPlacement(data, out ESolarSchoolTimeSlot slot, out int[] weekdays))
			{
				return TempData.CanPlaceSpecial(data.BehaviorId, slot, weekdays);
			}
			return true;
		}
		if (TryFindNextEmptyCell(data, out var weekday, out var slot2))
		{
			return TempData.CanPlaceNormal(data.BehaviorId, weekday, slot2);
		}
		return true;
	}

	private void RefreshBehaviorAddEnabled()
	{
		foreach (SolarSchoolScheduleBehaviorData selectTabBehavior in SelectTabBehaviors)
		{
			selectTabBehavior.IsAddEnabled = CanAddByFatigue(selectTabBehavior);
		}
		if (BehaviorScroll != null)
		{
			int num = Math.Min(BehaviorScroll.GetDisplayGridEndIndex(), SelectTabBehaviors.Count - 1);
			for (int i = Math.Max(0, BehaviorScroll.GetDisplayGridStartIndex()); i <= num; i++)
			{
				BehaviorScroll.UnsafeGetGridProxy(i)?.SetAddEnabled(SelectTabBehaviors[i].IsAddEnabled);
			}
		}
	}

	private void TrimFatigueOverflow()
	{
		if (TempData.TrimOverflow() > 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_Tired_3");
		}
	}

	private int GetDisplayFatigue()
	{
		return TempData.GetProjectedFatigue();
	}

	private void RefreshFatiguePreview()
	{
		IncreasedAttrs.Clear();
		Caption?.SetFatiguePreview(TempData.GetProjectedFatigue());
		foreach (var (item, num2) in TempData.GetProjectedAttrDeltas())
		{
			if (num2 > 0)
			{
				IncreasedAttrs.Add(item);
			}
		}
		RefreshAttrs();
	}

	private void OnClickPreWeek()
	{
		TryChangeWeek(WeekOffset - 1);
	}

	private void OnClickNextWeek()
	{
		TryChangeWeek(WeekOffset + 1);
	}

	private void TryChangeWeek(int offset)
	{
		int num = 3;
		if (offset >= -num && offset <= num && offset != WeekOffset)
		{
			WeekOffset = offset;
			if (IsCurrentWeek)
			{
				TrimFatigueOverflow();
			}
			RefreshWeekNav();
			RefreshLeftColumns(playAllItems: true, resetItemState: true);
		}
	}

	private void RefreshWeekNav()
	{
		int num = 3;
		UUIButtonComponent? button = GetButton(18);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(WeekOffset > -num);
		}
		UUIButtonComponent? button2 = GetButton(19);
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(WeekOffset < num);
		}
		UUIButtonComponent? button3 = GetButton(38);
		if (button3 != null)
		{
			((UUISelectableComponent)button3).SetSelfInteractive(IsCurrentWeek);
		}
		UUIText? text = GetText(20);
		if (text != null)
		{
			text.SetText(GetWeekPeriodText(), true);
		}
		RefreshWeekdayDates();
		UseLastWeekBtn?.SetEnable(SolarSchoolGamePlayModel.Instance.ScheduleData.HasLastWeekData);
	}

	private void RefreshWeekdayDates()
	{
		SolarSchoolTimeData timeData = SolarSchoolGamePlayModel.Instance.TimeData;
		int viewMondayDayIndex = GetViewMondayDayIndex();
		for (int i = 0; i < 5; i++)
		{
			int item = timeData.GetMonthDay(viewMondayDayIndex + i).Day;
			UUIArtText? artText = GetArtText(42 + i);
			if (artText != null)
			{
				artText.SetText(item.ToString("D2"));
			}
		}
	}

	private void RefreshCurrentDate()
	{
		SolarSchoolTimeData timeData = SolarSchoolGamePlayModel.Instance.TimeData;
		UUIText? text = GetText(39);
		if (text != null)
		{
			text.SetText($"{timeData.Month:D2}/{timeData.Day:D2}", true);
		}
		UUIArtText? artText = GetArtText(41);
		if (artText != null)
		{
			artText.SetText(timeData.Day.ToString("D2"));
		}
		UUIText? text2 = GetText(40);
		if (text2 != null)
		{
			text2.SetText(SolarSchoolUtils.GetWeekdayText(timeData.DayOfWeek), true);
		}
	}

	private string GetWeekPeriodText()
	{
		SolarSchoolTimeData timeData = SolarSchoolGamePlayModel.Instance.TimeData;
		int viewMondayDayIndex = GetViewMondayDayIndex();
		(int Month, int Day) monthDay = timeData.GetMonthDay(viewMondayDayIndex);
		int item = monthDay.Month;
		int item2 = monthDay.Day;
		(int Month, int Day) monthDay2 = timeData.GetMonthDay(viewMondayDayIndex + 5 - 1);
		int item3 = monthDay2.Month;
		int item4 = monthDay2.Day;
		string format = ConfigMultiTextLang.GetLocalTextNew("SolarSchool_Schedule_WeekPeriod", (string)null) ?? string.Empty;
		_003C_003Ey__InlineArray4<object> buffer = default;
		buffer[0] = item.ToString("D2");
		buffer[1] = item2.ToString("D2");
		buffer[2] = item3.ToString("D2");
		buffer[3] = item4.ToString("D2");
		return string.Format(format, (ReadOnlySpan<object?>)buffer);
	}

	private int GetViewMondayDayIndex()
	{
		return SolarSchoolGamePlayModel.Instance.TimeData.CurrentMondayDayIndex + WeekOffset * 7;
	}

	private void RefreshLeftColumns(bool playAllItems = false, bool resetItemState = false)
	{
		Dictionary<(ESolarSchoolTimeSlot, int), SolarSchoolScheduleCellData> dictionary = new Dictionary<(ESolarSchoolTimeSlot, int), SolarSchoolScheduleCellData>();
		for (int i = 0; i < ColumnSlots.Length; i++)
		{
			List<SolarSchoolScheduleGroupData> list = BuildGroups(ColumnSlots[i]);
			foreach (SolarSchoolScheduleGroupData item in list)
			{
				foreach (SolarSchoolScheduleCellData cell in item.Cells)
				{
					(ESolarSchoolTimeSlot, int) key = (cell.Slot, cell.Weekday);
					PreviousCells.TryGetValue(key, out SolarSchoolScheduleCellData value);
					bool flag = value == null || value.BehaviorId != cell.BehaviorId || value.State != cell.State || value.IsSpecialDay != cell.IsSpecialDay;
					bool flag2 = flag && cell.State == ESolarSchoolCellState.Scheduled && (value == null || value.State == ESolarSchoolCellState.Empty || value.BehaviorId != cell.BehaviorId);
					cell.PlayCancelAnimation = (!playAllItems & flag) && value != null && !value.IsSpecialDay && !cell.IsSpecialDay && (value.State == ESolarSchoolCellState.Empty || cell.State == ESolarSchoolCellState.Empty);
					cell.PlayRefreshAnimation = (playAllItems | flag2) || cell.PlayCancelAnimation;
					cell.PreviousBgPath = value?.BgPath ?? string.Empty;
					cell.WasPreviewCovered = !resetItemState && value != null && value.IsPreviewCovered;
					dictionary[key] = cell;
				}
			}
			List<SolarSchoolScheduleGroupItem> list2 = GroupLayouts[i]?.GetLayoutItemList();
			if (list2 != null)
			{
				for (int j = list.Count; j < list2.Count; j++)
				{
					list2[j].Clear();
				}
			}
			int currentColumnIndex = i;
			GroupLayouts[i]?.RefreshByData(list, () =>
			{
				if (ScheduleAnimationsEnabled)
				{
					RefreshPreviewCoveredCells(currentColumnIndex, GetPreviewCoveredWeekdays(ColumnSlots[currentColumnIndex]));
				}
			});
		}
		PreviousCells.Clear();
		foreach (KeyValuePair<(ESolarSchoolTimeSlot, int), SolarSchoolScheduleCellData> item2 in dictionary)
		{
			PreviousCells.Add(item2.Key, item2.Value);
		}
		RefreshSpecialDays();
		RefreshPreviewOnly();
		RefreshSaveBtnState();
		RefreshBehaviorAddEnabled();
		RefreshFatiguePreview();
		RefreshDetail(SelectedBehavior);
	}

	private HashSet<int>? GetPreviewCoveredWeekdays(ESolarSchoolTimeSlot slot)
	{
		if (!IsCurrentWeek || SelectedBehavior == null)
		{
			return null;
		}
		HashSet<int> hashSet = ComputeHighlightWeekdays(SelectedBehavior, out var highlightSlot);
		if (highlightSlot != slot || hashSet.Count <= 0)
		{
			return null;
		}
		return hashSet;
	}

	private void RefreshSpecialDays()
	{
		SolarSchoolScheduleData scheduleData = SolarSchoolGamePlayModel.Instance.ScheduleData;
		for (int i = 0; i < 5; i++)
		{
			SolarSchoolScheduleSpecialDayItem solarSchoolScheduleSpecialDayItem = SpecialDayItems[i];
			if (solarSchoolScheduleSpecialDayItem == null)
			{
				continue;
			}
			int weekday = i + 1;
			string nameTextKey;
			if (!scheduleData.IsNormalDay(WeekOffset, weekday))
			{
				nameTextKey = GetSpecialDayNameKey(scheduleData.GetWeekInstanceId(WeekOffset, weekday));
			}
			else
			{
				if (!scheduleData.IsSkippedDay(WeekOffset, weekday))
				{
					solarSchoolScheduleSpecialDayItem.SetUiActive(visibility: false);
					continue;
				}
				nameTextKey = GetSkippedDayNameKey(weekday);
			}
			solarSchoolScheduleSpecialDayItem.SetUiActive(visibility: true);
			solarSchoolScheduleSpecialDayItem.Refresh(nameTextKey);
		}
	}

	private string? GetSpecialDayNameKey(int instanceId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		Nullable instance = SolarSchoolConfig.Instance.GetInstance(activityId, instanceId);
		if (!instance.HasValue)
		{
			return null;
		}
		SolarSchoolInstance valueOrDefault = instance.GetValueOrDefault();
		return valueOrDefault.Name;
	}

	private string? GetSkippedDayNameKey(int weekday)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		int dayIndex = GetViewMondayDayIndex() + weekday - 1;
		Nullable calendarDay = SolarSchoolConfig.Instance.GetCalendarDay(activityId, dayIndex);
		if (!calendarDay.HasValue)
		{
			return null;
		}
		SolarSchoolCalendar valueOrDefault = calendarDay.GetValueOrDefault();
		return valueOrDefault.SkipDesc;
	}

	private bool IsSpecialDay(int weekday)
	{
		SolarSchoolScheduleData scheduleData = SolarSchoolGamePlayModel.Instance.ScheduleData;
		if (scheduleData.IsNormalDay(WeekOffset, weekday))
		{
			return scheduleData.IsSkippedDay(WeekOffset, weekday);
		}
		return true;
	}

	private void RefreshPreviewOnly()
	{
		ESolarSchoolTimeSlot highlightSlot = ESolarSchoolTimeSlot.None;
		HashSet<int> hashSet = ((IsCurrentWeek && SelectedBehavior != null) ? ComputeHighlightWeekdays(SelectedBehavior, out highlightSlot) : new HashSet<int>());
		for (int i = 0; i < ColumnSlots.Length; i++)
		{
			HashSet<int> hashSet2 = ((ColumnSlots[i] == highlightSlot && hashSet.Count > 0) ? hashSet : null);
			RefreshPreviewFrame(i, hashSet2);
			RefreshPreviewCoveredCells(i, hashSet2);
		}
		RefreshPreviewNotice(highlightSlot, hashSet);
	}

	private void RefreshPreviewCoveredCells(int columnIndex, HashSet<int>? coveredWeekdays)
	{
		List<SolarSchoolScheduleGroupItem> list = GroupLayouts[columnIndex]?.GetLayoutItemList();
		if (list == null)
		{
			return;
		}
		foreach (SolarSchoolScheduleGroupItem item in list)
		{
			item.SetPreviewCoveredWeekdays(coveredWeekdays);
		}
	}

	private List<SolarSchoolScheduleGroupData> BuildGroups(ESolarSchoolTimeSlot slot)
	{
		List<SolarSchoolScheduleGroupData> list = new List<SolarSchoolScheduleGroupData>();
		HashSet<int> previewCoveredWeekdays = GetPreviewCoveredWeekdays(slot);
		int i = 1;
		while (i <= 5)
		{
			int viewBehaviorId = GetViewBehaviorId(i, slot);
			ESolarSchoolBehaviorType? viewBehaviorType = GetViewBehaviorType(viewBehaviorId);
			if (viewBehaviorId != 0 && viewBehaviorType == ESolarSchoolBehaviorType.Special)
			{
				SolarSchoolScheduleGroupData solarSchoolScheduleGroupData = new SolarSchoolScheduleGroupData
				{
					Slot = slot,
					BehaviorId = viewBehaviorId,
					BehaviorType = viewBehaviorType,
					FirstWeekday = i,
					CanDelete = CanRemoveViewSlot(i, slot)
				};
				for (; i <= 5 && GetViewBehaviorId(i, slot) == viewBehaviorId; i++)
				{
					solarSchoolScheduleGroupData.Cells.Add(BuildCellData(i, slot, previewCoveredWeekdays));
				}
				list.Add(solarSchoolScheduleGroupData);
			}
			else
			{
				SolarSchoolScheduleGroupData solarSchoolScheduleGroupData2 = new SolarSchoolScheduleGroupData
				{
					Slot = slot,
					BehaviorId = viewBehaviorId,
					BehaviorType = viewBehaviorType,
					FirstWeekday = i,
					CanDelete = CanRemoveViewSlot(i, slot),
					IsEmptyClickable = (viewBehaviorId == 0 && IsEmptyCellClickable(i, slot))
				};
				solarSchoolScheduleGroupData2.Cells.Add(BuildCellData(i, slot, previewCoveredWeekdays));
				list.Add(solarSchoolScheduleGroupData2);
				i++;
			}
		}
		return list;
	}

	private SolarSchoolScheduleCellData BuildCellData(int weekday, ESolarSchoolTimeSlot slot, HashSet<int>? coveredWeekdays)
	{
		int viewBehaviorId = GetViewBehaviorId(weekday, slot);
		string text = string.Empty;
		ESolarSchoolCellState state;
		if (viewBehaviorId != 0)
		{
			state = ESolarSchoolCellState.Scheduled;
			text = SolarSchoolGamePlayModel.Instance.PlayerData.GetBehaviorNameWithLevel(viewBehaviorId);
		}
		else
		{
			state = ESolarSchoolCellState.Empty;
		}
		return new SolarSchoolScheduleCellData
		{
			Weekday = weekday,
			Slot = slot,
			BehaviorId = viewBehaviorId,
			BehaviorType = GetViewBehaviorType(viewBehaviorId),
			State = state,
			Text = text,
			BgPath = GetCellBgPath(viewBehaviorId, weekday, slot),
			CanDelete = CanRemoveViewSlot(weekday, slot),
			IsPreviewCovered = (coveredWeekdays?.Contains(weekday) ?? false),
			IsSpecialDay = IsSpecialDay(weekday)
		};
	}

	private string GetCellBgPath(int behaviorId, int weekday, ESolarSchoolTimeSlot slot)
	{
		string text;
		if (!IsCurrentWeek || !TempData.IsSlotAtOrAfterNow(weekday, slot))
		{
			text = "T_ScheduleCellBgOtherWeek";
		}
		else if (behaviorId == 0)
		{
			text = "T_ScheduleCellBgEmpty";
		}
		else
		{
			text = GetViewBehaviorType(behaviorId) switch
			{
				ESolarSchoolBehaviorType.Fixed => "T_ScheduleCellBgFixed", 
				ESolarSchoolBehaviorType.Low => "T_ScheduleCellBgLow", 
				ESolarSchoolBehaviorType.Normal => "T_ScheduleCellBgNormal", 
				ESolarSchoolBehaviorType.Special => "T_ScheduleCellBgSpecial", 
				_ => string.Empty, 
			};
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
		}
		return UiResourceConfig.Instance.GetResourcePath(text);
	}

	private int GetViewBehaviorId(int weekday, ESolarSchoolTimeSlot slot)
	{
		SolarSchoolScheduleData scheduleData = SolarSchoolGamePlayModel.Instance.ScheduleData;
		if (IsSpecialDay(weekday))
		{
			return 0;
		}
		if (IsCurrentWeek)
		{
			return TempData.GetScheduledBehaviorId(weekday, slot);
		}
		if (WeekOffset < 0)
		{
			return scheduleData.GetHistoryBehaviorId(-WeekOffset, weekday, slot);
		}
		int dayIndex = GetViewMondayDayIndex() + (weekday - 1);
		return SolarSchoolGamePlayModel.Instance.GetAutoPlacedBehaviorId(dayIndex, slot);
	}

	private ESolarSchoolBehaviorType? GetViewBehaviorType(int behaviorId)
	{
		if (behaviorId == 0)
		{
			return null;
		}
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		return SolarSchoolConfig.Instance.GetBehaviorType(activityId, behaviorId);
	}

	private bool CanRemoveViewSlot(int weekday, ESolarSchoolTimeSlot slot)
	{
		if (IsCurrentWeek)
		{
			return TempData.CanRemoveSlot(weekday, slot);
		}
		return false;
	}

	private bool IsEmptyCellClickable(int weekday, ESolarSchoolTimeSlot slot)
	{
		if (IsCurrentWeek && !IsSpecialDay(weekday))
		{
			return TempData.IsSlotAtOrAfterNow(weekday, slot);
		}
		return false;
	}

	private void RefreshPreviewFrame(int columnIndex, HashSet<int>? highlightWeekdays)
	{
		int name = ((columnIndex == 0) ? 8 : 11);
		UUISprite sprite = GetSprite(name);
		if (sprite == null || highlightWeekdays == null || highlightWeekdays.Count == 0)
		{
			return;
		}
		int num = int.MaxValue;
		int num2 = int.MinValue;
		foreach (int highlightWeekday in highlightWeekdays)
		{
			if (highlightWeekday < num)
			{
				num = highlightWeekday;
			}
			if (highlightWeekday > num2)
			{
				num2 = highlightWeekday;
			}
		}
		float num3 = 128f;
		float num4 = 8f;
		float stretchTop = (float)(num - 1) * num3 - num4;
		float stretchBottom = (float)(5 - num2) * num3 - num4;
		((UUIItem)sprite).SetStretchTop(stretchTop);
		((UUIItem)sprite).SetStretchBottom(stretchBottom);
	}

	private void RefreshPreviewNotice(ESolarSchoolTimeSlot highlightSlot, HashSet<int> highlightWeekdays)
	{
		int num = 0;
		foreach (int highlightWeekday in highlightWeekdays)
		{
			num |= 1 << highlightWeekday;
		}
		ESolarSchoolTimeSlot eSolarSchoolTimeSlot = ((num != 0) ? highlightSlot : ESolarSchoolTimeSlot.None);
		if (eSolarSchoolTimeSlot == PreviewSlot && num == PreviewWeekdayMask)
		{
			return;
		}
		bool flag = PreviewSlot != ESolarSchoolTimeSlot.None;
		PreviewSlot = eSolarSchoolTimeSlot;
		PreviewWeekdayMask = num;
		if (eSolarSchoolTimeSlot == ESolarSchoolTimeSlot.None)
		{
			if (flag)
			{
				StopPreviewNoticeSequences();
				PlayOrReplaySequence("NoticeClose");
			}
			return;
		}
		StopPreviewNoticeSequences();
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(eSolarSchoolTimeSlot == ESolarSchoolTimeSlot.Day);
		}
		UUISprite? sprite2 = GetSprite(11);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(eSolarSchoolTimeSlot == ESolarSchoolTimeSlot.Dusk);
		}
		PlayOrReplaySequence("Notice");
	}

	private void StopPreviewNoticeSequences()
	{
		UiViewSequence?.StopSequenceByKey("Notice");
		AActor? rootActor = GetRootActor();
		AActor? obj = ((rootActor is AUIBaseActor) ? rootActor : null);
		if (obj != null)
		{
			((AUIBaseActor)obj).StopSequenceByKey("NoticeLoop");
		}
		UiViewSequence?.StopSequenceByKey("NoticeClose");
	}

	private void ResetPreviewNotice()
	{
		StopPreviewNoticeSequences();
		PreviewSlot = ESolarSchoolTimeSlot.None;
		PreviewWeekdayMask = 0;
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(11);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}

	private void OnClickDeleteGroup(SolarSchoolScheduleGroupData group)
	{
		if (group.BehaviorId != 0 && IsCurrentWeek && ((group.BehaviorType != ESolarSchoolBehaviorType.Special) ? TempData.SetNormalBehavior(group.FirstWeekday, group.Slot, 0) : TempData.RemoveSpecialBehavior(group.BehaviorId)))
		{
			TrimFatigueOverflow();
			RefreshLeftColumns();
		}
	}

	private void OnClickReset()
	{
		if (!IsCurrentWeek)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_Schedule_OnlyCurrentWeek");
			return;
		}
		TempData.ResetEditable();
		RefreshLeftColumns(playAllItems: true);
	}

	private void OnClickUseLastWeek()
	{
		if (!IsCurrentWeek)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_Schedule_OnlyCurrentWeek");
		}
		else if (SolarSchoolGamePlayModel.Instance.ScheduleData.HasLastWeekData)
		{
			TempData.ResetEditable();
			HashSet<int> availableIds = CollectAvailableBehaviorIds();
			FillLastWeekSpecials(availableIds);
			FillLastWeekNormals(availableIds);
			int num = TempData.TrimOverflow();
			RefreshLeftColumns(playAllItems: true);
			ScrollingTipsController.Instance.ShowTipsByTextId((num > 0) ? "SolarSchool_Tired_3" : "SolarSchool_Schedule_UseLastWeekSuccess");
		}
	}

	private HashSet<int> CollectAvailableBehaviorIds()
	{
		HashSet<int> hashSet = new HashSet<int>();
		int count = GetTabCategories().Count;
		for (int i = 0; i < count; i++)
		{
			foreach (int tabBehaviorId in GetTabBehaviorIds(i))
			{
				hashSet.Add(tabBehaviorId);
			}
		}
		return hashSet;
	}

	private void FillLastWeekSpecials(HashSet<int> availableIds)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolScheduleData scheduleData = SolarSchoolGamePlayModel.Instance.ScheduleData;
		HashSet<int> hashSet = new HashSet<int>();
		ESolarSchoolTimeSlot[] columnSlots = ColumnSlots;
		foreach (ESolarSchoolTimeSlot slot in columnSlots)
		{
			for (int j = 1; j <= 5; j++)
			{
				int lastWeekBehaviorId = scheduleData.GetLastWeekBehaviorId(j, slot);
				if (lastWeekBehaviorId == 0 || !availableIds.Contains(lastWeekBehaviorId))
				{
					continue;
				}
				Nullable currentLevelRow = SolarSchoolGamePlayModel.Instance.PlayerData.GetCurrentLevelRow(lastWeekBehaviorId);
				if (!currentLevelRow.HasValue)
				{
					continue;
				}
				SolarSchoolBehavior value = currentLevelRow.Value;
				if (value.BehaviorType == 4 && hashSet.Add(lastWeekBehaviorId))
				{
					ESolarSchoolTimeSlot[] availableSlots = SolarSchoolUtils.GetAvailableSlots(currentLevelRow.Value);
					if (availableSlots.Length != 1)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("behaviorId", lastWeekBehaviorId);
						buffer[1] = ("slotCount", availableSlots.Length);
						instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 特批行为的 AvailableTimeSlot 必须且只能配一个时段", (ReadOnlySpan<(string, object)>)buffer);
					}
					else
					{
						SolarSchoolScheduleBoard tempData = TempData;
						ESolarSchoolTimeSlot slot2 = availableSlots[0];
						value = currentLevelRow.Value;
						tempData.SetSpecialBehavior(lastWeekBehaviorId, slot2, value.GetOccupyDayOfWeekArray());
					}
				}
			}
		}
	}

	private void FillLastWeekNormals(HashSet<int> availableIds)
	{
		SolarSchoolScheduleData scheduleData = SolarSchoolGamePlayModel.Instance.ScheduleData;
		ESolarSchoolTimeSlot[] columnSlots = ColumnSlots;
		foreach (ESolarSchoolTimeSlot slot in columnSlots)
		{
			for (int j = 1; j <= 5; j++)
			{
				int lastWeekBehaviorId = scheduleData.GetLastWeekBehaviorId(j, slot);
				if (lastWeekBehaviorId != 0 && availableIds.Contains(lastWeekBehaviorId) && CanFillLastWeekNormal(lastWeekBehaviorId, j, slot))
				{
					TempData.SetNormalBehavior(j, slot, lastWeekBehaviorId);
				}
			}
		}
	}

	private bool CanFillLastWeekNormal(int behaviorId, int weekday, ESolarSchoolTimeSlot slot)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentLevelRow = SolarSchoolGamePlayModel.Instance.PlayerData.GetCurrentLevelRow(behaviorId);
		if (currentLevelRow.HasValue)
		{
			SolarSchoolBehavior value = currentLevelRow.Value;
			if (value.BehaviorType == 3 && SolarSchoolGamePlayModel.Instance.ScheduleData.IsNormalDay(0, weekday) && TempData.GetScheduledBehaviorId(weekday, slot) == 0 && TempData.IsSlotAtOrAfterNow(weekday, slot))
			{
				return SolarSchoolUtils.CanPlaceInSlot(currentLevelRow.Value, slot);
			}
		}
		return false;
	}

	private void RefreshDetail(SolarSchoolScheduleBehaviorData? data)
	{
		UUIItem? item = GetItem(21);
		if (item != null)
		{
			item.SetUIActive(data != null);
		}
		if (data == null)
		{
			UUIText? text = GetText(22);
			if (text != null)
			{
				text.SetText(string.Empty, true);
			}
			return;
		}
		UUIText? text2 = GetText(22);
		if (text2 != null)
		{
			text2.SetText(SolarSchoolGamePlayModel.Instance.PlayerData.GetBehaviorNameWithLevel(data.BehaviorId), true);
		}
		UUIText? text3 = GetText(32);
		if (text3 != null)
		{
			text3.SetText(data.Desc, true);
		}
		RefreshOccupyInfo(data);
		RefreshConsumeList(data);
		RefreshSpecialInfo(data);
	}

	private void RefreshOccupyInfo(SolarSchoolScheduleBehaviorData data)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentLevelRow = SolarSchoolGamePlayModel.Instance.PlayerData.GetCurrentLevelRow(data.BehaviorId);
		UUIItem? item = GetItem(23);
		if (item != null)
		{
			item.SetUIActive(currentLevelRow.HasValue);
		}
		if (currentLevelRow.HasValue)
		{
			UUIText? text = GetText(25);
			SolarSchoolBehavior value;
			if (text != null)
			{
				value = currentLevelRow.Value;
				text.SetText(SolarSchoolUtils.GetTextWithPlaceholder(value.OccupyText), true);
			}
			value = currentLevelRow.Value;
			SetTextureByPath(value.OccupyIcon, GetTexture(24));
		}
	}

	private void RefreshConsumeList(SolarSchoolScheduleBehaviorData data)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Nullable currentLevelRow = instance.PlayerData.GetCurrentLevelRow(data.BehaviorId);
		List<SolarSchoolAttrDeltaItemData> list = new List<SolarSchoolAttrDeltaItemData>();
		if (currentLevelRow.HasValue)
		{
			int displayFatigue = GetDisplayFatigue();
			foreach (var (eSolarSchoolSecondAttr, delta) in instance.GetBehaviorSuccessAttrDeltas(currentLevelRow.Value))
			{
				if (eSolarSchoolSecondAttr == ESolarSchoolSecondAttr.Fatigue)
				{
					list.Insert(0, new SolarSchoolAttrDeltaItemData(eSolarSchoolSecondAttr, delta, displayFatigue));
				}
				else
				{
					list.Add(new SolarSchoolAttrDeltaItemData(eSolarSchoolSecondAttr, delta));
				}
			}
		}
		ConsumeLayout?.RefreshByData(list);
	}

	private void RefreshSpecialInfo(SolarSchoolScheduleBehaviorData data)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		bool flag = data.BehaviorType == ESolarSchoolBehaviorType.Special;
		UUIItem? item = GetItem(28);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(30);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		if (!flag)
		{
			return;
		}
		SolarSchoolSpecialBehaviorCenter instance = SolarSchoolSpecialBehaviorCenter.Instance;
		int behaviorId = data.BehaviorId;
		Nullable currentLevelRow = SolarSchoolGamePlayModel.Instance.PlayerData.GetCurrentLevelRow(behaviorId);
		int num;
		if (!currentLevelRow.HasValue)
		{
			num = 0;
		}
		else
		{
			SolarSchoolBehavior valueOrDefault = currentLevelRow.GetValueOrDefault();
			num = valueOrDefault.FinishCount;
		}
		int num2 = num;
		int num3 = Math.Max(0, num2 - instance.GetFinishedCount(behaviorId));
		UUIText? text = GetText(29);
		if (text != null)
		{
			text.SetText(string.Format(ConfigMultiTextLang.GetLocalTextNew("SolarSchool_Tepi_1", (string)null) ?? string.Empty, num3, num2), true);
		}
		int finishDeadline = instance.GetFinishDeadline(behaviorId);
		if (finishDeadline <= 0)
		{
			UUIText? text2 = GetText(31);
			if (text2 != null)
			{
				text2.SetText(string.Empty, true);
			}
			return;
		}
		(int Month, int Day) monthDay = SolarSchoolGamePlayModel.Instance.TimeData.GetMonthDay(finishDeadline);
		int item3 = monthDay.Month;
		int item4 = monthDay.Day;
		UUIText? text3 = GetText(31);
		if (text3 != null)
		{
			text3.SetText(string.Format(ConfigMultiTextLang.GetLocalTextNew("SolarSchool_Schedule_SpecialDeadline", (string)null) ?? string.Empty, item3.ToString("D2"), item4.ToString("D2")), true);
		}
	}

	private void OnClickSave()
	{
		bool flag = IsCurrentWeekFullyScheduled();
		SolarSchoolGamePlayModel.Instance.SaveScheduleTempData(TempData);
		CloseSelf();
		if (flag)
		{
			SolarSchoolGamePlayModel.Instance.OnClickGoOut();
		}
	}

	private void InitSaveBtnState()
	{
		IsSaveBtnInStartState = IsCurrentWeekFullyScheduled();
		SaveBtn?.SetTextByTextId(GetSaveBtnTextId(IsSaveBtnInStartState));
	}

	private void RefreshSaveBtnState()
	{
		bool flag = IsCurrentWeekFullyScheduled();
		if (flag != IsSaveBtnInStartState)
		{
			IsSaveBtnInStartState = flag;
			SaveBtn?.SetTextByTextId(GetSaveBtnTextId(flag));
			if (flag)
			{
				SaveBtn?.PlaySequenceByName("StartSchedule");
			}
		}
	}

	private static string GetSaveBtnTextId(bool isStartState)
	{
		if (!isStartState)
		{
			return "SolarSchool_SaveSchedule1";
		}
		return "SolarSchool_SaveSchedule2";
	}

	private bool IsCurrentWeekFullyScheduled()
	{
		SolarSchoolScheduleData scheduleData = SolarSchoolGamePlayModel.Instance.ScheduleData;
		for (int i = 1; i <= 5; i++)
		{
			if (!scheduleData.IsNormalDay(0, i))
			{
				continue;
			}
			ESolarSchoolTimeSlot[] columnSlots = ColumnSlots;
			foreach (ESolarSchoolTimeSlot slot in columnSlots)
			{
				if (TempData.IsSlotAtOrAfterNow(i, slot) && TempData.GetScheduledBehaviorId(i, slot) == 0)
				{
					return false;
				}
			}
		}
		return true;
	}
}
