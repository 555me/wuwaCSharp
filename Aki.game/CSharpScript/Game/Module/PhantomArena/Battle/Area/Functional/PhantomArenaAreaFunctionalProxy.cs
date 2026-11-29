using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Battle.Area.Hand;
using CSharpScript.Game.Module.PhantomArena.Battle.Canvas;
using CSharpScript.Game.Module.PhantomArena.Battle.Card;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Area.Functional;

public class PhantomArenaAreaFunctionalProxy : PhantomArenaAreaProxyBase, IAreaCanvas, ISkillInteractMainInterface
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHandleAreaBySetCard_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaAreaFunctionalProxy _003C_003E4__this;

		private Awaiter<EPhantomArenaSkillInteractExecuteResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaFunctionalProxy phantomArenaAreaFunctionalProxy = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<EPhantomArenaSkillInteractExecuteResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ff;
				}
				ISkillTriggerInfo cardSkillTriggerInfo = PhantomArenaBattleModel.Instance.BuffEffectData.CardSkillTriggerInfo;
				if (cardSkillTriggerInfo != null)
				{
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行卡牌技能", new ReadOnlySpan<(string, object)>(("卡牌配置id", (object)phantomArenaAreaFunctionalProxy.Card.Data.ConfigId)));
					val = PhantomArenaSkillInteractFactory.GetSkillInteract((int)cardSkillTriggerInfo.InteractType).Execute(phantomArenaAreaFunctionalProxy.ParentArea.ParentArea.ViewProxy, phantomArenaAreaFunctionalProxy).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPhantomArenaSkillInteractExecuteResult>, _003COnHandleAreaBySetCard_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00ff;
				}
				Log.Instance.Error((ELogModule)272, (ELogAuthor)10, "卡牌技能触发信息不存在", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_00ff:
				switch (val.GetResult())
				{
				case EPhantomArenaSkillInteractExecuteResult.Success:
					phantomArenaAreaFunctionalProxy.MagicUseCard();
					EventSystem.Instance.Emit(EEventName.RefreshHandCardState);
					result = true;
					break;
				case EPhantomArenaSkillInteractExecuteResult.Fail:
					result = false;
					break;
				default:
					result = true;
					break;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnHandleCardSetting_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaAreaFunctionalProxy _003C_003E4__this;

		public PhantomArenaCard card;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaFunctionalProxy phantomArenaAreaFunctionalProxy = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
					phantomArenaAreaFunctionalProxy.SetCardResetPosition(card);
					val = PhantomArenaBattleController.RequestPhantomBattleCardTargetInfo(card.Data.CardId, card.Data.ActiveSkillId, card.Data.Index != -1, isClickInteract: false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnHandleCardSetting_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00ba;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ba;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012b;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012b:
					val2.GetResult();
					val = phantomArenaAreaFunctionalProxy.OnHandleAreaBySetCard().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnHandleCardSetting_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_00ba:
					if (val.GetResult())
					{
						UniTask val3 = phantomArenaAreaFunctionalProxy.SetCard(card);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandleCardSetting_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_012b;
					}
					result = false;
					goto end_IL_000e;
				}
				if (!val.GetResult())
				{
					phantomArenaAreaFunctionalProxy.ResetCardProxy();
					EventSystem.Instance.Emit(EEventName.RefreshHandCardState);
					result = false;
				}
				else
				{
					phantomArenaAreaFunctionalProxy.ParentArea.ParentArea.ViewProxy.GuideManager.FinishCurrentGuide();
					result = true;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CStartSkillInteract_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaFunctionalProxy _003C_003E4__this;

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
			PhantomArenaAreaFunctionalProxy phantomArenaAreaFunctionalProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaAreaFunctionalProxy.AreaItem.SetIncreaseActive(isActive: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartSkillInteract_003Ed__17>(ref val2, ref this);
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

	public bool InSkillInteract;

	public new PhantomArenaAreaFunctionalItem AreaItem
	{
		get
		{
			return base.AreaItem as PhantomArenaAreaFunctionalItem;
		}
		set
		{
			base.AreaItem = value;
		}
	}

	public override EPhantomArenaCardAreaType AreaType => EPhantomArenaCardAreaType.Functional;

	public PhantomArenaAreaFunctionalProxy(int index, PhantomArenaFunctionalArea area)
		: base(index, area)
	{
	}

	private void MagicUseCard()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (Card != null)
		{
			UniTaskExtensions.Forget(Card.MagicUse());
			Card = null;
		}
	}

	[AsyncStateMachine(typeof(_003COnHandleAreaBySetCard_003Ed__8))]
	protected UniTask<bool> OnHandleAreaBySetCard()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandleAreaBySetCard_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandleAreaBySetCard_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void ResetCardProxy()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (Card != null)
		{
			if (Card.Data.Index == -1)
			{
				PhantomArenaHandCardProxy cardProxy = ParentArea.ParentArea.HandArea.GetCardProxy(Card.Data.CardId);
				Card.SetCardProxy(cardProxy);
				UniTaskExtensions.Forget(SetCard(null));
			}
			else
			{
				PhantomArenaAreaProxyBase cardProxyByIndex = ParentArea.ParentArea.FunctionalArea.GetCardProxyByIndex(Card.Data.Index);
				Card.SetCardProxy(cardProxyByIndex.GetCardProxy());
				UniTaskExtensions.Forget(SetCard(null));
			}
		}
	}

	[AsyncStateMachine(typeof(_003COnHandleCardSetting_003Ed__10))]
	protected override UniTask<bool> OnHandleCardSetting(PhantomArenaCard card)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandleCardSetting_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandleCardSetting_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool CheckGuideCondition(PhantomArenaCard card)
	{
		if (card.Data.Index == -1)
		{
			int handIndexByCardId = PhantomArenaBattleModel.Instance.OwnData.GetHandIndexByCardId(card.Data.CardId);
			return ParentArea.ParentArea.ViewProxy.GuideManager.CheckCanExecuteAndShowFailTips((EBvbPlayerOperationType)2, handIndexByCardId);
		}
		return ParentArea.ParentArea.ViewProxy.GuideManager.CheckCanExecuteAndShowFailTips((EBvbPlayerOperationType)3, card.Data.Index);
	}

	public override bool CheckSettingCardCondition(PhantomArenaCard card)
	{
		var (result, settingFailReason) = card.CardLogic.CheckFunctionalSettingCondition(Card);
		SettingFailReason = settingFailReason;
		return result;
	}

	protected override UUIItem GetCardRootItem()
	{
		return AreaItem.GetCardRootItem();
	}

	public bool CheckCanvasSortOrder(List<EPhantomArenaInteractTag> tagList, ISkillTriggerInfo skillTriggerInfo)
	{
		if (Card == null)
		{
			return false;
		}
		return true;
	}

	public void HandleSortOrder()
	{
		if (Card != null)
		{
			Card.OverrideCanvasSortOrder(bActive: true);
			ULGUICanvas renderCanvas = AreaItem.GetCardRootItem().GetRenderCanvas();
			if (renderCanvas != null)
			{
				renderCanvas.SetSortOrderNew(2, true);
			}
			Card.PlayStateSequence("PointStart");
			InSkillInteract = true;
		}
	}

	public void CancelSortOrder()
	{
		if (Card != null)
		{
			Card.OverrideCanvasSortOrder(bActive: false);
			ULGUICanvas renderCanvas = AreaItem.GetCardRootItem().GetRenderCanvas();
			if (renderCanvas != null)
			{
				renderCanvas.SetSortOrderNew(0, true);
			}
			Card.PlayStateSequence("PointClose");
			InSkillInteract = false;
		}
	}

	[AsyncStateMachine(typeof(_003CStartSkillInteract_003Ed__17))]
	public UniTask StartSkillInteract()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartSkillInteract_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartSkillInteract_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CancelSkillInteract()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(AreaItem.SetIncreaseActive(isActive: false));
		if (Card != null)
		{
			if (Card.Data.Index != -1)
			{
				UniTaskExtensions.Forget(ParentArea.ParentArea.FunctionalArea.ResetFunctionalToMonster(Card, Card.Data.Index, Index));
			}
			else
			{
				ParentArea.ParentArea.ResetFunctionalToHand(Card, Index);
			}
		}
	}

	public ISkillTriggerInfo GetData()
	{
		return PhantomArenaBattleModel.Instance.BuffEffectData.CardSkillTriggerInfo;
	}

	public void FinishSkillInteract()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(AreaItem.SetIncreaseActive(isActive: false));
		DestroyCard();
		ParentArea.FinishBuffEffect(Index);
	}

	public void ReceiveUiInteract(ISkillInteractMainUiInteract? uiInteract)
	{
	}
}
