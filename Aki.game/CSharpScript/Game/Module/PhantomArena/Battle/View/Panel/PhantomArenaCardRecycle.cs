using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.PhantomArena.Battle.Card;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;

public class PhantomArenaCardRecycle : UiPanelBase
{
	private class EComponentDefine
	{
		public const int CostNum = 0;

		public const int EffectItem = 1;

		public const int AddNum = 2;

		public const int SealCount = 3;

		public const int SealEffectItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTrySettingCardByFunctional_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaCardRecycle _003C_003E4__this;

		public bool fromGamepad;

		public PhantomArenaCard card;

		public int index;

		private int _003ClastCostNum_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCardRecycle phantomArenaCardRecycle = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fc;
				}
				phantomArenaCardRecycle.ResetSettingFailReason();
				if (!fromGamepad && !phantomArenaCardRecycle.CheckCardInRecycleArea(card))
				{
					result = false;
				}
				else if (!phantomArenaCardRecycle.CheckEvolveGuideCondition(index))
				{
					result = false;
				}
				else
				{
					Tuple<bool, EPhantomCardSettingFailReason> tuple = card.CardLogic.CheckRecycleSettingConditionFromFunctional();
					bool item = tuple.Item1;
					EPhantomCardSettingFailReason item2 = tuple.Item2;
					phantomArenaCardRecycle.SettingFailReason = item2;
					if (item)
					{
						_003ClastCostNum_003E5__2 = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)2);
						val = PhantomArenaBattleController.RequestPhantomBattleBackSlotCardLibrary(card.Data.CardId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTrySettingCardByFunctional_003Ed__26>(ref val, ref this);
							return;
						}
						goto IL_00fc;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00fc:
				if (!val.GetResult())
				{
					result = false;
				}
				else
				{
					int num2 = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)2) - _003ClastCostNum_003E5__2;
					if (num2 > 0)
					{
						phantomArenaCardRecycle.GetText(2).SetText("+" + num2, true);
					}
					((UUIItem)phantomArenaCardRecycle.GetText(2)).SetUIActive(num2 > 0);
					phantomArenaCardRecycle.ViewProxy.GuideManager.FinishCurrentGuide();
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
	private struct _003CTrySettingCardByHand_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaCardRecycle _003C_003E4__this;

		public bool fromGamepad;

		public PhantomArenaCard card;

		private int _003ClastCostNum_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCardRecycle phantomArenaCardRecycle = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0106;
				}
				phantomArenaCardRecycle.ResetSettingFailReason();
				if (!fromGamepad && !phantomArenaCardRecycle.CheckCardInRecycleArea(card))
				{
					result = false;
				}
				else if (!phantomArenaCardRecycle.CheckSettingGuideCondition(card.Data.CardId))
				{
					result = false;
				}
				else
				{
					Tuple<bool, EPhantomCardSettingFailReason> tuple = card.CardLogic.CheckRecycleSettingConditionFromHead();
					bool item = tuple.Item1;
					EPhantomCardSettingFailReason item2 = tuple.Item2;
					phantomArenaCardRecycle.SettingFailReason = item2;
					if (item)
					{
						_003ClastCostNum_003E5__2 = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)2);
						val = PhantomArenaBattleController.RequestPhantomBattleBackLibrary(card.Data.CardId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTrySettingCardByHand_003Ed__25>(ref val, ref this);
							return;
						}
						goto IL_0106;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_0106:
				if (!val.GetResult())
				{
					result = false;
				}
				else
				{
					int num2 = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)2) - _003ClastCostNum_003E5__2;
					if (num2 > 0)
					{
						phantomArenaCardRecycle.GetText(2).SetText("+" + num2, true);
					}
					((UUIItem)phantomArenaCardRecycle.GetText(2)).SetUIActive(num2 > 0);
					phantomArenaCardRecycle.ViewProxy.GuideManager.FinishCurrentGuide();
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

	protected PhantomArenaBattleProxy ViewProxy;

	protected readonly Vector TempCardPos = Vector.Create();

	protected readonly Transform ItemWorldTrans = Transform.Create();

	protected float TotalWidth;

	protected float TotalHeight;

	protected Vector2D Pivot = Vector2D.Create(0.0, 0.0);

	protected UUIItem EffectItem;

	protected UUIItem SealEffectItem;

	protected bool EffectItemActive;

	protected EPhantomCardSettingFailReason SettingFailReason = EPhantomCardSettingFailReason.None;

	protected UiSequencePlayer Sequence;

	protected UiSequencePlayer LightSequence;

	protected UiSequencePlayer SealLightSequence;

	protected string LightSequenceName = "RecycleLightClose";

	protected string SealLightSequenceName = "RecycleLightRedClose";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Sequence = new UiSequencePlayer(RootItem);
		Sequence.BindOnEndSequenceEvent(SequenceEnd);
		Transform itemWorldTrans = ItemWorldTrans;
		FTransform val = ((USceneComponent)RootItem).K2_GetComponentToWorld();
		itemWorldTrans.FromUeTransform(ref val);
		TotalWidth = RootItem.GetWidth();
		TotalHeight = RootItem.GetHeight();
		Pivot.FromUeVector2D((IVector2D)(object)RootItem.GetPivot());
		EffectItem = GetItem(1);
		SealEffectItem = GetItem(4);
		LightSequence = new UiSequencePlayer(EffectItem);
		SealLightSequence = new UiSequencePlayer(SealEffectItem);
		EffectItem.SetUIActive(false);
		SealEffectItem.SetUIActive(false);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
		LightSequence.Clear();
		SealLightSequence.Clear();
	}

	private void SequenceEnd(string sequenceName)
	{
		switch (sequenceName)
		{
		case "RecycleDisactive":
		case "RecycleSuccess":
			EffectItem.SetUIActive(false);
			break;
		case "BanSuccess":
		case "BanDisactive":
			SealEffectItem.SetUIActive(false);
			break;
		}
	}

	public bool CheckCardInRecycleArea(PhantomArenaCard card)
	{
		TempCardPos.FromUeVector(card.GetWorldLocation());
		ItemWorldTrans.InverseTransformPosition(TempCardPos, TempCardPos);
		if (TempCardPos.X < (0.0 - Pivot.X) * (double)TotalWidth)
		{
			return false;
		}
		return true;
	}

	public void SetEffectActive(ERecycleSequenceType type)
	{
		bool flag = type == ERecycleSequenceType.Active;
		if (EffectItemActive != flag)
		{
			EffectItemActive = flag;
			bool recycleIsInSeal = PhantomArenaBattleModel.Instance.OwnData.RecycleIsInSeal;
			switch (type)
			{
			case ERecycleSequenceType.Active:
			{
				EffectItem.SetUIActive(!recycleIsInSeal);
				SealEffectItem.SetUIActive(recycleIsInSeal);
				Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
				string sequenceName3 = (recycleIsInSeal ? "BanActive" : "RecycleActive");
				Sequence.PlaySequencePurely(sequenceName3);
				break;
			}
			case ERecycleSequenceType.DisActive:
			{
				Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
				string sequenceName2 = (recycleIsInSeal ? "BanDisactive" : "RecycleDisactive");
				Sequence.PlaySequencePurely(sequenceName2);
				break;
			}
			default:
			{
				Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
				string sequenceName = (recycleIsInSeal ? "BanSuccess" : "RecycleSuccess");
				Sequence.PlaySequencePurely(sequenceName);
				SealLightSequenceName = "RecycleLightRedClose";
				LightSequenceName = "RecycleLightClose";
				break;
			}
			}
		}
	}

	protected bool CheckSettingGuideCondition(int cardId)
	{
		int handIndexByCardId = PhantomArenaBattleModel.Instance.OwnData.GetHandIndexByCardId(cardId);
		return ViewProxy.GuideManager.CheckCanExecuteAndShowFailTips((EBvbPlayerOperationType)4, handIndexByCardId);
	}

	protected bool CheckEvolveGuideCondition(int index)
	{
		return ViewProxy.GuideManager.CheckCanExecuteAndShowFailTips((EBvbPlayerOperationType)5, index);
	}

	public void RefreshCardRecycleArea(PhantomArenaCard card)
	{
		bool flag = CheckCardInRecycleArea(card);
		if (PhantomArenaBattleModel.Instance.OwnData.RecycleIsInSeal)
		{
			string text = (flag ? "RecycleLightRed" : "RecycleLightRedClose");
			if (!(SealLightSequenceName == text))
			{
				SealLightSequenceName = text;
				SealLightSequence.PlaySequence(text);
			}
		}
		else
		{
			string text2 = (flag ? "RecycleLight" : "RecycleLightClose");
			if (!(LightSequenceName == text2))
			{
				LightSequenceName = text2;
				LightSequence.PlaySequence(text2);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CTrySettingCardByHand_003Ed__25))]
	public UniTask<bool> TrySettingCardByHand(PhantomArenaCard card, bool fromGamepad = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTrySettingCardByHand_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj.fromGamepad = fromGamepad;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrySettingCardByHand_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTrySettingCardByFunctional_003Ed__26))]
	public UniTask<bool> TrySettingCardByFunctional(PhantomArenaCard card, int index, bool fromGamepad = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CTrySettingCardByFunctional_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj.index = index;
		obj.fromGamepad = fromGamepad;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrySettingCardByFunctional_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshCostNum()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int battleStatusValue = PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)2);
		int challengeId = PhantomArenaBattleModel.Instance.ChallengeId;
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		GetText(0).SetText(battleStatusValue + "/" + phantomBattleChallenge.RecoverCostPoint, true);
	}

	public EPhantomCardSettingFailReason GetSettingFailReason()
	{
		return SettingFailReason;
	}

	public void ResetSettingFailReason()
	{
		SettingFailReason = EPhantomCardSettingFailReason.None;
	}

	public void RegisterViewProxy(PhantomArenaBattleProxy proxy)
	{
		ViewProxy = proxy;
	}
}
