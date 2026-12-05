using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarQiuYuan : SpecialEnergyBarBase
{
	private enum EChildType
	{
		SlotItem,
		BarTexture,
		StateItem1,
		StateItem2,
		StateItem3,
		AniStateIn1,
		AniStateOut1,
		AniStateIn2,
		AniStateOut2,
		AniStateIn3,
		AniStateOut3,
		AniBarIn,
		AniBarOut
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarQiuYuan _003C_003E4__this;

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
			SpecialEnergyBarQiuYuan specialEnergyBarQiuYuan = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarQiuYuan.BarItem = new SpecialEnergyBarSlot();
					specialEnergyBarQiuYuan.BarItem.InitData(specialEnergyBarQiuYuan.RoleData, specialEnergyBarQiuYuan.Config);
					specialEnergyBarQiuYuan.BarItem.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarQiuYuan.BarItem.InitByActorAsync(((UActorComponent)specialEnergyBarQiuYuan.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__12>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarQiuYuan _003C_003E4__this;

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
			SpecialEnergyBarQiuYuan specialEnergyBarQiuYuan = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarQiuYuan.InitBarItem();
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
	private static readonly int CountDownTag = GameplayTagDefine.EGameplayTagId["角色.R2T1Qiuyuan01Md10011.特殊机制.心眼展开"];

	private int StateCount;

	private SpecialEnergyBarSlot? BarItem;

	private UUITexture? BarTexture;

	private float BarPercent;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private bool CountDownState;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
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
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		base.OnInitData();
		ListenForTagAddOrRemoveChanged(CountDownTag, OnCountDownTagChanged);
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

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__12))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(5);
		InitTweenAnim(6);
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
		InitTweenAnim(11);
		InitTweenAnim(12);
		BarTexture = GetTexture(1);
		RefreshBarPercent(isStart: true);
		SetCountDownState(TagComponent.HasTag(CountDownTag), isStart: true);
		SetCountDownBarPercent(0f, isStart: true);
	}

	private void OnCountDownTagChanged(int tagId, bool tagExist)
	{
		SetCountDownState(tagExist);
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	protected void RefreshBarPercent(bool isStart = false)
	{
		int tagCount = (int)Math.Floor(PercentMachine.GetCurPercent() * 3f);
		RefreshStateCount(tagCount, isStart);
	}

	private void RefreshStateCount(int tagCount, bool isStart = false)
	{
		if (tagCount == StateCount && !isStart)
		{
			return;
		}
		int stateCount = StateCount;
		StateCount = tagCount;
		if (stateCount > StateCount)
		{
			for (int i = StateCount; i < stateCount; i++)
			{
				StopTweenAnim(5 + i * 2);
				PlayTweenAnim(6 + i * 2);
			}
		}
		else
		{
			for (int j = stateCount; j < StateCount; j++)
			{
				StopTweenAnim(6 + j * 2);
				PlayTweenAnim(5 + j * 2);
			}
		}
	}

	private void SetCountDownState(bool state, bool isStart = false)
	{
		if (CountDownState != state || isStart)
		{
			CountDownState = state;
		}
	}

	private void SetCountDownBarPercent(float percent = 0f, bool isStart = false)
	{
		if (isStart)
		{
			BarPercent = percent;
			BarTexture.SetFillAmount(percent);
		}
		else if (BarPercent != percent)
		{
			BarTexture.SetFillAmount(percent);
			if (percent <= 0f && BarPercent > 0f)
			{
				StopTweenAnim(11);
				PlayTweenAnim(12);
			}
			else if (percent > 0f && BarPercent <= 0f)
			{
				StopTweenAnim(12);
				PlayTweenAnim(11);
			}
			BarPercent = percent;
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItem?.Tick(delta);
		if (!CountDownState)
		{
			SetCountDownBarPercent();
			return;
		}
		if (Buff == null || BuffComponent?.GetBuffByHandle(BuffHandle) == null)
		{
			RefreshBuff();
		}
		if (Buff != null)
		{
			SetCountDownBarPercent(Buff.GetRemainDuration() / Buff.Duration);
		}
	}

	private void RefreshBuff()
	{
		SpecialEnergyBarInfo? config = Config;
		if (config != null)
		{
			_ = config.BuffId;
			if (true)
			{
				Buff = BuffComponent?.GetBuffById(Config.BuffId);
				BuffHandle = Buff?.Handle ?? 0;
				return;
			}
		}
		Buff = null;
		BuffHandle = 0;
	}
}
