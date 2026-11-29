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

public class UseCardSkillOperation : NpcAiOperation
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteAiOperation_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UseCardSkillOperation _003C_003E4__this;

		public PhantomArenaBattleProxy proxy;

		private PhantomArenaOpponentData _003CopponentData_003E5__2;

		private int _003ChandCardNum_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0335: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_033e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UseCardSkillOperation useCardSkillOperation = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				int fightId;
				switch (num)
				{
				default:
				{
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "上阵变化卡牌", new ReadOnlySpan<(string, object)>(("CardId", (object)useCardSkillOperation.Info.CardUId)));
					_003CopponentData_003E5__2 = PhantomArenaBattleModel.Instance.OpponentData;
					_003ChandCardNum_003E5__3 = _003CopponentData_003E5__2.HandCardNum - 1;
					_003CopponentData_003E5__2.RefreshHandCardNum(_003ChandCardNum_003E5__3, fire: false);
					PhantomCardData cardData = _003CopponentData_003E5__2.CreatePhantomCardData(useCardSkillOperation.Info.CardUId, useCardSkillOperation.Info.CardConfId);
					PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(useCardSkillOperation.Info.CardConfId);
					if (phantomBattleCardConfig.Type == 3 && _003CopponentData_003E5__2.FieldData != null)
					{
						_003CopponentData_003E5__2.FieldData.SetCardData(cardData);
					}
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						proxy.OpponentArea.FunctionalArea.TryUseCardSkill(cardData),
						proxy.OpponentArea.HandArea.RefreshHandCardNum(_003ChandCardNum_003E5__3)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAiOperation_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_018d;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018d;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02c0;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_018d:
					val.GetResult();
					_003CopponentData_003E5__2.RefreshCardLibraryNum(useCardSkillOperation.Info.CurCardLibraryNum);
					if (_003CopponentData_003E5__2.HandCardNum != useCardSkillOperation.Info.HandCardNum)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("最终手牌数量", useCardSkillOperation.Info.HandCardNum);
						buffer[1] = ("当前手牌数量", _003ChandCardNum_003E5__3);
						instance.Info((ELogModule)272, (ELogAuthor)10, "使用服务器数量", (ReadOnlySpan<(string, object)>)buffer);
						_003CopponentData_003E5__2.RefreshHandCardNum(useCardSkillOperation.Info.HandCardNum, fire: false);
						val2 = proxy.OpponentArea.HandArea.RefreshHandCardNum(useCardSkillOperation.Info.HandCardNum);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAiOperation_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_02c0;
					}
					goto IL_02c7;
					IL_02c0:
					val.GetResult();
					goto IL_02c7;
					IL_02c7:
					fightId = _003CopponentData_003E5__2.FightId;
					PhantomArenaBattleModel.Instance.BuffEffectData.PushBuffEffectDataByNpc(fightId, useCardSkillOperation.Info, (ENotifyMessageId)18019, isWaitEffect: false);
					Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "执行上阵变化卡牌附带效果", new ReadOnlySpan<(string, object)>(("CardId", (object)useCardSkillOperation.Info.CardUId)));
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

	public NpcPhantomBattleCardSkillInfo Info { get; private set; }

	public UseCardSkillOperation(NpcPhantomBattleCardSkillInfo info)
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
