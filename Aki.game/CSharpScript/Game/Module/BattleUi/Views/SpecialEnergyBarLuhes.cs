using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLuhes : SpecialEnergyBarBase
{
	private enum EState
	{
		Normal,
		Advance
	}

	private enum EChildType
	{
		SlotBarItem,
		PnlState1,
		PnlState2,
		PnlState3,
		Point1,
		AniDefA,
		AniC2A,
		AniA2B,
		AniB2C,
		MaxCount
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLuhes _003C_003E4__this;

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
			SpecialEnergyBarLuhes specialEnergyBarLuhes = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarLuhes.BarSlot = new SpecialEnergyBarLuhesSlot();
					specialEnergyBarLuhes.BarSlot.InitData(specialEnergyBarLuhes.RoleData, specialEnergyBarLuhes.Config);
					specialEnergyBarLuhes.BarSlot.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarLuhes.BarSlot.InitByActorAsync(((UActorComponent)specialEnergyBarLuhes.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__11>(ref val2, ref this);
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

		public SpecialEnergyBarLuhes _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarLuhes specialEnergyBarLuhes = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarLuhes.InitBarItem();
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

	private const int ADV_BAR_ID = 151002;

	private SpecialEnergyBarLuhesSlot? BarSlot;

	private EState CurState;

	private readonly List<SpecialEnergyBarInfo> ConfigList = new List<SpecialEnergyBarInfo>();

	private bool EnteredC;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>();
		for (int i = 0; i < 9; i++)
		{
			ComponentRegisterInfos.Add((i, typeof(UUIItem)));
		}
	}

	protected override void OnInitData()
	{
		base.OnInitData();
		ConfigList.Add(Config);
		ConfigList.Add(BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(151002));
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1LuhesiMd10011.状态.超级强化状态"], OnStateChanged);
		ListenForTagCountChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1LuhesiMd10011.技能.强化E使用次数"], OnAdvanceCountChanged);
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

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__11))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(5);
		InitTweenAnim(6);
		InitTweenAnim(7);
		InitTweenAnim(8);
	}

	protected override void OnBeforeShow()
	{
		EnteredC = false;
		RefreshState();
		UpdatePoint(TagComponent?.GetTagCount(GameplayTagDefine.EGameplayTagId["角色.R2T1LuhesiMd10011.技能.强化E使用次数"]) ?? 0, isStart: true);
	}

	protected override void ClearAllTweenAnim()
	{
		TweenAnimPlayer?.Clear(stopAll: true);
		base.ClearAllTweenAnim();
	}

	private void OnStateChanged(int tagId, bool tagExist)
	{
		RefreshState();
	}

	private void OnAdvanceCountChanged(int count, int tagId, int exactTagId, int oldCount)
	{
		UpdatePoint(count);
	}

	private void SwitchKeyItem()
	{
		BarSlot?.SwitchKeyItem((CurState == EState.Normal) ? ConfigList[0] : ConfigList[1]);
		BarSlot?.SetBarState(CurState == EState.Advance);
	}

	private void RefreshState()
	{
		CurState = (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1LuhesiMd10011.状态.超级强化状态"]) ? EState.Advance : EState.Normal);
		SwitchKeyItem();
	}

	private void UpdatePoint(int point, bool isStart = false)
	{
		switch (point)
		{
		case 0:
			EnteredC = false;
			TweenAnimPlayer?.PlayTweenAnim(isStart ? 5 : 6);
			return;
		case 1:
			EnteredC = false;
			TweenAnimPlayer?.PlayTweenAnim(7);
			return;
		}
		if (!EnteredC)
		{
			EnteredC = true;
			TweenAnimPlayer?.PlayTweenAnim(8);
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarSlot?.Tick(delta);
	}
}
