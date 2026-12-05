using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarBuLing : SpecialEnergyBarBase
{
	private enum EChildType
	{
		SlotItem,
		StateNoneItem,
		StateRightItem,
		StateLeftItem,
		StateAllItem,
		LeftBottomItem,
		RightBottomItem,
		AniLeftIn,
		AniRightIn,
		AniAllIn,
		AniAllOut,
		AniLeftOut,
		AniRightOut
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarBuLing _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarBuLing specialEnergyBarBuLing = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarBuLing.BarItem = new SpecialEnergyBarBuLingSlot();
					specialEnergyBarBuLing.BarItem.InitData(specialEnergyBarBuLing.RoleData, specialEnergyBarBuLing.Config);
					specialEnergyBarBuLing.BarItem.ForceEffectBasePercent = 0.41463414f;
					specialEnergyBarBuLing.BarItem.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarBuLing.BarItem.InitByActorAsync(((UActorComponent)specialEnergyBarBuLing.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__14>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarBuLing _003C_003E4__this;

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
			SpecialEnergyBarBuLing specialEnergyBarBuLing = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarBuLing.InitBarItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
	private static readonly int TagLeft = GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.阴阳鱼.阳侧"];

	[StaticVariableRuleIgnore]
	private static readonly int TagRight = GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.阴阳鱼.阴侧"];

	[StaticVariableRuleIgnore]
	private static readonly int TagAll = GameplayTagDefine.EGameplayTagId["角色.BulingMd10011.阴阳鱼.嵌合中"];

	private const float EFFECT_BASE_PERCENT = 0.41463414f;

	private bool HasTagLeft;

	private bool HasTagRight;

	private bool HasTagAll;

	private int State;

	private int LastAni = -1;

	private SpecialEnergyBarBuLingSlot? BarItem;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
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
		ListenForTagAddOrRemoveChanged(TagLeft, OnTagLeftChanged);
		ListenForTagAddOrRemoveChanged(TagRight, OnTagRightChanged);
		ListenForTagAddOrRemoveChanged(TagAll, OnTagAllChanged);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__14))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTagLeftChanged(int tagId, bool tagExist)
	{
		HasTagLeft = tagExist;
		RefreshState();
	}

	private void OnTagRightChanged(int tagId, bool tagExist)
	{
		HasTagRight = tagExist;
		RefreshState();
	}

	private void OnTagAllChanged(int tagId, bool tagExist)
	{
		HasTagAll = tagExist;
		RefreshState();
	}

	protected override void OnStart()
	{
		InitTweenAnim(7);
		InitTweenAnim(9);
		InitTweenAnim(8);
		InitTweenAnim(10);
		InitTweenAnim(11);
		InitTweenAnim(12);
		HasTagLeft = TagComponent?.HasTag(TagLeft) ?? false;
		HasTagRight = TagComponent?.HasTag(TagRight) ?? false;
		HasTagAll = TagComponent?.HasTag(TagAll) ?? false;
		RefreshState(isStart: true);
	}

	private void RefreshState(bool isStart = false)
	{
		BarItem.SetState(HasTagLeft || HasTagAll, HasTagRight || HasTagAll);
		int num = 0;
		if (HasTagAll)
		{
			num = 3;
		}
		else if (HasTagLeft)
		{
			num = 1;
		}
		else if (HasTagRight)
		{
			num = 2;
		}
		if (num == State && !isStart)
		{
			return;
		}
		int state = State;
		State = num;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(State == 0);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(State == 1);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(State == 2);
		}
		UUIItem? item4 = GetItem(4);
		if (item4 != null)
		{
			item4.SetUIActive(State == 3);
		}
		UUIItem? item5 = GetItem(5);
		if (item5 != null)
		{
			item5.SetUIActive(HasTagLeft || HasTagAll);
		}
		UUIItem? item6 = GetItem(6);
		if (item6 != null)
		{
			item6.SetUIActive(HasTagRight || HasTagAll);
		}
		if (isStart)
		{
			return;
		}
		if (State == 0)
		{
			switch (state)
			{
			case 3:
				PlayTweenAnimOnly(10);
				break;
			case 1:
				PlayTweenAnimOnly(11);
				break;
			case 2:
				PlayTweenAnimOnly(12);
				break;
			}
		}
		else if (State == 3)
		{
			PlayTweenAnimOnly(9);
		}
		else if (State == 1)
		{
			if (state == 0)
			{
				PlayTweenAnimOnly(7);
			}
		}
		else if (State == 2 && state == 0)
		{
			PlayTweenAnimOnly(8);
		}
	}

	protected void PlayTweenAnimOnly(int componentType)
	{
		if (LastAni >= 0)
		{
			StopTweenAnim(LastAni);
		}
		LastAni = componentType;
		PlayTweenAnim(componentType);
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItem?.Tick(delta);
	}
}
