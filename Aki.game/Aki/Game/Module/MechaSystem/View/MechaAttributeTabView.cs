using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.MechaSystem.Data;
using Aki.Game.Module.MechaSystem.View.Item;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View;

public class MechaAttributeTabView : MechaTabViewBase
{
	private static class EComponents
	{
		public const int TxtMechaName = 0;

		public const int SprTitleHead = 1;

		public const int ArtTextMechaNum = 2;

		public const int PnlEquipped = 3;

		public const int TxtMechInfo = 4;

		public const int SvMechaInfo = 5;

		public const int BtnFeature = 6;

		public const int SprFeatureIcon = 7;

		public const int TxtFeatureName = 8;

		public const int BtnEquip = 9;

		public const int PnlRoll = 10;

		public const int SprRoll = 11;

		public const int PnlDrag = 12;

		public const int TogLevel = 13;

		public const int BtnArrowL = 14;

		public const int BtnArrowR = 15;

		public const int BtnFunctionExp = 16;

		public const int BtnLimitedTips = 17;

		public const int PnlAtiLayout = 18;

		public const int PnlAti = 19;

		public const int BtnAtiMore = 20;

		public const int BtnFunctionReward = 21;

		public const int Content = 22;

		public const int UiItem_ItemBaseB = 23;

		public const int BtnConfirmB1 = 24;

		public const int BtnGetWay = 25;

		public const int PnlActivated = 26;

		public const int PnlReward = 27;

		public const int PnlBottom = 28;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaAttributeTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaAttributeTabView mechaAttributeTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AActor owner = ((UActorComponent)mechaAttributeTabView.PnlDrag).GetOwner();
					mechaAttributeTabView.LevelAttachView = new NoCircleAttachView<MechaLevelAttachData, MechaLevelAttachItem>(owner, isNeedScrollCallback: true);
					mechaAttributeTabView.LevelAttachView.SetMoveItemsCallback(mechaAttributeTabView.OnLevelAttachMoveItems);
					UUIItem rootComponent = ((ULGUIBehaviour)mechaAttributeTabView.TogLevel).GetRootComponent();
					rootComponent.SetUIActive(false);
					mechaAttributeTabView.LevelAttachView.CreateItems(((UActorComponent)rootComponent).GetOwner(), 5f, mechaAttributeTabView.CreateLevelAttachItem);
					mechaAttributeTabView.LeftArrowButton = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(mechaAttributeTabView.BtnArrowL), LongPressButtonItem.ELongPressConfigId.LongPressOne, mechaAttributeTabView.OnLeftArrowButtonClick)
					{
						ShouldPlayLongPressSound = true
					};
					mechaAttributeTabView.RightArrowButton = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(mechaAttributeTabView.BtnArrowR), LongPressButtonItem.ELongPressConfigId.LongPressOne, mechaAttributeTabView.OnRightArrowButtonClick)
					{
						ShouldPlayLongPressSound = true
					};
					UUIVerticalLayout pnlAtiLayout = mechaAttributeTabView.PnlAtiLayout;
					Func<MechaAttributeItem> gridProxyCreateFunction = CreateAttributeGridProxy;
					AActor owner2 = ((UActorComponent)mechaAttributeTabView.PnlAti).GetOwner();
					mechaAttributeTabView.AttributeLayout = new GenericLayout<MechaAttributeItem, MechaAttrDisplayData>((UUILayoutBase)(object)pnlAtiLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
					UUIHorizontalLayout content = mechaAttributeTabView.Content;
					Func<CommonItemSmallItemGrid> gridProxyCreateFunction2 = mechaAttributeTabView.CreateRewardGridProxy;
					AActor owner3 = ((UActorComponent)mechaAttributeTabView.UiItem_ItemBaseB).GetOwner();
					mechaAttributeTabView.RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)content, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner3 is AUIBaseActor) ? owner3 : null));
					mechaAttributeTabView.LevelUpButton = new ButtonItem();
					mechaAttributeTabView.LevelUpButton.SetFunction(mechaAttributeTabView.OnLevelUpButtonClick);
					UniTask val = mechaAttributeTabView.LevelUpButton.CreateThenShowByActorAsync(((UActorComponent)mechaAttributeTabView.BtnConfirmB1).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__77>(ref val2, ref this);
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

	private MechaRootViewModel ViewModel;

	private const int SHOW_GAP = 5;

	private const string SWITCH_EVENT = "Sequence_Switch";

	private NoCircleAttachView<MechaLevelAttachData, MechaLevelAttachItem> LevelAttachView;

	private LongPressButtonItem LeftArrowButton;

	private LongPressButtonItem RightArrowButton;

	private GenericLayout<MechaAttributeItem, MechaAttrDisplayData> AttributeLayout;

	private GenericLayout<CommonItemSmallItemGrid, TItem> RewardLayout;

	private ButtonItem LevelUpButton;

	private int? BoundLevelUpModelId;

	private int? DisplayedMechaId;

	private int SelectedLevel;

	private bool IsHideUi;

	private UUIText TxtMechaName => GetText(0);

	private UUISprite SprTitleHead => GetSprite(1);

	private UUIArtText ArtTextMechaNum => GetArtText(2);

	private UUIItem PnlEquipped => GetItem(3);

	private UUIText TxtMechInfo => GetText(4);

	private UUIScrollViewWithScrollbarComponent SvMechaInfo => GetScrollViewWithScrollbar(5);

	private UUIButtonComponent BtnFeature => GetButton(6);

	private UUISprite SprFeatureIcon => GetSprite(7);

	private UUIText TxtFeatureName => GetText(8);

	private UUIButtonComponent BtnEquip => GetButton(9);

	private UUIItem PnlRoll => GetItem(10);

	private UUISprite SprRoll => GetSprite(11);

	private UUIDraggableComponent PnlDrag => GetDraggable(12);

	private UUIExtendToggle TogLevel => GetExtendToggle(13);

	private UUIButtonComponent BtnArrowL => GetButton(14);

	private UUIButtonComponent BtnArrowR => GetButton(15);

	private UUIButtonComponent BtnFunctionExp => GetButton(16);

	private UUIButtonComponent BtnLimitedTips => GetButton(17);

	private UUIVerticalLayout PnlAtiLayout => GetVerticalLayout(18);

	private UUIItem PnlAti => GetItem(19);

	private UUIButtonComponent BtnAtiMore => GetButton(20);

	private UUIButtonComponent BtnFunctionReward => GetButton(21);

	private UUIHorizontalLayout Content => GetHorizontalLayout(22);

	private UUIItem UiItem_ItemBaseB => GetItem(23);

	private UUIButtonComponent BtnConfirmB1 => GetButton(24);

	private UUIButtonComponent BtnGetWay => GetButton(25);

	private UUIItem PnlActivated => GetItem(26);

	private UUIItem PnlReward => GetItem(27);

	private UUIItem PnlBottom => GetItem(28);

	public override bool ShouldPlayVoiceOnEnter => true;

	protected override void OnRegisterComponent()
	{
		int num = 29;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (13, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (21, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (22, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (25, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 7;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnBtnFeatureClick));
		num++;
		span2[num] = (9, new Action(OnBtnEquipClick));
		num++;
		span2[num] = (16, new Action(OnBtnFunctionExpClick));
		num++;
		span2[num] = (17, new Action(OnBtnLimitedTipsClick));
		num++;
		span2[num] = (20, new Action(OnBtnAtiMoreClick));
		num++;
		span2[num] = (21, new Action(OnBtnFunctionRewardClick));
		num++;
		span2[num] = (25, new Action(OnBtnGetWayClick));
		BtnBindInfo = list2;
	}

	private void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MechaDiyEquippedChange, (Action)OnMechaDiyEquippedChange);
		EventSystem.Instance.Add(EEventName.MechaExpGainedDailyChanged, (Action)OnMechaExpGainedDailyChanged);
		EventSystem.Instance.Add(EEventName.MechaDiyRedDotChanged, (Action)RefreshLevelUpButton);
		EventSystem.Instance.Add(EEventName.MechaGrowthInfoChanged, (Action)RefreshLevelUpButton);
		EventSystem.Instance.Add(EEventName.MechaLevelUp, (Delegate)new Action<int, int, int>(OnMechaLevelUp));
	}

	private void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MechaDiyEquippedChange, (Action)OnMechaDiyEquippedChange);
		EventSystem.Instance.Remove(EEventName.MechaExpGainedDailyChanged, (Action)OnMechaExpGainedDailyChanged);
		EventSystem.Instance.Remove(EEventName.MechaDiyRedDotChanged, (Action)RefreshLevelUpButton);
		EventSystem.Instance.Remove(EEventName.MechaGrowthInfoChanged, (Action)RefreshLevelUpButton);
		EventSystem.Instance.Remove(EEventName.MechaLevelUp, (Delegate)new Action<int, int, int>(OnMechaLevelUp));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__77))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (ExtraParams is MechaRootViewModel viewModel)
		{
			ViewModel = viewModel;
			OnAddEventListener();
			RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		}
		else
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "MechaRootViewModel为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"MechaAttributeTabView")));
		}
	}

	protected override void OnBeforeShow()
	{
		int? displayedMechaId = DisplayedMechaId;
		if (displayedMechaId.HasValue)
		{
			int valueOrDefault = displayedMechaId.GetValueOrDefault();
			if (valueOrDefault == ViewModel.GetCurSelectMechaId())
			{
				return;
			}
		}
		Refresh();
	}

	protected override void OnAfterShow()
	{
		RefreshLevelUpButton();
		ApplyMechaPerformance();
	}

	protected override void OnBeforeDestroy()
	{
		if (LevelAttachView != null)
		{
			LevelAttachView.Clear();
			LevelAttachView = null;
		}
		if (LeftArrowButton != null)
		{
			LeftArrowButton.Clear();
			LeftArrowButton = null;
		}
		if (RightArrowButton != null)
		{
			RightArrowButton.Clear();
			RightArrowButton = null;
		}
		if (AttributeLayout != null)
		{
			AttributeLayout.ClearChildren();
			AttributeLayout = null;
		}
		if (RewardLayout != null)
		{
			RewardLayout.ClearChildren();
			RewardLayout = null;
		}
		if (LevelUpButton != null)
		{
			if (BoundLevelUpModelId.HasValue)
			{
				LevelUpButton.UnBindGivenUid(BoundLevelUpModelId.Value);
				BoundLevelUpModelId = null;
			}
			LevelUpButton.Destroy();
			LevelUpButton = null;
		}
		OnRemoveEventListener();
		((FScriptDelegate)RootActor.OnSequencePlayEvent).Unbind();
	}

	public override void OnMechaChangedWhenShowing()
	{
		Refresh();
		ApplyMechaPerformance();
	}

	public override void OnHideUiChanged(bool isHideUi)
	{
		if (IsHideUi != isHideUi)
		{
			IsHideUi = isHideUi;
			UiViewSequence?.StopSequenceByKey(IsHideUi ? "UI_Show" : "UI_Hide");
			UiViewSequence?.PlayOrReplaySequenceByName(IsHideUi ? "UI_Hide" : "UI_Show");
		}
	}

	private void ApplyMechaPerformance()
	{
		MechaSystemUtil.SetMechaState(ViewModel.UiModelHandle, EPerformanceMechaState.MechaIdle);
		int curSelectModelId = ViewModel.GetCurSelectModelId();
		ViewModel.CameraComponent.SwitchCamera(MechaSystemUtil.GetMechaCameraId(curSelectModelId, EMechaStateType.MechaIdle));
	}

	private void Refresh()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		int curSelectMechaId = ViewModel.GetCurSelectMechaId();
		DisplayedMechaId = curSelectMechaId;
		int modelEquipped = MechaSystemModel.Instance.GetDiyData().GetModelEquipped();
		Nullable modelConfig = MechaSystemModel.Instance.GetMechaData(curSelectMechaId).GetModelConfig();
		if (modelConfig.HasValue)
		{
			MechaModel valueOrDefault = modelConfig.GetValueOrDefault();
			LguiUtil.Instance.SetLocalTextNew(TxtMechaName, valueOrDefault.Name);
			SetSpriteByPath(valueOrDefault.Icon, SprTitleHead, setSize: false);
			LguiUtil.Instance.SetLocalTextNew(TxtMechInfo, valueOrDefault.BgDescription);
			SetSpriteByPath(valueOrDefault.ManouevreTraitIcon, SprFeatureIcon, setSize: false);
			LguiUtil.Instance.SetLocalTextNew(TxtFeatureName, valueOrDefault.ManouevreTraitName);
		}
		RefreshEquippedInfo(curSelectMechaId == modelEquipped);
		RefreshLevelList();
		RefreshExpItemDailyLimitTips();
		RefreshLevelUpButton();
		RefreshBottomPanel();
	}

	private void RefreshLevelList()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		int curSelectMechaId = ViewModel.GetCurSelectMechaId();
		MechaBaseData mechaData = MechaSystemModel.Instance.GetMechaData(curSelectMechaId);
		SelectedLevel = mechaData.GetLevel();
		IReadOnlyList<MechaLevel> mechaLevelConfigList = MechaSystemConfig.Instance.GetMechaLevelConfigList(mechaData.GetModelId());
		if (mechaLevelConfigList == null)
		{
			LevelAttachView.Clear();
			return;
		}
		MechaLevelAttachData[] array = new MechaLevelAttachData[mechaLevelConfigList.Count];
		int attachTo = 0;
		for (int i = 0; i < mechaLevelConfigList.Count; i++)
		{
			MechaLevel val = mechaLevelConfigList[i];
			int level = val.Level;
			array[i] = new MechaLevelAttachData
			{
				MechaData = mechaData,
				Level = level
			};
			if (level == SelectedLevel)
			{
				attachTo = i;
			}
		}
		LevelAttachView.ReloadView(array.Length, array, attachTo);
	}

	private void RefreshEquippedInfo(bool isEquipped)
	{
		MechaSystemUiParams? mechaSystemUiParams = ViewModel.GetMechaSystemUiParams();
		if ((object)mechaSystemUiParams != null && mechaSystemUiParams.EquipEntrance)
		{
			PnlEquipped.SetUIActive(isEquipped);
			UUIItem rootComponent = ((ULGUIBehaviour)BtnEquip).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(!isEquipped);
			}
		}
		else
		{
			PnlEquipped.SetUIActive(false);
			UUIItem rootComponent2 = ((ULGUIBehaviour)BtnEquip).GetRootComponent();
			if (rootComponent2 != null)
			{
				rootComponent2.SetUIActive(false);
			}
		}
	}

	private void RefreshLevelInfo()
	{
		IReadOnlyList<MechaAttrDisplayData> attrDisplayDataList = ViewModel.GetAttrDisplayDataList(SelectedLevel, EMechaAttrDisplayMode.AttrTabView);
		AttributeLayout.RefreshByData(attrDisplayDataList);
		if (!MechaSystemModel.Instance.GetMechaData(ViewModel.GetCurSelectMechaId()).IsMaxLevel(SelectedLevel))
		{
			PnlReward.SetUIActive(true);
			IReadOnlyList<TItem> nextLevelRewardList = ViewModel.GetNextLevelRewardList(SelectedLevel);
			RewardLayout.RefreshByData(nextLevelRewardList);
		}
		else
		{
			PnlReward.SetUIActive(false);
		}
	}

	private void RefreshExpItemDailyLimitTips()
	{
		UUIItem rootComponent = ((ULGUIBehaviour)BtnLimitedTips).GetRootComponent();
		if (rootComponent != null)
		{
			rootComponent.SetUIActive(ViewModel.GetMechaSystemMode() == EMechaSystemMode.Normal && MechaSystemModel.Instance.ExpItemGainedDaily >= MechaSystemConfig.Instance.ExpItemDailyLimit);
		}
	}

	private void RefreshLevelUpButton()
	{
		if (ViewModel != null && LevelUpButton != null)
		{
			int curSelectMechaId = ViewModel.GetCurSelectMechaId();
			bool flag = MechaSystemModel.Instance.GetMechaData(curSelectMechaId).IsMaxLevel();
			LevelUpButton.SetEnableClick(!flag);
			LevelUpButton.SetLocalTextNew((!flag) ? "Text_RoleLevelUp_Text" : "Text_RoleMaxLevel01_Text");
			if (BoundLevelUpModelId.HasValue)
			{
				LevelUpButton.UnBindGivenUid(BoundLevelUpModelId.Value);
				BoundLevelUpModelId = null;
			}
			if (MechaSystemModel.Instance.CanShowDevelopRedDot(ViewModel.GetMechaSystemMode(), curSelectMechaId))
			{
				BoundLevelUpModelId = curSelectMechaId;
				LevelUpButton.BindGivenUid(ERedDotName.MechaLevelUp, curSelectMechaId);
			}
			else
			{
				LevelUpButton.SetRedDotVisible(bVisible: false);
			}
		}
	}

	private void RefreshBottomPanel()
	{
		PnlBottom.SetUIActive(ViewModel.GetMechaSystemUiParams()?.LevelUpEntrance ?? false);
	}

	private void OnLevelAttachMoveItems()
	{
		MechaLevelAttachItem mechaLevelAttachItem = LevelAttachView.FindNearestMiddleItem();
		if (mechaLevelAttachItem != null)
		{
			((UUIItem)SprRoll).SetAnchorOffsetX(0f - mechaLevelAttachItem.GetCurrentPosition());
		}
	}

	private MechaLevelAttachItem CreateLevelAttachItem(AActor actor, int index, int showNum)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		MechaLevelAttachItem mechaLevelAttachItem = new MechaLevelAttachItem
		{
			OnClickAttachItem = OnClickAttachItem,
			OnSelectAttachItem = OnSelectAttachItem,
			CanClickAttachItem = CanClickAttachItem,
			IsSelectAnimEnable = IsSelectAnimEnable
		};
		UniTaskExtensions.Forget(mechaLevelAttachItem.CreateByActorAsync(actor));
		return mechaLevelAttachItem;
	}

	private void OnClickAttachItem(MechaLevelAttachItem item)
	{
		LevelAttachView.AttachToIndex(item.GetCurrentShowItemIndex());
	}

	private void OnSelectAttachItem(MechaLevelAttachItem item)
	{
		SelectedLevel = item.GetLevel();
		RefreshArrowButtons();
		UiViewSequence.PlayOrReplaySequenceByName("Switch");
	}

	private bool CanClickAttachItem(MechaLevelAttachData data)
	{
		if (!LevelAttachView.MovingState())
		{
			return data.Level != SelectedLevel;
		}
		return false;
	}

	private bool IsSelectAnimEnable()
	{
		return true;
	}

	private void OnLeftArrowButtonClick(bool _)
	{
		LevelAttachView.AttachToNextItem(-1);
		RefreshArrowButtons();
	}

	private void OnRightArrowButtonClick(bool _)
	{
		LevelAttachView.AttachToNextItem(1);
		RefreshArrowButtons();
	}

	private void RefreshArrowButtons()
	{
		int currentSelectIndex = LevelAttachView.GetCurrentSelectIndex();
		bool flag = currentSelectIndex > 0;
		bool flag2 = currentSelectIndex < LevelAttachView.GetDataLength() - 1;
		LeftArrowButton.SetInteractive(flag);
		LeftArrowButton.SetActive(flag);
		RightArrowButton.SetInteractive(flag2);
		RightArrowButton.SetActive(flag2);
	}

	private static MechaAttributeItem CreateAttributeGridProxy()
	{
		return new MechaAttributeItem();
	}

	private CommonItemSmallItemGrid CreateRewardGridProxy()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = ShowReceivedCallBack
		};
	}

	private bool ShowReceivedCallBack(TItem data)
	{
		int curSelectMechaId = ViewModel.GetCurSelectMechaId();
		MechaBaseData mechaData = MechaSystemModel.Instance.GetMechaData(curSelectMechaId);
		return SelectedLevel + 1 <= mechaData.GetLevel();
	}

	private void OnMechaDiyEquippedChange()
	{
		if (!WaitToDestroy && !IsDestroyOrDestroying)
		{
			int curSelectMechaId = ViewModel.GetCurSelectMechaId();
			int modelEquipped = MechaSystemModel.Instance.GetDiyData().GetModelEquipped();
			RefreshEquippedInfo(curSelectMechaId == modelEquipped);
			RefreshLevelUpButton();
		}
	}

	private void OnMechaExpGainedDailyChanged()
	{
		RefreshExpItemDailyLimitTips();
	}

	private void OnMechaLevelUp(int modelId, int fromLevel, int toLevel)
	{
		if (!WaitToDestroy && !IsDestroyOrDestroying && modelId == ViewModel.GetCurSelectMechaId())
		{
			Refresh();
		}
	}

	private void OnBtnFeatureClick()
	{
		UiManager.Instance.OpenView(EUiViewName.MechaManoeuvreTraitPopupView, ViewModel.GetCurSelectModelId());
	}

	private void OnBtnEquipClick()
	{
		int modelEquipped = MechaSystemModel.Instance.GetDiyData().GetModelEquipped();
		int curSelectMechaId = ViewModel.GetCurSelectMechaId();
		if (modelEquipped != curSelectMechaId)
		{
			MechaSystemController.Instance.RequestUseModel(curSelectMechaId);
		}
	}

	private static void OnBtnFunctionExpClick()
	{
		HelpController.Instance.OpenHelpById(721);
	}

	private static void OnBtnLimitedTipsClick()
	{
		HelpController.Instance.OpenHelpById(721);
	}

	private void OnBtnAtiMoreClick()
	{
		IReadOnlyList<MechaAttrDisplayData> attrDisplayDataList = ViewModel.GetAttrDisplayDataList(SelectedLevel, EMechaAttrDisplayMode.AttrDetailView, useEntityAttr: true);
		UiManager.Instance.OpenView(EUiViewName.MechaAttributeDetailView, attrDisplayDataList);
	}

	private void OnBtnFunctionRewardClick()
	{
		int curSelectModelId = ViewModel.GetCurSelectModelId();
		IReadOnlyList<TItem> allRewardList = MechaSystemModel.Instance.GetAllRewardList(curSelectModelId);
		UiManager.Instance.OpenView(EUiViewName.MechaRewardPreviewView, allRewardList, (bool success, int viewId) =>
		{
			if (success && UiManager.Instance.GetViewByName(EUiViewName.MechaRootView) is MechaRootView mechaRootView)
			{
				mechaRootView.AddChildViewById(viewId);
			}
		});
	}

	private void OnLevelUpButtonClick(int _)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(MechaSystemController.Instance.OpenLevelUpView(ViewModel));
	}

	private void OnBtnGetWayClick()
	{
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (sequenceName == string.Empty && eventName == "Sequence_Switch")
		{
			RefreshLevelInfo();
		}
	}
}
