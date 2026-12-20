using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Ai;

public class EvolveCardOperation : NpcAiOperation
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteAiOperation_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EvolveCardOperation _003C_003E4__this;

		public PhantomArenaBattleProxy proxy;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EvolveCardOperation evolveCardOperation = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016e;
				}
				PhantomBattleFighterInfo phantomBattleFighterInfo = evolveCardOperation.Info.PhantomBattleFighterInfo;
				PhantomBattleCardFighterInfoCtx val2 = ((phantomBattleFighterInfo != null) ? phantomBattleFighterInfo.PhantomBattleCardFighterInfoCtx : null);
				if (val2 != null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("进化索引", val2.SlotIndex);
					buffer[1] = ("CardId", val2.CardUid);
					instance.Info((ELogModule)272, (ELogAuthor)10, "执行进化卡牌操作", (ReadOnlySpan<(string, object)>)buffer);
					PhantomArenaOpponentData opponentData = PhantomArenaBattleModel.Instance.OpponentData;
					opponentData.RefreshCanEvolveNum(evolveCardOperation.Info.CanEvolveNum);
					if (evolveCardOperation.Info.PhantomBattleFighterInfo != null)
					{
						opponentData.SetBattleCardData(evolveCardOperation.Info.PhantomBattleFighterInfo);
					}
					opponentData.RefreshHandCardNum(evolveCardOperation.Info.HandCardNum);
					opponentData.RefreshCardLibraryNum(evolveCardOperation.Info.CardLibraryNum);
					UniTask val3 = proxy.OpponentArea.FunctionalArea.TryEvolveCard(val2.CardUid, val2.SlotIndex);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAiOperation_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_016e;
				}
				goto end_IL_000e;
				IL_016e:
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

	public NpcPhantomBattleEvolveInfo Info { get; private set; }

	public EvolveCardOperation(NpcPhantomBattleEvolveInfo info)
	{
		Info = info;
	}

	[AsyncStateMachine(typeof(_003CExecuteAiOperation_003Ed__5))]
	public override UniTask ExecuteAiOperation(PhantomArenaBattleProxy proxy)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteAiOperation_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.proxy = proxy;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteAiOperation_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
