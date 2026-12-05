using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomStackCountPopupView : UiViewBase
{
	private class EComp
	{
		public const int TxtTitle = 0;

		public const int BtnCancel = 1;

		public const int BtnConfirm = 2;

		public const int NumControl = 3;

		public const int PnlTips = 4;

		public const int TxtTips = 5;

		public const int ItemGrid = 6;

		public const int PnlEchoStack = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomStackCountPopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomStackCountPopupView phantomStackCountPopupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomStackCountPopupView.CancelButton = new ButtonItem();
					phantomStackCountPopupView.ConfirmButton = new ButtonItem();
					phantomStackCountPopupView.ItemGrid = new MediumItemGrid();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						phantomStackCountPopupView.CancelButton.CreateThenShowByActorAsync(((UActorComponent)phantomStackCountPopupView.GetItem(1)).GetOwner()),
						phantomStackCountPopupView.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)phantomStackCountPopupView.GetItem(2)).GetOwner()),
						phantomStackCountPopupView.ItemGrid.CreateThenShowByActorAsync(((UActorComponent)phantomStackCountPopupView.GetItem(6)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private PhantomStackCountPopupData? ViewData;

	private ButtonItem? CancelButton;

	private ButtonItem? ConfirmButton;

	private NumberSelectComponent? NumberSelect;

	private MediumItemGrid? ItemGrid;

	private int StackCount;

	private bool CanStack;

	public PhantomStackCountPopupView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ViewData = OpenParam as PhantomStackCountPopupData;
		if (ViewData == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(ViewData.FrameTitleText))
		{
			ChildPopView?.SetTitleByTextIdAndArg(ViewData.FrameTitleText);
		}
		if (!string.IsNullOrEmpty(ViewData.TitleText))
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.ShowTextNew(ViewData.TitleText);
			}
		}
		CancelButton.SetFunction(OnClickCancel);
		ConfirmButton.SetFunction(OnClickConfirm);
		ItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		ItemGrid.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
		{
			OnClickItemGrid();
		});
		if (!string.IsNullOrEmpty(ViewData.CancelText))
		{
			CancelButton.SetShowText(ViewData.CancelText);
		}
		if (!string.IsNullOrEmpty(ViewData.ConfirmText))
		{
			ConfirmButton.SetShowText(ViewData.ConfirmText);
		}
		bool flag = !string.IsNullOrEmpty(ViewData.TipsText);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.ShowTextNew(ViewData.TipsText);
			}
		}
		NumberSelect = new NumberSelectComponent(GetItem(3));
		NumberSelect.SetMinValue(ViewData.MinCount);
		NumberSelect.EnableUseCustomMinValue(enable: true);
		NumberSelect.Init(new INumberSelectData
		{
			MaxNumber = ViewData.MaxCount,
			GetExchangeTableText = (ViewData.GetCountText ?? ((Func<int, TableTextArgNew>)((int count) => new TableTextArgNew("PhantomStack_AmountPickedTips", new _003C_003Ez__ReadOnlySingleElementList<object>(count))))),
			ValueChangeFunction = OnSelectCountChange
		});
		int num = MathUtils.Instance.Clamp(ViewData.InitCount, ViewData.MinCount, ViewData.MaxCount);
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		RefreshItemGrid(num);
		NumberSelect.ChangeValue(num);
	}

	protected override void OnBeforeDestroy()
	{
		NumberSelect?.Destroy();
	}

	private void RefreshItemGrid(int initSelectedCount)
	{
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomDataBase(ViewData.IncId) as PhantomBattleData;
		PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(ViewData.IncId);
		if (phantomBattleData != null && phantomItemData != null)
		{
			int quality = phantomBattleData.GetQuality();
			StackCount = phantomItemData.GetStackCount();
			CanStack = PhantomStackUtil.CanStackWithSameSpec(phantomBattleData);
			ItemGrid.Apply(new PhantomMediumItemGrid
			{
				Data = phantomBattleData,
				ItemConfigId = phantomBattleData.GetConfigId(useSkin: true),
				BottomText = "+" + phantomBattleData.GetPhantomLevel(),
				StarLevel = quality,
				QualityId = quality,
				Level = phantomBattleData.GetCost(),
				IsLevelTextUseChangeColor = true,
				FetterGroupId = phantomBattleData.GetFetterGroupId(),
				IsLockVisible = phantomItemData.GetIsLock(),
				IsDeprecate = phantomItemData.GetIsDeprecated(),
				StackDisplayInfo = new PhantomStackDisplay
				{
					StackCount = StackCount,
					SelectedCount = initSelectedCount,
					AlwaysShowSelected = true,
					CanStack = CanStack
				}
			});
		}
	}

	private void RefreshStackDisplay(int selectedCount)
	{
		ItemGrid?.SetPhantomStackDisplay(new PhantomStackDisplay
		{
			StackCount = StackCount,
			SelectedCount = selectedCount,
			AlwaysShowSelected = true,
			CanStack = CanStack
		});
	}

	private void OnClickItemGrid()
	{
		if (ViewData != null)
		{
			PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(ViewData.IncId);
			if (phantomItemData != null)
			{
				ItemController.Instance.OpenItemTipsByItemUid(ViewData.IncId, phantomItemData.GetConfigId());
			}
		}
	}

	private void OnSelectCountChange(int count)
	{
		RefreshStackDisplay(count);
	}

	private void OnClickCancel(int _)
	{
		ViewData?.OnCancel?.Invoke();
		CloseMe();
	}

	private void OnClickConfirm(int _)
	{
		int selectNumber = NumberSelect.GetSelectNumber();
		ViewData?.OnConfirm?.Invoke(selectNumber);
		CloseMe();
	}
}
