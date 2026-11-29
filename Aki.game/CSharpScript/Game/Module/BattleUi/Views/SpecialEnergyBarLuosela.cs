using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLuosela : SpecialEnergyBarBase
{
	private class EChildType
	{
		public const int SlotItem = 0;

		public const int PnlNor = 1;

		public const int PnlFull = 2;

		public const int PnlUltimate = 3;

		public const int Photo1 = 4;

		public const int Photo2 = 5;

		public const int Photo3 = 6;

		public const int AniState1 = 7;

		public const int AniState2 = 8;

		public const int AniState3 = 9;

		public const int AniState0 = 10;

		public const int AniDefault = 11;

		public const int MaxCount = 12;
	}

	private enum EState
	{
		StateA,
		StateB
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLuosela _003C_003E4__this;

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
			SpecialEnergyBarLuosela specialEnergyBarLuosela = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarLuosela.BarSlot = new SpecialEnergyBarLuoselaSlot();
					specialEnergyBarLuosela.BarSlot.InitData(specialEnergyBarLuosela.RoleData, specialEnergyBarLuosela.Config);
					specialEnergyBarLuosela.BarSlot.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarLuosela.BarSlot.InitByActorAsync(((UActorComponent)specialEnergyBarLuosela.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__10>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLuosela _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarLuosela specialEnergyBarLuosela = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask> { specialEnergyBarLuosela.InitBarItem() };
					for (int i = 4; i <= 6; i++)
					{
						SpecialEnergyBarLuoselaPoint specialEnergyBarLuoselaPoint = new SpecialEnergyBarLuoselaPoint();
						specialEnergyBarLuosela.PointList.Add(specialEnergyBarLuoselaPoint);
						specialEnergyBarLuoselaPoint.SkipDestroyActor = true;
						list.Add(specialEnergyBarLuoselaPoint.CreateByActorAsync(((UActorComponent)specialEnergyBarLuosela.GetItem(i)).GetOwner()));
					}
					for (int j = 1; j <= 3; j++)
					{
						specialEnergyBarLuosela.BgItems.Add(specialEnergyBarLuosela.GetItem(j));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private const int BTN_CONFIG = 110902;

	private SpecialEnergyBarLuoselaSlot? BarSlot;

	private readonly List<UUIItem> BgItems = new List<UUIItem>();

	private readonly List<SpecialEnergyBarLuoselaPoint> PointList = new List<SpecialEnergyBarLuoselaPoint>();

	private readonly List<SpecialEnergyBarInfo> ConfigList = new List<SpecialEnergyBarInfo>();

	private EState CurState;

	private int LastPoint;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>();
		for (int i = 0; i < 12; i++)
		{
			ComponentRegisterInfos.Add((i, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__10))]
	private UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1LuoselaMd10011.状态.强化状态"], OnStateChanged);
	}

	protected override void OnStart()
	{
		base.OnStart();
		ConfigList.Add(Config);
		ConfigList.Add(BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(110902));
		for (int i = 7; i <= 11; i++)
		{
			InitTweenAnim(i);
		}
		bool flag = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1LuoselaMd10011.状态.强化状态"]) ?? false;
		SetState(flag ? EState.StateB : EState.StateA);
	}

	private void OnStateChanged(int tagId, bool tagExist)
	{
		SetState(tagExist ? EState.StateB : EState.StateA);
	}

	private void SetState(EState state)
	{
		PointList.ForEach((SpecialEnergyBarLuoselaPoint logic) =>
		{
			logic.SetUlt(state == EState.StateB);
		});
		if (state == EState.StateA)
		{
			BarSlot?.SwitchKeyItem(ConfigList[0]);
		}
		else
		{
			BarSlot?.SwitchKeyItem(ConfigList[1]);
		}
		BarSlot?.SetSlotUlt(state == EState.StateB);
		BarSlot?.SwitchPointColor(enhanced: false);
		CurState = state;
		OnBarPercentChanged();
	}

	protected override void OnBarPercentChanged()
	{
		int num = 0;
		if (CurState == EState.StateA)
		{
			if (PercentMachine.GetCurPercent() >= 1f)
			{
				num = 1;
			}
		}
		else
		{
			num = 2;
		}
		for (int i = 0; i < BgItems.Count; i++)
		{
			BgItems[i].SetUIActive(num == i);
		}
		int num2 = -1;
		if (PercentMachine.GetCurPercent() >= 1f)
		{
			num2 = 2;
		}
		else if (PercentMachine.GetCurPercent() > 0.66f)
		{
			num2 = 1;
		}
		else if (PercentMachine.GetCurPercent() > 0.33f)
		{
			num2 = 0;
		}
		for (int j = 0; j < PointList.Count; j++)
		{
			PointList[j].SetVisible(j <= num2);
		}
		BarSlot?.SetSlotPoint(num2);
		int num3 = Math.Max(num2, 0);
		if (Math.Abs(LastPoint - num3) > 1)
		{
			PlayTweenAnim(11);
		}
		else if (LastPoint < num2)
		{
			PlayTweenAnim(num3 + 7);
		}
		else if (LastPoint > num2)
		{
			if (num2 == -1)
			{
				PlayTweenAnim(10);
			}
			else
			{
				PlayTweenAnim(num3 + 7);
			}
		}
		LastPoint = num2;
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarSlot?.Tick(delta);
	}

	protected override void OnBeforeDestroy()
	{
		BgItems.Clear();
		PointList.Clear();
		ConfigList.Clear();
		base.OnBeforeDestroy();
	}
}
