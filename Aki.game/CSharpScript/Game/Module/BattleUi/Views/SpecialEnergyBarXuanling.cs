using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarXuanling : SpecialEnergyBarBase
{
	private enum EChildType
	{
		SlotBarItem,
		PnlWing,
		EmptyStart,
		EmptyClose,
		LogicAnimSoft,
		LogicAnimSoftSPZero,
		LogicAnimSoftSPHalf,
		LogicAnimSoftSPFull,
		LogicAnimHard,
		LogicAnimHardZero,
		LogicAnimHardHalf,
		LogicAnimHardFull
	}

	private enum ESwordState
	{
		HardSword,
		SoftSword
	}

	private enum ESpEnergyState
	{
		Zero,
		Half,
		Full
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarXuanling _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarXuanling specialEnergyBarXuanling = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarXuanling.BarItem = new SpecialEnergyBarXuanlingSlot();
					specialEnergyBarXuanling.BarItem.ForceHideBottomLine = false;
					specialEnergyBarXuanling.BarItem.InitData(specialEnergyBarXuanling.RoleData, specialEnergyBarXuanling.Config);
					UniTask val = specialEnergyBarXuanling.BarItem.InitByActorAsync(((UActorComponent)specialEnergyBarXuanling.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__13>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarXuanling _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarXuanling specialEnergyBarXuanling = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask> { specialEnergyBarXuanling.InitBarItem() });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly int SoftSwordTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1XuanlingMd10011.逻辑.副武器"];

	[StaticVariableRuleIgnore]
	private static readonly int EnergyEmptyTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1XuanlingMd10011.状态.满特殊能量1"];

	private const EAttributeType SpEnergyAttrId = (EAttributeType)64;

	private const EAttributeType SpEnergyMaxAttrId = (EAttributeType)63;

	private SpecialEnergyBarXuanlingSlot? BarItem;

	private bool IsEmpty;

	private ESwordState CurSwordState;

	private ESpEnergyState CurSpEnergyState;

	protected override void OnRegisterComponent()
	{
		int num = 12;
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
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__13))]
	private UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(SoftSwordTagId, OnSoftSwordTagChanged);
		ListenForTagAddOrRemoveChanged(EnergyEmptyTagId, OnEnergyEmptyTagChanged);
		ListenForAttributeChanged((EAttributeType)64, OnSpEnergyChanged);
	}

	protected override void RemoveEvents()
	{
		base.RemoveEvents();
		RemoveListenAttributeChanged((EAttributeType)64, OnSpEnergyChanged);
	}

	protected override void OnStart()
	{
		InitTweenAnim(2);
		InitTweenAnim(3);
		InitTweenAnim(4);
		InitTweenAnim(5);
		InitTweenAnim(6);
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
		InitTweenAnim(11);
		RefreshState(isStart: true);
		RefreshEmptyState(isStart: true);
		RefreshSpEnergyState(isStart: true);
	}

	private void OnSoftSwordTagChanged(int tagId, bool tagExist)
	{
		SetSwordState(tagExist ? ESwordState.SoftSword : ESwordState.HardSword);
	}

	private void OnEnergyEmptyTagChanged(int tagId, bool tagExist)
	{
		SetEmptyState(tagExist);
	}

	private void OnSpEnergyChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		SetSpEnergyState(CalcSpEnergyState(newValue));
	}

	private void RefreshState(bool isStart = false)
	{
		bool flag = TagComponent?.HasTag(SoftSwordTagId) ?? false;
		SetSwordState(flag ? ESwordState.SoftSword : ESwordState.HardSword, isStart);
	}

	private void RefreshEmptyState(bool isStart = false)
	{
		bool isEmpty = TagComponent?.HasTag(EnergyEmptyTagId) ?? false;
		SetEmptyState(isEmpty, isStart);
	}

	private void RefreshSpEnergyState(bool isStart = false)
	{
		float spEnergy = AttributeComponent?.GetCurrentValue((EAttributeType)64) ?? 0f;
		SetSpEnergyState(CalcSpEnergyState(spEnergy), isStart);
	}

	private ESpEnergyState CalcSpEnergyState(float spEnergy)
	{
		if (spEnergy <= 0f)
		{
			return ESpEnergyState.Zero;
		}
		float num = AttributeComponent?.GetCurrentValue((EAttributeType)63) ?? 0f;
		if (num > 0f && spEnergy >= num)
		{
			return ESpEnergyState.Full;
		}
		return ESpEnergyState.Half;
	}

	private void SetSwordState(ESwordState state, bool isStart = false)
	{
		if (CurSwordState != state || isStart)
		{
			CurSwordState = state;
			if (state == ESwordState.SoftSword)
			{
				StopTweenAnim(8);
				PlayTweenAnim(4);
			}
			else
			{
				StopTweenAnim(4);
				PlayTweenAnim(8);
			}
			SetSpEnergyState(CurSpEnergyState, isStart: true);
		}
	}

	private void SetEmptyState(bool isEmpty, bool isStart = false)
	{
		if (IsEmpty != isEmpty || isStart)
		{
			IsEmpty = isEmpty;
			if (isEmpty)
			{
				StopTweenAnim(3);
				PlayTweenAnim(2);
			}
			else
			{
				StopTweenAnim(2);
				PlayTweenAnim(3);
			}
		}
	}

	private void SetSpEnergyState(ESpEnergyState state, bool isStart = false)
	{
		if (CurSpEnergyState == state && !isStart)
		{
			return;
		}
		CurSpEnergyState = state;
		BarItem?.SetKeyActionBySpEnergy(state == ESpEnergyState.Full, isStart);
		if (CurSwordState == ESwordState.SoftSword)
		{
			switch (state)
			{
			case ESpEnergyState.Zero:
				StopTweenAnim(6);
				StopTweenAnim(7);
				PlayTweenAnim(5);
				break;
			case ESpEnergyState.Half:
				StopTweenAnim(5);
				StopTweenAnim(7);
				PlayTweenAnim(6);
				break;
			case ESpEnergyState.Full:
				StopTweenAnim(5);
				StopTweenAnim(6);
				PlayTweenAnim(7);
				break;
			}
		}
		else
		{
			switch (state)
			{
			case ESpEnergyState.Zero:
				StopTweenAnim(10);
				StopTweenAnim(11);
				PlayTweenAnim(9);
				break;
			case ESpEnergyState.Half:
				StopTweenAnim(9);
				StopTweenAnim(11);
				PlayTweenAnim(10);
				break;
			case ESpEnergyState.Full:
				StopTweenAnim(9);
				StopTweenAnim(10);
				PlayTweenAnim(11);
				break;
			}
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItem?.Tick(delta);
	}
}
