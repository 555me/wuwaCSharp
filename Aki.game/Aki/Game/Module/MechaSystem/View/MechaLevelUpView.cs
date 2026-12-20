using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.Module.MechaSystem.Data;
using Aki.Game.Module.MechaSystem.View.Item;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.RoleUi.RoleBreach;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View;

public class MechaLevelUpView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IUiViewCameraBehavior
{
	private static class EComponents
	{
		public const int TxtLevel = 0;

		public const int BtnLimitedTips = 1;

		public const int PnlAtiLayout = 2;

		public const int PnlAti = 3;

		public const int BtnAtiMore = 4;

		public const int SvConsumeList = 5;

		public const int UiItem_ItemBaseA = 6;

		public const int UiItem_NumControl = 7;

		public const int BtnConfirmB2 = 8;

		public const int PnlActivated = 9;

		public const int UiItem_Caption = 10;

		public const int BtnBackB = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDestroyComponents_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaLevelUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaLevelUpView mechaLevelUpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					if (mechaLevelUpView.CostItemGrid != null)
					{
						list.Add(UniTask<bool>.op_Implicit(mechaLevelUpView.CostItemGrid.DestroyAsync()));
						mechaLevelUpView.CostItemGrid = null;
					}
					if (mechaLevelUpView.NumberSelectComponent != null)
					{
						list.Add(UniTask<bool>.op_Implicit(mechaLevelUpView.NumberSelectComponent.DestroyAsync()));
						mechaLevelUpView.NumberSelectComponent = null;
					}
					if (mechaLevelUpView.CaptionItem != null)
					{
						list.Add(UniTask<bool>.op_Implicit(mechaLevelUpView.CaptionItem.DestroyAsync()));
						mechaLevelUpView.CaptionItem = null;
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDestroyComponents_003Ed__30>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaLevelUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaLevelUpView mechaLevelUpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIVerticalLayout? verticalLayout = mechaLevelUpView.GetVerticalLayout(2);
					Func<MechaAttributeItem> gridProxyCreateFunction = CreateAttributeGridProxy;
					AActor owner = ((UActorComponent)mechaLevelUpView.GetItem(3)).GetOwner();
					mechaLevelUpView.AttributeLayout = new GenericLayout<MechaAttributeItem, MechaAttrDisplayData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					mechaLevelUpView.CostItemGrid = new CostMediumItemGrid();
					mechaLevelUpView.CostItemGrid.BindOnExtendToggleClicked(OnCostGridExtendToggleClicked);
					mechaLevelUpView.CostItemGrid.BindOnCanExecuteChange(OnCostGridCanExecuteChange);
					mechaLevelUpView.NumberSelectComponent = new NumberSelectComponent();
					mechaLevelUpView.NumberSelectComponent.EnableUseCustomMinValue(enable: true);
					mechaLevelUpView.CaptionItem = new PopupCaptionItem();
					mechaLevelUpView.CaptionItem.SetHelpCallBack(OnHelpBtnClick);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						mechaLevelUpView.CostItemGrid.CreateThenShowByActorAsync(((UActorComponent)mechaLevelUpView.GetItem(6)).GetOwner()),
						mechaLevelUpView.NumberSelectComponent.CreateThenShowByActorAsync(((UActorComponent)mechaLevelUpView.GetItem(7)).GetOwner()),
						mechaLevelUpView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)mechaLevelUpView.GetItem(10)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingCloseSequenceAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__19>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingStartSequenceAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__18>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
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

	private MechaRootViewModel ViewModel;

	private SkeletalObserverHandle? VehicleSkeletalHandle;

	private GenericLayout<MechaAttributeItem, MechaAttrDisplayData> AttributeLayout;

	private CostMediumItemGrid CostItemGrid;

	private NumberSelectComponent NumberSelectComponent;

	private PopupCaptionItem CaptionItem;

	private MechaLevelUpData LevelUpData;

	private int SelectedLevel;

	private List<RewardItemData>? ReceiveItemList;

	private EUiViewName CameraViewName = (EUiViewName)string.Empty;

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MechaExpGainedDailyChanged, (Action)OnMechaExpGainedDailyChanged);
		EventSystem.Instance.Add(EEventName.MechaLevelUp, (Delegate)new Action<int, int, int>(OnMechaLevelUp));
		EventSystem.Instance.Add(EEventName.MechaLevelUpReceiveItem, (Delegate)new Action<List<RewardItemData>>(OnMechaLevelUpReceiveItem));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MechaExpGainedDailyChanged, (Action)OnMechaExpGainedDailyChanged);
		EventSystem.Instance.Remove(EEventName.MechaLevelUp, (Delegate)new Action<int, int, int>(OnMechaLevelUp));
		EventSystem.Instance.Remove(EEventName.MechaLevelUpReceiveItem, (Delegate)new Action<List<RewardItemData>>(OnMechaLevelUpReceiveItem));
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnBtnLimitedTipsClick));
		num++;
		span2[num] = (4, new Action(OnBtnAtiMoreClick));
		num++;
		span2[num] = (8, new Action(OnBtnConfirmB2Click));
		num++;
		span2[num] = (11, new Action(OnBtnBackBClick));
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
		MechaSystemUtil.CreateMecha(ref VehicleSkeletalHandle);
		if (OpenParam is MechaRootViewModel viewModel)
		{
			ViewModel = viewModel;
			LevelUpData = new MechaLevelUpData(ViewModel.GetCurSelectMechaId());
			if (LevelUpData.MaxLevel <= 0)
			{
				CloseMe();
			}
			else
			{
				Refresh(isInit: true);
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "进入机甲升级界面参数不对", default(ReadOnlySpan<(string, object)>));
			CloseMe();
		}
	}

	protected override void OnBeforeDestroy()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		MechaSystemUtil.DestroyMecha(VehicleSkeletalHandle);
		VehicleSkeletalHandle = null;
		if (AttributeLayout != null)
		{
			AttributeLayout.ClearChildren();
			AttributeLayout = null;
		}
		UniTaskExtensions.Forget(DestroyComponents());
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__18))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__19))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		MechaSystemUtil.CreateMecha(ref VehicleSkeletalHandle);
		MechaSystemUtil.AlignMechaToSceneCase(VehicleSkeletalHandle);
	}

	protected override void OnHandleReleaseScene()
	{
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		string levelUpCameraViewName = MechaSystemConfig.Instance.GetLevelUpCameraViewName(ViewModel.GetCurSelectModelId());
		if (levelUpCameraViewName != null)
		{
			CameraViewName = (EUiViewName)levelUpCameraViewName;
			UiCameraController.Instance.PushCameraHandleByOpenView(CameraViewName, viewId, operationType);
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		if (!string.IsNullOrWhiteSpace(CameraViewName.ToString()))
		{
			UiCameraController.Instance.PopCameraHandleByCloseView(CameraViewName, nextViewName, closeViewId, operationType);
		}
	}

	private void Refresh(bool isInit)
	{
		RefreshExpItemDailyLimitTips();
		bool flag = LevelUpData.MinLevel == 0;
		bool flag2 = flag || LevelUpData.MinLevel == LevelUpData.MaxLevel;
		NumberSelectComponent.SetMinValue(flag2 ? (LevelUpData.MaxLevel - 1) : LevelUpData.MinLevel);
		if (isInit)
		{
			NumberSelectComponent.Init(new INumberSelectData
			{
				MaxNumber = LevelUpData.MaxLevel,
				GetExchangeTableText = GetExchangeTableText,
				ValueChangeFunction = OnNumberSelectValueChange
			});
		}
		else
		{
			NumberSelectComponent.Refresh(LevelUpData.MaxLevel);
		}
		NumberSelectComponent.SetAddReduceButtonActive(state: true);
		NumberSelectComponent.SetMinTextShowState(!flag2);
		if (flag2)
		{
			NumberSelectComponent.SelectMax();
			NumberSelectComponent.SetSliderAndButtonInteractive(state: false);
		}
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!flag);
		}
	}

	private void RefreshExpItemDailyLimitTips()
	{
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)button).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetUIActive(MechaSystemModel.Instance.ExpItemGainedDaily >= MechaSystemConfig.Instance.ExpItemDailyLimit);
			}
		}
	}

	private void RefreshLevelInfo()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "MotorBike_Status_Speed_Lv", new _003C_003Ez__ReadOnlySingleElementList<object>(SelectedLevel));
		IReadOnlyList<MechaAttrDisplayData> attrDisplayDataList = ViewModel.GetAttrDisplayDataList(SelectedLevel, EMechaAttrDisplayMode.LevelUpView);
		AttributeLayout.RefreshByData(attrDisplayDataList);
		if (LevelUpData.Cost.TryGetValue(SelectedLevel, out var value))
		{
			int expItemId = MechaSystemConfig.Instance.ExpItemId;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(expItemId);
			CostItemGrid.Refresh(new SelectedData
			{
				ItemId = expItemId,
				IncId = 0,
				Count = value,
				SelectedCount = itemCountByConfigId
			}, isSelected: false, 0);
		}
	}

	private void AfterLevelUpSuccessRewards()
	{
		ItemRewardController.Instance.OpenCommonRewardView(1009, ReceiveItemList);
		ReceiveItemList = null;
	}

	private void AfterLevelUpSuccessMaxLevel()
	{
		CloseMe();
	}

	private void AfterLevelUpSuccessMaxLevelRewards()
	{
		ItemRewardController.Instance.OpenCommonRewardView(1009, ReceiveItemList, AfterLevelUpSuccessMaxLevel);
		ReceiveItemList = null;
	}

	[AsyncStateMachine(typeof(_003CDestroyComponents_003Ed__30))]
	private UniTask DestroyComponents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyComponents_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyComponents_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static MechaAttributeItem CreateAttributeGridProxy()
	{
		return new MechaAttributeItem();
	}

	private static void OnCostGridExtendToggleClicked(MediumItemGridExtendCallback callbackParameter)
	{
		if (callbackParameter.Data is SelectedData selectedData)
		{
			ItemController.Instance.OpenItemTipsByItemId(selectedData.ItemId);
		}
	}

	private static bool OnCostGridCanExecuteChange(object? data, bool isForceSelected, EToggleState toggleState)
	{
		return false;
	}

	private static TableTextArgNew GetExchangeTableText(int value)
	{
		return new TableTextArgNew("QuickUpgrade_TargetLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(value));
	}

	private void OnNumberSelectValueChange(int value)
	{
		bool flag;
		if (LevelUpData.MaxLevel != 0)
		{
			flag = ((LevelUpData.MinLevel != 0) ? (value >= LevelUpData.MinLevel && value <= LevelUpData.MaxLevel) : (value == LevelUpData.MaxLevel));
		}
		else
		{
			flag = value == MechaSystemUtil.GetMaxLevel(ViewModel.GetCurSelectModelId());
		}
		if (flag)
		{
			SelectedLevel = value;
			RefreshLevelInfo();
		}
	}

	private void OnMechaExpGainedDailyChanged()
	{
		RefreshExpItemDailyLimitTips();
	}

	private void OnMechaLevelUp(int modelId, int fromLevel, int toLevel)
	{
		if (ClosePromise == null && !WaitToDestroy && !IsDestroyOrDestroying && modelId == ViewModel.GetCurSelectMechaId())
		{
			bool flag = MechaSystemModel.Instance.GetMechaData(modelId).IsMaxLevel(toLevel);
			List<RewardItemData> receiveItemList = ReceiveItemList;
			bool flag2 = receiveItemList != null && receiveItemList.Count > 0;
			List<IAttributeInfo> levelUpAttributeDataList = MechaSystemModel.Instance.GetLevelUpAttributeDataList(modelId, fromLevel, toLevel);
			RoleLevelUpSuccessController.Instance.OpenSuccessAttributeView(new LevelUpSuccessAttributeData
			{
				LevelInfo = new LevelInfo
				{
					PreUpgradeLv = fromLevel,
					UpgradeLv = toLevel,
					FormatStringId = "Text_LevelShow_Text",
					IsMaxLevel = flag
				},
				AttributeInfo = levelUpAttributeDataList,
				ClickFunction = ((!flag) ? (flag2 ? new Action(AfterLevelUpSuccessRewards) : null) : (flag2 ? new Action(AfterLevelUpSuccessMaxLevelRewards) : new Action(AfterLevelUpSuccessMaxLevel)))
			});
			LevelUpData = new MechaLevelUpData(ViewModel.GetCurSelectMechaId());
			if (LevelUpData.MaxLevel > 0)
			{
				Refresh(isInit: false);
			}
		}
	}

	private void OnMechaLevelUpReceiveItem(List<RewardItemData> rewardList)
	{
		ReceiveItemList = rewardList;
	}

	private static void OnBtnLimitedTipsClick()
	{
		HelpController.Instance.OpenHelpById(721);
	}

	private void OnBtnAtiMoreClick()
	{
		IReadOnlyList<MechaAttrDisplayData> attrDisplayDataList = ViewModel.GetAttrDisplayDataList(SelectedLevel, EMechaAttrDisplayMode.AttrDetailView);
		UiManager.Instance.OpenView(EUiViewName.MechaAttributeDetailView, attrDisplayDataList);
	}

	private void OnBtnConfirmB2Click()
	{
		int curSelectMechaId = ViewModel.GetCurSelectMechaId();
		MechaSystemController.Instance.RequestLevelUp(curSelectMechaId, SelectedLevel);
	}

	private static void OnHelpBtnClick()
	{
		HelpController.Instance.OpenHelpById(718);
	}

	private void OnBtnBackBClick()
	{
		CloseMe();
	}
}
