using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Ai;

public class ClickCardSkillOperation : NpcAiOperation
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteAiOperation_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ClickCardSkillOperation _003C_003E4__this;

		public PhantomArenaBattleProxy proxy;

		private PhantomArenaOpponentData _003CopponentData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ClickCardSkillOperation clickCardSkillOperation = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				int fightId;
				switch (num)
				{
				default:
					if (clickCardSkillOperation.Info.SelectFighterUId != null && clickCardSkillOperation.Info.SelectFighterUId.Count != 0)
					{
						Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "点击卡牌技能", new ReadOnlySpan<(string, object)>(("CardId", (object)clickCardSkillOperation.Info.CardUId)));
						_003CopponentData_003E5__2 = PhantomArenaBattleModel.Instance.OpponentData;
						PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(clickCardSkillOperation.Info.CardConfId);
						if (phantomBattleCardConfig.Type == 3)
						{
							val2 = proxy.OpponentArea.FiledArea.TriggerSkill();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAiOperation_003Ed__5>(ref val, ref this);
								return;
							}
							goto IL_0117;
						}
						goto IL_011e;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0117;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_024f;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0117:
					val.GetResult();
					goto IL_011e;
					IL_011e:
					_003CopponentData_003E5__2.RefreshCardLibraryNum(clickCardSkillOperation.Info.CurCardLibraryNum);
					if (_003CopponentData_003E5__2.HandCardNum != clickCardSkillOperation.Info.HandCardNum)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("最终手牌数量", clickCardSkillOperation.Info.HandCardNum);
						buffer[1] = ("当前手牌数量", _003CopponentData_003E5__2.HandCardNum);
						instance.Info((ELogModule)272, (ELogAuthor)10, "使用服务器数量", (ReadOnlySpan<(string, object)>)buffer);
						_003CopponentData_003E5__2.RefreshHandCardNum(clickCardSkillOperation.Info.HandCardNum, fire: false);
						val2 = proxy.OpponentArea.HandArea.RefreshHandCardNum(clickCardSkillOperation.Info.HandCardNum);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAiOperation_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_024f;
					}
					goto IL_0256;
					IL_024f:
					val.GetResult();
					goto IL_0256;
					IL_0256:
					fightId = PhantomArenaBattleModel.Instance.OpponentData.FightId;
					PhantomArenaBattleModel.Instance.BuffEffectData.PushBuffEffectDataByNpc(fightId, clickCardSkillOperation.Info, (ENotifyMessageId)18019, isWaitEffect: false);
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行点击技能附带效果", new ReadOnlySpan<(string, object)>(("CardId", (object)clickCardSkillOperation.Info.CardUId)));
					val2 = proxy.BuffEffectManager.ShowSkillEffect();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAiOperation_003Ed__5>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CopponentData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CopponentData_003E5__2 = null;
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

	public NpcPhantomBattleCardDurableSkillInfo Info { get; private set; }

	public ClickCardSkillOperation(NpcPhantomBattleCardDurableSkillInfo info)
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
