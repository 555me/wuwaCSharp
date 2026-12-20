using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MotorcycleSkillButtonMobilePanel : UiPanelBase
{
	private enum EPadChildType
	{
		SkillItem1,
		SkillItem2,
		SkillItem3,
		SkillItem4,
		SkillItem5,
		SkillItem6,
		SkillItem7,
		LockButtonItem,
		AimItem,
		SkillItem8
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewAllBattleSkillItems_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleSkillButtonMobilePanel _003C_003E4__this;

		private Awaiter<(BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleSkillButtonMobilePanel motorcycleSkillButtonMobilePanel = _003C_003E4__this;
			try
			{
				Awaiter<(BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem)> val;
				if (num != 0)
				{
					for (int i = 0; i < 8; i++)
					{
						motorcycleSkillButtonMobilePanel.BattleSkillItemList.Add(null);
					}
					val = UniTask.WhenAll<BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem>(motorcycleSkillButtonMobilePanel.NewBattleSkillItem(((UActorComponent)motorcycleSkillButtonMobilePanel.GetItem(0)).GetOwner(), 0), motorcycleSkillButtonMobilePanel.NewBattleSkillItem(((UActorComponent)motorcycleSkillButtonMobilePanel.GetItem(1)).GetOwner(), 1), motorcycleSkillButtonMobilePanel.NewBattleSkillItem(((UActorComponent)motorcycleSkillButtonMobilePanel.GetItem(2)).GetOwner(), 2), motorcycleSkillButtonMobilePanel.NewBattleSkillItem(((UActorComponent)motorcycleSkillButtonMobilePanel.GetItem(3)).GetOwner(), 3), motorcycleSkillButtonMobilePanel.NewBattleSkillItem(((UActorComponent)motorcycleSkillButtonMobilePanel.GetItem(4)).GetOwner(), 4), motorcycleSkillButtonMobilePanel.NewBattleSkillItem(((UActorComponent)motorcycleSkillButtonMobilePanel.GetItem(5)).GetOwner(), 5), motorcycleSkillButtonMobilePanel.NewBattleSkillItem(((UActorComponent)motorcycleSkillButtonMobilePanel.GetItem(6)).GetOwner(), 6), motorcycleSkillButtonMobilePanel.NewBattleSkillItem(((UActorComponent)motorcycleSkillButtonMobilePanel.GetItem(9)).GetOwner(), 7)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem, BattleSkillItem)>, _003CNewAllBattleSkillItems_003Ed__19>(ref val, ref this);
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
	private struct _003CNewAllBehaviorButton_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleSkillButtonMobilePanel _003C_003E4__this;

		private Awaiter<BehaviorButton> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleSkillButtonMobilePanel motorcycleSkillButtonMobilePanel = _003C_003E4__this;
			try
			{
				Awaiter<BehaviorButton> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f3;
					}
					UUIItem item = motorcycleSkillButtonMobilePanel.GetItem(7);
					val = motorcycleSkillButtonMobilePanel.NewBehaviorButton(((UActorComponent)item).GetOwner(), EBehaviorType.LockTarget).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BehaviorButton>, _003CNewAllBehaviorButton_003Ed__23>(ref val, ref this);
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
				UUIItem item2 = motorcycleSkillButtonMobilePanel.GetItem(8);
				val = motorcycleSkillButtonMobilePanel.NewBehaviorButton(((UActorComponent)item2).GetOwner(), EBehaviorType.Aim).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BehaviorButton>, _003CNewAllBehaviorButton_003Ed__23>(ref val, ref this);
					return;
				}
				goto IL_00f3;
				IL_00f3:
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
	private struct _003CNewBattleSkillItem_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BattleSkillItem> _003C_003Et__builder;

		public int inputIndex;

		public AActor rootActor;

		public MotorcycleSkillButtonMobilePanel _003C_003E4__this;

		private BattleSkillItem _003CbattleSkillItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleSkillButtonMobilePanel motorcycleSkillButtonMobilePanel = _003C_003E4__this;
			BattleSkillItem result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (inputIndex == 3)
					{
						_003CbattleSkillItem_003E5__2 = new BattleSkillExploreItem();
					}
					else
					{
						_003CbattleSkillItem_003E5__2 = new MotorcycleSkillItem();
					}
					UniTask val = _003CbattleSkillItem_003E5__2.NewByRootActorAsync(rootActor, inputIndex);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewBattleSkillItem_003Ed__20>(ref val2, ref this);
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
				motorcycleSkillButtonMobilePanel.BattleSkillItemList[inputIndex] = _003CbattleSkillItem_003E5__2;
				result = _003CbattleSkillItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbattleSkillItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbattleSkillItem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CNewBehaviorButton_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BehaviorButton> _003C_003Et__builder;

		public AActor rootActor;

		public EBehaviorType inputActionType;

		public MotorcycleSkillButtonMobilePanel _003C_003E4__this;

		private BehaviorButton _003CbehaviorButton_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleSkillButtonMobilePanel motorcycleSkillButtonMobilePanel = _003C_003E4__this;
			BehaviorButton result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CbehaviorButton_003E5__2 = new BehaviorButton();
					UniTask val = _003CbehaviorButton_003E5__2.NewByRootActorAsync(rootActor, inputActionType);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewBehaviorButton_003Ed__24>(ref val2, ref this);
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
				motorcycleSkillButtonMobilePanel.BehaviorButtonMap[inputActionType] = _003CbehaviorButton_003E5__2;
				result = _003CbehaviorButton_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbehaviorButton_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbehaviorButton_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleSkillButtonMobilePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleSkillButtonMobilePanel motorcycleSkillButtonMobilePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						motorcycleSkillButtonMobilePanel.NewAllBattleSkillItems(),
						motorcycleSkillButtonMobilePanel.NewAllBehaviorButton()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				motorcycleSkillButtonMobilePanel.BaseVisible = BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.MotorcycleMobileSkillButton);
				BattleUiModel.Instance.ChildViewData.AddCallback(EBattleUiChild.MotorcycleMobileSkillButton, motorcycleSkillButtonMobilePanel.OnSkillButtonVisibleChanged);
				motorcycleSkillButtonMobilePanel.RefreshAllBattleSkillItems();
				motorcycleSkillButtonMobilePanel.RefreshAllBehaviorButton();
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

	private const int MOBILE_INDEX_EXPLORE_ITEM = 3;

	private readonly List<BattleSkillItem> BattleSkillItemList = new List<BattleSkillItem>();

	private readonly Dictionary<EBehaviorType, BehaviorButton> BehaviorButtonMap = new Dictionary<EBehaviorType, BehaviorButton>();

	[StaticVariableRuleIgnore]
	private static readonly Stat RefreshAllBattleSkillItemObject = Stat.Create("[SkillButton]RefreshAllBattleSkillItem", "", "");

	private bool BaseVisible;

	private int InnerVisibleState = 1;

	private bool DataDirty;

	protected bool CurActive;

	protected bool CurRenderable;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		BattleSkillItemList.Clear();
		BehaviorButtonMap.Clear();
		BattleUiModel.Instance.ChildViewData.RemoveCallback(EBattleUiChild.MotorcycleMobileSkillButton, OnSkillButtonVisibleChanged);
	}

	protected override void OnAfterShow()
	{
		AddEvents();
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshEnable(bForce: true);
		}
		foreach (BehaviorButton value in BehaviorButtonMap.Values)
		{
			value.UpdateAlpha();
		}
		DataDirty = true;
	}

	protected override void OnBeforeHide()
	{
		RemoveEvents();
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			if (battleSkillItem.IsShowOrShowing)
			{
				battleSkillItem.TryReleaseButton();
			}
		}
	}

	protected override void OnBeforeShow()
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshSkillCoolDownOnShow();
		}
	}

	public void Tick(float delta)
	{
		if (!IsShowOrShowing)
		{
			return;
		}
		if (DataDirty)
		{
			DataDirty = false;
			RefreshAllBattleSkillItems();
			RefreshAllBehaviorButton();
		}
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.Tick(delta);
		}
	}

	private void RefreshAllBattleSkillItems()
	{
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		IList<int> motorPadButtonTypeList = instance.GetMotorPadButtonTypeList();
		for (int i = 0; i < BattleSkillItemList.Count; i++)
		{
			int num = ((motorPadButtonTypeList.Count > i) ? motorPadButtonTypeList[i] : 0);
			BattleSkillItem battleSkillItem = BattleSkillItemList[i];
			SkillButtonData skillButtonDataByButton = instance.GetSkillButtonDataByButton((ESkillButtonType)num);
			if (skillButtonDataByButton == null)
			{
				battleSkillItem.Deactivate();
				continue;
			}
			if (num == 0)
			{
				battleSkillItem.Deactivate();
				continue;
			}
			if (num < 0)
			{
				battleSkillItem.Deactivate();
				continue;
			}
			skillButtonDataByButton.GetSkillId();
			battleSkillItem.Refresh(skillButtonDataByButton);
		}
	}

	private void DeactivateAllBattleSkillItems()
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.Deactivate();
		}
	}

	[AsyncStateMachine(typeof(_003CNewAllBattleSkillItems_003Ed__19))]
	public UniTask NewAllBattleSkillItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllBattleSkillItems_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllBattleSkillItems_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewBattleSkillItem_003Ed__20))]
	private UniTask<BattleSkillItem> NewBattleSkillItem(AActor rootActor, int inputIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBattleSkillItem_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BattleSkillItem>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.inputIndex = inputIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBattleSkillItem_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private BattleSkillItem GetBattleSkillItem(int inputIndex)
	{
		return BattleSkillItemList[inputIndex];
	}

	public BattleSkillItem? GetBattleSkillItemByButtonType(ESkillButtonType buttonType)
	{
		int motorPadSkillButtonIndexByButton = SkillButtonUiModel.Instance.GetMotorPadSkillButtonIndexByButton((int)buttonType);
		if (motorPadSkillButtonIndexByButton < 0)
		{
			return null;
		}
		return GetBattleSkillItem(motorPadSkillButtonIndexByButton);
	}

	[AsyncStateMachine(typeof(_003CNewAllBehaviorButton_003Ed__23))]
	private UniTask NewAllBehaviorButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllBehaviorButton_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllBehaviorButton_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewBehaviorButton_003Ed__24))]
	private UniTask<BehaviorButton> NewBehaviorButton(AActor rootActor, EBehaviorType inputActionType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBehaviorButton_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BehaviorButton>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.inputActionType = inputActionType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBehaviorButton_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAllBehaviorButton()
	{
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		foreach (BehaviorButton value in BehaviorButtonMap.Values)
		{
			BehaviorButtonData behaviorButtonDataByButton = instance.GetBehaviorButtonDataByButton(value.BehaviorType);
			if (behaviorButtonDataByButton != null)
			{
				value.Refresh(behaviorButtonDataByButton);
			}
		}
	}

	private BehaviorButton? GetBehaviorButton(EBehaviorType inputActionType)
	{
		return BehaviorButtonMap.GetValueOrDefault(inputActionType);
	}

	protected void AddEvents()
	{
		EventSystem.Instance.Add<bool>(EEventName.OnUiScreenRootVisibleChange, OnSetUiVisible);
		EventSystem.Instance.Add<ESkillButtonRefreshReason>(EEventName.OnSkillButtonDataRefresh, OnSkillButtonDataRefresh);
		EventSystem.Instance.Add(EEventName.OnSkillButtonDataClear, (Action)OnSkillButtonDataClear);
		EventSystem.Instance.Add(EEventName.OnMotorPadSkillButtonIndexRefresh, (Action)OnSkillButtonIndexRefresh);
		EventSystem.Instance.Add<ESkillButtonType, int>(EEventName.OnSkillButtonEnableRefresh, OnSkillButtonEnableRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonVisibleRefresh, OnSkillButtonVisibleRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonDynamicEffectRefresh, OnSkillButtonDynamicEffectRefresh);
		EventSystem.Instance.Add<ESkillButtonType, int, int>(EEventName.OnSkillButtonCustomRefresh, OnSkillButtonCustomRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonSkillIdRefresh, OnSkillButtonSkillIdRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonAttributeRefresh, OnSkillButtonAttributeRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonIconPathRefresh, OnSkillButtonIconPathRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonCdRefresh, OnSkillButtonCdRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonLongPressRefresh, OnSkillButtonLongPressRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonExtraEffectRefresh, OnSkillButtonExtraEffectRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonEnableRefresh, OnBehaviorButtonEnableRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonVisibleRefresh, OnBehaviorButtonVisibleRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonSkillIdRefresh, OnBehaviorButtonSkillIdRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonIconPathRefresh, OnBehaviorButtonIconPathRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonDynamicEffectRefresh, OnBehaviorButtonDynamicEffectRefresh);
		EventSystem.Instance.Add<int>(EEventName.PauseGame, OnPauseGame);
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Add<bool>(EEventName.CharSkillCdPauseStateChanged, OnCharSkillCdPauseStateChanged);
	}

	protected void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnUiScreenRootVisibleChange, (Delegate)new Action<bool>(OnSetUiVisible));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDataRefresh, (Delegate)new Action<ESkillButtonRefreshReason>(OnSkillButtonDataRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDataClear, (Action)OnSkillButtonDataClear);
		EventSystem.Instance.Remove(EEventName.OnMotorPadSkillButtonIndexRefresh, (Action)OnSkillButtonIndexRefresh);
		EventSystem.Instance.Remove(EEventName.OnSkillButtonEnableRefresh, (Delegate)new Action<ESkillButtonType, int>(OnSkillButtonEnableRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonVisibleRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonVisibleRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDynamicEffectRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonDynamicEffectRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCustomRefresh, (Delegate)new Action<ESkillButtonType, int, int>(OnSkillButtonCustomRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonSkillIdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonSkillIdRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonAttributeRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonAttributeRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonIconPathRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonIconPathRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonCdRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonLongPressRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonLongPressRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonExtraEffectRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonExtraEffectRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonEnableRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonEnableRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonVisibleRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonVisibleRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonSkillIdRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonSkillIdRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonIconPathRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonIconPathRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonDynamicEffectRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonDynamicEffectRefresh));
		EventSystem.Instance.Remove(EEventName.PauseGame, (Delegate)new Action<int>(OnPauseGame));
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Remove(EEventName.CharSkillCdPauseStateChanged, (Delegate)new Action<bool>(OnCharSkillCdPauseStateChanged));
	}

	private void OnSetUiVisible(bool bVisible)
	{
		if (!bVisible)
		{
			return;
		}
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshEnable(bForce: true);
		}
	}

	private void OnSkillButtonDataRefresh(ESkillButtonRefreshReason refreshReason)
	{
		if (refreshReason != ESkillButtonRefreshReason.GamepadRefreshAimState && refreshReason != ESkillButtonRefreshReason.GamepadRefreshKeyAction)
		{
			DataDirty = true;
		}
	}

	private void OnSkillButtonDataClear()
	{
		DeactivateAllBattleSkillItems();
	}

	private void OnSkillButtonIndexRefresh()
	{
		if (BattleUiModel.Instance.MotorcycleData.IsDriving)
		{
			DataDirty = true;
		}
	}

	private void OnSkillButtonEnableRefresh(ESkillButtonType buttonType, int extendCoolDown)
	{
		BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(buttonType);
		if (battleSkillItemByButtonType != null && battleSkillItemByButtonType.GetSkillButtonData() != null)
		{
			battleSkillItemByButtonType.RefreshEnable();
		}
	}

	private void OnSkillButtonVisibleRefresh(ESkillButtonType buttonType)
	{
		BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(buttonType);
		if (battleSkillItemByButtonType != null && battleSkillItemByButtonType.GetSkillButtonData() != null)
		{
			battleSkillItemByButtonType.RefreshVisible();
			battleSkillItemByButtonType.RefreshKey();
		}
	}

	private void OnSkillButtonDynamicEffectRefresh(ESkillButtonType buttonType)
	{
		BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(buttonType);
		if (battleSkillItemByButtonType != null && battleSkillItemByButtonType.GetSkillButtonData() != null)
		{
			battleSkillItemByButtonType.RefreshDynamicEffect();
		}
	}

	private void OnSkillButtonCustomRefresh(ESkillButtonType buttonType, int from, int param)
	{
		BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(buttonType);
		if (battleSkillItemByButtonType?.GetSkillButtonData() != null)
		{
			battleSkillItemByButtonType.RefreshCustomHdData(from, param);
		}
	}

	private void OnSkillButtonSkillIdRefresh(ESkillButtonType actionType)
	{
		SkillButtonData skillButtonDataByButton = SkillButtonUiModel.Instance.GetSkillButtonDataByButton(actionType);
		if (skillButtonDataByButton != null)
		{
			BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(actionType);
			if (battleSkillItemByButtonType != null)
			{
				skillButtonDataByButton.GetSkillId();
				battleSkillItemByButtonType.Refresh(skillButtonDataByButton);
			}
		}
	}

	private void OnSkillButtonAttributeRefresh(ESkillButtonType buttonType)
	{
		GetBattleSkillItemByButtonType(buttonType)?.RefreshAttribute();
	}

	private void OnSkillButtonIconPathRefresh(ESkillButtonType buttonType)
	{
		BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(buttonType);
		if (battleSkillItemByButtonType != null)
		{
			battleSkillItemByButtonType.RefreshSkillIcon();
			battleSkillItemByButtonType.RefreshSkillName();
		}
	}

	private void OnSkillButtonCdRefresh(ESkillButtonType buttonType)
	{
		GetBattleSkillItemByButtonType(buttonType)?.RefreshSkillCoolDown();
	}

	private void OnSkillButtonLongPressRefresh(ESkillButtonType buttonType)
	{
		BattleSkillItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(buttonType);
		if (battleSkillItemByButtonType != null)
		{
			battleSkillItemByButtonType.RefreshSkillButtonLongPress();
			battleSkillItemByButtonType.RefreshConfigLongPress();
		}
	}

	private void OnSkillButtonExtraEffectRefresh(ESkillButtonType buttonType)
	{
		GetBattleSkillItemByButtonType(buttonType)?.RefreshExtraEffect();
	}

	private void OnBehaviorButtonEnableRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshEnable(bForce: false);
	}

	private void OnBehaviorButtonVisibleRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshVisible();
	}

	private void OnBehaviorButtonSkillIdRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshAll();
	}

	private void OnBehaviorButtonIconPathRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshSkillIcon();
	}

	private void OnBehaviorButtonDynamicEffectRefresh(EBehaviorType buttonType)
	{
		GetBehaviorButton(buttonType)?.RefreshDynamicEffect();
	}

	private void OnPauseGame(int flag)
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.PauseGame(flag);
		}
	}

	private void OnChangedTimeScale()
	{
		foreach (BattleSkillItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshTimeDilation();
		}
	}

	private void OnCharSkillCdPauseStateChanged(bool _)
	{
		OnChangedTimeScale();
	}

	private void OnSkillButtonVisibleChanged()
	{
		bool visible = GetVisible();
		BaseVisible = BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.MotorcycleMobileSkillButton);
		CheckVisibleChange(visible);
	}

	public override void SetActive(bool visibility)
	{
		if (GetVisible() != visibility)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "战斗子界面不要直接调用SetActive, 请调用SetVisible", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CurActive = visibility;
		base.SetActive(visibility);
	}

	protected void SetActiveOrRenderable(bool visibility)
	{
		if (!CurActive)
		{
			if (visibility)
			{
				SetActive(visibility: true);
				SetRenderable(visibility: true);
			}
		}
		else
		{
			SetRenderable(visibility);
		}
	}

	protected void SetRenderable(bool visibility)
	{
		if (RootItem == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ComponentName", GetType().Name);
			buffer[1] = ("ComponentId", ComponentId);
			instance.Warn((ELogModule)35, (ELogAuthor)17, "SetRenderable时RootItem为空", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			CurRenderable = visibility;
			ULGUIBPLibrary.SetUIRenderable(RootItem, visibility);
		}
	}

	public void SetVisible(int visibleReason, bool bVisible)
	{
		bool visible = GetVisible();
		SetVisibleInner(visibleReason, bVisible);
		CheckVisibleChange(visible);
	}

	private void SetVisibleInner(int visibleReason, bool bVisible)
	{
		InnerVisibleState = VisibleStateUtil.SetVisible(InnerVisibleState, bVisible, visibleReason);
	}

	public bool GetVisible()
	{
		if (BaseVisible)
		{
			return InnerVisibleState == 0;
		}
		return false;
	}

	private void CheckVisibleChange(bool oldVisible)
	{
		bool visible = GetVisible();
		if (oldVisible != visible)
		{
			SetActiveOrRenderable(visible);
		}
	}
}
