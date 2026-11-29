using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Card.Logic;

public class PhantomArenaToolLogic : PhantomArenaCardLogic
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnRefreshEffect_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int curEffectCount;

		public PhantomArenaToolLogic _003C_003E4__this;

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
			PhantomArenaToolLogic phantomArenaToolLogic = _003C_003E4__this;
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
					EffectCountMax = phantomArenaToolLogic.Card.Data.MaxEffectCount,
					InFight = true
				};
				CardEffectCountComponent component = phantomArenaToolLogic.Card.GetComponent<CardEffectCountComponent>(ECardItemComponent.CardEffectCountComponent);
				if (component != null)
				{
					UniTask val2 = component.RefreshEffect(data);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnRefreshEffect_003Ed__9>(ref val, ref this);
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

	public PhantomArenaToolLogic(PhantomArenaCard card, PhantomArenaBattleProxy viewProxy)
		: base(card, viewProxy)
	{
	}

	public override Tuple<bool, EPhantomCardSettingFailReason> CheckFunctionalSettingCondition(PhantomArenaCard oldCard)
	{
		return Tuple.Create(item1: false, EPhantomCardSettingFailReason.ToolCantDragToFunctional);
	}

	public override Tuple<bool, EPhantomCardSettingFailReason> CheckMonsterSettingCondition(PhantomArenaCard oldCard)
	{
		if (Card.Data.Index == -1)
		{
			if (oldCard != null)
			{
				return Tuple.Create(item1: false, EPhantomCardSettingFailReason.ExistCard);
			}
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
		if (oldCard != null && !PhantomArenaBattleModel.Instance.CanSetSlotIndex(oldCard.Data.Index))
		{
			return Tuple.Create(item1: false, EPhantomCardSettingFailReason.WaitBattleSlotIndex);
		}
		if (!PhantomArenaBattleModel.Instance.CanSetSlotIndex(Card.Data.Index))
		{
			return Tuple.Create(item1: false, EPhantomCardSettingFailReason.WaitBattleSlotIndex);
		}
		return Tuple.Create(item1: true, EPhantomCardSettingFailReason.None);
	}

	protected override Tuple<bool, EPhantomCardSettingFailReason> OnCheckRecycleSettingConditionFromHead()
	{
		return Tuple.Create(item1: true, EPhantomCardSettingFailReason.None);
	}

	protected override Tuple<bool, EPhantomCardSettingFailReason> OnCheckRecycleSettingConditionFromFunctional()
	{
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
		bool inFight = Card.Data.Index != -1;
		CardSkillComponentData data = new CardSkillComponentData
		{
			SkillCd = Card.Data.SkillCd,
			InSelect = false,
			InFight = inFight
		};
		Card.GetComponent<CardSkillComponent>(ECardItemComponent.CardSkillComponent)?.Refresh(data);
		CardEffectCountComponentData data2 = new CardEffectCountComponentData
		{
			EffectCount = Card.Data.CurEffectCount,
			EffectCountMax = Card.Data.MaxEffectCount,
			InFight = inFight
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

	[AsyncStateMachine(typeof(_003COnRefreshEffect_003Ed__9))]
	protected override UniTask OnRefreshEffect(int curEffectCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnRefreshEffect_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.curEffectCount = curEffectCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnRefreshEffect_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
