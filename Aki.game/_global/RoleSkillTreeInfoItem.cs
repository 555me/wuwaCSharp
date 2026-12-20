using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Compose;
using CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.RoleUi.RoleBreach;
using CSharpScript.Game.Module.RoleUi.RoleSkill;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleSkillTreeInfoItem : UiPanelBase
{
	private enum EComponent
	{
		IconSprite,
		IconTexture,
		SkillTypeText,
		LevelText,
		IntroductionToggle,
		AttrDetailToggle,
		TogglesItem,
		IntroductionItem,
		AttrDetailScrollView,
		SkillNameText,
		SkillDescText,
		ConsumeItemScroll,
		MoneyTexture,
		MoneyText,
		ConfirmButtonItem,
		ActivatedItem,
		ActivatedText,
		LockItem,
		ConditionText,
		RightPanelToggle,
		NextLevelItem,
		CaptionItem,
		ConsumeItem,
		ConsumeTextItem,
		BackButton,
		NextLevelMaskButton,
		LockTipBtn,
		RoleSkillInputRoot,
		RoleSkillInputPanel,
		RoleSkillMaskButton,
		SkillModeToggle,
		SkillModeItem,
		NextLevelText,
		SkillModeText,
		RoleBGMSwitchItem,
		BranchItem,
		BranchText,
		BtnBranchDetail,
		ItemBranchDetailRoot,
		BoxPanel,
		FullLevelPanel,
		SlideAmountText,
		NumControlItem,
		NextLevelMaxSprite,
		ConsumeItemContent,
		ConsumeItemGrid,
		BoxText,
		ConsumePanelItem
	}

	public class RoleSkillBranchDetailItem : UiPanelBase
	{
		private enum EComponent
		{
			ItemSelf,
			TextTitle,
			TextDesc,
			BtnClose
		}

		protected override void OnRegisterComponent()
		{
			int num = 4;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIText));
			num2++;
			span[num2] = (2, typeof(UUIText));
			num2++;
			span[num2] = (3, typeof(UUIButtonComponent));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (3, new Action(OnCloseBtnClick));
			BtnBindInfo = list2;
		}

		public void Refresh(string desc)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), desc);
		}

		private void OnCloseBtnClick()
		{
			Hide();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillTreeInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillTreeInfoItem roleSkillTreeInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleSkillTreeInfoItem.LevelSequencePlayer = new LevelSequencePlayer(roleSkillTreeInfoItem.GetRootItem());
					roleSkillTreeInfoItem.ConsumeLevelSequencePlayer = new LevelSequencePlayer(roleSkillTreeInfoItem.GetItem(47));
					roleSkillTreeInfoItem.RoleSkillInputPanel = new RoleSkillInputPanel();
					AActor owner = ((UActorComponent)roleSkillTreeInfoItem.GetItem(28)).GetOwner();
					roleSkillTreeInfoItem.RoleBackgroundMusicSwitchItem = new RoleBackgroundMusicSwitchItem();
					AActor owner2 = ((UActorComponent)roleSkillTreeInfoItem.GetItem(34)).GetOwner();
					roleSkillTreeInfoItem.BranchDetailItem = new RoleSkillBranchDetailItem();
					UUIItem item = roleSkillTreeInfoItem.GetItem(38);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						roleSkillTreeInfoItem.RoleSkillInputPanel.CreateThenShowByActorAsync(owner),
						roleSkillTreeInfoItem.RoleBackgroundMusicSwitchItem.CreateThenShowByActorAsync(owner2),
						roleSkillTreeInfoItem.BranchDetailItem.CreateByResourceIdAsync("UiItem_RoleTagDetail", item)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				LguiUtil.Instance.SetLocalTextNew(roleSkillTreeInfoItem.GetText(46), "QuickUpgrade_SupplyChest");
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
	private struct _003CPlayItemSequenceAsync_003Ed__104 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillTreeInfoItem _003C_003E4__this;

		public string seq;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillTreeInfoItem roleSkillTreeInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roleSkillTreeInfoItem.LevelSequencePlayer.PlaySequenceAsync(seq, new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayItemSequenceAsync_003Ed__104>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	private IRoleSkillTreeInfoItemData RoleSkillTreeInfoItemData = new RoleSkillTreeInfoItemData();

	private RoleSkillData? SkillData;

	private Nullable SkillTreeConfig;

	private int SkillId;

	private int UpgradeSkillId;

	private int ShowSkillId;

	private Nullable SkillConfig;

	private Nullable ShowSkillConfig;

	private GenericScrollViewNew<CostMediumItemGrid, ISelectedData>? ConsumeItemScroll;

	private GenericScrollView<RoleSkillTreeAttributeItem>? CurrentLevelAttrScrollView;

	private PopupCaptionItem? CaptionItem;

	private ButtonItem? ConfirmButtonItem;

	private bool IsLevelUpPending;

	private RoleSkillInputPanel? RoleSkillInputPanel;

	protected RoleBackgroundMusicSwitchItem? RoleBackgroundMusicSwitchItem;

	private bool UseTexture;

	private bool IsShowRightPanel;

	private ESkillTabShowType CurSkillTabShowType = ESkillTabShowType.Introduction;

	private readonly List<CommonAttributeData> CurAttributeDataList = new List<CommonAttributeData>();

	private readonly List<CommonAttributeData> NextAttributeDataList = new List<CommonAttributeData>();

	private LevelSequencePlayer? LevelSequencePlayer;

	private LevelSequencePlayer? ConsumeLevelSequencePlayer;

	public Action? OnBackBtnCallBack;

	private ERoleSkillDescType SkillDescType;

	private List<ISelectedData>? CachedConsumeList;

	private int ItemListLength;

	private bool IsShowSkillBranch;

	private bool IsSkillBranchEnable;

	private bool IsTrialRole;

	private UiViewBase? ParentView;

	private RoleSkillBranchDetailItem? BranchDetailItem;

	private NumberSelectComponent? NumberSelectComponent;

	private int TargetLevel;

	private int MaxTargetLevel;

	private int CurrentSkillLevel;

	private int MaxSkillLevel;

	private int LastInitSnapshotSkillNodeId;

	private int LastInitSnapshotCurrentLevel = -1;

	private Dictionary<int, int>? LastInitSnapshotItemCounts;

	protected override void OnRegisterComponent()
	{
		int num = 48;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (25, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (26, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (30, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIText));
		num2++;
		span[num2] = (33, typeof(UUIText));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		num2++;
		span[num2] = (36, typeof(UUIText));
		num2++;
		span[num2] = (37, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (38, typeof(UUIItem));
		num2++;
		span[num2] = (39, typeof(UUIItem));
		num2++;
		span[num2] = (40, typeof(UUIItem));
		num2++;
		span[num2] = (41, typeof(UUIText));
		num2++;
		span[num2] = (42, typeof(UUIItem));
		num2++;
		span[num2] = (43, typeof(UUIItem));
		num2++;
		span[num2] = (44, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (45, typeof(UUIItem));
		num2++;
		span[num2] = (46, typeof(UUIText));
		num2++;
		span[num2] = (47, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 9;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnIntroductionToggleClick));
		num++;
		span2[num] = (5, new Action<EToggleState>(OnAttrDetailToggleClick));
		num++;
		span2[num] = (19, new Action<EToggleState>(OnRightPanelToggleClick));
		num++;
		span2[num] = (24, new Action(OnBtnCloseClick));
		num++;
		span2[num] = (25, new Action(OnNextLevelMaskBtnClick));
		num++;
		span2[num] = (26, new Action(OnLockTipBtnClick));
		num++;
		span2[num] = (29, new Action(OnRoleSkillMaskBtnClick));
		num++;
		span2[num] = (30, new Action<EToggleState>(SkillModeToggleClick));
		num++;
		span2[num] = (37, new Action(ClickBranchDetailBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__41))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		ConsumeItemScroll = new GenericScrollViewNew<CostMediumItemGrid, ISelectedData>(GetScrollViewWithScrollbar(11), InitCostItem);
		CurrentLevelAttrScrollView = new GenericScrollView<RoleSkillTreeAttributeItem>(GetScrollViewWithScrollbar(8), InitAttrItem);
		CaptionItem = new PopupCaptionItem(GetItem(21));
		CaptionItem.SetCurrencyItemList(new int[1] { 2 });
		CaptionItem.SetCurrencyItemVisible(bVisible: true);
		ConfirmButtonItem = new ButtonItem(GetItem(14));
		ConfirmButtonItem.SetFunction(OnLevelUpClick);
		GetItem(20).SetUIActive(false);
		SetItemIcon(GetTexture(12), 2);
		RefreshSkillModeToggle();
		if (OpenParam is RoleSkillTreeInfoViewData roleSkillTreeInfoViewData)
		{
			RoleSkillTreeInfoItemData = new RoleSkillTreeInfoItemData
			{
				RoleId = roleSkillTreeInfoViewData.RoleId,
				SkillNodeId = roleSkillTreeInfoViewData.SkillNodeId
			};
		}
		CurSkillTabShowType = ESkillTabShowType.Introduction;
		TermExplanationController.Instance.RegisterTextHyperlink(GetText(10), ETermExplanationViewType.Side, ETermExplanationReportType.RoleSkill, ETermExplanationViewAttachDirection.Right);
		UUIItem item = GetItem(42);
		if (item != null)
		{
			NumberSelectComponent = new NumberSelectComponent(item);
			NumberSelectComponent.EnableUseCustomMinValue(enable: true);
			NumberSelectComponent.SetMaxBtnShowState(state: false);
			UUIItem? item2 = GetItem(40);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(10));
	}

	private void RefreshSkillModeToggle()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		SkillDescType = RoleModel.Instance.GetRoleSkillDescType();
		if (SkillDescType == ERoleSkillDescType.MultiDesc)
		{
			EToggleState val = (EToggleState)(RoleModel.Instance.IsShowMultiSkillDesc ? 1 : 0);
			GetExtendToggle(30).SetToggleState(val, false, false, false);
			LguiUtil.Instance.SetLocalTextNew(GetText(33), "MultiplayerSkillDescription_text");
		}
		else
		{
			EToggleState val2 = (EToggleState)(RoleModel.Instance.IsShowSkillResume ? 1 : 0);
			GetExtendToggle(30).SetToggleState(val2, false, false, false);
			LguiUtil.Instance.SetLocalTextNew(GetText(33), "SkillBriefDescription_text");
		}
	}

	public void OnCommonItemCountAnyChange()
	{
		if (!IsLevelUpPending)
		{
			Refresh();
		}
	}

	public void OnSkillTreeNodeLevelUp()
	{
		IsLevelUpPending = false;
		Refresh();
	}

	private void OnBtnCloseClick()
	{
		OnBackBtnCallBack?.Invoke();
	}

	private void OnRightPanelToggleClick(EToggleState toggleState)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		IsShowRightPanel = (int)toggleState == 1;
		EventSystem.Instance.Emit(EEventName.OnRoleSkillInputPanelVisible, IsShowRightPanel);
		if ((int)toggleState == 1)
		{
			CurSkillTabShowType = ESkillTabShowType.Detail;
			ShowLeftPanelByTabType(CurSkillTabShowType);
		}
		else
		{
			ShowRightPanel(CurSkillTabShowType, isActive: false);
		}
		PlayRightPanelSequence((int)toggleState == 1);
	}

	private void SkillModeToggleClick(EToggleState toggleState)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (SkillDescType == ERoleSkillDescType.MultiDesc)
		{
			RoleModel.Instance.IsShowMultiSkillDesc = (int)toggleState == 1;
		}
		else
		{
			RoleModel.Instance.IsShowSkillResume = (int)toggleState == 1;
		}
		Update(RoleSkillTreeInfoItemData);
	}

	private void OnNextLevelMaskBtnClick()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		IsShowRightPanel = false;
		EventSystem.Instance.Emit(EEventName.OnRoleSkillInputPanelVisible, IsShowRightPanel);
		GetExtendToggle(19).SetToggleState((EToggleState)0, false, false, false);
		HideNextLevelItem();
		PlayRightPanelSequence(showState: false);
	}

	private void OnRoleSkillMaskBtnClick()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		IsShowRightPanel = false;
		EventSystem.Instance.Emit(EEventName.OnRoleSkillInputPanelVisible, IsShowRightPanel);
		GetExtendToggle(19).SetToggleState((EToggleState)0, false, false, false);
		HideRoleSkillInputPanel();
		PlayRightPanelSequence(showState: false);
	}

	private void OnIntroductionToggleClick(EToggleState toggleState)
	{
		CurSkillTabShowType = ESkillTabShowType.Introduction;
		ShowLeftPanelByTabType(CurSkillTabShowType);
	}

	private void OnAttrDetailToggleClick(EToggleState toggleState)
	{
		CurSkillTabShowType = ESkillTabShowType.Detail;
		ShowLeftPanelByTabType(CurSkillTabShowType);
	}

	private void OnLevelUpClick(int _)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable skillTreeConfig = ref SkillTreeConfig;
		int? num;
		if (!skillTreeConfig.HasValue)
		{
			num = null;
		}
		else
		{
			SkillTree valueOrDefault = skillTreeConfig.GetValueOrDefault();
			num = valueOrDefault.NodeType;
		}
		int? num2 = num;
		if ((num2 == 2 || num2 == 1) && TargetLevel > CurrentSkillLevel + 1)
		{
			OnQuickLevelUpClick();
		}
		else
		{
			OnNormalLevelUpClick();
		}
	}

	private void OnNormalLevelUpClick()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		int skillNodeLevel = SkillData.GetSkillNodeLevel(SkillTreeConfig.Value);
		IEnumerable<Nullable> roleSkillTreeConsume = RoleSkillConfig.Instance.GetRoleSkillTreeConsume(RoleSkillTreeInfoItemData.SkillNodeId, skillNodeLevel + 1);
		if (roleSkillTreeConsume != null)
		{
			foreach (Nullable item in roleSkillTreeConsume)
			{
				DicIntInt value = item.Value;
				int key = value.Key;
				value = item.Value;
				int value2 = value.Value;
				if (InventoryModel.Instance.GetItemCountByConfigId(key) >= value2)
				{
					continue;
				}
				List<ISelectedData> selectedDataList = GetSelectedDataList();
				ComposePopupViewData param = new ComposePopupViewData
				{
					SelectedItemList = selectedDataList,
					BeforeCompose = () =>
					{
						IsLevelUpPending = true;
					},
					ClickConfirm = LevelUpRequest,
					BelongView = EUiViewName.RoleSkillTreeInfoView
				};
				UiManager.Instance.OpenView(EUiViewName.SynthesisTipsInfoView, param, (bool isSuccess, int viewId) =>
				{
					if (isSuccess && ParentView != null)
					{
						ParentView.AddChildViewById(viewId);
					}
				});
				return;
			}
		}
		LevelUpRequest();
	}

	private void OnQuickLevelUpClick()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		int targetLevel = TargetLevel;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = CurrentSkillLevel + 1; i <= targetLevel; i++)
		{
			IEnumerable<Nullable> roleSkillTreeConsume = RoleSkillConfig.Instance.GetRoleSkillTreeConsume(RoleSkillTreeInfoItemData.SkillNodeId, i);
			if (roleSkillTreeConsume == null)
			{
				continue;
			}
			foreach (Nullable item in roleSkillTreeConsume)
			{
				DicIntInt value = item.Value;
				int key = value.Key;
				value = item.Value;
				int value2 = value.Value;
				if (!dictionary.TryGetValue(key, out var value3))
				{
					value3 = 0;
				}
				dictionary[key] = value3 + value2;
			}
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key2 = item2.Key;
			int value4 = item2.Value;
			if (InventoryModel.Instance.GetItemCountByConfigId(key2) >= value4)
			{
				continue;
			}
			List<ISelectedData> selectedDataList = GetSelectedDataList();
			ComposePopupViewData param = new ComposePopupViewData
			{
				SelectedItemList = selectedDataList,
				BeforeCompose = () =>
				{
					IsLevelUpPending = true;
				},
				ClickConfirm = () =>
				{
					QuickLevelUpRequest(targetLevel);
				},
				BelongView = EUiViewName.RoleSkillTreeInfoView
			};
			UiManager.Instance.OpenView(EUiViewName.SynthesisTipsInfoView, param, (bool isSuccess, int viewId) =>
			{
				if (isSuccess && ParentView != null)
				{
					ParentView.AddChildViewById(viewId);
				}
			});
			return;
		}
		QuickLevelUpRequest(targetLevel);
	}

	private void LevelUpRequest()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		IsLevelUpPending = true;
		SkillTree value = SkillTreeConfig.Value;
		int nodeType = value.NodeType;
		if (nodeType == 1 || nodeType == 2)
		{
			RoleController.Instance.SendPbUpLevelSkillRequest(RoleSkillTreeInfoItemData.RoleId, RoleSkillTreeInfoItemData.SkillNodeId);
		}
		else
		{
			RoleController.Instance.SendRoleActivateSkillRequest(RoleSkillTreeInfoItemData.RoleId, RoleSkillTreeInfoItemData.SkillNodeId);
		}
	}

	private void QuickLevelUpRequest(int targetLevel)
	{
		IsLevelUpPending = true;
		RoleController.SendRoleSkillQuickLevelUpRequest(RoleSkillTreeInfoItemData.RoleId, RoleSkillTreeInfoItemData.SkillNodeId, targetLevel);
	}

	private List<ISelectedData> GetSelectedDataList()
	{
		return SortConsumeList(CachedConsumeList ?? new List<ISelectedData>());
	}

	private void OnLockTipBtnClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleSkillLevelUpTip);
		int roleId = RoleSkillTreeInfoItemData.RoleId;
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			EUiViewName? eUiViewName = ParentView?.ViewInfo.Name;
			if (eUiViewName.HasValue)
			{
				UiManager.Instance.CloseView(eUiViewName.Value);
			}
			if (UiManager.Instance.GetViewByName(EUiViewName.RoleRootView) != null)
			{
				UiManager.Instance.NormalResetToView(EUiViewName.RoleRootView);
				EventSystem.Instance.Emit(EEventName.SelectRoleTabOutside, EUiTabViewName.RoleAttributeTabView, roleId);
			}
			else
			{
				RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal, roleId, new List<int>(), EUiTabViewName.RoleAttributeTabView);
			}
		});
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private CostMediumItemGrid InitCostItem()
	{
		CostMediumItemGrid costMediumItemGrid = new CostMediumItemGrid();
		costMediumItemGrid.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
		{
			ISelectedData selectedData = callbackParameter.Data as ISelectedData;
			ItemController.Instance.OpenItemTipsByItemId(selectedData.ItemId);
			ComposeModel.Instance.ComposeSelectItem = selectedData;
			ComposeModel.Instance.ComposeSkipSourceView = EUiViewName.RoleSkillTreeInfoView;
			InventoryModel.Instance.SetItemNeedCount(selectedData.Count - selectedData.SelectedCount);
		});
		costMediumItemGrid.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
		return costMediumItemGrid;
	}

	private ILayoutItem<RoleSkillTreeAttributeItem> InitAttrItem(object data, UUIItem uiItem, int index)
	{
		RoleSkillTreeAttributeItem roleSkillTreeAttributeItem = new RoleSkillTreeAttributeItem(uiItem);
		CommonAttributeData curData = CurAttributeDataList[index];
		CommonAttributeData nextData = ((index < NextAttributeDataList.Count) ? NextAttributeDataList[index] : null);
		roleSkillTreeAttributeItem.Refresh(curData, nextData);
		roleSkillTreeAttributeItem.SetNextLevelItem(IsShowRightPanel);
		return new LayoutItem<RoleSkillTreeAttributeItem>
		{
			Key = index,
			Value = roleSkillTreeAttributeItem
		};
	}

	public void Update(IRoleSkillTreeInfoItemData data)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		IsLevelUpPending = false;
		RoleSkillTreeInfoItemData = data;
		SkillTreeConfig = RoleSkillConfig.Instance.GetSkillTreeNode(RoleSkillTreeInfoItemData.SkillNodeId);
		SkillTree value = SkillTreeConfig.Value;
		SkillId = value.SkillId;
		UpgradeSkillId = RoleModel.Instance.GetUpgradeSkillIdIfUpgraded(SkillId, RoleSkillTreeInfoItemData.RoleId);
		ShowSkillId = ((UpgradeSkillId > 0) ? UpgradeSkillId : SkillId);
		SkillConfig = ((SkillId > 0) ? RoleSkillConfig.Instance.GetSkillConfigById(SkillId) : ((Nullable)null));
		ShowSkillConfig = ((ShowSkillId > 0) ? RoleSkillConfig.Instance.GetSkillConfigById(ShowSkillId) : ((Nullable)null));
		RoleDataBase roleDataBase = RoleModel.Instance.GetRoleInstanceById(RoleSkillTreeInfoItemData.RoleId);
		if (roleDataBase == null)
		{
			roleDataBase = RoleModel.Instance.GetRoleDataById(RoleSkillTreeInfoItemData.RoleId);
		}
		SkillData = roleDataBase.GetSkillData();
		IsTrialRole = roleDataBase.IsTrialRole();
		RoleSkillInputPanel?.Refresh(roleDataBase.GetRoleId(), IsTrialRole, showSkipButton: true);
		Refresh();
		RefreshSkillBranch();
	}

	public void Refresh()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		SkillTree value = RoleSkillConfig.Instance.GetSkillTreeNode(RoleSkillTreeInfoItemData.SkillNodeId).Value;
		switch ((ESkillTreeNodeType)value.NodeType)
		{
		case ESkillTreeNodeType.OuterAttribute:
			RefreshByOuterAttribute();
			break;
		case ESkillTreeNodeType.OuterPassiveSkill:
			RefreshByOuterPassiveSkill();
			break;
		case ESkillTreeNodeType.InnerSkill:
			RefreshByInnerSkill();
			break;
		case ESkillTreeNodeType.InnerPassiveSkill:
			RefreshByInnerPassiveSkill();
			break;
		}
		RefreshRoleBackgroundMusicSwitchItem();
		if (IsTrialRole)
		{
			RefreshTrial();
		}
	}

	private void RefreshTrial()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		GetItem(22).SetUIActive(false);
		GetItem(17).SetUIActive(false);
		GetItem(15).SetUIActive(false);
		ConfirmButtonItem.SetActive(visibility: false);
		((ULGUIBehaviour)GetExtendToggle(19)).RootUIComp.Get().SetUIActive(false);
		CaptionItem.SetCurrencyItemVisible(bVisible: false);
	}

	private void RefreshByOuterAttribute()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		UseTexture = true;
		CurSkillTabShowType = ESkillTabShowType.Introduction;
		((UUIItem)GetText(3)).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		((ULGUIBehaviour)GetExtendToggle(19)).RootUIComp.Get().SetUIActive(false);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "SkillType_AttributeNode_TypeName");
		SkillTree value = RoleSkillConfig.Instance.GetSkillTreeNode(RoleSkillTreeInfoItemData.SkillNodeId).Value;
		object[] array = new object[value.PropertyNodeParamLength];
		for (int i = 0; i < value.PropertyNodeParamLength; i++)
		{
			array[i] = value.PropertyNodeParam(i);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(9), value.PropertyNodeTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(10), value.PropertyNodeDescribe, array);
		GetText(10).bBestFit = false;
		RefreshNoLevelNodeState();
		RefreshSkillIcon();
	}

	private void RefreshByOuterPassiveSkill()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UseTexture = false;
		CurSkillTabShowType = ESkillTabShowType.Introduction;
		((UUIItem)GetText(3)).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		((ULGUIBehaviour)GetExtendToggle(19)).RootUIComp.Get().SetUIActive(false);
		RefreshSkillInfo();
		RefreshNoLevelNodeState();
		RefreshSkillIcon();
	}

	private void RefreshByInnerPassiveSkill()
	{
		UseTexture = false;
		RefreshByCanLevelUpSkill();
		RefreshSkillIcon();
	}

	private void RefreshByInnerSkill()
	{
		UseTexture = false;
		RefreshByCanLevelUpSkill();
		RefreshSkillIcon();
	}

	private void RefreshByCanLevelUpSkill()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(3)).SetUIActive(true);
		GetItem(6).SetUIActive(true);
		int roleSkillTreeNodeLevel = RoleModel.Instance.GetRoleSkillTreeNodeLevel(RoleSkillTreeInfoItemData.RoleId, RoleSkillTreeInfoItemData.SkillNodeId);
		Skill value = SkillConfig.Value;
		int maxSkillLevel = value.MaxSkillLevel;
		CurrentSkillLevel = roleSkillTreeNodeLevel;
		MaxSkillLevel = maxSkillLevel;
		LguiUtil.Instance.SetLocalText(GetText(3), "RoleResonanceLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(roleSkillTreeNodeLevel));
		RefreshSkillInfo();
		RefreshHasLevelNodeState();
		RefreshNextLevelText();
	}

	private void RefreshSkillInfo()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!ShowSkillConfig.HasValue)
		{
			return;
		}
		Skill value = ShowSkillConfig.Value;
		string skillTypeNameLocalText = RoleSkillConfig.Instance.GetSkillTypeNameLocalText(value.SkillType);
		if (!string.IsNullOrEmpty(skillTypeNameLocalText))
		{
			GetText(2).SetText(skillTypeNameLocalText, true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(9), value.SkillName);
		UUIText text = GetText(10);
		if (SkillDescType == ERoleSkillDescType.MultiDesc)
		{
			if (RoleModel.Instance.IsShowMultiSkillDesc)
			{
				object[] array = new object[value.MultiSkillDetailNumLength];
				for (int i = 0; i < value.MultiSkillDetailNumLength; i++)
				{
					array[i] = value.MultiSkillDetailNum(i);
				}
				LguiUtil.Instance.SetLocalTextNew(text, value.MultiSkillDescribe, array);
			}
			else
			{
				object[] array2 = new object[value.SkillDetailNumLength];
				for (int j = 0; j < value.SkillDetailNumLength; j++)
				{
					array2[j] = value.SkillDetailNum(j);
				}
				LguiUtil.Instance.SetLocalTextNew(text, value.SkillDescribe, array2);
			}
		}
		else if (RoleModel.Instance.IsShowSkillResume)
		{
			object[] array3 = new object[value.SkillResumeNumLength];
			for (int k = 0; k < value.SkillResumeNumLength; k++)
			{
				array3[k] = value.SkillResumeNum(k);
			}
			LguiUtil.Instance.SetLocalTextNew(text, value.SkillResume, array3);
		}
		else
		{
			object[] array4 = new object[value.SkillDetailNumLength];
			for (int l = 0; l < value.SkillDetailNumLength; l++)
			{
				array4[l] = value.SkillDetailNum(l);
			}
			LguiUtil.Instance.SetLocalTextNew(text, value.SkillDescribe, array4);
		}
		text.bBestFit = false;
	}

	private void RefreshSkillIcon()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		if (ShowSkillConfig.HasValue)
		{
			Skill value = ShowSkillConfig.Value;
			text = value.Icon;
		}
		else
		{
			SkillTree value2 = SkillTreeConfig.Value;
			text = value2.PropertyNodeIcon;
		}
		UUITexture texture = GetTexture(1);
		UUISprite sprite = GetSprite(0);
		if (UseTexture)
		{
			((UUIItem)texture).SetUIActive(true);
			((UUIItem)sprite).SetUIActive(false);
			SetTextureByPath(text, texture);
		}
		else
		{
			((UUIItem)texture).SetUIActive(false);
			((UUIItem)sprite).SetUIActive(true);
			SetSpriteByPath(text, sprite, setSize: false);
		}
	}

	private void RefreshConsume(int nextLevel = 1)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<Nullable> roleSkillTreeConsume = RoleSkillConfig.Instance.GetRoleSkillTreeConsume(RoleSkillTreeInfoItemData.SkillNodeId, nextLevel);
		if (roleSkillTreeConsume == null || !NoLinq.Any<Nullable>(roleSkillTreeConsume))
		{
			GetItem(22).SetUIActive(false);
			GetItem(23).SetUIActive(false);
			return;
		}
		GetItem(22).SetUIActive(true);
		GetItem(23).SetUIActive(true);
		List<ISelectedData> list = new List<ISelectedData>();
		int num = 0;
		foreach (Nullable item2 in roleSkillTreeConsume)
		{
			DicIntInt value = item2.Value;
			int key = value.Key;
			value = item2.Value;
			int value2 = value.Value;
			if (key == 2)
			{
				num = value2;
				continue;
			}
			SelectedData item = new SelectedData
			{
				ItemId = key,
				IncId = 0,
				Count = value2,
				SelectedCount = InventoryModel.Instance.GetCommonItemCount(key)
			};
			list.Add(item);
		}
		CachedConsumeList = new List<ISelectedData>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			ISelectedData selectedData = list[i];
			CachedConsumeList.Add(new SelectedData
			{
				ItemId = selectedData.ItemId,
				IncId = selectedData.IncId,
				Count = selectedData.Count,
				SelectedCount = selectedData.SelectedCount
			});
		}
		ItemListLength = list.Count;
		if (num > 0)
		{
			CachedConsumeList.Add(new SelectedData
			{
				ItemId = 2,
				IncId = 0,
				Count = num,
				SelectedCount = InventoryModel.Instance.GetItemCountByConfigId(2)
			});
		}
		UUIText text = GetText(13);
		text.SetText(num.ToString(), true);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(2);
		bool flag = itemCountByConfigId < num;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		ConsumeItemScroll.RefreshByData(SortConsumeList(list));
	}

	private List<ISelectedData> SortConsumeList(List<ISelectedData> consumeList)
	{
		InventoryConfig inventoryConfig = InventoryConfig.Instance;
		return NoLinq.OrderByThenByDescendingToList<ISelectedData, int, int>((IEnumerable<ISelectedData>)consumeList, (Func<ISelectedData, int>)((ISelectedData item) => (item.SelectedCount >= item.Count) ? 1 : 0), (Func<ISelectedData, int>)((ISelectedData item) => inventoryConfig.GetItemConfigData(item.ItemId)?.QualityId ?? 0));
	}

	private void RefreshCostItemButton(string passButtonTextId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		int skillNodeLevel = SkillData.GetSkillNodeLevel(SkillTreeConfig.Value);
		IEnumerable<Nullable> roleSkillTreeConsume = RoleSkillConfig.Instance.GetRoleSkillTreeConsume(RoleSkillTreeInfoItemData.SkillNodeId, skillNodeLevel + 1);
		if (roleSkillTreeConsume != null)
		{
			foreach (Nullable item in roleSkillTreeConsume)
			{
				DicIntInt value = item.Value;
				int key = value.Key;
				value = item.Value;
				int value2 = value.Value;
				if (InventoryModel.Instance.GetItemCountByConfigId(key) < value2)
				{
					bool flag = ComposePopupModel.Instance.CheckOpenResult(GetSelectedDataList());
					if (flag)
					{
						ConfirmButtonItem?.SetShowText("AutoSynthesis_MaterialReplenishBtn_Text");
					}
					else
					{
						ConfirmButtonItem?.SetShowText("AutoSynthesis_MaterialMissingBtn_Text");
					}
					ConfirmButtonItem?.SetEnableClick(flag);
					return;
				}
			}
		}
		ConfirmButtonItem?.SetLocalText(passButtonTextId);
		ConfirmButtonItem?.SetEnableClick(state: true);
	}

	private void RefreshNoLevelNodeState()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		ESkillTreeNodeState skillTreeNodeState = SkillData.GetSkillTreeNodeState(SkillTreeConfig.Value, RoleSkillTreeInfoItemData.RoleId);
		ConfirmButtonItem.SetActive(skillTreeNodeState == ESkillTreeNodeState.Inactive);
		GetItem(22).SetUIActive(skillTreeNodeState == ESkillTreeNodeState.Inactive);
		GetItem(23).SetUIActive(skillTreeNodeState == ESkillTreeNodeState.Inactive);
		GetItem(17).SetUIActive(skillTreeNodeState == ESkillTreeNodeState.Lock);
		GetItem(15).SetUIActive(skillTreeNodeState == ESkillTreeNodeState.Active);
		if (skillTreeNodeState == ESkillTreeNodeState.Active)
		{
			LguiUtil.Instance.SetLocalText(GetText(16), "Actived");
		}
		else
		{
			RefreshConsume();
			switch (skillTreeNodeState)
			{
			case ESkillTreeNodeState.Inactive:
				RefreshCostItemButton("RoleResonActive");
				break;
			case ESkillTreeNodeState.Lock:
			{
				string unlockConditionTextId = SkillData.GetUnlockConditionTextId(SkillTreeConfig.Value);
				LguiUtil.Instance.SetLocalTextNew(GetText(18), unlockConditionTextId);
				break;
			}
			}
			Nullable skillTreeUnsatisfiedCondition = SkillData.GetSkillTreeUnsatisfiedCondition(SkillTreeConfig.Value);
			UUIItem val = ((ULGUIBehaviour)GetButton(26)).RootUIComp.Get();
			int num;
			if (!skillTreeUnsatisfiedCondition.HasValue)
			{
				num = 0;
			}
			else
			{
				SkillCondition valueOrDefault = skillTreeUnsatisfiedCondition.GetValueOrDefault();
				num = ((valueOrDefault.ConditionType == 2) ? 1 : 0);
			}
			val.SetUIActive(num == 0);
		}
		UUIItem? item = GetItem(40);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		TargetLevel = 0;
		CurrentSkillLevel = 0;
		MaxSkillLevel = 0;
		LastInitSnapshotSkillNodeId = 0;
		LastInitSnapshotCurrentLevel = -1;
		LastInitSnapshotItemCounts = null;
		SetBoxPanelVisibility(visible: false);
	}

	private void RefreshHasLevelNodeState()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		ESkillTreeNodeState skillTreeNodeState = SkillData.GetSkillTreeNodeState(SkillTreeConfig.Value, RoleSkillTreeInfoItemData.RoleId);
		ConfirmButtonItem.SetActive(skillTreeNodeState == ESkillTreeNodeState.Inactive);
		GetItem(22).SetUIActive(skillTreeNodeState != ESkillTreeNodeState.Active);
		GetItem(23).SetUIActive(skillTreeNodeState != ESkillTreeNodeState.Active);
		GetItem(17).SetUIActive(skillTreeNodeState == ESkillTreeNodeState.Lock);
		GetItem(15).SetUIActive(skillTreeNodeState == ESkillTreeNodeState.Active);
		((ULGUIBehaviour)GetExtendToggle(19)).RootUIComp.Get().SetUIActive(true);
		RefreshCurrentLevelAttribute();
		if (skillTreeNodeState == ESkillTreeNodeState.Active)
		{
			LguiUtil.Instance.SetLocalText(GetText(16), "RoleAlreadyMax");
		}
		else
		{
			int skillNodeLevel = SkillData.GetSkillNodeLevel(SkillTreeConfig.Value);
			RefreshConsume(skillNodeLevel + 1);
			switch (skillTreeNodeState)
			{
			case ESkillTreeNodeState.Inactive:
				RefreshCostItemButton("RoleLevelUp");
				break;
			case ESkillTreeNodeState.Lock:
			{
				string unlockConditionTextId = SkillData.GetUnlockConditionTextId(SkillTreeConfig.Value);
				LguiUtil.Instance.SetLocalTextNew(GetText(18), unlockConditionTextId);
				break;
			}
			}
			Nullable skillTreeUnsatisfiedCondition = SkillData.GetSkillTreeUnsatisfiedCondition(SkillTreeConfig.Value);
			UUIItem val = ((ULGUIBehaviour)GetButton(26)).RootUIComp.Get();
			int num;
			if (!skillTreeUnsatisfiedCondition.HasValue)
			{
				num = 0;
			}
			else
			{
				SkillCondition valueOrDefault = skillTreeUnsatisfiedCondition.GetValueOrDefault();
				num = ((valueOrDefault.ConditionType == 2) ? 1 : 0);
			}
			val.SetUIActive(num == 0);
		}
		InitQuickLevelUpPanel(skillTreeNodeState);
		RefreshBoxPanelVisibility();
	}

	private CommonAttributeData CreateAttributeData(OneSkillEffect effect)
	{
		CommonAttributeData commonAttributeData = new CommonAttributeData();
		string skillAttributeNameByOneSkillEffect = RoleModel.Instance.GetSkillAttributeNameByOneSkillEffect(effect);
		commonAttributeData.AttrNameText = ConfigMultiTextLang.GetLocalTextNew(skillAttributeNameByOneSkillEffect, (string)null) ?? "";
		commonAttributeData.AttrBaseValue = RoleModel.Instance.GetSkillAttributeDescriptionByOneSkillEffect(effect);
		return commonAttributeData;
	}

	private void RefreshNextLevelText()
	{
		UUIText text = GetText(32);
		UUIItem item = GetItem(43);
		if (text == null)
		{
			return;
		}
		if (CurrentSkillLevel >= MaxSkillLevel)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "PrefabTextItem_3463157315_Text");
			if (item != null)
			{
				item.SetUIActive(true);
			}
			return;
		}
		if (MaxTargetLevel <= CurrentSkillLevel)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "PrefabTextItem_SkillNext_Text");
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		int num = ((TargetLevel > 0) ? TargetLevel : (CurrentSkillLevel + 1));
		LguiUtil.Instance.SetLocalTextNew(text, "Text_LevelText_Text", num);
		if (item != null)
		{
			item.SetUIActive(num >= MaxSkillLevel);
		}
	}

	private void InitQuickLevelUpPanel(ESkillTreeNodeState state)
	{
		UUIItem item = GetItem(40);
		if (item == null)
		{
			return;
		}
		if (state == ESkillTreeNodeState.Lock || state == ESkillTreeNodeState.Active)
		{
			item.SetUIActive(false);
			LastInitSnapshotSkillNodeId = 0;
			LastInitSnapshotCurrentLevel = -1;
			LastInitSnapshotItemCounts = null;
			return;
		}
		CalcMaxTargetLevel();
		bool flag = MaxTargetLevel > CurrentSkillLevel;
		item.SetUIActive(true);
		int num = (flag ? (CurrentSkillLevel + 1) : CurrentSkillLevel);
		int num2 = (flag ? MaxTargetLevel : (CurrentSkillLevel + 1));
		Dictionary<int, int> dictionary = CalcQuickLevelUpItemCountSnapshot();
		bool flag2 = flag && LastInitSnapshotSkillNodeId == RoleSkillTreeInfoItemData.SkillNodeId && LastInitSnapshotCurrentLevel == CurrentSkillLevel && IsItemCountSnapshotEqual(LastInitSnapshotItemCounts, dictionary);
		int targetLevel = TargetLevel;
		INumberSelectData data = new INumberSelectData
		{
			MaxNumber = num2,
			ValueChangeFunction = OnTargetLevelChange
		};
		int minValue = ((flag && num != num2) ? num : (num - 1));
		NumberSelectComponent?.Init(data);
		NumberSelectComponent?.SetMinValue(minValue);
		NumberSelectComponent?.Refresh(num2);
		if (flag)
		{
			bool flag3 = num == num2;
			NumberSelectComponent?.SetMinTextShowState(!flag3);
			int value = (TargetLevel = (flag2 ? Math.Min(Math.Max(targetLevel, num), num2) : num));
			NumberSelectComponent?.ChangeValue(value, forceRefresh: false);
			if (flag3)
			{
				NumberSelectComponent?.SelectMax();
				NumberSelectComponent?.SetSliderAndButtonInteractive(state: false);
			}
			RefreshConsumeForTargetLevel();
		}
		else
		{
			NumberSelectComponent?.SetMinTextShowState(state: false);
			NumberSelectComponent?.SelectMax();
			NumberSelectComponent?.SetSliderAndButtonInteractive(state: false);
			TargetLevel = num;
		}
		RefreshNextLevelText();
		LastInitSnapshotSkillNodeId = RoleSkillTreeInfoItemData.SkillNodeId;
		LastInitSnapshotCurrentLevel = CurrentSkillLevel;
		LastInitSnapshotItemCounts = dictionary;
	}

	private Dictionary<int, int> CalcQuickLevelUpItemCountSnapshot()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = CurrentSkillLevel + 1; i <= MaxSkillLevel; i++)
		{
			IEnumerable<Nullable> roleSkillTreeConsume = RoleSkillConfig.Instance.GetRoleSkillTreeConsume(RoleSkillTreeInfoItemData.SkillNodeId, i);
			if (roleSkillTreeConsume == null)
			{
				continue;
			}
			foreach (Nullable item in roleSkillTreeConsume)
			{
				DicIntInt value = item.Value;
				hashSet.Add(value.Key);
			}
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item2 in hashSet)
		{
			dictionary[item2] = InventoryModel.Instance.GetItemCountByConfigId(item2);
		}
		return dictionary;
	}

	private bool IsItemCountSnapshotEqual(Dictionary<int, int>? a, Dictionary<int, int>? b)
	{
		if (a == null || b == null)
		{
			return false;
		}
		if (a.Count != b.Count)
		{
			return false;
		}
		foreach (KeyValuePair<int, int> item in a)
		{
			if (!b.TryGetValue(item.Key, out var value) || value != item.Value)
			{
				return false;
			}
		}
		return true;
	}

	private void CalcMaxTargetLevel()
	{
		int maxSkillLevel = MaxSkillLevel;
		int maxTargetLevel = CurrentSkillLevel;
		for (int i = CurrentSkillLevel + 1; i <= maxSkillLevel && CanLevelUpToTarget(i); i++)
		{
			maxTargetLevel = i;
		}
		MaxTargetLevel = maxTargetLevel;
	}

	private bool CanUpgradeToLevel(int targetLevel)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		SkillTree value = SkillTreeConfig.Value;
		int skillId = value.SkillId;
		if (skillId == 0)
		{
			return false;
		}
		Nullable skillConfigById = RoleSkillConfig.Instance.GetSkillConfigById(skillId);
		if (!skillConfigById.HasValue)
		{
			return false;
		}
		RoleSkillConfig instance = RoleSkillConfig.Instance;
		Skill value2 = skillConfigById.Value;
		Nullable skillLevelConfigByGroupIdAndLevel = instance.GetSkillLevelConfigByGroupIdAndLevel(value2.SkillLevelGroupId, targetLevel);
		if (!skillLevelConfigByGroupIdAndLevel.HasValue)
		{
			return false;
		}
		SkillLevel value3 = skillLevelConfigByGroupIdAndLevel.Value;
		int condition = value3.Condition;
		if (condition > 0 && !LevelGeneralController.Instance.CheckCondition(condition.ToString(), null, true, RoleSkillTreeInfoItemData.RoleId))
		{
			return false;
		}
		return true;
	}

	private bool CanLevelUpToTarget(int targetLevel)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (!CanUpgradeToLevel(targetLevel))
		{
			return false;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = CurrentSkillLevel + 1; i <= targetLevel; i++)
		{
			IEnumerable<Nullable> roleSkillTreeConsume = RoleSkillConfig.Instance.GetRoleSkillTreeConsume(RoleSkillTreeInfoItemData.SkillNodeId, i);
			if (roleSkillTreeConsume == null)
			{
				continue;
			}
			foreach (Nullable item2 in roleSkillTreeConsume)
			{
				DicIntInt value = item2.Value;
				int key = value.Key;
				value = item2.Value;
				int value2 = value.Value;
				if (!dictionary.TryGetValue(key, out var value3))
				{
					value3 = 0;
				}
				dictionary[key] = value3 + value2;
			}
		}
		List<ISelectedData> list = new List<ISelectedData>();
		foreach (KeyValuePair<int, int> item3 in dictionary)
		{
			int key2 = item3.Key;
			int value4 = item3.Value;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(key2);
			SelectedData item = new SelectedData
			{
				ItemId = key2,
				IncId = 0,
				Count = value4,
				SelectedCount = itemCountByConfigId
			};
			list.Add(item);
		}
		list.Sort((ISelectedData a, ISelectedData b) =>
		{
			int num = InventoryConfig.Instance.GetItemConfigData(a.ItemId)?.QualityId ?? 0;
			int num2 = InventoryConfig.Instance.GetItemConfigData(b.ItemId)?.QualityId ?? 0;
			return num - num2;
		});
		foreach (IComposePopupGridItemData item4 in ComposePopupModel.Instance.CheckComposeResult(list, useGift: true).GridDataList)
		{
			if (item4.State == EGridState.NotEnough)
			{
				return false;
			}
		}
		return true;
	}

	private void OnTargetLevelChange(int value)
	{
		TargetLevel = value;
		RefreshConsumeForTargetLevel();
		RefreshCostItemButtonForQuickLevelUp();
		RefreshBoxPanelVisibility();
		RefreshCurrentLevelAttributeForTargetLevel();
		RefreshNextLevelText();
		LguiUtil.Instance.SetLocalTextNew(GetText(41), "QuickUpgrade_TargetLevel", value);
	}

	private void RefreshConsumeForTargetLevel()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = CurrentSkillLevel + 1; i <= TargetLevel; i++)
		{
			IEnumerable<Nullable> roleSkillTreeConsume = RoleSkillConfig.Instance.GetRoleSkillTreeConsume(RoleSkillTreeInfoItemData.SkillNodeId, i);
			if (roleSkillTreeConsume == null)
			{
				continue;
			}
			foreach (Nullable item2 in roleSkillTreeConsume)
			{
				DicIntInt value = item2.Value;
				int key = value.Key;
				value = item2.Value;
				int value2 = value.Value;
				if (!dictionary.TryGetValue(key, out var value3))
				{
					value3 = 0;
				}
				dictionary[key] = value3 + value2;
			}
		}
		if (dictionary.Count == 0)
		{
			GetItem(22).SetUIActive(false);
			GetItem(23).SetUIActive(false);
			return;
		}
		GetItem(22).SetUIActive(true);
		GetItem(23).SetUIActive(true);
		List<ISelectedData> list = new List<ISelectedData>();
		int num = 0;
		foreach (KeyValuePair<int, int> item3 in dictionary)
		{
			int key2 = item3.Key;
			int value4 = item3.Value;
			if (key2 == 2)
			{
				num = value4;
				continue;
			}
			SelectedData item = new SelectedData
			{
				ItemId = key2,
				IncId = 0,
				Count = value4,
				SelectedCount = InventoryModel.Instance.GetCommonItemCount(key2)
			};
			list.Add(item);
		}
		CachedConsumeList = new List<ISelectedData>(list.Count);
		for (int j = 0; j < list.Count; j++)
		{
			ISelectedData selectedData = list[j];
			CachedConsumeList.Add(new SelectedData
			{
				ItemId = selectedData.ItemId,
				IncId = selectedData.IncId,
				Count = selectedData.Count,
				SelectedCount = selectedData.SelectedCount
			});
		}
		ItemListLength = list.Count;
		if (num > 0)
		{
			CachedConsumeList.Add(new SelectedData
			{
				ItemId = 2,
				IncId = 0,
				Count = num,
				SelectedCount = InventoryModel.Instance.GetItemCountByConfigId(2)
			});
		}
		UUIText text = GetText(13);
		text.SetText(num.ToString(), true);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(2);
		bool flag = itemCountByConfigId < num;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		ConsumeItemScroll.RefreshByData(SortConsumeList(list));
	}

	private void RefreshCostItemButtonForQuickLevelUp()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = CurrentSkillLevel + 1; i <= TargetLevel; i++)
		{
			IEnumerable<Nullable> roleSkillTreeConsume = RoleSkillConfig.Instance.GetRoleSkillTreeConsume(RoleSkillTreeInfoItemData.SkillNodeId, i);
			if (roleSkillTreeConsume == null)
			{
				continue;
			}
			foreach (Nullable item in roleSkillTreeConsume)
			{
				DicIntInt value = item.Value;
				int key = value.Key;
				value = item.Value;
				int value2 = value.Value;
				if (!dictionary.TryGetValue(key, out var value3))
				{
					value3 = 0;
				}
				dictionary[key] = value3 + value2;
			}
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key2 = item2.Key;
			int value4 = item2.Value;
			if (InventoryModel.Instance.GetItemCountByConfigId(key2) < value4)
			{
				List<ISelectedData> selectedDataList = GetSelectedDataList();
				bool flag = ComposePopupModel.Instance.CheckOpenResult(selectedDataList);
				if (flag)
				{
					ConfirmButtonItem?.SetShowText("AutoSynthesis_MaterialReplenishBtn_Text");
				}
				else
				{
					ConfirmButtonItem?.SetShowText("AutoSynthesis_MaterialMissingBtn_Text");
				}
				ConfirmButtonItem?.SetEnableClick(flag);
				return;
			}
		}
		ConfirmButtonItem?.SetLocalText("RoleLevelUp");
		ConfirmButtonItem?.SetEnableClick(state: true);
	}

	private void RefreshBoxPanelVisibility()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (GetItem(39) == null)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = CurrentSkillLevel + 1; i <= TargetLevel; i++)
		{
			IEnumerable<Nullable> roleSkillTreeConsume = RoleSkillConfig.Instance.GetRoleSkillTreeConsume(RoleSkillTreeInfoItemData.SkillNodeId, i);
			if (roleSkillTreeConsume == null)
			{
				continue;
			}
			foreach (Nullable item in roleSkillTreeConsume)
			{
				DicIntInt value = item.Value;
				int key = value.Key;
				value = item.Value;
				int value2 = value.Value;
				dictionary[key] = (dictionary.TryGetValue(key, out var value3) ? value3 : 0) + value2;
			}
		}
		List<ISelectedData> list = new List<ISelectedData>();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key2 = item2.Key;
			int value4 = item2.Value;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(key2);
			list.Add(new SelectedData
			{
				ItemId = key2,
				IncId = 0,
				Count = value4,
				SelectedCount = Math.Min(itemCountByConfigId, value4)
			});
		}
		bool boxPanelVisibility = list.Count > 0 && ComposePopupModel.Instance.IsComposeGiftShouldShow(list);
		SetBoxPanelVisibility(boxPanelVisibility);
	}

	private void SetBoxPanelVisibility(bool visible)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(39);
		if (item == null)
		{
			return;
		}
		bool flag = item.IsUIActiveSelf();
		item.SetUIActive(visible);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(11);
		UUIItem? item2 = GetItem(45);
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(44);
		float num = 0f;
		num = ((!visible) ? GetItem(22).GetWidth() : (GetItem(22).GetWidth() - item.GetWidth()));
		float spacing = horizontalLayout.GetSpacing();
		float num2 = horizontalLayout.GetPadding().Left + horizontalLayout.GetPadding().Right;
		FTransformDouble val = ((USceneComponent)item2).D_GetRelativeTransform();
		float x = val.GetScale3D().X;
		float num3 = (item2.GetWidth() * x + spacing) * (float)ItemListLength - spacing + num2;
		if (num3 < num)
		{
			num = num3;
		}
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetWidth(num);
			}
		}
		ConsumeLevelSequencePlayer?.StopCurrentSequence();
		if (visible)
		{
			if (flag == visible)
			{
				ConsumeLevelSequencePlayer?.PlayLevelSequenceByName("BoxStart", blockClick: false, null, bJumpToLastFrame: true);
			}
			else
			{
				ConsumeLevelSequencePlayer?.PlayLevelSequenceByName("BoxStart");
			}
		}
	}

	private void RefreshCurrentLevelAttributeForTargetLevel()
	{
		CurAttributeDataList.Clear();
		NextAttributeDataList.Clear();
		List<OneSkillEffect> list = GetSkillEffectByLevel(CurrentSkillLevel)?.EffectDescList ?? new List<OneSkillEffect>();
		List<OneSkillEffect> list2 = GetSkillEffectByLevel(TargetLevel)?.EffectDescList ?? new List<OneSkillEffect>();
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			CurAttributeDataList.Add(CreateAttributeData(list[i]));
			if (i < list2.Count)
			{
				NextAttributeDataList.Add(CreateAttributeData(list2[i]));
			}
		}
		CurrentLevelAttrScrollView.RefreshByData(CurAttributeDataList);
	}

	private SkillEffect? GetSkillEffectByLevel(int level)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		SkillTree value = SkillTreeConfig.Value;
		int skillId = value.SkillId;
		if (skillId == 0)
		{
			return null;
		}
		return RoleModel.Instance.GetRoleSkillEffect(skillId, level);
	}

	private void RefreshCurrentLevelAttribute()
	{
		CurAttributeDataList.Clear();
		NextAttributeDataList.Clear();
		List<OneSkillEffect> effectDescList = RoleModel.Instance.RoleSkillResponseData.GetSkillEffect().EffectDescList;
		int count = effectDescList.Count;
		List<OneSkillEffect> list = RoleModel.Instance.RoleSkillResponseData.GetNextLevelSkillEffect()?.EffectDescList;
		for (int i = 0; i < count; i++)
		{
			CurAttributeDataList.Add(CreateAttributeData(effectDescList[i]));
			if (list != null)
			{
				NextAttributeDataList.Add(CreateAttributeData(list[i]));
			}
		}
		CurrentLevelAttrScrollView.RefreshByData(CurAttributeDataList);
	}

	public void ShowLeftPanelByTabType(ESkillTabShowType tabShowType)
	{
		if (tabShowType == ESkillTabShowType.Introduction)
		{
			ShowToIntroductionItem();
		}
		else
		{
			ShowToAttrDetailItem();
		}
	}

	private void ShowToIntroductionItem(bool isPlaySequence = true)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(4).SetToggleState((EToggleState)1, false, false, false);
		GetExtendToggle(5).SetToggleState((EToggleState)0, false, false, false);
		GetItem(7).SetUIActive(true);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(8)).GetRootComponent().SetUIActive(false);
		HideNextLevelItem();
		ShowRightPanel(CurSkillTabShowType, IsShowRightPanel);
		ShowSkillBranchItem(isActive: true);
	}

	private void ShowToAttrDetailItem()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(4).SetToggleState((EToggleState)0, false, false, false);
		GetExtendToggle(5).SetToggleState((EToggleState)1, false, false, false);
		GetItem(7).SetUIActive(false);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(8)).GetRootComponent().SetUIActive(true);
		HideRoleSkillInputPanel();
		ShowRightPanel(CurSkillTabShowType, IsShowRightPanel);
		ShowSkillBranchItem(isActive: false);
	}

	private void ShowRightPanel(ESkillTabShowType showType, bool isActive)
	{
		EventSystem.Instance.Emit(EEventName.OnRoleSkillInputPanelVisible, isActive);
		if (CurSkillTabShowType == ESkillTabShowType.Detail)
		{
			if (isActive)
			{
				ShowNextLevelItem();
			}
			else
			{
				HideNextLevelItem();
			}
		}
		else if (isActive)
		{
			ShowRoleSkillInputPanel();
		}
		else
		{
			HideRoleSkillInputPanel();
		}
	}

	private void ShowRoleSkillInputPanel()
	{
		GetItem(27).SetUIActive(true);
	}

	private void HideRoleSkillInputPanel()
	{
		GetItem(27).SetUIActive(false);
	}

	private void ShowNextLevelItem()
	{
		GetItem(20).SetUIActive(true);
		foreach (RoleSkillTreeAttributeItem scrollItem in CurrentLevelAttrScrollView.GetScrollItemList())
		{
			scrollItem.SetNextLevelItem(bActive: true);
		}
	}

	private void HideNextLevelItem()
	{
		GetItem(20).SetUIActive(false);
		foreach (RoleSkillTreeAttributeItem scrollItem in CurrentLevelAttrScrollView.GetScrollItemList())
		{
			scrollItem.SetNextLevelItem(bActive: false);
		}
	}

	private void PlayRightPanelSequence(bool showState)
	{
		if (showState)
		{
			LevelSequencePlayer.PlayOrReplaySequenceByName("ViewShow");
		}
		else
		{
			LevelSequencePlayer.PlayOrReplaySequenceByName("ViewHide");
		}
	}

	public void PlayItemSequence(string seq)
	{
		LevelSequencePlayer.PlayOrReplaySequenceByName(seq);
	}

	[AsyncStateMachine(typeof(_003CPlayItemSequenceAsync_003Ed__104))]
	public UniTask PlayItemSequenceAsync(string seq)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayItemSequenceAsync_003Ed__104 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.seq = seq;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayItemSequenceAsync_003Ed__104>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshRoleBackgroundMusicSwitchItem()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleSkillTreeInfoItemData.RoleId);
		if (roleInstanceById != null && !roleInstanceById.IsTrialRole())
		{
			RoleInfo roleConfig = roleInstanceById.GetRoleConfig();
			if (roleConfig.EnableOperateSelfBgm)
			{
				GetItem(34).SetUIActive(true);
				RoleBackgroundMusicSwitchItem?.RefreshByRoleData(roleInstanceById);
				return;
			}
		}
		GetItem(34).SetUIActive(false);
	}

	protected override void OnHide()
	{
		IsShowRightPanel = false;
		CurSkillTabShowType = ESkillTabShowType.Introduction;
		ShowLeftPanelByTabType(CurSkillTabShowType);
	}

	public ESkillTabShowType GetCurSkillTabShowType()
	{
		return CurSkillTabShowType;
	}

	private void RefreshSkillBranch()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		int skillNodeId = RoleSkillTreeInfoItemData.SkillNodeId;
		if (!RoleModel.Instance.IsSkillNodeHasBranch(skillNodeId))
		{
			IsShowSkillBranch = false;
			return;
		}
		IsShowSkillBranch = true;
		int roleId = RoleSkillTreeInfoItemData.RoleId;
		int skillNodeCurrentBranchId = RoleModel.Instance.GetSkillNodeCurrentBranchId(roleId, skillNodeId);
		SkillBranch value = RoleConfig.Instance.GetSkillBranchConfigById(skillNodeCurrentBranchId).Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
		string skillBranchActivatedDescKey = RoleConfig.Instance.GetSkillBranchActivatedDescKey();
		LguiUtil.Instance.SetLocalTextNew(GetText(36), skillBranchActivatedDescKey, new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
		Nullable skillTreeNode = RoleSkillConfig.Instance.GetSkillTreeNode(skillNodeId);
		int num;
		SkillTree valueOrDefault;
		if (!skillTreeNode.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = skillTreeNode.GetValueOrDefault();
			num = valueOrDefault.SkillBranchDescListLength;
		}
		bool flag = num > 0;
		((ULGUIBehaviour)GetButton(37)).RootUIComp.Get().SetUIActive(flag);
		if (!flag)
		{
			return;
		}
		int roleCurrentBranchIndex = RoleModel.Instance.GetRoleCurrentBranchIndex(roleId);
		int num2;
		if (!skillTreeNode.HasValue)
		{
			num2 = 0;
		}
		else
		{
			valueOrDefault = skillTreeNode.GetValueOrDefault();
			num2 = valueOrDefault.SkillBranchDescListLength;
		}
		int num3 = num2;
		if (roleCurrentBranchIndex < num3)
		{
			object obj;
			if (!skillTreeNode.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = skillTreeNode.GetValueOrDefault();
				obj = valueOrDefault.SkillBranchDescList(RoleModel.Instance.GetRoleCurrentBranchIndex(roleId));
			}
			string text = (string)obj;
			BranchDetailItem?.Refresh(text ?? "");
		}
	}

	private void ClickBranchDetailBtn()
	{
		if (BranchDetailItem != null)
		{
			if (BranchDetailItem.IsShowOrShowing)
			{
				BranchDetailItem.Hide();
			}
			else
			{
				BranchDetailItem.Show();
			}
		}
	}

	private void ShowSkillBranchItem(bool isActive)
	{
		GetItem(35).SetUIActive((IsSkillBranchEnable && IsShowSkillBranch) & isActive);
	}

	public void OnRoleSkillBranchChanged()
	{
		RefreshSkillBranch();
		Refresh();
	}

	public void SetSkillBranchEnable(bool isEnable)
	{
		IsSkillBranchEnable = isEnable;
	}

	public void SetParentView(UiViewBase? view)
	{
		ParentView = view;
	}
}
