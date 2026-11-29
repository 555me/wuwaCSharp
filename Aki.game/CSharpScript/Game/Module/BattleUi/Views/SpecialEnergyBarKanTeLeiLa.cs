using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarKanTeLeiLa : SpecialEnergyBarBase
{
	private enum EChildType
	{
		PointA1Item,
		PointA2Item,
		PointA3Item,
		PointB1Item,
		PointB2Item,
		PointB3Item,
		NormalItem,
		DrownItem,
		PinkItem,
		ColorfulItem,
		SlotBarItemNormal,
		SlotBarItemPink,
		SlotBarItemColorful,
		AnimDrownIn,
		AnimDrownOut,
		AnimColorfulIn,
		AnimColorfulOut,
		AnimBurst,
		AnimWarning,
		AnimCoreIn,
		AnimPoint1,
		AnimPoint2,
		AnimPoint3,
		ExtraItem,
		AnimPreColorful
	}

	private enum EState
	{
		Normal,
		Pink,
		Colorful
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarKanTeLeiLa _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarKanTeLeiLa specialEnergyBarKanTeLeiLa = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					specialEnergyBarKanTeLeiLa.BarItemNormal = new SpecialEnergyBarKanTeLeiLaSlot();
					specialEnergyBarKanTeLeiLa.BarItemNormal.InitData(specialEnergyBarKanTeLeiLa.RoleData, specialEnergyBarKanTeLeiLa.NormalConfig);
					specialEnergyBarKanTeLeiLa.BarItemNormal.FullEffectForceDisable = true;
					specialEnergyBarKanTeLeiLa.BarItemNormal.ForceHideBottomLine = true;
					val2 = specialEnergyBarKanTeLeiLa.BarItemNormal.InitByActorAsync(((UActorComponent)specialEnergyBarKanTeLeiLa.GetItem(10)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_00c4;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0163;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0163:
					val.GetResult();
					specialEnergyBarKanTeLeiLa.BarItemColorful = new SpecialEnergyBarKanTeLeiLaSlot();
					specialEnergyBarKanTeLeiLa.BarItemColorful.InitData(specialEnergyBarKanTeLeiLa.RoleData, specialEnergyBarKanTeLeiLa.ColorfulConfig);
					specialEnergyBarKanTeLeiLa.BarItemColorful.ForceHideBottomLine = true;
					val2 = specialEnergyBarKanTeLeiLa.BarItemColorful.InitByActorAsync(((UActorComponent)specialEnergyBarKanTeLeiLa.GetItem(12)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__27>(ref val, ref this);
						return;
					}
					break;
					IL_00c4:
					val.GetResult();
					specialEnergyBarKanTeLeiLa.BarItemPink = new SpecialEnergyBarKanTeLeiLaSlot();
					specialEnergyBarKanTeLeiLa.BarItemPink.InitData(specialEnergyBarKanTeLeiLa.RoleData, specialEnergyBarKanTeLeiLa.PinkConfig);
					specialEnergyBarKanTeLeiLa.BarItemPink.ForceHideBottomLine = true;
					val2 = specialEnergyBarKanTeLeiLa.BarItemPink.InitByActorAsync(((UActorComponent)specialEnergyBarKanTeLeiLa.GetItem(11)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_0163;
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
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarKanTeLeiLa _003C_003E4__this;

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
			SpecialEnergyBarKanTeLeiLa specialEnergyBarKanTeLeiLa = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarKanTeLeiLa.InitBarItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val2, ref this);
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

	private const int NORMAL_CONFIG_ID = 160701;

	private const int PINK_CONFIG_ID = 160702;

	private const int COLORFUL_CONFIG_ID = 160703;

	private const int POINT_NUM = 3;

	private SpecialEnergyBarInfo? NormalConfig;

	private SpecialEnergyBarInfo? PinkConfig;

	private SpecialEnergyBarInfo? ColorfulConfig;

	private SpecialEnergyBarKanTeLeiLaSlot? BarItemNormal;

	private SpecialEnergyBarKanTeLeiLaSlot? BarItemPink;

	private SpecialEnergyBarKanTeLeiLaSlot? BarItemColorful;

	private readonly List<UUIItem> PointItemsA = new List<UUIItem>();

	private readonly List<UUIItem> PointItemsB = new List<UUIItem>();

	private float LastPointCount;

	private EState CurState;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private bool IsPlayWarnAnim;

	private bool IsInCd;

	private bool NeedRefreshState;

	protected override void OnRegisterComponent()
	{
		int num = 25;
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
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		NormalConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(160701);
		PinkConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(160702);
		ColorfulConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(160703);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1KanteleilaMd10011.状态标识.强化状态"], OnDrownTagChange);
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1KanteleilaMd10011.状态标识.普通状态"], OnFinisherTagChange);
	}

	private void OnDrownTagChange(int tagId, bool tagExist)
	{
		NeedRefreshState = true;
	}

	private void OnFinisherTagChange(int tagId, bool tagExist)
	{
		NeedRefreshState = true;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__26))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__27))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(13);
		InitTweenAnim(14);
		InitTweenAnim(15);
		InitTweenAnim(16);
		InitTweenAnim(17);
		InitTweenAnim(18);
		InitTweenAnim(19);
		InitTweenAnim(20);
		InitTweenAnim(21);
		InitTweenAnim(22);
		InitTweenAnim(24);
		PointItemsA.Add(GetItem(0));
		PointItemsA.Add(GetItem(1));
		PointItemsA.Add(GetItem(2));
		PointItemsB.Add(GetItem(3));
		PointItemsB.Add(GetItem(4));
		PointItemsB.Add(GetItem(5));
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
		RefreshState(isStart: true);
		RefreshPointItems(bForce: true);
	}

	protected override void ClearAllTweenAnim()
	{
		StopTweenAnim(18);
		base.ClearAllTweenAnim();
	}

	protected override void OnAttributeChanged()
	{
		RefreshPointItems();
	}

	protected override void OnMaxAttributeChanged()
	{
	}

	private void RefreshState(bool isStart = false)
	{
		bool flag = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1KanteleilaMd10011.状态标识.普通状态"]) ?? false;
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1KanteleilaMd10011.状态标识.强化状态"]))
		{
			if (flag)
			{
				SetState(EState.Pink, isStart);
			}
			else
			{
				SetState(EState.Colorful, isStart);
			}
		}
		else
		{
			SetState(EState.Normal, isStart);
		}
		if ((IsInCd != flag) | isStart)
		{
			IsInCd = flag;
			RefreshNormalEffect(isStart);
		}
	}

	private void RefreshNormalEffect(bool isStart = false)
	{
		bool flag = !IsInCd;
		if (isStart || CurState != EState.Normal)
		{
			UUIItem? item = GetItem(23);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			UUIItem? item2 = GetItem(23);
			if (item2 != null)
			{
				item2.SetAlpha((float)(flag ? 1 : 0));
			}
		}
		else if (flag)
		{
			PlayTweenAnim(24);
		}
	}

	private void SetState(EState state, bool isStart = false)
	{
		if (state == CurState && !isStart)
		{
			return;
		}
		EState curState = CurState;
		CurState = state;
		switch (CurState)
		{
		case EState.Normal:
		{
			if (!isStart)
			{
				StopTweenAnim(13);
				PlayTweenAnim(14);
				if (curState == EState.Colorful)
				{
					StopTweenAnim(15);
					PlayTweenAnim(16);
				}
				break;
			}
			UUIItem? item14 = GetItem(6);
			if (item14 != null)
			{
				item14.SetUIActive(true);
			}
			UUIItem? item15 = GetItem(7);
			if (item15 != null)
			{
				item15.SetUIActive(false);
			}
			break;
		}
		case EState.Pink:
		{
			UUIItem? item7 = GetItem(9);
			if (item7 != null)
			{
				item7.SetUIActive(false);
			}
			UUIItem? item8 = GetItem(8);
			if (item8 != null)
			{
				item8.SetUIActive(true);
			}
			UUIItem? item9 = GetItem(8);
			if (item9 != null)
			{
				item9.SetAlpha(1f);
			}
			if (!isStart)
			{
				if (curState == EState.Normal)
				{
					StopTweenAnim(14);
					PlayTweenAnim(13);
					UUIItem? item10 = GetItem(9);
					if (item10 != null)
					{
						item10.SetUIActive(false);
					}
					UUIItem? item11 = GetItem(8);
					if (item11 != null)
					{
						item11.SetUIActive(true);
					}
				}
				else
				{
					StopTweenAnim(15);
					PlayTweenAnim(16);
				}
			}
			else
			{
				UUIItem? item12 = GetItem(6);
				if (item12 != null)
				{
					item12.SetUIActive(false);
				}
				UUIItem? item13 = GetItem(7);
				if (item13 != null)
				{
					item13.SetUIActive(true);
				}
			}
			break;
		}
		case EState.Colorful:
		{
			if (!isStart)
			{
				if (curState == EState.Normal)
				{
					StopTweenAnim(14);
					PlayTweenAnim(13);
					UUIItem? item = GetItem(9);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					UUIItem? item2 = GetItem(8);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
				}
				StopTweenAnim(16);
				PlayTweenAnim(15);
				break;
			}
			UUIItem? item3 = GetItem(6);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(7);
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
			UUIItem? item5 = GetItem(9);
			if (item5 != null)
			{
				item5.SetUIActive(true);
			}
			UUIItem? item6 = GetItem(8);
			if (item6 != null)
			{
				item6.SetUIActive(false);
			}
			break;
		}
		}
		if (!isStart && (curState == EState.Colorful || CurState == EState.Colorful))
		{
			RefreshPointItems(bForce: true);
			if (CurState == EState.Colorful)
			{
				PlayTweenAnim(19);
			}
		}
	}

	private void RefreshPointItems(bool bForce = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		float currentValue = AttributeComponent.GetCurrentValue(AttributeId);
		if (!bForce && LastPointCount == currentValue)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			bool flag = currentValue > (float)i;
			bool flag2 = CurState == EState.Colorful && currentValue == 3f;
			PointItemsA[i].SetUIActive(flag && !flag2);
			PointItemsB[i].SetUIActive(flag & flag2);
			if (flag && LastPointCount <= (float)i)
			{
				PlayTweenAnim(20 + i);
			}
		}
		if (currentValue < LastPointCount)
		{
			PlayTweenAnim(17);
		}
		LastPointCount = currentValue;
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItemNormal?.Tick(delta);
		BarItemPink?.Tick(delta);
		BarItemColorful?.Tick(delta);
		if (NeedRefreshState)
		{
			RefreshState();
			NeedRefreshState = false;
		}
		if (CurState == EState.Normal)
		{
			PlayWarnAnim(bPlay: false);
			return;
		}
		if (Buff == null || BuffComponent?.GetBuffByHandle(BuffHandle) == null)
		{
			RefreshBuff();
		}
		if (Buff != null)
		{
			PlayWarnAnim(Buff.GetRemainDuration() < Config.ExtraFloatParams[0]);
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

	private void PlayWarnAnim(bool bPlay)
	{
		if (IsPlayWarnAnim == bPlay)
		{
			return;
		}
		IsPlayWarnAnim = bPlay;
		if (bPlay)
		{
			PlayTweenAnim(18);
			return;
		}
		StopTweenAnim(18);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
	}
}
