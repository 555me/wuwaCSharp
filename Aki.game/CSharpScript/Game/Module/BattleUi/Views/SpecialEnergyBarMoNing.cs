using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarMoNing : SpecialEnergyBarBase
{
	private enum EState
	{
		Red,
		Blue
	}

	private enum EChildType
	{
		SlotBarItem1,
		PnlBlue,
		PnlRed,
		PnlRedBg,
		PnlRedFullBg,
		AnimRedFull,
		AnimBlueDefault,
		AnimBlueFull,
		AnimBlueEmpty,
		AnimBlueToRed,
		AnimBlueToRedFull,
		SlotBarItem2,
		MaxCount
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem1_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarMoNing _003C_003E4__this;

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
			SpecialEnergyBarMoNing specialEnergyBarMoNing = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarMoNing.BarSlotRed = new SpecialEnergyBarMoNingSlot();
					specialEnergyBarMoNing.BarSlotRed.InitData(specialEnergyBarMoNing.RoleData, specialEnergyBarMoNing.Config);
					specialEnergyBarMoNing.BarSlotRed.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarMoNing.BarSlotRed.InitByActorAsync(((UActorComponent)specialEnergyBarMoNing.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem1_003Ed__11>(ref val2, ref this);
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
	private struct _003CInitBarItem2_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarMoNing _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarMoNing specialEnergyBarMoNing = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarMoNing.BarSlotBlue = new SpecialEnergyBarMoNingSlot();
					SpecialEnergyBarInfo specialEnergyBarInfo = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(120901);
					specialEnergyBarMoNing.BarSlotBlue.InitData(specialEnergyBarMoNing.RoleData, specialEnergyBarInfo);
					specialEnergyBarMoNing.BarSlotBlue.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarMoNing.BarSlotBlue.InitByActorAsync(((UActorComponent)specialEnergyBarMoNing.GetItem(11)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem2_003Ed__12>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarMoNing _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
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
			SpecialEnergyBarMoNing specialEnergyBarMoNing = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						specialEnergyBarMoNing.InitBarItem1(),
						specialEnergyBarMoNing.InitBarItem2()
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

	private const int DOMAIN_CONFIG = 120901;

	private SpecialEnergyBarMoNingSlot? BarSlotRed;

	private SpecialEnergyBarMoNingSlot? BarSlotBlue;

	private EState CurState;

	private float LastPercent = -1f;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>();
		for (int i = 0; i < 12; i++)
		{
			ComponentRegisterInfos.Add((i, typeof(UUIItem)));
		}
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1MoneMd10011.状态标识.清扫模式"], OnTagChanged);
	}

	private void OnTagChanged(int tagId, bool tagExist)
	{
		SetState(tagExist ? EState.Blue : EState.Red);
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

	[AsyncStateMachine(typeof(_003CInitBarItem1_003Ed__11))]
	protected UniTask InitBarItem1()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem1_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem1_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem2_003Ed__12))]
	protected UniTask InitBarItem2()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem2_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem2_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(5);
		InitTweenAnim(8);
		InitTweenAnim(10);
		InitTweenAnim(9);
		InitTweenAnim(6);
		InitTweenAnim(7);
		RefreshState(isStart: true);
		OnBarPercentChanged();
	}

	protected override void ClearAllTweenAnim()
	{
		TweenAnimPlayer?.Clear(stopAll: true);
		base.ClearAllTweenAnim();
	}

	protected override void OnBarPercentChanged()
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool flag = LastPercent >= 1f && curPercent < 1f;
		bool flag2 = LastPercent < 1f && curPercent >= 1f;
		int num = 0;
		if ((double)curPercent <= 1E-08)
		{
			num = -1;
		}
		else if ((double)curPercent >= 0.99999999)
		{
			num = 1;
		}
		if (CurState == EState.Blue)
		{
			if (flag)
			{
				PlayTweenAnim(8);
			}
			else if (flag2)
			{
				PlayTweenAnim(7);
			}
		}
		else
		{
			if (num != 1)
			{
				GetItem(3).SetUIActive(true);
			}
			GetItem(4).SetUIActive(num == 1);
			if (flag2)
			{
				PlayTweenAnim(5);
			}
		}
		LastPercent = curPercent;
	}

	private void RefreshState(bool isStart = false)
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1MoneMd10011.状态标识.清扫模式"]))
		{
			SetState(EState.Blue, isStart);
		}
		else
		{
			SetState(EState.Red, isStart);
		}
	}

	private void SetState(EState state, bool isStart = false)
	{
		if (state == CurState && !isStart)
		{
			return;
		}
		CurState = state;
		LastPercent = -1f;
		switch (CurState)
		{
		case EState.Red:
		{
			UUIItem? item3 = GetItem(1);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(2);
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
			PlayTweenAnim(9);
			break;
		}
		case EState.Blue:
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			PlayTweenAnim(6);
			break;
		}
		}
		GetItem(0).SetUIActive(state == EState.Red);
		GetItem(11).SetUIActive(state == EState.Blue);
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarSlotRed?.Tick(delta);
		BarSlotBlue?.Tick(delta);
	}
}
