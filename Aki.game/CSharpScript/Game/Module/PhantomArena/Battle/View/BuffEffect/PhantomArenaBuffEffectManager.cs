using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.BuffEffect;

public class PhantomArenaBuffEffectManager
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteEffectContext_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		public IBuffEffectData effectData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[12]
					{
						phantomArenaBuffEffectManager.PhantomBattleDealEffectContext(effectData),
						phantomArenaBuffEffectManager.NpcPhantomBattleDealEffectContext(effectData),
						phantomArenaBuffEffectManager.PhantomBattleAddBuffEffectContext(effectData),
						phantomArenaBuffEffectManager.PhantomBattleCardSelectEffectContext(effectData),
						phantomArenaBuffEffectManager.NpcPhantomBattleCardSelectEffectContext(effectData),
						phantomArenaBuffEffectManager.PhantomBattleCopyCardEffectContext(effectData),
						phantomArenaBuffEffectManager.PhantomBattleDestroyCardEffectContext(effectData),
						phantomArenaBuffEffectManager.PhantomBattleTakeTargetAttrEffectContext(effectData),
						phantomArenaBuffEffectManager.PhantomBattleCallCardEffectContext(effectData),
						phantomArenaBuffEffectManager.NpcPhantomBattleAreaLockEffectContext(effectData),
						phantomArenaBuffEffectManager.PhantomBattleDirectDamage(effectData),
						phantomArenaBuffEffectManager.PhantomBattleReconstruct(effectData)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteEffectContext_003Ed__4>(ref val2, ref this);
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
	private struct _003CHandleNpcFieldSealEffect_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NpcPhantomBattleAreaLockEffectCtx effectContext;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Invalid comparison between Unknown and I4
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ec;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a6;
				}
				if ((int)effectContext.AreaType == 1)
				{
					UniTask val2;
					if (!effectContext.Seal)
					{
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发解封Npc领域效果", default(ReadOnlySpan<(string, object)>));
						PhantomArenaBattleModel.Instance.OpponentData.RefreshFieldLockData(effectContext.UnLockRound, fire: false);
						val2 = phantomArenaBuffEffectManager.Proxy.ShowNpcFieldUnlockEffect();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleNpcFieldSealEffect_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_01a6;
					}
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发封印Npc领域效果", default(ReadOnlySpan<(string, object)>));
					PhantomArenaOpponentData opponentData = PhantomArenaBattleModel.Instance.OpponentData;
					PhantomArenaFieldData fieldData = opponentData.FieldData;
					if (fieldData == null || !fieldData.IsInSeal)
					{
						opponentData.RefreshFieldLockData(effectContext.UnLockRound, fire: false);
						val2 = phantomArenaBuffEffectManager.Proxy.ShowNpcFieldSealEffect();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleNpcFieldSealEffect_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_00ec;
					}
					opponentData.RefreshFieldLockData(effectContext.UnLockRound);
				}
				goto end_IL_000e;
				IL_01a6:
				val.GetResult();
				goto end_IL_000e;
				IL_00ec:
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
	private struct _003CHandleOwnFieldSealEffect_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NpcPhantomBattleAreaLockEffectCtx context;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		private PhantomArenaOwnData _003CownData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Invalid comparison between Unknown and I4
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0186;
				}
				if ((int)context.AreaType == 1)
				{
					_003CownData_003E5__2 = PhantomArenaBattleModel.Instance.OwnData;
					UniTask val2;
					if (context.Seal)
					{
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发封印己方领域效果", default(ReadOnlySpan<(string, object)>));
						_003CownData_003E5__2.RefreshFieldLockData(context.UnLockRound);
						val2 = phantomArenaBuffEffectManager.Proxy.ShowOwnFieldSealEffect();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleOwnFieldSealEffect_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_00e1;
					}
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发解封己方领域效果", default(ReadOnlySpan<(string, object)>));
					PhantomArenaBattleModel.Instance.OwnData.RefreshFieldLockData(context.UnLockRound);
					val2 = phantomArenaBuffEffectManager.Proxy.ShowOwnFieldUnlockEffect();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleOwnFieldSealEffect_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0186;
				}
				if ((int)context.AreaType == 0)
				{
					if (context.Seal)
					{
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发封印己方回收效果", default(ReadOnlySpan<(string, object)>));
						PhantomArenaBattleModel.Instance.OwnData.RefreshRecycleLockData(context.UnLockRound, fire: false);
					}
					else
					{
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发解封己方回收效果", default(ReadOnlySpan<(string, object)>));
						PhantomArenaBattleModel.Instance.OwnData.RefreshRecycleLockData(context.UnLockRound, fire: false);
					}
				}
				goto end_IL_000e;
				IL_018d:
				PhantomCardData phantomCardData = _003CownData_003E5__2.FieldData?.CardData;
				if (phantomCardData != null)
				{
					_003CownData_003E5__2.HandCardToFightCard(phantomCardData, context.PhantomBattleFighterInfo);
				}
				_003CownData_003E5__2 = null;
				goto end_IL_000e;
				IL_00e1:
				val.GetResult();
				goto IL_018d;
				IL_0186:
				val.GetResult();
				goto IL_018d;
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
	private struct _003CNpcPhantomBattleAreaLockEffectContext_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IBuffEffectData info;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Invalid comparison between Unknown and I4
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				}
				PhantomBattleEffectResultInfo effect = info.Effect;
				if (((effect != null) ? effect.NpcPhantomBattleAreaLockEffectCtx : null) != null)
				{
					NpcPhantomBattleAreaLockEffectCtx npcPhantomBattleAreaLockEffectCtx = info.Effect.NpcPhantomBattleAreaLockEffectCtx;
					UniTask val2;
					if ((int)npcPhantomBattleAreaLockEffectCtx.Camp == 0)
					{
						val2 = phantomArenaBuffEffectManager.HandleNpcFieldSealEffect(npcPhantomBattleAreaLockEffectCtx);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNpcPhantomBattleAreaLockEffectContext_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_00a6;
					}
					if ((int)npcPhantomBattleAreaLockEffectCtx.Camp == 1)
					{
						val2 = phantomArenaBuffEffectManager.HandleOwnFieldSealEffect(npcPhantomBattleAreaLockEffectCtx);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNpcPhantomBattleAreaLockEffectContext_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_010e;
					}
				}
				goto end_IL_000e;
				IL_010e:
				val.GetResult();
				goto end_IL_000e;
				IL_00a6:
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
	private struct _003CNpcPhantomBattleCardSelectEffectContext_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IBuffEffectData info;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0108;
				}
				PhantomBattleEffectResultInfo effect = info.Effect;
				if (((effect != null) ? effect.NpcPhantomBattleCardSelectEffectCtx : null) != null)
				{
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发Npc选牌效果", default(ReadOnlySpan<(string, object)>));
					PhantomArenaOpponentData opponentData = PhantomArenaBattleModel.Instance.OpponentData;
					opponentData.RefreshHandCardNum(info.Effect.NpcPhantomBattleCardSelectEffectCtx.CurHandNum, fire: false);
					opponentData.RefreshCardLibraryNum(info.Effect.NpcPhantomBattleCardSelectEffectCtx.CardLibraryNum);
					UniTask val2 = phantomArenaBuffEffectManager.Proxy.OpponentArea.HandArea.RefreshHandCardNum(info.Effect.NpcPhantomBattleCardSelectEffectCtx.CurHandNum);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNpcPhantomBattleCardSelectEffectContext_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0108;
				}
				goto end_IL_000e;
				IL_0108:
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
	private struct _003CNpcPhantomBattleDealEffectContext_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IBuffEffectData info;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0108;
				}
				PhantomBattleEffectResultInfo effect = info.Effect;
				if (((effect != null) ? effect.NpcPhantomBattleDealEffectCtx : null) != null)
				{
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发Npc抽牌效果", default(ReadOnlySpan<(string, object)>));
					PhantomArenaOpponentData opponentData = PhantomArenaBattleModel.Instance.OpponentData;
					opponentData.RefreshHandCardNum(info.Effect.NpcPhantomBattleDealEffectCtx.CurHandNum, fire: false);
					opponentData.RefreshCardLibraryNum(info.Effect.NpcPhantomBattleDealEffectCtx.CardLibraryNum);
					UniTask val2 = phantomArenaBuffEffectManager.Proxy.OpponentArea.HandArea.RefreshHandCardNum(info.Effect.NpcPhantomBattleDealEffectCtx.CurHandNum);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNpcPhantomBattleDealEffectContext_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0108;
				}
				goto end_IL_000e;
				IL_0108:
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
	private struct _003CPhantomBattleCallCardEffectContext_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IBuffEffectData info;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0330: Unknown result type (might be due to invalid IL or missing references)
			//IL_0335: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Invalid comparison between Unknown and I4
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Invalid comparison between Unknown and I4
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Invalid comparison between Unknown and I4
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Invalid comparison between Unknown and I4
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				switch (num)
				{
				default:
				{
					PhantomBattleEffectResultInfo effect = info.Effect;
					if (((effect != null) ? effect.PhantomBattleCallCardEffectCtx : null) != null)
					{
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发召唤卡效果", default(ReadOnlySpan<(string, object)>));
						PhantomBattleCallCardEffectCtx phantomBattleCallCardEffectCtx = info.Effect.PhantomBattleCallCardEffectCtx;
						UniTask val2;
						if (phantomBattleCallCardEffectCtx != null && (int)phantomBattleCallCardEffectCtx.Camp == 1)
						{
							RepeatedField<PhantomBattleFighterInfo> phantomBattleFighterInfo = info.Effect.PhantomBattleCallCardEffectCtx.PhantomBattleFighterInfo;
							PhantomBattleSelectedCardFromType fromType = info.Effect.PhantomBattleCallCardEffectCtx.FromType;
							PhantomArenaOwnData ownData = PhantomArenaBattleModel.Instance.OwnData;
							PhantomBattleFighterInfo[] array = new PhantomBattleFighterInfo[phantomBattleFighterInfo.Count];
							phantomBattleFighterInfo.CopyTo(array, 0);
							ownData.CallCardListToFight(array, fromType);
							ownData.RefreshCardLibraryNum(info.Effect.PhantomBattleCallCardEffectCtx.HeapNum);
							if ((int)fromType == 0)
							{
								PhantomBattleFighterInfo[] array2 = new PhantomBattleFighterInfo[phantomBattleFighterInfo.Count];
								phantomBattleFighterInfo.CopyTo(array2, 0);
								val2 = phantomArenaBuffEffectManager.Proxy.OwnArea.CallHandCardListToFight(array2);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleCallCardEffectContext_003Ed__13>(ref val, ref this);
									return;
								}
								goto IL_0178;
							}
							if ((int)fromType == 1)
							{
								PhantomBattleFighterInfo[] array3 = new PhantomBattleFighterInfo[phantomBattleFighterInfo.Count];
								phantomBattleFighterInfo.CopyTo(array3, 0);
								val2 = phantomArenaBuffEffectManager.Proxy.OwnArea.CallLibraryCardListToFight(array3);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleCallCardEffectContext_003Ed__13>(ref val, ref this);
									return;
								}
								goto IL_0209;
							}
							goto IL_0210;
						}
						PhantomBattleCallCardEffectCtx phantomBattleCallCardEffectCtx2 = info.Effect.PhantomBattleCallCardEffectCtx;
						if (phantomBattleCallCardEffectCtx2 != null && (int)phantomBattleCallCardEffectCtx2.Camp == 0)
						{
							RepeatedField<PhantomBattleFighterInfo> phantomBattleFighterInfo2 = info.Effect.PhantomBattleCallCardEffectCtx.PhantomBattleFighterInfo;
							PhantomBattleSelectedCardFromType fromType2 = info.Effect.PhantomBattleCallCardEffectCtx.FromType;
							PhantomArenaOpponentData opponentData = PhantomArenaBattleModel.Instance.OpponentData;
							PhantomBattleFighterInfo[] array4 = new PhantomBattleFighterInfo[phantomBattleFighterInfo2.Count];
							phantomBattleFighterInfo2.CopyTo(array4, 0);
							opponentData.SetBattleCardDataList(array4);
							if ((int)fromType2 == 0)
							{
								opponentData.RefreshHandCardNum(info.Effect.PhantomBattleCallCardEffectCtx.HeadNum);
								PhantomBattleFighterInfo[] array5 = new PhantomBattleFighterInfo[phantomBattleFighterInfo2.Count];
								phantomBattleFighterInfo2.CopyTo(array5, 0);
								val2 = phantomArenaBuffEffectManager.Proxy.OpponentArea.CallHandCardListToFight(array5);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleCallCardEffectContext_003Ed__13>(ref val, ref this);
									return;
								}
								goto IL_034c;
							}
							if ((int)fromType2 == 1)
							{
								opponentData.RefreshCardLibraryNum(info.Effect.PhantomBattleCallCardEffectCtx.HeapNum);
								PhantomBattleFighterInfo[] array6 = new PhantomBattleFighterInfo[phantomBattleFighterInfo2.Count];
								phantomBattleFighterInfo2.CopyTo(array6, 0);
								val2 = phantomArenaBuffEffectManager.Proxy.OpponentArea.CallLibraryCardListToFight(array6);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleCallCardEffectContext_003Ed__13>(ref val, ref this);
									return;
								}
								break;
							}
						}
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0178;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0209;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_034c;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0178:
					val.GetResult();
					goto IL_0210;
					IL_034c:
					val.GetResult();
					goto end_IL_000e;
					IL_0209:
					val.GetResult();
					goto IL_0210;
					IL_0210:
					phantomArenaBuffEffectManager.Proxy.OwnArea.HandArea.RefreshHandCardSequence();
					goto end_IL_000e;
				}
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
	private struct _003CPhantomBattleCopyCardEffectContext_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IBuffEffectData info;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Invalid comparison between Unknown and I4
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Invalid comparison between Unknown and I4
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0139;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0227;
				}
				PhantomBattleEffectResultInfo effect = info.Effect;
				if (((effect != null) ? effect.PhantomBattleCopyCardEffectCtx : null) != null)
				{
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发复制效果", default(ReadOnlySpan<(string, object)>));
					PhantomBattleCopyCardEffectCtx phantomBattleCopyCardEffectCtx = info.Effect.PhantomBattleCopyCardEffectCtx;
					UniTask val2;
					if (phantomBattleCopyCardEffectCtx != null && (int)phantomBattleCopyCardEffectCtx.Camp == 1)
					{
						RepeatedField<PhantomBattleFighterInfo> phantomBattleFighterInfo = info.Effect.PhantomBattleCopyCardEffectCtx.PhantomBattleFighterInfo;
						PhantomArenaOwnData ownData = PhantomArenaBattleModel.Instance.OwnData;
						PhantomBattleFighterInfo[] array = new PhantomBattleFighterInfo[phantomBattleFighterInfo.Count];
						phantomBattleFighterInfo.CopyTo(array, 0);
						ownData.AddCardListToFight(array);
						PhantomBattleFighterInfo[] array2 = new PhantomBattleFighterInfo[phantomBattleFighterInfo.Count];
						phantomBattleFighterInfo.CopyTo(array2, 0);
						val2 = phantomArenaBuffEffectManager.Proxy.OwnArea.FunctionalArea.CopyCardListToFight(array2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleCopyCardEffectContext_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_0139;
					}
					PhantomBattleCopyCardEffectCtx phantomBattleCopyCardEffectCtx2 = info.Effect.PhantomBattleCopyCardEffectCtx;
					if (phantomBattleCopyCardEffectCtx2 != null && (int)phantomBattleCopyCardEffectCtx2.Camp == 0)
					{
						RepeatedField<PhantomBattleFighterInfo> phantomBattleFighterInfo2 = info.Effect.PhantomBattleCopyCardEffectCtx.PhantomBattleFighterInfo;
						PhantomArenaOpponentData opponentData = PhantomArenaBattleModel.Instance.OpponentData;
						PhantomBattleFighterInfo[] array3 = new PhantomBattleFighterInfo[phantomBattleFighterInfo2.Count];
						phantomBattleFighterInfo2.CopyTo(array3, 0);
						opponentData.SetBattleCardDataList(array3);
						val2 = phantomArenaBuffEffectManager.Proxy.OpponentArea.FunctionalArea.CopyCardListToFight((IEnumerable<PhantomBattleFighterInfo>)phantomBattleFighterInfo2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleCopyCardEffectContext_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_0227;
					}
				}
				goto end_IL_000e;
				IL_0227:
				val.GetResult();
				goto end_IL_000e;
				IL_0139:
				val.GetResult();
				phantomArenaBuffEffectManager.Proxy.OwnArea.HandArea.RefreshHandCardSequence();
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
	private struct _003CPhantomBattleDealEffectContext_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IBuffEffectData info;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0161;
				}
				PhantomBattleEffectResultInfo effect = info.Effect;
				if (((effect != null) ? effect.PhantomBattleDealEffectCtx : null) != null)
				{
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发抽牌效果", default(ReadOnlySpan<(string, object)>));
					PhantomArenaOwnData ownData = PhantomArenaBattleModel.Instance.OwnData;
					ownData.RefreshCardLibraryNum(info.Effect.PhantomBattleDealEffectCtx.CardLibraryNum);
					RepeatedField<PhantomBattleHandCardInfo> phantomBattleHandCardInfos = info.Effect.PhantomBattleDealEffectCtx.PhantomBattleHandCardInfos;
					PhantomBattleHandCardInfo[] array = new PhantomBattleHandCardInfo[phantomBattleHandCardInfos.Count];
					phantomBattleHandCardInfos.CopyTo(array, 0);
					ownData.AddHandDataList(array, fire: false);
					List<int> list = new List<int>();
					IEnumerator<PhantomBattleHandCardInfo> enumerator = info.Effect.PhantomBattleDealEffectCtx.PhantomBattleHandCardInfos.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhantomBattleHandCardInfo current = enumerator.Current;
							list.Add(current.CardUid);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					UniTask val2 = phantomArenaBuffEffectManager.Proxy.OwnArea.HandArea.AddCard(list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleDealEffectContext_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0161;
				}
				goto end_IL_000e;
				IL_0161:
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
	private struct _003CPhantomBattleDestroyCardEffectContext_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IBuffEffectData info;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Invalid comparison between Unknown and I4
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Invalid comparison between Unknown and I4
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0124;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0200;
				}
				PhantomBattleEffectResultInfo effect = info.Effect;
				if (((effect != null) ? effect.PhantomBattleDestroyCardEffectCtx : null) != null)
				{
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发销毁效果", default(ReadOnlySpan<(string, object)>));
					PhantomBattleFighterInfo phantomBattleFighterInfo = info.Effect.PhantomBattleDestroyCardEffectCtx.PhantomBattleFighterInfo;
					PhantomBattleDestroyCardEffectCtx phantomBattleDestroyCardEffectCtx = info.Effect.PhantomBattleDestroyCardEffectCtx;
					UniTask val2;
					if (phantomBattleDestroyCardEffectCtx != null && (int)phantomBattleDestroyCardEffectCtx.Camp == 1)
					{
						PhantomArenaOwnData ownData = PhantomArenaBattleModel.Instance.OwnData;
						int uId = phantomBattleFighterInfo.UId;
						PhantomCardData battleCardByCardId = ownData.GetBattleCardByCardId(uId);
						ownData.DestroyFightCard(uId);
						val2 = phantomArenaBuffEffectManager.Proxy.OwnArea.FunctionalArea.DestroyCardByLibrary(battleCardByCardId.Index);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleDestroyCardEffectContext_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_0124;
					}
					PhantomBattleDestroyCardEffectCtx phantomBattleDestroyCardEffectCtx2 = info.Effect.PhantomBattleDestroyCardEffectCtx;
					if (phantomBattleDestroyCardEffectCtx2 != null && (int)phantomBattleDestroyCardEffectCtx2.Camp == 0)
					{
						PhantomArenaOpponentData opponentData = PhantomArenaBattleModel.Instance.OpponentData;
						int uId2 = phantomBattleFighterInfo.UId;
						PhantomCardData battleCardByCardId2 = opponentData.GetBattleCardByCardId(uId2);
						opponentData.RemoveBattleCardDataByIndex(battleCardByCardId2.Index);
						val2 = phantomArenaBuffEffectManager.Proxy.OpponentArea.FunctionalArea.DestroyCardByIndex(battleCardByCardId2.Index);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleDestroyCardEffectContext_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_0200;
					}
				}
				goto end_IL_000e;
				IL_0200:
				val.GetResult();
				goto end_IL_000e;
				IL_0124:
				val.GetResult();
				phantomArenaBuffEffectManager.Proxy.OwnArea.HandArea.RefreshHandCardSequence();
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
	private struct _003CPhantomBattleDirectDamage_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IBuffEffectData info;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		private PhantomBattleDirectDamage _003Ccontext_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					PhantomBattleEffectResultInfo effect = info.Effect;
					if (((effect != null) ? effect.PhantomBattleDirectDamage : null) != null)
					{
						_003Ccontext_003E5__2 = info.Effect.PhantomBattleDirectDamage;
						if (_003Ccontext_003E5__2.TargetIsPlayer)
						{
							Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发Npc直伤效果", default(ReadOnlySpan<(string, object)>));
							PhantomArenaBattleModel.Instance.OwnData.RefreshBattleHpStatus(_003Ccontext_003E5__2.FinalHp, fire: false);
							UUIItem roleRootItem = phantomArenaBuffEffectManager.Proxy.OwnArea.RolePanel.GetRoleRootItem();
							val2 = phantomArenaBuffEffectManager.Proxy.OpponentArea.FunctionalArea.PlayDamageHitEffect(_003Ccontext_003E5__2.CardFighterUid, roleRootItem);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleDirectDamage_003Ed__17>(ref val, ref this);
								return;
							}
							goto IL_012c;
						}
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发己方直伤效果", default(ReadOnlySpan<(string, object)>));
						PhantomArenaBattleModel.Instance.OpponentData.RefreshBattleHpStatus(_003Ccontext_003E5__2.FinalHp, fire: false);
						UUIItem roleRootItem2 = phantomArenaBuffEffectManager.Proxy.OpponentArea.RolePanel.GetRoleRootItem();
						val2 = phantomArenaBuffEffectManager.Proxy.OwnArea.FunctionalArea.PlayDamageHitEffect(_003Ccontext_003E5__2.CardFighterUid, roleRootItem2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleDirectDamage_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_027d;
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012c;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a9;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_027d;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02f7;
					}
					IL_027d:
					val.GetResult();
					val2 = phantomArenaBuffEffectManager.Proxy.OpponentArea.RolePanel.PlayBeHitEffect(-_003Ccontext_003E5__2.Damage);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleDirectDamage_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_02f7;
					IL_012c:
					val.GetResult();
					val2 = phantomArenaBuffEffectManager.Proxy.OwnArea.RolePanel.PlayBeHitEffect(-_003Ccontext_003E5__2.Damage);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleDirectDamage_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_01a9;
					IL_01a9:
					val.GetResult();
					break;
					IL_02f7:
					val.GetResult();
					break;
				}
				_003Ccontext_003E5__2 = null;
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
	private struct _003CPhantomBattleReconstruct_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IBuffEffectData info;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		private PhantomBattleReconstruct _003Ccontext_003E5__2;

		private Awaiter _003C_003Eu__1;

		private PhantomArenaOpponentData _003CopponentData_003E5__3;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Invalid comparison between Unknown and I4
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Invalid comparison between Unknown and I4
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					PhantomBattleEffectResultInfo effect = info.Effect;
					if (((effect != null) ? effect.PhantomBattleReconstruct : null) != null)
					{
						_003Ccontext_003E5__2 = info.Effect.PhantomBattleReconstruct;
						if ((int)_003Ccontext_003E5__2.Camp == 1)
						{
							Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发己方重构效果", default(ReadOnlySpan<(string, object)>));
							PhantomArenaOwnData ownData = PhantomArenaBattleModel.Instance.OwnData;
							ownData.RemoveFightCardListToRecycle((IEnumerable<int>)_003Ccontext_003E5__2.CardUid);
							ownData.RefreshCardLibraryNum(_003Ccontext_003E5__2.HeapNum);
							val2 = phantomArenaBuffEffectManager.Proxy.OwnArea.FunctionalArea.ReconstructFightCardToRecycle((IEnumerable<int>)_003Ccontext_003E5__2.CardUid);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleReconstruct_003Ed__18>(ref val, ref this);
								return;
							}
							goto IL_0123;
						}
						if ((int)_003Ccontext_003E5__2.Camp != 0)
						{
							break;
						}
						_003CopponentData_003E5__3 = PhantomArenaBattleModel.Instance.OpponentData;
						_003CopponentData_003E5__3.RefreshCardLibraryNum(_003Ccontext_003E5__2.HeapNum);
						if ((int)_003Ccontext_003E5__2.Type == 1)
						{
							Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发Npc重构场上效果", default(ReadOnlySpan<(string, object)>));
							_003CopponentData_003E5__3.RefreshCardLibraryNum(_003Ccontext_003E5__2.HeapNum);
							_003CopponentData_003E5__3.RemoveFightCardListToRecycle((IEnumerable<int>)_003Ccontext_003E5__2.CardUid);
							val2 = phantomArenaBuffEffectManager.Proxy.OpponentArea.FunctionalArea.ReconstructFightCardToRecycle((IEnumerable<int>)_003Ccontext_003E5__2.CardUid);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleReconstruct_003Ed__18>(ref val, ref this);
								return;
							}
							goto IL_025d;
						}
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发Npc重构手牌效果", default(ReadOnlySpan<(string, object)>));
						val2 = phantomArenaBuffEffectManager.Proxy.OpponentArea.HandArea.BackToRecycle(_003Ccontext_003E5__2.CardUid.Count);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleReconstruct_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_02ff;
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0123;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_025d;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02ff;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03a2;
					}
					IL_0123:
					val.GetResult();
					PhantomArenaBattleModel.Instance.RemoveWaitReconstructCardIdList((IEnumerable<int>)_003Ccontext_003E5__2.CardUid);
					phantomArenaBuffEffectManager.Proxy.OwnArea.HandArea.RefreshHandCardSequence();
					break;
					IL_03a9:
					_003CopponentData_003E5__3 = null;
					break;
					IL_025d:
					val.GetResult();
					goto IL_03a9;
					IL_02ff:
					val.GetResult();
					_003CopponentData_003E5__3.RefreshCardLibraryNum(_003Ccontext_003E5__2.HeapNum);
					_003CopponentData_003E5__3.RefreshHandCardNum(_003Ccontext_003E5__2.HandNum, fire: false);
					val2 = phantomArenaBuffEffectManager.Proxy.OpponentArea.HandArea.RefreshHandCardNum(_003Ccontext_003E5__2.HandNum);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPhantomBattleReconstruct_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_03a2;
					IL_03a2:
					val.GetResult();
					goto IL_03a9;
				}
				_003Ccontext_003E5__2 = null;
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
	private struct _003CShowSkillEffect_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				switch (num)
				{
				default:
				{
					IBuffEffectData buffEffectData = PhantomArenaBattleModel.Instance.BuffEffectData.PopBuffEffectData();
					if (buffEffectData != null)
					{
						UniTask val2;
						if (buffEffectData.Effect == null)
						{
							val2 = phantomArenaBuffEffectManager.ShowSkillEffect();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowSkillEffect_003Ed__2>(ref val, ref this);
								return;
							}
							goto IL_0098;
						}
						if ((int)buffEffectData.Effect.Result != 0)
						{
							ErrorCodeController.Instance.OpenErrorCodeTipView(buffEffectData.Effect.Result, buffEffectData.NotifyId.HasValue ? ((int)buffEffectData.NotifyId.Value) : 0);
							val2 = phantomArenaBuffEffectManager.ShowSkillEffect();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowSkillEffect_003Ed__2>(ref val, ref this);
								return;
							}
							goto IL_0147;
						}
						val2 = phantomArenaBuffEffectManager.ExecuteEffectContext(buffEffectData);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowSkillEffect_003Ed__2>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0098;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0147;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0147:
					val.GetResult();
					goto end_IL_000e;
					IL_0098:
					val.GetResult();
					goto end_IL_000e;
				}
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
	private struct _003CTriggerSkillEffectByNpc_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IBuffEffectData effectData;

		public PhantomArenaBuffEffectManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBuffEffectManager phantomArenaBuffEffectManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dd;
				}
				if (effectData.Effect != null)
				{
					if ((int)effectData.Effect.Result == 0)
					{
						UniTask val2 = phantomArenaBuffEffectManager.ExecuteEffectContext(effectData);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTriggerSkillEffectByNpc_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_00dd;
					}
					ErrorCodeController.Instance.OpenErrorCodeTipView(effectData.Effect.Result, effectData.NotifyId.HasValue ? ((int)effectData.NotifyId.Value) : 0);
				}
				goto end_IL_000e;
				IL_00dd:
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

	public PhantomArenaBattleProxy Proxy;

	public PhantomArenaBuffEffectManager(PhantomArenaBattleProxy proxy)
	{
		Proxy = proxy;
	}

	[AsyncStateMachine(typeof(_003CShowSkillEffect_003Ed__2))]
	public UniTask ShowSkillEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowSkillEffect_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowSkillEffect_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTriggerSkillEffectByNpc_003Ed__3))]
	public UniTask TriggerSkillEffectByNpc(IBuffEffectData effectData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTriggerSkillEffectByNpc_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.effectData = effectData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTriggerSkillEffectByNpc_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteEffectContext_003Ed__4))]
	private UniTask ExecuteEffectContext(IBuffEffectData effectData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteEffectContext_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.effectData = effectData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteEffectContext_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPhantomBattleDealEffectContext_003Ed__5))]
	private UniTask PhantomBattleDealEffectContext(IBuffEffectData info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPhantomBattleDealEffectContext_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPhantomBattleDealEffectContext_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNpcPhantomBattleDealEffectContext_003Ed__6))]
	private UniTask NpcPhantomBattleDealEffectContext(IBuffEffectData info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNpcPhantomBattleDealEffectContext_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNpcPhantomBattleDealEffectContext_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask PhantomBattleAddBuffEffectContext(IBuffEffectData info)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleEffectResultInfo effect = info.Effect;
		if (((effect != null) ? effect.PhantomBattleAddBuffEffectCtx : null) != null)
		{
			Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发添加buff效果", default(ReadOnlySpan<(string, object)>));
			new PhantomArenaBuffEffectAddBuff(info, this).ShowBuffEffect();
		}
		return UniTask.CompletedTask;
	}

	private UniTask PhantomBattleCardSelectEffectContext(IBuffEffectData info)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleEffectResultInfo effect = info.Effect;
		if (((effect != null) ? effect.PhantomBattleCardSelectEffectCtx : null) != null)
		{
			Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发选牌效果", default(ReadOnlySpan<(string, object)>));
			new PhantomArenaBuffEffectChooseCard(info, this).ShowChooseCard();
		}
		return UniTask.CompletedTask;
	}

	[AsyncStateMachine(typeof(_003CNpcPhantomBattleCardSelectEffectContext_003Ed__9))]
	private UniTask NpcPhantomBattleCardSelectEffectContext(IBuffEffectData info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNpcPhantomBattleCardSelectEffectContext_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNpcPhantomBattleCardSelectEffectContext_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPhantomBattleCopyCardEffectContext_003Ed__10))]
	private UniTask PhantomBattleCopyCardEffectContext(IBuffEffectData info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPhantomBattleCopyCardEffectContext_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPhantomBattleCopyCardEffectContext_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPhantomBattleDestroyCardEffectContext_003Ed__11))]
	private UniTask PhantomBattleDestroyCardEffectContext(IBuffEffectData info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPhantomBattleDestroyCardEffectContext_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPhantomBattleDestroyCardEffectContext_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask PhantomBattleTakeTargetAttrEffectContext(IBuffEffectData info)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleEffectResultInfo effect = info.Effect;
		if (((effect != null) ? effect.PhantomBattleTakeTargetAttrEffectCtx : null) != null)
		{
			Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "触发获取目标属性效果", default(ReadOnlySpan<(string, object)>));
			if ((int)info.Effect.PhantomBattleTakeTargetAttrEffectCtx.Camp == 1)
			{
				PhantomArenaBattleModel.Instance.OwnData.RefreshCardAttr(battleAttrMap: new Dictionary<int, int>((IDictionary<int, int>)info.Effect.PhantomBattleTakeTargetAttrEffectCtx.TakeAttrInfo.BattleStatus), fightId: info.Effect.PhantomBattleTakeTargetAttrEffectCtx.TargetUid);
			}
			else if ((int)info.Effect.PhantomBattleTakeTargetAttrEffectCtx.Camp == 0)
			{
				PhantomArenaBattleModel.Instance.OpponentData.RefreshCardAttr(battleStatusMap: new Dictionary<int, int>((IDictionary<int, int>)info.Effect.PhantomBattleTakeTargetAttrEffectCtx.TakeAttrInfo.BattleStatus), fightId: info.Effect.PhantomBattleTakeTargetAttrEffectCtx.TargetUid);
			}
		}
		return UniTask.CompletedTask;
	}

	[AsyncStateMachine(typeof(_003CPhantomBattleCallCardEffectContext_003Ed__13))]
	private UniTask PhantomBattleCallCardEffectContext(IBuffEffectData info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPhantomBattleCallCardEffectContext_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPhantomBattleCallCardEffectContext_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHandleNpcFieldSealEffect_003Ed__14))]
	private UniTask HandleNpcFieldSealEffect(NpcPhantomBattleAreaLockEffectCtx effectContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleNpcFieldSealEffect_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.effectContext = effectContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleNpcFieldSealEffect_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHandleOwnFieldSealEffect_003Ed__15))]
	private UniTask HandleOwnFieldSealEffect(NpcPhantomBattleAreaLockEffectCtx context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleOwnFieldSealEffect_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleOwnFieldSealEffect_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNpcPhantomBattleAreaLockEffectContext_003Ed__16))]
	private UniTask NpcPhantomBattleAreaLockEffectContext(IBuffEffectData info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNpcPhantomBattleAreaLockEffectContext_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNpcPhantomBattleAreaLockEffectContext_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPhantomBattleDirectDamage_003Ed__17))]
	private UniTask PhantomBattleDirectDamage(IBuffEffectData info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPhantomBattleDirectDamage_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPhantomBattleDirectDamage_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPhantomBattleReconstruct_003Ed__18))]
	private UniTask PhantomBattleReconstruct(IBuffEffectData info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPhantomBattleReconstruct_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPhantomBattleReconstruct_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
