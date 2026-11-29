using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Module.Manufacture.Common.Item;
using CSharpScript.Game.Module.Manufacture.Compose;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Forging.View;

public class ForgingRootView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EForgingRootDefine
	{
		CaptionItem,
		ItemLoopScroll,
		LoopScrollItem,
		FilterItem,
		SortItem,
		ItemQualitySprite,
		ItemTexture,
		ItemNumberText,
		ItemNameText,
		ItemLevelText,
		StarLayout,
		StarItem,
		WeaponFirstAttributeIconTexture,
		WeaponFirstAttributeNameText,
		WeaponFirstAttributeNumberText,
		WeaponSecondAttributeIconTexture,
		WeaponSecondAttributeNameText,
		WeaponSecondAttributeNumberText,
		WeaponRankText,
		WeaponRankDesText,
		WeaponMainText,
		MaterialItem,
		MaterialScrollView,
		MaterialScrollContent,
		NumberSelectItem,
		BottomLeftText,
		BottomTimeText,
		ConfirmBtn,
		LockItem,
		BottomTextRootItem,
		ConfirmText,
		LockText,
		CostItem,
		CostCountText,
		CostIconTexture
	}

	private enum EStarItemComponents
	{
		ImgStarOn,
		ImgStarOff
	}

	public class StarItem : UiPanelBase, IGridProxy<EStartState>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCreateByActorAsync_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public StarItem _003C_003E4__this;

			public AActor actor;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				StarItem starItem = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = starItem.CreateByActorAsync(actor, null, false);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateByActorAsync_003Ed__18>(ref val2, ref this);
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
		private struct _003CCreateThenShowByActorAsync_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public StarItem _003C_003E4__this;

			public AActor actor;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				StarItem starItem = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = starItem.CreateThenShowByActorAsync(actor, null, false);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateThenShowByActorAsync_003Ed__17>(ref val2, ref this);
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

		public IScrollViewDelegate<IGridProxy<EStartState>, EStartState>? ScrollViewDelegate { get; set; }

		public int GridIndex { get; set; }

		public int DisplayIndex { get; set; }

		public void Refresh(EStartState data, bool isSelected, int gridIndex)
		{
			if (data == EStartState.ON)
			{
				((UUIItem)GetSprite(0)).SetUIActive(true);
				((UUIItem)GetSprite(1)).SetUIActive(false);
			}
			else
			{
				((UUIItem)GetSprite(0)).SetUIActive(false);
				((UUIItem)GetSprite(1)).SetUIActive(true);
			}
		}

		public void Clear()
		{
		}

		public void OnSelected(bool fireEvent)
		{
		}

		public void OnDeselected(bool fireEvent)
		{
		}

		public void CreateThenShowByActor(AActor actor)
		{
			CreateThenShowByActor(actor, null);
		}

		[AsyncStateMachine(typeof(_003CCreateThenShowByActorAsync_003Ed__17))]
		public UniTask CreateThenShowByActorAsync(AActor actor)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003CCreateThenShowByActorAsync_003Ed__17 obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.actor = actor;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003CCreateThenShowByActorAsync_003Ed__17>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003CCreateByActorAsync_003Ed__18))]
		public UniTask CreateByActorAsync(AActor actor)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003CCreateByActorAsync_003Ed__18 obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.actor = actor;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003CCreateByActorAsync_003Ed__18>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		public object GetKey(EStartState data, int gridIndex)
		{
			return data;
		}

		protected override void OnRegisterComponent()
		{
			int num = 2;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUISprite));
			num2++;
			span[num2] = (1, typeof(UUISprite));
			ComponentRegisterInfos = list;
			BtnBindInfo = new List<(int, Delegate)>();
		}

		public void SetState(bool isOn)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnSecondTimerRefresh_003Eg__Temp_007C26_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ForgingRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ForgingRootView forgingRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ForgingController.Instance.SendForgeInfoRequestAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnSecondTimerRefresh_003Eg__Temp_007C26_0_003Ed>(ref val2, ref this);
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
				forgingRootView.OnForgingResponse();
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
	private struct _003C_003COnSecondTimerRefresh_003Eg__Temp_007C26_1_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ForgingRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ForgingRootView forgingRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ForgingController.Instance.SendForgeInfoRequestAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnSecondTimerRefresh_003Eg__Temp_007C26_1_003Ed>(ref val2, ref this);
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
				forgingRootView.OnForgingResponse();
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
	private struct _003COnBeforeStartAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ForgingRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ForgingRootView forgingRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					forgingRootView.CaptionItem = new PopupCaptionItem(forgingRootView.GetItem(0));
					forgingRootView.CaptionItem.SetCloseCallBack(forgingRootView.OnClickBackBtn);
					forgingRootView.CaptionItem.SetTitleIcon("/Game/Aki/UI/UIResources/Common/Atlas/TabIcon/SP_IconForge.SP_IconForge");
					forgingRootView.CaptionItem.SetTitleByTextIdAndArgNew("NpcSystemBackground_1008_Title");
					UniTask val = forgingRootView.CaptionItem.SetCurrencyItemList(new int[1] { 2 });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__32>(ref val2, ref this);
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
				forgingRootView.CaptionItem.SetCurrencyItemVisible(bVisible: true);
				forgingRootView.NumberSelect = new NumberSelectComponent(forgingRootView.GetItem(24));
				INumberSelectData data = new INumberSelectData
				{
					MaxNumber = 0,
					ValueChangeFunction = forgingRootView.SetSum
				};
				forgingRootView.NumberSelect.Init(data);
				forgingRootView.NumberSelect.SetNumberSelectTipsVisible(bVisible: false);
				forgingRootView.NumberSelect.SetAddReduceButtonActive(state: true);
				forgingRootView.MaterialScrollView = new GenericScrollViewNew<ManufactureMaterialItem, ISingleItemInfo>(forgingRootView.GetScrollViewWithScrollbar(22), forgingRootView.OnMaterialItemCreate);
				forgingRootView.UnlockMaterialComponent = new MediumItemGrid();
				forgingRootView.UnlockMaterialComponent.Initialize(((UActorComponent)forgingRootView.GetItem(21)).GetOwner());
				forgingRootView.UnlockMaterialComponent.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
				forgingRootView.UnlockMaterialComponent.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
				{
					int itemId = (int)callbackParameter.Data;
					ItemController.Instance.OpenItemTipsByItemId(itemId);
				});
				forgingRootView.StarView = new GenericLayout<StarItem, EStartState>((UUILayoutBase)(object)forgingRootView.GetHorizontalLayout(10), forgingRootView.InitStarItem);
				EventSystem.Instance.Add(EEventName.OnExecuteUiCameraSequenceEvent, (Delegate)new Action<string>(forgingRootView.OnExecuteUiCameraSequenceEvent));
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

	private const int TIMERGAP = 1000;

	private PopupCaptionItem? CaptionItem;

	private int SelectedForgingIndex;

	private LoopScrollView<ForgingMediumItemGrid, IWeaponForgingData>? ForgingItemScrollView;

	private List<IWeaponForgingData> WeaponForgingDataList = new List<IWeaponForgingData>();

	private IWeaponForgingData? SelectedForgingData;

	private FilterEntrance<IWeaponForgingData>? FilterComponent;

	private SortEntrance<IWeaponForgingData>? SortComponent;

	private TimerHandle? RefreshTimer;

	private NumberSelectComponent? NumberSelect;

	private bool NeedShowBottomText;

	private int Count = 1;

	private IWeaponForgingData? ItemData;

	private bool HasCoin;

	private int SingleNeedCoinCount;

	private MediumItemGrid? UnlockMaterialComponent;

	private GenericScrollViewNew<ManufactureMaterialItem, ISingleItemInfo>? MaterialScrollView;

	private Nullable WeaponConfig;

	private Nullable WeaponBreachConfig;

	private GenericLayout<StarItem, EStartState>? StarView;

	private const int CurrentLevel = 1;

	private const int CurrentBreach = 0;

	protected override void OnAddEventListener()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		EventSystem.Instance.Add(EEventName.GetForgingData, (Action)ShowForgingRootView);
		EventSystem.Instance.Add(EEventName.OpenHelpRole, (Delegate)new Action<int>(OpenRoleView));
		EventSystem.Instance.Add(EEventName.ForgingSuccess, (Action)OnForgingResponse);
		EventSystem.Instance.Add(EEventName.ForgingFail, (Action)OnForgingResponse);
		RefreshTimer = TimerSystem.Instance.Forever((TTimerAction)OnSecondTimerRefresh, 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.GetForgingData, (Action)ShowForgingRootView);
		EventSystem.Instance.Remove(EEventName.OpenHelpRole, (Delegate)new Action<int>(OpenRoleView));
		EventSystem.Instance.Remove(EEventName.ForgingSuccess, (Action)RefreshItemScrollView);
		EventSystem.Instance.Remove(EEventName.ForgingFail, (Action)RefreshItemScrollView);
		if (RefreshTimer != null && TimerSystem.Instance.Has(RefreshTimer))
		{
			TimerSystem.Instance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	private void OnSecondTimerRefresh(float _)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		RefreshBottomText();
		if (CheckIsLimitCountRefresh())
		{
			UniTaskExtensions.Forget(Temp());
		}
		else if (CheckHasItemTimeOut())
		{
			UniTaskExtensions.Forget(Temp2());
		}
		[AsyncStateMachine(typeof(_003C_003COnSecondTimerRefresh_003Eg__Temp_007C26_0_003Ed))]
		UniTask Temp()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnSecondTimerRefresh_003Eg__Temp_007C26_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnSecondTimerRefresh_003Eg__Temp_007C26_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
		[AsyncStateMachine(typeof(_003C_003COnSecondTimerRefresh_003Eg__Temp_007C26_1_003Ed))]
		UniTask Temp2()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnSecondTimerRefresh_003Eg__Temp_007C26_1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnSecondTimerRefresh_003Eg__Temp_007C26_1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private void RefreshBottomText()
	{
		NeedShowBottomText = false;
		RefreshItemRefreshTime();
		RefreshLimitCount();
		UUIItem? item = GetItem(29);
		if (item != null)
		{
			item.SetUIActive(NeedShowBottomText);
		}
	}

	private void RefreshItemRefreshTime()
	{
		string refreshLimitTime = ForgingModel.Instance.GetRefreshLimitTime();
		if (!string.IsNullOrEmpty(refreshLimitTime))
		{
			NeedShowBottomText = true;
			UUIText? text = GetText(26);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(26), "RefreshTime", new _003C_003Ez__ReadOnlySingleElementList<object>(refreshLimitTime));
		}
		else
		{
			UUIText? text2 = GetText(26);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
		}
	}

	private bool CheckIsLimitCountRefresh()
	{
		return ForgingModel.Instance.GetRefreshLimitTimeValue() <= 0.0;
	}

	private bool CheckHasItemTimeOut()
	{
		List<IWeaponForgingData> itemList = GetItemList();
		if (itemList == null)
		{
			return false;
		}
		foreach (IWeaponForgingData item in itemList)
		{
			if (item.ExistEndTime > 0.0 && !TimeUtil.Instance.IsInTimeSpan(item.ExistStartTime, item.ExistEndTime))
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnRegisterComponent()
	{
		int num = 35;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUIText));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIText));
		num2++;
		span[num2] = (26, typeof(UUIText));
		num2++;
		span[num2] = (27, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIText));
		num2++;
		span[num2] = (31, typeof(UUIText));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUITexture));
		num2++;
		span[num2] = (33, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (27, new Action(OnClickConfirmButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__32))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		FilterComponent = new FilterEntrance<IWeaponForgingData>(GetItem(3), OnFilterSortRefresh);
		SortComponent = new SortEntrance<IWeaponForgingData>(GetItem(4), OnFilterSortRefresh);
		FilterComponent.SetActive(visibility: false);
		ForgingItemScrollView = new LoopScrollView<ForgingMediumItemGrid, IWeaponForgingData>(GetLoopScrollViewComponent(1), TWeakObjectPtr<AUIBaseActor>.op_Implicit(GetLoopScrollViewComponent(1).TemplateGrid), OnGridProxyCreate);
		ForgingController.Instance.RegisterCurrentInteractionEntity();
		CommonManager.Instance.SetCurrentSystem(ESystemType.ForgingSystem);
		ForgingModel.Instance.CurrentForgingViewType = EForgingViewType.ForgingMainType;
		ForgingModel.Instance.CurrentInteractCreatureDataLongId = InteractionModel.Instance.InteractCreatureDataLongId;
		if (!InteractionModel.Instance.CurrentInteractEntityId.HasValue)
		{
			Log.Instance.Info((ELogModule)180, (ELogAuthor)65, "[LevelEventOpenSystem] 打开合成界面时找不到交互对象，直接关闭界面", default(ReadOnlySpan<(string, object)>));
			CloseMe();
		}
	}

	protected override void OnBeforeShow()
	{
		UpdateForgingItemScroll();
		ShowForgingRootView();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnExecuteUiCameraSequenceEvent, (Delegate)new Action<string>(OnExecuteUiCameraSequenceEvent));
		FilterComponent.Destroy();
		SortComponent.Destroy();
		ForgingController.Instance.PlayLeaveForgingAudio();
		ForgingController.Instance.ClearCurrentInteractionEntityDisplay();
		ForgingModel.Instance.CurrentForgingRoleId = 0;
	}

	private void ShowForgingRootView()
	{
		SortComponent.UpdateData(EFilterSortGroupId.ForgingList, GetItemList());
	}

	private void OnExecuteUiCameraSequenceEvent(string sequenceEventName)
	{
		if (!(sequenceEventName != "OnBlackScreen"))
		{
			ForgingController.Instance.PlayForgingEnterDisplay();
		}
	}

	private ForgingMediumItemGrid OnGridProxyCreate()
	{
		ForgingMediumItemGrid forgingMediumItemGrid = new ForgingMediumItemGrid();
		forgingMediumItemGrid.BindOnExtendToggleStateChanged(OnComposeItemClick);
		return forgingMediumItemGrid;
	}

	private void OnComposeItemClick(MediumItemGridExtendCallback callbackParameter)
	{
		IWeaponForgingData weaponForgingData = (IWeaponForgingData)callbackParameter.Data;
		ForgingItemScrollView.DeselectCurrentGridProxy();
		SelectedForgingIndex = WeaponForgingDataList.IndexOf(weaponForgingData);
		SelectedForgingData = weaponForgingData;
		if (ForgingItemScrollView.IsGridDisplaying(SelectedForgingIndex))
		{
			if (weaponForgingData.IsNew)
			{
				weaponForgingData.IsNew = false;
				NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.ForgingLevelKey, weaponForgingData.ItemId);
			}
			ForgingItemScrollView.SelectGridProxy(SelectedForgingIndex);
			ForgingItemScrollView.RefreshGridProxy(SelectedForgingIndex);
			RefreshItemTips(weaponForgingData);
			CheckCanInteractConfirm(weaponForgingData);
			RefreshForging(weaponForgingData);
		}
	}

	private void RefreshItemTips(IWeaponForgingData data)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(data.ItemId);
		WeaponConfig instance = global::WeaponConfig.Instance;
		ForgeFormula value = forgeFormulaById.Value;
		Nullable weaponConfigByItemId = instance.GetWeaponConfigByItemId(value.ItemId);
		UUIText? text = GetText(8);
		object obj;
		if (!weaponConfigByItemId.HasValue)
		{
			obj = null;
		}
		else
		{
			WeaponConf valueOrDefault = weaponConfigByItemId.GetValueOrDefault();
			obj = valueOrDefault.WeaponName;
		}
		if (obj == null)
		{
			obj = "";
		}
		text.ShowTextNew((string)obj);
		InventoryModel instance2 = InventoryModel.Instance;
		value = forgeFormulaById.Value;
		int itemCountByConfigId = instance2.GetItemCountByConfigId(value.ItemId);
		LguiUtil.Instance.SetLocalText(GetText(7), "Have", new _003C_003Ez__ReadOnlySingleElementList<object>(itemCountByConfigId));
	}

	private void CheckCanInteractConfirm(IWeaponForgingData data)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		ForgingModel instance = ForgingModel.Instance;
		bool flag2 = instance.CheckUnlock(data);
		bool isCoinEnough = instance.CheckCoinEnough(data.ItemId);
		bool flag3 = instance.CheckLimitCount(data);
		string text = "";
		if (flag2)
		{
			text = TextConfig.Instance.GetTextById("WeaponMaking");
			flag = instance.CheckMaterialEnough(data.ItemId);
		}
		else
		{
			text = TextConfig.Instance.GetTextById("UnlockWeapon");
		}
		GetText(30).SetText(text, true);
		GetText(31).SetText(GetDisableText(flag2, flag, isCoinEnough, flag3), true);
		GetItem(28).SetUIActive(!(flag2 & flag & flag3));
		((ULGUIBehaviour)GetButton(27)).RootUIComp.Get().SetUIActive(flag2 & flag & flag3);
	}

	private string GetDisableText(bool isUnlock, bool isMatEnough, bool isCoinEnough, bool isMakeCountEnough)
	{
		if (!isUnlock)
		{
			return ConfigMultiTextLang.GetLocalTextNew("GenericPrompt_Unlocked_TipsText", (string)null);
		}
		if (!isMatEnough)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("LackMakeMaterial", (string)null);
			if (!isCoinEnough)
			{
				return StringUtils.Format(localTextNew, new string[1] { CSharpScript.Game.Module.Item.ItemConfig.Instance.GetItemName(ForgingController.Instance.ForgingCostId) });
			}
			return StringUtils.Format(localTextNew, new string[1] { ConfigMultiTextLang.GetLocalTextNew("Material_Text", (string)null) });
		}
		if (!isMakeCountEnough)
		{
			string refreshLimitTime = ForgingModel.Instance.GetRefreshLimitTime();
			if (refreshLimitTime != null)
			{
				return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("LackMakeCount", (string)null), new string[1] { refreshLimitTime });
			}
			return ConfigMultiTextLang.GetLocalTextNew("LackMakeCountWithoutTime", (string)null);
		}
		return "";
	}

	private StarItem InitStarItem()
	{
		return new StarItem();
	}

	private ManufactureMaterialItem OnMaterialItemCreate()
	{
		ManufactureMaterialItem manufactureMaterialItem = new ManufactureMaterialItem();
		manufactureMaterialItem.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		manufactureMaterialItem.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
		{
			ISingleItemInfo singleItemInfo = (ISingleItemInfo)callbackParameter.Data;
			ItemController.Instance.OpenItemTipsByItemId(singleItemInfo.Proto_ItemId);
		});
		return manufactureMaterialItem;
	}

	private void SetSum(int sum)
	{
		Count = sum;
		if (ItemData != null)
		{
			int maxCreateCount = ForgingController.Instance.GetMaxCreateCount(ItemData.ItemId);
			NumberSelect.SetAddButtonInteractive(sum < maxCreateCount);
			NumberSelect.SetReduceButtonInteractive(sum > 1);
		}
		string numberSelectTipsText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_ItemSelectForgeQuantityTip_text", (string)null), new string[1] { Count.ToString() });
		NumberSelect.SetNumberSelectTipsText(numberSelectTipsText);
		RefreshMaterialNeedNum();
	}

	private void RefreshMaterialNeedNum()
	{
		RefreshCost(HasCoin, SingleNeedCoinCount * Count);
		List<ManufactureMaterialItem> list = MaterialScrollView?.GetScrollItemList();
		if (list == null)
		{
			return;
		}
		foreach (ManufactureMaterialItem item in list)
		{
			item.SetTimes(Count);
		}
	}

	private void RefreshCommon(IWeaponForgingData data)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		Count = 1;
		int maxCreateCount = CommonManager.Instance.GetMaxCreateCount(ItemData.ItemId);
		NumberSelect.Refresh(maxCreateCount);
		NumberSelect.SetAddReduceButtonActive(state: true);
		NumberSelect.SetReduceButtonInteractive(state: false);
		Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(data.ItemId);
		InventoryConfig instance = InventoryConfig.Instance;
		ForgeFormula value = forgeFormulaById.Value;
		Nullable weaponItemConfig = instance.GetWeaponItemConfig(value.ItemId);
		string[] weaponConfigDescParams = WeaponModel.Instance.GetWeaponConfigDescParams(weaponItemConfig.Value, 1);
		WeaponConf value2 = weaponItemConfig.Value;
		string text = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(value2.Desc, (string)null), weaponConfigDescParams);
		GetText(20).SetText(text, true);
	}

	private (bool hasCoin, int coinCount, List<ISingleItemInfo> list) FilterMaterialList(List<ISingleItemInfo> list)
	{
		bool item = false;
		int item2 = 0;
		List<ISingleItemInfo> list2 = new List<ISingleItemInfo>(list.Count);
		foreach (ISingleItemInfo item3 in list)
		{
			if (item3.Proto_ItemId != ComposeController.Instance.ComposeCoinId)
			{
				list2.Add(item3);
				continue;
			}
			item = true;
			item2 = item3.Proto_ItemNum;
		}
		return (hasCoin: item, coinCount: item2, list: list2);
	}

	private void RefreshMaterial()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		if (ItemData.IsUnlock > 0)
		{
			UnlockMaterialComponent.SetUiActive(visibility: false);
			MaterialScrollView.SetActive(bActive: true);
			List<ISingleItemInfo> forgingMaterialList = ForgingModel.Instance.GetForgingMaterialList(ItemData.ItemId);
			(bool, int, List<ISingleItemInfo>) tuple = FilterMaterialList(forgingMaterialList);
			(HasCoin, SingleNeedCoinCount, _) = tuple;
			MaterialScrollView.RefreshByData(tuple.Item3, RefreshMaterialNeedNum);
			return;
		}
		UnlockMaterialComponent.SetUiActive(visibility: true);
		MaterialScrollView.SetActive(bActive: false);
		Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(ItemData.ItemId);
		InventoryConfig instance = InventoryConfig.Instance;
		ForgeFormula value = forgeFormulaById.Value;
		Nullable itemConfig = instance.GetItemConfig(value.FormulaItemId);
		if (itemConfig.HasValue)
		{
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid();
			value = forgeFormulaById.Value;
			propMediumItemGrid.Data = value.FormulaItemId;
			value = forgeFormulaById.Value;
			propMediumItemGrid.ItemConfigId = value.FormulaItemId;
			ItemInfo value2 = itemConfig.Value;
			propMediumItemGrid.BottomTextId = value2.Name;
			propMediumItemGrid.IsProhibit = true;
			propMediumItemGrid.IsOmitBottomText = true;
			PropMediumItemGrid parameters = propMediumItemGrid;
			UnlockMaterialComponent.Apply(parameters);
		}
	}

	private void RefreshCost(bool hasCoin, int count)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		GetItem(32).GetParentAsUIItem().SetUIActive(hasCoin);
		if (hasCoin)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(ComposeController.Instance.ComposeCoinId);
			Nullable config = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(ComposeController.Instance.ComposeCoinId);
			if (itemCountByConfigId < count)
			{
				GetText(33).SetText(StringUtils.Format("<color=#c25757>{0}</color>", new string[1] { count.ToString() }), true);
			}
			else
			{
				GetText(33).SetText(count.ToString(), true);
			}
			ItemInfo value = config.Value;
			SetTextureByPath(value.IconSmall, GetTexture(34));
		}
	}

	private void RefreshLimitCount()
	{
		if ((ItemData?.TotalMakeCountInLimitTime ?? 0) <= 0)
		{
			NumberSelect.ResetLimitMaxValue();
			UUIText? text = GetText(25);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		NeedShowBottomText = true;
		UUIText? text2 = GetText(25);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		int num = ItemData.TotalMakeCountInLimitTime - ItemData.MadeCountInLimitTime;
		NumberSelect.SetLimitMaxValue(Math.Max(1, num));
		string text3 = num.ToString();
		if (num == 0)
		{
			text3 = StringUtils.Format("<color=#c25757>{0}</color>", new string[1] { num.ToString() });
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(25), "MakeLimit", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { text3, ItemData.TotalMakeCountInLimitTime }));
	}

	private void UpdateForgingItemScroll()
	{
		SortComponent.UpdateData(EFilterSortGroupId.ForgingList, GetItemList());
	}

	private List<IWeaponForgingData>? GetItemList(bool needFilter = true)
	{
		List<IWeaponForgingData> list = ForgingModel.Instance.GetForgingDataList();
		if ((list != null) & needFilter)
		{
			List<IWeaponForgingData> list2 = new List<IWeaponForgingData>(list.Count);
			foreach (IWeaponForgingData item in list)
			{
				if (item.IsUnlock > 0 || item.FormulaItemId > 0)
				{
					list2.Add(item);
				}
			}
			list = list2;
		}
		return list;
	}

	private void RefreshItemScrollView()
	{
		ForgingItemScrollView.ReloadData(WeaponForgingDataList);
	}

	private void OnForgingResponse()
	{
		SortComponent.UpdateData(EFilterSortGroupId.ForgingList, GetItemList());
	}

	private void OnClickConfirmButton()
	{
		if (((UUISelectableComponent)GetButton(27)).IsSelfInteractive)
		{
			if (ItemData.IsUnlock == 0)
			{
				ForgingController.Instance.SendForgeFormulaUnlockRequest(ItemData.ItemId);
			}
			else
			{
				CommonManager.Instance.SendManufacture(ItemData.ItemId, Count);
			}
		}
		else
		{
			ForgingController.Instance.PlayForgingFailDisplay(() =>
			{
				ForgingController.Instance.PlayForgingLoopDisplay();
			});
		}
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnFilterSortRefresh(List<IWeaponForgingData> list, bool isOutSideChange, EFilterSortType operationType)
	{
		WeaponForgingDataList = list;
		List<IWeaponForgingData> list2 = new List<IWeaponForgingData>(list.Count);
		foreach (IWeaponForgingData item in list)
		{
			if (item.ExistStartTime <= 0.0 || TimeUtil.Instance.IsInTimeSpan(item.ExistStartTime, item.ExistEndTime))
			{
				list2.Add(item);
			}
		}
		WeaponForgingDataList = list2;
		RefreshItemScrollView();
		if (WeaponForgingDataList.Count != 0)
		{
			SetSelectedForgingItem(isNeedScroll: true);
		}
	}

	private void OpenRoleView(int itemId)
	{
		UiManager.Instance.OpenView(EUiViewName.ManufactureHelpRoleView, SelectedForgingData.ItemId);
	}

	private void RefreshForging(IWeaponForgingData data)
	{
		RefreshCommon(data);
		RefreshMaterial();
		RefreshBottomText();
		RefreshWeaponTips();
		NumberSelect.SetUiActive(data.IsUnlock > 0);
	}

	private void SetSelectedForgingItem(bool isNeedScroll = false)
	{
		ForgingItemScrollView.DeselectCurrentGridProxy();
		if (isNeedScroll)
		{
			ForgingItemScrollView.ScrollToGridIndex(SelectedForgingIndex);
		}
		ForgingItemScrollView.SelectGridProxy(SelectedForgingIndex);
		IWeaponForgingData data = WeaponForgingDataList[SelectedForgingIndex];
		RefreshItemTips(data);
		CheckCanInteractConfirm(data);
		RefreshForging(data);
	}

	private void RefreshWeaponTips()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(ItemData.ItemId);
		WeaponConfig instance = global::WeaponConfig.Instance;
		ForgeFormula value = forgeFormulaById.Value;
		WeaponConfig = instance.GetWeaponConfigByItemId(value.ItemId);
		WeaponConfig instance2 = global::WeaponConfig.Instance;
		WeaponConf value2 = WeaponConfig.Value;
		WeaponBreachConfig = instance2.GetWeaponBreach(value2.BreachId, 1);
		RefreshSkillNameText();
		RefreshWeaponLevel();
		RefreshStar();
		RefreshWeaponAttribute();
		RefreshWeaponItem();
	}

	private void RefreshSkillNameText()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		WeaponConfig instance = global::WeaponConfig.Instance;
		WeaponConf value = WeaponConfig.Value;
		Nullable weaponResonanceConfig = instance.GetWeaponResonanceConfig(value.ResonId, 1);
		if (weaponResonanceConfig.HasValue)
		{
			UUIText? text = GetText(19);
			WeaponReson value2 = weaponResonanceConfig.Value;
			text.ShowTextNew(value2.Name);
		}
	}

	private void RefreshWeaponLevel()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		int num = 1;
		WeaponBreach value = WeaponBreachConfig.Value;
		int levelLimit = value.LevelLimit;
		LguiUtil.Instance.SetLocalText(GetText(9), "ForgingWeaponLevel", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, levelLimit }));
	}

	private void RefreshStar()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		WeaponModel instance = WeaponModel.Instance;
		WeaponConf value = WeaponConfig.Value;
		EStartState[] array = new EStartState[instance.GetWeaponBreachMaxLevel(value.BreachId)];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = EStartState.OFF;
		}
		StarView.RefreshByData(array);
	}

	private void RefreshWeaponAttribute()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		PropertyIndexConfig instance = PropertyIndexConfig.Instance;
		WeaponConf value = WeaponConfig.Value;
		ConfigPropValue value2 = value.FirstPropId.Value;
		Nullable propertyIndexInfo = instance.GetPropertyIndexInfo(value2.Id);
		UUIText? text = GetText(13);
		PropertyIndex value3;
		if (text != null)
		{
			value3 = propertyIndexInfo.Value;
			text.ShowTextNew(value3.Name);
		}
		value3 = propertyIndexInfo.Value;
		SetTextureByPath(value3.Icon, GetTexture(12));
		WeaponModel instance2 = WeaponModel.Instance;
		value = WeaponConfig.Value;
		int firstCurve = value.FirstCurve;
		value = WeaponConfig.Value;
		value2 = value.FirstPropId.Value;
		float curveValue = instance2.GetCurveValue(firstCurve, value2.Value, 1, 0);
		AttributeModel instance3 = AttributeModel.Instance;
		value = WeaponConfig.Value;
		value2 = value.FirstPropId.Value;
		int id = value2.Id;
		double value4 = curveValue;
		value = WeaponConfig.Value;
		value2 = value.FirstPropId.Value;
		string formatAttributeValueString = instance3.GetFormatAttributeValueString(id, value4, value2.IsRatio);
		UUIText? text2 = GetText(14);
		if (text2 != null)
		{
			text2.SetText(formatAttributeValueString, true);
		}
		PropertyIndexConfig instance4 = PropertyIndexConfig.Instance;
		value = WeaponConfig.Value;
		value2 = value.SecondPropId.Value;
		Nullable propertyIndexInfo2 = instance4.GetPropertyIndexInfo(value2.Id);
		UUIText? text3 = GetText(16);
		if (text3 != null)
		{
			value3 = propertyIndexInfo2.Value;
			text3.ShowTextNew(value3.Name);
		}
		value3 = propertyIndexInfo.Value;
		SetTextureByPath(value3.Icon, GetTexture(15));
		WeaponModel instance5 = WeaponModel.Instance;
		value = WeaponConfig.Value;
		int secondCurve = value.SecondCurve;
		value = WeaponConfig.Value;
		value2 = value.SecondPropId.Value;
		float curveValue2 = instance5.GetCurveValue(secondCurve, value2.Value, 1, 0);
		AttributeModel instance6 = AttributeModel.Instance;
		value = WeaponConfig.Value;
		value2 = value.SecondPropId.Value;
		int id2 = value2.Id;
		double value5 = curveValue2;
		value = WeaponConfig.Value;
		value2 = value.SecondPropId.Value;
		string formatAttributeValueString2 = instance6.GetFormatAttributeValueString(id2, value5, value2.IsRatio);
		UUIText? text4 = GetText(17);
		if (text4 != null)
		{
			text4.SetText(formatAttributeValueString2, true);
		}
		LguiUtil.Instance.SetLocalText(GetText(18), "WeaponResonanceItemLevelText", new _003C_003Ez__ReadOnlySingleElementList<object>("1"));
	}

	private void RefreshWeaponItem()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		WeaponConf value = WeaponConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(6));
		CSharpScript.Game.Module.Item.ItemConfig instance = CSharpScript.Game.Module.Item.ItemConfig.Instance;
		value = WeaponConfig.Value;
		Nullable qualityConfig = instance.GetQualityConfig(value.QualityId);
		if (qualityConfig.HasValue)
		{
			QualityInfo value2 = qualityConfig.Value;
			SetSpriteByPath(value2.ComposeQualityBg, GetSprite(5), setSize: false);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		LoopScrollView<ForgingMediumItemGrid, IWeaponForgingData>? forgingItemScrollView = ForgingItemScrollView;
		if (forgingItemScrollView == null || !forgingItemScrollView.DataInited)
		{
			return null;
		}
		int displayIndex = int.Parse(configParams[0]);
		UUIItem gridByDisplayIndex = ForgingItemScrollView.GetGridByDisplayIndex(displayIndex);
		if (gridByDisplayIndex != null)
		{
			return new UUIItem[2] { gridByDisplayIndex, gridByDisplayIndex };
		}
		Log.Instance.Error((ELogModule)52, (ELogAuthor)54, "印造界面聚焦引导的额外参数配置错误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
		return null;
	}
}
