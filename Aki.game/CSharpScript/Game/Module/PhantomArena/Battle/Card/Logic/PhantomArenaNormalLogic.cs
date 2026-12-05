using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Card.Logic;

public class PhantomArenaNormalLogic : PhantomArenaCardLogic
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnRefreshEffect_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int curEffectCount;

		public PhantomArenaNormalLogic _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaNormalLogic phantomArenaNormalLogic = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				}
				CardEffectCountComponentData data = new CardEffectCountComponentData
				{
					EffectCount = curEffectCount,
					EffectCountMax = phantomArenaNormalLogic.Card.Data.MaxEffectCount,
					InFight = true
				};
				CardEffectCountComponent component = phantomArenaNormalLogic.Card.GetComponent<CardEffectCountComponent>(ECardItemComponent.CardEffectCountComponent);
				if (component != null)
				{
					UniTask val2 = component.RefreshEffect(data);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnRefreshEffect_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00aa;
				}
				goto end_IL_000e;
				IL_00aa:
				val.GetResult();
				end_IL_000e:;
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

	public PhantomArenaNormalLogic(PhantomArenaCard card, PhantomArenaBattleProxy viewProxy)
		: base(card, viewProxy)
	{
	}

	public override Tuple<bool, EPhantomCardSettingFailReason> CheckFunctionalSettingCondition(PhantomArenaCard oldCard)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (oldCard != null)
		{
			return Tuple.Create(item1: false, EPhantomCardSettingFailReason.ExistCard);
		}
		if (Card.Data.Index == -1)
		{
			int battleStatusValue = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)2);
			if (Card.Data.HasActiveSkill)
			{
				PhantomBattleSkill phantomBattleSkillConfig = PhantomArenaConfig.Instance.GetPhantomBattleSkillConfig(Card.Data.ActiveSkillId);
				int costConsume = phantomBattleSkillConfig.CostConsume;
				if (battleStatusValue - costConsume < 0)
				{
					return Tuple.Create(item1: false, EPhantomCardSettingFailReason.NotEnoughCost);
				}
			}
		}
		if (!Card.Data.CanUse)
		{
			return Tuple.Create(item1: false, EPhantomCardSettingFailReason.CardLock);
		}
		if (!Card.Data.HasActiveSkill)
		{
			return Tuple.Create(item1: false, EPhantomCardSettingFailReason.NotHasActiveSkill);
		}
		return Tuple.Create(item1: true, EPhantomCardSettingFailReason.None);
	}

	private Tuple<bool, EPhantomCardSettingFailReason> CheckCanSettingCardByEvolve(PhantomArenaCard oldCard)
	{
		if (Card.Data.Index == -1)
		{
			if (PhantomArenaBattleModel.Instance.OwnData.CanEvolveNum <= 0)
			{
				return Tuple.Create(item1: false, EPhantomCardSettingFailReason.EvolveNumLimit);
			}
			(bool, EPhantomCardSettingFailReason) tuple = oldCard.Data.IsOtherCardCanEvolve(Card.Data);
			if (!tuple.Item1)
			{
				return Tuple.Create(item1: false, tuple.Item2);
			}
		}
		return Tuple.Create(item1: true, EPhantomCardSettingFailReason.None);
	}

	private Tuple<bool, EPhantomCardSettingFailReason> CheckCanSettingCardBySetting()
	{
		if (Card.Data.Index == -1)
		{
			if (PhantomArenaBattleModel.Instance.OwnData.MonsterCardLength >= 4)
			{
				return Tuple.Create(item1: false, EPhantomCardSettingFailReason.SettingLimit);
			}
			if (Card.Data.ConfigCost == 3)
			{
				return Tuple.Create(item1: false, EPhantomCardSettingFailReason.CantDragMonsterByThreeCost);
			}
		}
		return Tuple.Create(item1: true, EPhantomCardSettingFailReason.None);
	}

	public override Tuple<bool, EPhantomCardSettingFailReason> CheckMonsterSettingCondition(PhantomArenaCard oldCard)
	{
		if (Card.Data.Index == -1)
		{
			int battleStatusValue = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)2);
			int useCost = Card.Data.UseCost;
			if (battleStatusValue - useCost < 0)
			{
				return Tuple.Create(item1: false, EPhantomCardSettingFailReason.NotEnoughCost);
			}
		}
		if (!Card.Data.CanUse)
		{
			return Tuple.Create(item1: false, EPhantomCardSettingFailReason.CardLock);
		}
		if (oldCard != null)
		{
			if (!PhantomArenaBattleModel.Instance.CanSetSlotIndex(oldCard.Data.Index))
			{
				return Tuple.Create(item1: false, EPhantomCardSettingFailReason.WaitBattleSlotIndex);
			}
			return CheckCanSettingCardByEvolve(oldCard);
		}
		if (!PhantomArenaBattleModel.Instance.CanSetSlotIndex(Card.Data.Index))
		{
			return Tuple.Create(item1: false, EPhantomCardSettingFailReason.WaitBattleSlotIndex);
		}
		return CheckCanSettingCardBySetting();
	}

	protected override Tuple<bool, EPhantomCardSettingFailReason> OnCheckRecycleSettingConditionFromHead()
	{
		if (Card.Data.UseCost == 0)
		{
			return Tuple.Create(item1: false, EPhantomCardSettingFailReason.CantDragToRecycle);
		}
		return Tuple.Create(item1: true, EPhantomCardSettingFailReason.None);
	}

	protected override Tuple<bool, EPhantomCardSettingFailReason> OnCheckRecycleSettingConditionFromFunctional()
	{
		if (Card.Data.UseCost == 0)
		{
			return Tuple.Create(item1: false, EPhantomCardSettingFailReason.CantDragToRecycle);
		}
		return Tuple.Create(item1: true, EPhantomCardSettingFailReason.None);
	}

	protected override void OnBeforeStart()
	{
		CardSkillComponent component = Card.GetComponent<CardSkillComponent>(ECardItemComponent.CardSkillComponent);
		if (component != null)
		{
			component.SkillBtnClick = SkillBtnClick;
		}
	}

	public override List<TCardComponentsRegisterInfoByResourceId> GetComponentsDataList()
	{
		List<TCardComponentsRegisterInfoByResourceId> list = new List<TCardComponentsRegisterInfoByResourceId>();
		if (Card.Data.HasClickActiveSkill)
		{
			list.Add(new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardSkillComponent, "UiItem_ActiveSkill", Card.GetPhantomArenaCardSpineRootItem()));
		}
		if (Card.Data.HasCountSkill)
		{
			list.Add(new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardEffectCountComponent, "UiItem_CardCount", Card.GetPhantomArenaCardSpineRootItem()));
		}
		return list;
	}

	protected override void OnRefresh()
	{
		CardSkillComponentData data = new CardSkillComponentData
		{
			SkillCd = Card.Data.SkillCd,
			InSelect = false,
			InFight = (Card.Data.Index != -1)
		};
		Card.GetComponent<CardSkillComponent>(ECardItemComponent.CardSkillComponent)?.Refresh(data);
		CardEffectCountComponentData data2 = new CardEffectCountComponentData
		{
			EffectCount = Card.Data.CurEffectCount,
			EffectCountMax = Card.Data.MaxEffectCount,
			InFight = (Card.Data.Index != -1)
		};
		Card.GetComponent<CardEffectCountComponent>(ECardItemComponent.CardEffectCountComponent)?.Refresh(data2);
	}

	protected override void OnSetSelectedState(bool value)
	{
		CardSkillComponentData data = new CardSkillComponentData
		{
			SkillCd = Card.Data.SkillCd,
			InSelect = (value && !Card.Data.IsNpcCard),
			InFight = (Card.Data.Index != -1)
		};
		Card.GetComponent<CardSkillComponent>(ECardItemComponent.CardSkillComponent)?.Refresh(data);
	}

	[AsyncStateMachine(typeof(_003COnRefreshEffect_003Ed__11))]
	protected override UniTask OnRefreshEffect(int curEffectCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnRefreshEffect_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.curEffectCount = curEffectCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnRefreshEffect_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
