using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.PhantomArena.Battle.Area.Functional;
using CSharpScript.Game.Module.PhantomArena.Battle.Guide;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Card.Logic;

public abstract class PhantomArenaCardLogic
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshEffect_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCardLogic _003C_003E4__this;

		public int curEffectCount;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCardLogic phantomArenaCardLogic = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaCardLogic.OnRefreshEffect(curEffectCount);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshEffect_003Ed__13>(ref val2, ref this);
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
	private struct _003CTriggerToolActiveSkill_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCardLogic _003C_003E4__this;

		private ISkillTriggerInfo _003CskillTriggerInfo_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<EPhantomArenaSkillInteractExecuteResult> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCardLogic phantomArenaCardLogic = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0143;
				}
				Awaiter<EPhantomArenaSkillInteractExecuteResult> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_027e;
				}
				if (phantomArenaCardLogic.Card.Data.HasClickActiveSkill && !phantomArenaCardLogic.ViewProxy.InCantDragState() && phantomArenaCardLogic.ViewProxy.GuideManager.CheckCanExecuteAndShowFailTips((EBvbPlayerOperationType)7, phantomArenaCardLogic.Card.Data.Index))
				{
					phantomArenaCardLogic.ViewProxy?.GuideManager.TryCacheGuideData((EBvbPlayerOperationType)7, phantomArenaCardLogic.Card.Data.CardId, phantomArenaCardLogic.Card.Data.ClickActiveSkillId);
					val = PhantomArenaBattleController.RequestPhantomBattleCardTargetInfo(phantomArenaCardLogic.Card.Data.CardId, phantomArenaCardLogic.Card.Data.ClickActiveSkillId, isFight: true, isClickInteract: true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTriggerToolActiveSkill_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0143;
				}
				goto end_IL_000e;
				IL_0143:
				if (val.GetResult())
				{
					_003CskillTriggerInfo_003E5__2 = PhantomArenaBattleModel.Instance.BuffEffectData.CardSkillTriggerInfo;
					if (_003CskillTriggerInfo_003E5__2 != null)
					{
						phantomArenaCardLogic.ViewProxy?.HideCardTips();
						Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "执行卡牌技能", new ReadOnlySpan<(string, object)>(("卡牌配置id", (object)phantomArenaCardLogic.Card.Data.ConfigId)));
						val2 = PhantomArenaSkillInteractFactory.GetSkillInteract((int)_003CskillTriggerInfo_003E5__2.InteractType).Execute(info: phantomArenaCardLogic.ViewProxy.OwnArea.FunctionalArea.GetCardProxyByIndex(phantomArenaCardLogic.Card.Data.Index) as PhantomArenaAreaMonsterProxy, proxy: phantomArenaCardLogic.ViewProxy).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPhantomArenaSkillInteractExecuteResult>, _003CTriggerToolActiveSkill_003Ed__20>(ref val2, ref this);
							return;
						}
						goto IL_027e;
					}
					Log.Instance.Error((ELogModule)269, (ELogAuthor)10, "卡牌技能触发信息不存在", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_027e:
				EPhantomArenaSkillInteractExecuteResult result = val2.GetResult();
				PhantomArenaGuideCardSkillData phantomArenaGuideCardSkillData = new PhantomArenaGuideCardSkillData
				{
					CardId = phantomArenaCardLogic.Card.Data.CardId,
					BuffType = _003CskillTriggerInfo_003E5__2.InteractType
				};
				phantomArenaCardLogic.ViewProxy.GuideManager.TryFinishGuideByType((EBvbPlayerOperationType)7, result, phantomArenaGuideCardSkillData);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CskillTriggerInfo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CskillTriggerInfo_003E5__2 = null;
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

	protected PhantomArenaCard Card;

	protected PhantomArenaBattleProxy ViewProxy;

	public PhantomArenaCardLogic(PhantomArenaCard card, PhantomArenaBattleProxy viewProxy)
	{
		Card = card;
		ViewProxy = viewProxy;
	}

	public Tuple<bool, EPhantomCardSettingFailReason> CheckRecycleSettingConditionFromHead()
	{
		return OnCheckRecycleSettingConditionFromHead();
	}

	public Tuple<bool, EPhantomCardSettingFailReason> CheckRecycleSettingConditionFromFunctional()
	{
		return OnCheckRecycleSettingConditionFromFunctional();
	}

	public abstract Tuple<bool, EPhantomCardSettingFailReason> CheckFunctionalSettingCondition(PhantomArenaCard oldCard);

	public abstract Tuple<bool, EPhantomCardSettingFailReason> CheckMonsterSettingCondition(PhantomArenaCard oldCard);

	protected abstract Tuple<bool, EPhantomCardSettingFailReason> OnCheckRecycleSettingConditionFromHead();

	protected abstract Tuple<bool, EPhantomCardSettingFailReason> OnCheckRecycleSettingConditionFromFunctional();

	public void BeforeStart()
	{
		OnBeforeStart();
	}

	public virtual List<TCardComponentsRegisterInfoByResourceId> GetComponentsDataList()
	{
		return new List<TCardComponentsRegisterInfoByResourceId>();
	}

	public void Refresh(PhantomCardData data)
	{
		Card.Data = data;
		OnRefresh();
	}

	public void SetSelectedState(bool value)
	{
		OnSetSelectedState(value);
	}

	[AsyncStateMachine(typeof(_003CRefreshEffect_003Ed__13))]
	public UniTask RefreshEffect(int curEffectCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshEffect_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.curEffectCount = curEffectCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshEffect_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TryFinishCurrentGuide()
	{
		PhantomArenaGuideCardSkillData phantomArenaGuideCardSkillData = new PhantomArenaGuideCardSkillData
		{
			CardId = Card.Data.CardId
		};
		ViewProxy.GuideManager.TryFinishGuideByType((EBvbPlayerOperationType)7, phantomArenaGuideCardSkillData);
	}

	protected virtual void OnBeforeStart()
	{
	}

	protected virtual void OnRefresh()
	{
	}

	protected virtual void OnSetSelectedState(bool value)
	{
	}

	protected virtual UniTask OnRefreshEffect(int curEffectCount)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected void SkillBtnClick()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(TriggerToolActiveSkill());
	}

	[AsyncStateMachine(typeof(_003CTriggerToolActiveSkill_003Ed__20))]
	private UniTask TriggerToolActiveSkill()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTriggerToolActiveSkill_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTriggerToolActiveSkill_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
