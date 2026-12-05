using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Card;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Area.Functional;

public class PhantomArenaFunctionalArea : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int MonsterOne = 0;

		public const int MonsterTwo = 1;

		public const int MonsterThree = 2;

		public const int MonsterFour = 3;

		public const int MonsterFive = 4;

		public const int MonsterSix = 5;

		public const int FunctionOne = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCopyCardListToFight_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomBattleFighterInfo[] cardInfoList;

		public PhantomArenaFunctionalArea _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					PhantomBattleFighterInfo[] array = cardInfoList;
					foreach (PhantomBattleFighterInfo val in array)
					{
						PhantomCardData battleCardByCardId = PhantomArenaBattleModel.Instance.OwnData.GetBattleCardByCardId(val.UId);
						if (battleCardByCardId != null)
						{
							PhantomArenaAreaMonsterProxy phantomArenaAreaMonsterProxy = phantomArenaFunctionalArea.CardProxyMap[battleCardByCardId.Index] as PhantomArenaAreaMonsterProxy;
							list.Add(phantomArenaAreaMonsterProxy.CopyCard(battleCardByCardId));
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCopyCardListToFight_003Ed__29>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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
	private struct _003CDestroyCardByLibrary_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFunctionalArea _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				if (phantomArenaFunctionalArea.CardProxyMap.ContainsKey(index))
				{
					UniTask val2 = phantomArenaFunctionalArea.CardProxyMap[index].DissolveByLibrary();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDestroyCardByLibrary_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_000e;
				IL_0088:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFunctionalCardToFunctionalTop_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFunctionalArea _003C_003E4__this;

		public PhantomArenaCard card;

		public int slotIndex;

		public bool needDragUpTween;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cb;
				}
				if (phantomArenaFunctionalArea.CardProxyMap.ContainsKey(card.Data.Index))
				{
					PhantomArenaAreaProxyBase phantomArenaAreaProxyBase = phantomArenaFunctionalArea.CardProxyMap[card.Data.Index];
					UUIItem rootItem = phantomArenaFunctionalArea.CardProxyMap[slotIndex].AreaItem.GetRootItem();
					UniTask val2 = phantomArenaAreaProxyBase.PlayFunctionalCardToFunctionalTopTween(rootItem, needDragUpTween);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFunctionalCardToFunctionalTop_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00cb;
				}
				goto end_IL_000e;
				IL_00cb:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFunctionalToRecycle_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFunctionalArea _003C_003E4__this;

		public PhantomArenaCard card;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				if (phantomArenaFunctionalArea.CardProxyMap.ContainsKey(card.Data.Index))
				{
					UniTask val2 = phantomArenaFunctionalArea.CardProxyMap[card.Data.Index].PlayFunctionalCardToRecycleTween();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFunctionalToRecycle_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_009c;
				}
				goto end_IL_000e;
				IL_009c:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAreaProxy_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFunctionalArea _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					List<UUIItem> list = new List<UUIItem>
					{
						phantomArenaFunctionalArea.GetItem(0),
						phantomArenaFunctionalArea.GetItem(1),
						phantomArenaFunctionalArea.GetItem(2),
						phantomArenaFunctionalArea.GetItem(3),
						phantomArenaFunctionalArea.GetItem(4),
						phantomArenaFunctionalArea.GetItem(5),
						phantomArenaFunctionalArea.GetItem(6)
					};
					int count = list.Count;
					List<UniTask> list2 = new List<UniTask>();
					for (int i = 0; i < PhantomArenaBattleDefine.functionAreaTypeList.Length && i < count; i++)
					{
						UUIItem val = list[i];
						switch (PhantomArenaBattleDefine.functionAreaTypeList[i])
						{
						case 1:
						{
							PhantomArenaAreaFunctionalItem phantomArenaAreaFunctionalItem = new PhantomArenaAreaFunctionalItem();
							list2.Add(phantomArenaAreaFunctionalItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()));
							PhantomArenaAreaFunctionalProxy phantomArenaAreaFunctionalProxy = new PhantomArenaAreaFunctionalProxy(i, phantomArenaFunctionalArea);
							phantomArenaAreaFunctionalProxy.SetAreaItem(phantomArenaAreaFunctionalItem);
							phantomArenaFunctionalArea.CardProxyMap[i] = phantomArenaAreaFunctionalProxy;
							phantomArenaFunctionalArea.ParentArea.ViewProxy.CanvasManager.AddAreaCanvas(phantomArenaAreaFunctionalProxy);
							break;
						}
						case 0:
						{
							PhantomArenaAreaMonsterItem phantomArenaAreaMonsterItem = new PhantomArenaAreaMonsterItem();
							list2.Add(phantomArenaAreaMonsterItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()));
							PhantomArenaAreaMonsterProxy phantomArenaAreaMonsterProxy = new PhantomArenaAreaMonsterProxy(i, phantomArenaFunctionalArea);
							phantomArenaAreaMonsterProxy.SetAreaItem(phantomArenaAreaMonsterItem);
							phantomArenaFunctionalArea.CardProxyMap[i] = phantomArenaAreaMonsterProxy;
							phantomArenaFunctionalArea.ParentArea.ViewProxy.CanvasManager.AddAreaCanvas(phantomArenaAreaMonsterProxy);
							break;
						}
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAreaProxy_003Ed__6>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFunctionalArea _003C_003E4__this;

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
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaFunctionalArea.InitAreaProxy();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
	private struct _003CPlayDamageHitEffect_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFunctionalArea _003C_003E4__this;

		public int fightId;

		public UUIItem toItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				PhantomArenaAreaProxyBase cardProxyByCardId = phantomArenaFunctionalArea.GetCardProxyByCardId(fightId);
				if (cardProxyByCardId != null && cardProxyByCardId.Card != null)
				{
					UniTask val2 = cardProxyByCardId.Card.PlayHitEffect(toItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDamageHitEffect_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0089;
				}
				goto end_IL_000e;
				IL_0089:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CReconstructFightCardToRecycle_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IEnumerable<int> cardIdList;

		public PhantomArenaFunctionalArea _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					IEnumerator<int> enumerator = cardIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							PhantomArenaAreaProxyBase cardProxyByCardId = phantomArenaFunctionalArea.GetCardProxyByCardId(current);
							if (cardProxyByCardId != null)
							{
								phantomArenaFunctionalArea.ParentArea.ViewProxy.CancelSelectedCard();
								list.Add(cardProxyByCardId.PlayFunctionalCardToRecycleTween());
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReconstructFightCardToRecycle_003Ed__34>(ref val2, ref this);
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
	private struct _003CRefreshEffect_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFunctionalArea _003C_003E4__this;

		public int cardId;

		public int curEffectCount;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				PhantomArenaAreaProxyBase cardProxyByCardId = phantomArenaFunctionalArea.GetCardProxyByCardId(cardId);
				if (cardProxyByCardId != null && cardProxyByCardId.Card != null)
				{
					UniTask val2 = cardProxyByCardId.Card.RefreshEffect(curEffectCount);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshEffect_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_0089;
				}
				goto end_IL_000e;
				IL_0089:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRemoveCardToLibrary_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFunctionalArea _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				if (phantomArenaFunctionalArea.CardProxyMap.ContainsKey(index))
				{
					UniTask val2 = phantomArenaFunctionalArea.CardProxyMap[index].PlayCardToLibraryTween();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRemoveCardToLibrary_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_000e;
				IL_0088:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CResetCardPosition_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFunctionalArea _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				if (phantomArenaFunctionalArea.CardProxyMap.ContainsKey(index))
				{
					UniTask val2 = phantomArenaFunctionalArea.CardProxyMap[index].PlayResetPositionTween();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetCardPosition_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_000e;
				IL_0088:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CResetFunctionalToMonster_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaFunctionalArea _003C_003E4__this;

		public int index;

		public int lastCardIndex;

		public PhantomArenaCard card;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0117;
					}
					if (!phantomArenaFunctionalArea.CardProxyMap.ContainsKey(index))
					{
						goto IL_009a;
					}
					val2 = phantomArenaFunctionalArea.CardProxyMap[index].SetCard(null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetFunctionalToMonster_003Ed__27>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto IL_009a;
				IL_0117:
				val.GetResult();
				goto end_IL_000e;
				IL_009a:
				if (phantomArenaFunctionalArea.CardProxyMap.ContainsKey(lastCardIndex))
				{
					val2 = phantomArenaFunctionalArea.CardProxyMap[lastCardIndex].ChangeCard(card);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetFunctionalToMonster_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_0117;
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
	private struct _003CTryChangeCard_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaFunctionalArea _003C_003E4__this;

		public int index;

		public PhantomArenaCard card;

		private PhantomArenaAreaProxyBase _003CtargetProxy_003E5__2;

		private PhantomArenaAreaProxyBase _003ClastProxy2_003E5__3;

		private PhantomArenaCard _003CtargetProxyCard_003E5__4;

		private bool _003CisSuccess_003E5__5;

		private Awaiter<bool> _003C_003Eu__1;

		private bool _003Cresult_003E5__6;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_038b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0404: Unknown result type (might be due to invalid IL or missing references)
			//IL_046a: Unknown result type (might be due to invalid IL or missing references)
			//IL_046f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0476: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			//IL_03df: Unknown result type (might be due to invalid IL or missing references)
			//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_04af: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_042e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0433: Unknown result type (might be due to invalid IL or missing references)
			//IL_0437: Unknown result type (might be due to invalid IL or missing references)
			//IL_043c: Unknown result type (might be due to invalid IL or missing references)
			//IL_034d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Unknown result type (might be due to invalid IL or missing references)
			//IL_0356: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0450: Unknown result type (might be due to invalid IL or missing references)
			//IL_0451: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				UniTask val3;
				bool result2;
				switch (num)
				{
				default:
					if (phantomArenaFunctionalArea.LastProxyIndex == -1 || index == -1)
					{
						result = false;
					}
					else
					{
						if (phantomArenaFunctionalArea.LastProxyIndex == index)
						{
							val2 = phantomArenaFunctionalArea.TrySettingCard(card, index, needExecLogic: false).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryChangeCard_003Ed__16>(ref val2, ref this);
								return;
							}
							goto IL_00c0;
						}
						if (!phantomArenaFunctionalArea.CardProxyMap.ContainsKey(phantomArenaFunctionalArea.LastProxyIndex))
						{
							result = false;
						}
						else
						{
							_003CtargetProxy_003E5__2 = phantomArenaFunctionalArea.CardProxyMap[phantomArenaFunctionalArea.LastProxyIndex];
							if (phantomArenaFunctionalArea.ParentArea.ViewProxy.GuideManager.InGuiding)
							{
								phantomArenaFunctionalArea.ParentArea.ViewProxy.GuideManager.ShowGuideTips();
								_003CtargetProxy_003E5__2?.SetHoverStateActive(value: false);
								phantomArenaFunctionalArea.SetAllCardProxyUseActiveState(value: false, card);
								result = false;
							}
							else
							{
								if (PhantomArenaBattleDefine.functionAreaTypeList[phantomArenaFunctionalArea.LastProxyIndex] == 1)
								{
									val2 = phantomArenaFunctionalArea.TrySettingCard(card, index, needExecLogic: true).GetAwaiter();
									if (!val2.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__1 = val2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryChangeCard_003Ed__16>(ref val2, ref this);
										return;
									}
									goto IL_01c9;
								}
								if (PhantomArenaBattleModel.Instance.CanSetSlotIndex(phantomArenaFunctionalArea.LastProxyIndex))
								{
									val2 = PhantomArenaBattleController.RequestPhantomBattleSlotInstead(index, phantomArenaFunctionalArea.LastProxyIndex).GetAwaiter();
									if (!val2.IsCompleted)
									{
										num = (_003C_003E1__state = 3);
										_003C_003Eu__1 = val2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryChangeCard_003Ed__16>(ref val2, ref this);
										return;
									}
									goto IL_02dd;
								}
								result = false;
							}
						}
					}
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c9;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_024e;
				case 3:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02dd;
				case 4:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03a7;
				case 5:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0413;
				case 6:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0485;
				case 7:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0504;
					}
					IL_0504:
					val.GetResult();
					break;
					IL_0255:
					result = _003Cresult_003E5__6;
					goto end_IL_000e;
					IL_0485:
					result2 = val2.GetResult();
					_003CisSuccess_003E5__5 = result2;
					if (!_003CisSuccess_003E5__5)
					{
						break;
					}
					val3 = _003ClastProxy2_003E5__3.ChangeCard(_003CtargetProxyCard_003E5__4);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryChangeCard_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0504;
					IL_01c9:
					result2 = val2.GetResult();
					_003Cresult_003E5__6 = result2;
					if (_003Cresult_003E5__6)
					{
						val3 = phantomArenaFunctionalArea.CardProxyMap[index].SetCard(null);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryChangeCard_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_024e;
					}
					goto IL_0255;
					IL_00c0:
					val2.GetResult();
					result = true;
					goto end_IL_000e;
					IL_02dd:
					if (val2.GetResult())
					{
						_003ClastProxy2_003E5__3 = phantomArenaFunctionalArea.CardProxyMap[index];
						_003CtargetProxyCard_003E5__4 = _003CtargetProxy_003E5__2?.Card;
						if (_003CtargetProxyCard_003E5__4 == null)
						{
							val3 = _003ClastProxy2_003E5__3.SetCard(null);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryChangeCard_003Ed__16>(ref val, ref this);
								return;
							}
							goto IL_03a7;
						}
						val2 = phantomArenaFunctionalArea.TrySettingCard(card, index, needExecLogic: false).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryChangeCard_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_0485;
					}
					phantomArenaFunctionalArea.SetAllCardProxyUseActiveState(value: false, card);
					_003CtargetProxy_003E5__2?.SetHoverStateActive(value: false);
					result = false;
					goto end_IL_000e;
					IL_03a7:
					val.GetResult();
					val2 = phantomArenaFunctionalArea.TrySettingCard(card, index, needExecLogic: false).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryChangeCard_003Ed__16>(ref val2, ref this);
						return;
					}
					goto IL_0413;
					IL_0413:
					result = val2.GetResult();
					goto end_IL_000e;
					IL_024e:
					val.GetResult();
					goto IL_0255;
				}
				result = _003CisSuccess_003E5__5;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtargetProxy_003E5__2 = null;
				_003ClastProxy2_003E5__3 = null;
				_003CtargetProxyCard_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtargetProxy_003E5__2 = null;
			_003ClastProxy2_003E5__3 = null;
			_003CtargetProxyCard_003E5__4 = null;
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
	private struct _003CTrySettingCard_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaFunctionalArea _003C_003E4__this;

		public PhantomArenaCard card;

		public bool needExecLogic;

		public int index;

		private PhantomArenaAreaProxyBase _003CcardProxy_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaFunctionalArea phantomArenaFunctionalArea = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b9;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013e;
				}
				phantomArenaFunctionalArea.SetAllCardProxyUseActiveState(value: false, card);
				if (phantomArenaFunctionalArea.LastProxyIndex != -1)
				{
					_003CcardProxy_003E5__2 = phantomArenaFunctionalArea.CardProxyMap[phantomArenaFunctionalArea.LastProxyIndex];
					if (needExecLogic)
					{
						val = _003CcardProxy_003E5__2.HandleCardSetting(card).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTrySettingCard_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_00b9;
					}
					UniTask val3 = _003CcardProxy_003E5__2.SetCard(card);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTrySettingCard_003Ed__14>(ref val2, ref this);
						return;
					}
					goto IL_013e;
				}
				result = false;
				goto end_IL_000e;
				IL_0145:
				_003CcardProxy_003E5__2.SetHoverStateActive(value: false);
				card.PlaySequenceWithoutStop("PutDownHandtoTable");
				if (index != phantomArenaFunctionalArea.LastProxyIndex)
				{
					card.PlaySpineAnimAndEffect(ECardSpineAnimation.Start.ToString(), isLoop: false);
				}
				phantomArenaFunctionalArea.LastProxyIndex = -1;
				result = true;
				goto end_IL_000e;
				IL_013e:
				val2.GetResult();
				goto IL_0145;
				IL_00b9:
				if (val.GetResult())
				{
					goto IL_0145;
				}
				_003CcardProxy_003E5__2.SetHoverStateActive(value: false);
				result = false;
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

	public PhantomArenaOwnArea ParentArea;

	protected Dictionary<int, PhantomArenaAreaProxyBase> CardProxyMap = new Dictionary<int, PhantomArenaAreaProxyBase>();

	private int LastProxyIndex = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitAreaProxy_003Ed__6))]
	private UniTask InitAreaProxy()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAreaProxy_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAreaProxy_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetAllCardProxyUseActiveState(bool value, PhantomArenaCard card)
	{
		foreach (PhantomArenaAreaProxyBase value2 in CardProxyMap.Values)
		{
			if (value && value2.CheckSettingCardCondition(card))
			{
				value2.SetCanUseStateActive(value);
			}
			else
			{
				value2.SetCanUseStateActive(value: false);
			}
		}
	}

	public bool CheckSettingCardPosition(PhantomArenaCard card)
	{
		foreach (PhantomArenaAreaProxyBase value in CardProxyMap.Values)
		{
			if (value.CheckSettingCardCondition(card))
			{
				return true;
			}
		}
		return false;
	}

	public void RegisterBattleArea(PhantomArenaOwnArea area)
	{
		ParentArea = area;
	}

	public void RefreshStateByDragCard(PhantomArenaCard card)
	{
		int num = -1;
		double num2 = 99999.0;
		foreach (KeyValuePair<int, PhantomArenaAreaProxyBase> item in CardProxyMap)
		{
			PhantomArenaAreaProxyBase value = item.Value;
			if (value.IsCanSettingCard(card) && value.Distance < num2)
			{
				num2 = value.Distance;
				num = item.Key;
			}
		}
		if (LastProxyIndex != num)
		{
			if (LastProxyIndex == -1 && num != -1)
			{
				SetAllCardProxyUseActiveState(value: true, card);
			}
			else if (LastProxyIndex != -1 && num == -1)
			{
				SetAllCardProxyUseActiveState(value: false, card);
			}
			if (LastProxyIndex != -1 && CardProxyMap.ContainsKey(LastProxyIndex))
			{
				CardProxyMap[LastProxyIndex].SetHoverStateActive(value: false);
			}
			if (num != -1 && CardProxyMap.ContainsKey(num))
			{
				CardProxyMap[num].SetHoverStateActive(value: true);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("LastProxyIndex", LastProxyIndex);
			buffer[1] = ("CurrentProxyIndex", num);
			instance.Info((ELogModule)269, (ELogAuthor)10, "找到放置区的位置", (ReadOnlySpan<(string, object)>)buffer);
			LastProxyIndex = num;
		}
	}

	public void RefreshStateByGamepad(PhantomArenaCard card, int slotIndex)
	{
		int num = -1;
		if (CardProxyMap.ContainsKey(slotIndex) && CardProxyMap[slotIndex].CheckSettingCardCondition(card))
		{
			num = slotIndex;
		}
		if (LastProxyIndex != num)
		{
			if (LastProxyIndex == -1 && num != -1)
			{
				SetAllCardProxyUseActiveState(value: true, card);
			}
			else if (LastProxyIndex != -1 && num == -1)
			{
				SetAllCardProxyUseActiveState(value: false, card);
			}
			if (LastProxyIndex != -1 && CardProxyMap.ContainsKey(LastProxyIndex))
			{
				CardProxyMap[LastProxyIndex].SetHoverStateActive(value: false);
			}
			if (num != -1 && CardProxyMap.ContainsKey(num))
			{
				CardProxyMap[num].SetHoverStateActive(value: true);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("LastProxyIndex", LastProxyIndex);
			buffer[1] = ("CurrentProxyIndex", num);
			instance.Info((ELogModule)269, (ELogAuthor)10, "找到放置区的位置", (ReadOnlySpan<(string, object)>)buffer);
			LastProxyIndex = num;
		}
	}

	public void ResetLastProxyIndexByGamepad()
	{
		LastProxyIndex = -1;
	}

	public bool CheckGuideCondition(PhantomArenaCard card)
	{
		if (!ParentArea.ViewProxy.GuideManager.InGuiding)
		{
			return true;
		}
		return GetNearlyAreaItemProxyByCard(card)?.CheckGuideCondition(card) ?? true;
	}

	[AsyncStateMachine(typeof(_003CTrySettingCard_003Ed__14))]
	public UniTask<bool> TrySettingCard(PhantomArenaCard card, int index, bool needExecLogic)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CTrySettingCard_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj.index = index;
		obj.needExecLogic = needExecLogic;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrySettingCard_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public PhantomArenaAreaProxyBase GetNearlyAreaItemProxyByCard(PhantomArenaCard card)
	{
		double num = 99999.0;
		PhantomArenaAreaProxyBase result = null;
		foreach (PhantomArenaAreaProxyBase value in CardProxyMap.Values)
		{
			if (value.IsCardNearlyAreaItem(card) && value.Distance < num)
			{
				num = value.Distance;
				result = value;
			}
		}
		return result;
	}

	[AsyncStateMachine(typeof(_003CTryChangeCard_003Ed__16))]
	public UniTask<bool> TryChangeCard(PhantomArenaCard card, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTryChangeCard_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryChangeCard_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RemoveCard(int index)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (CardProxyMap.ContainsKey(index))
		{
			UniTaskExtensions.Forget(CardProxyMap[index].SetCard(null));
		}
	}

	public void ResetCardSelectState(int index)
	{
		if (CardProxyMap.ContainsKey(index))
		{
			CardProxyMap[index].ResetCardSelectState();
		}
	}

	public void FinishBuffEffect(int index)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (CardProxyMap.ContainsKey(index))
		{
			PhantomArenaAreaFunctionalProxy obj = CardProxyMap[index] as PhantomArenaAreaFunctionalProxy;
			if (obj != null)
			{
				UniTaskExtensions.Forget(obj.SetCard(null));
			}
		}
	}

	public void ShowAddBuffEffect(EBuffShowType buffShowType, List<int> fightIdList)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhantomArenaAreaProxyBase value in CardProxyMap.Values)
		{
			if (value.Card != null && fightIdList.Contains(value.Card.Data.FightId))
			{
				PhantomArenaAreaMonsterProxy phantomArenaAreaMonsterProxy = (PhantomArenaAreaMonsterProxy)value;
				switch (buffShowType)
				{
				case EBuffShowType.UpGrade:
					phantomArenaAreaMonsterProxy?.AreaItem.SetBuffUpActive(isActive: true);
					break;
				case EBuffShowType.DownGrade:
					phantomArenaAreaMonsterProxy?.AreaItem.SetBuffDownActive(isActive: true);
					break;
				}
			}
		}
	}

	public void RefreshBattleCard(int cardId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhantomArenaAreaProxyBase value in CardProxyMap.Values)
		{
			if (value.Card != null && value.Card.Data.CardId == cardId)
			{
				UniTaskExtensions.Forget(value.Card.RefreshSelfAsync());
				break;
			}
		}
	}

	public void RefreshAllBattleCard()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhantomArenaAreaProxyBase value in CardProxyMap.Values)
		{
			if (value.Card != null)
			{
				Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "RefreshAllBattleCard", new ReadOnlySpan<(string, object)>(("CardId", (object)value.Card.Data.CardId)));
				UniTaskExtensions.Forget(value.Card.RefreshSelfAsync());
			}
		}
	}

	public PhantomArenaAreaProxyBase GetCardProxyByCardId(int cardId)
	{
		foreach (PhantomArenaAreaProxyBase value in CardProxyMap.Values)
		{
			if (value.Card != null && value.Card.Data.CardId == cardId)
			{
				return value;
			}
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CDestroyCardByLibrary_003Ed__24))]
	public UniTask DestroyCardByLibrary(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyCardByLibrary_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyCardByLibrary_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CResetCardPosition_003Ed__25))]
	public UniTask ResetCardPosition(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CResetCardPosition_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetCardPosition_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRemoveCardToLibrary_003Ed__26))]
	public UniTask RemoveCardToLibrary(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRemoveCardToLibrary_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRemoveCardToLibrary_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CResetFunctionalToMonster_003Ed__27))]
	public UniTask ResetFunctionalToMonster(PhantomArenaCard card, int lastCardIndex, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CResetFunctionalToMonster_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj.lastCardIndex = lastCardIndex;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetFunctionalToMonster_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFunctionalCardToFunctionalTop_003Ed__28))]
	public UniTask FunctionalCardToFunctionalTop(PhantomArenaCard card, int slotIndex, bool needDragUpTween)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CFunctionalCardToFunctionalTop_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj.slotIndex = slotIndex;
		obj.needDragUpTween = needDragUpTween;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFunctionalCardToFunctionalTop_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCopyCardListToFight_003Ed__29))]
	public UniTask CopyCardListToFight(PhantomBattleFighterInfo[] cardInfoList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCopyCardListToFight_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cardInfoList = cardInfoList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCopyCardListToFight_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayDamageHitEffect_003Ed__30))]
	public UniTask PlayDamageHitEffect(int fightId, UUIItem toItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDamageHitEffect_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fightId = fightId;
		obj.toItem = toItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDamageHitEffect_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFunctionalToRecycle_003Ed__31))]
	public UniTask FunctionalToRecycle(PhantomArenaCard card)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFunctionalToRecycle_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFunctionalToRecycle_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public PhantomArenaAreaProxyBase GetCardProxyByIndex(int index)
	{
		if (!CardProxyMap.ContainsKey(index))
		{
			return null;
		}
		return CardProxyMap[index];
	}

	[AsyncStateMachine(typeof(_003CRefreshEffect_003Ed__33))]
	public UniTask RefreshEffect(int cardId, int curEffectCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshEffect_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cardId = cardId;
		obj.curEffectCount = curEffectCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshEffect_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CReconstructFightCardToRecycle_003Ed__34))]
	public UniTask ReconstructFightCardToRecycle(IEnumerable<int> cardIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CReconstructFightCardToRecycle_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cardIdList = cardIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReconstructFightCardToRecycle_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length < 3)
		{
			return null;
		}
		switch (configParams[0])
		{
		case "BattleCard":
		{
			int key = int.Parse(configParams[2]);
			if (CardProxyMap.ContainsKey(key))
			{
				return CardProxyMap[key].Card?.GetGuideUiItemAndUiItemForShowEx(configParams);
			}
			return null;
		}
		case "BattleCardById":
		case "BattleCardSkillById":
		{
			int num = int.Parse(configParams[2]);
			foreach (PhantomArenaAreaProxyBase value in CardProxyMap.Values)
			{
				PhantomArenaCard? card = value.Card;
				if (card != null && card.Data?.ConfigId == num)
				{
					return value.Card.GetGuideUiItemAndUiItemForShowEx(configParams);
				}
			}
			break;
		}
		}
		return null;
	}
}
