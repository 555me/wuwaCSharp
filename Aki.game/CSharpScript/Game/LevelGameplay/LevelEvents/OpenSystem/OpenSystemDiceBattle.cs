using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;

public class OpenSystemDiceBattle : OpenSystemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteOpenView_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public OpenSystemBoard inParams;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0369: Unknown result type (might be due to invalid IL or missing references)
			//IL_036e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_033c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0385;
				}
				int boardId = inParams.BoardId;
				if (boardId <= 0 || !DiceGameConfig.Instance.GetDungeon(boardId).HasValue)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] open preparation failed because dungeon config is unavailable", new ReadOnlySpan<(string, object)>(("InstanceId", (object)boardId)));
					result = false;
				}
				else
				{
					int num2 = 0;
					int num3 = 0;
					IEnumerator<DiceGameDungeonGroup> enumerator = DiceGameConfig.Instance.GetDungeonGroups().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DiceGameDungeonGroup current = enumerator.Current;
							for (int i = 0; i < current.InsListLength; i++)
							{
								if (current.InsList(i) != boardId)
								{
									continue;
								}
								Nullable npc = DiceGameConfig.Instance.GetNpc(current.NpcId);
								int num4;
								DiceGameNpc val2;
								if (current.ActivityId <= 0)
								{
									if (!npc.HasValue)
									{
										num4 = 0;
									}
									else
									{
										val2 = npc.GetValueOrDefault();
										num4 = val2.ActivityId;
									}
								}
								else
								{
									num4 = current.ActivityId;
								}
								int num5 = num4;
								if (!npc.HasValue || num5 <= 0)
								{
									goto IL_010d;
								}
								val2 = npc.Value;
								if (val2.ActivityId != num5)
								{
									goto IL_010d;
								}
								if (num2 <= 0 || (num2 == num5 && num3 == current.NpcId))
								{
									num2 = num5;
									num3 = current.NpcId;
									continue;
								}
								Log instance = Log.Instance;
								_003C_003Ey__InlineArray5<(string, object)> buffer = default;
								buffer[0] = ("InstanceId", boardId);
								buffer[1] = ("ActivityId", num2);
								buffer[2] = ("NpcId", num3);
								buffer[3] = ("ConflictActivityId", num5);
								buffer[4] = ("ConflictNpcId", current.NpcId);
								instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] open preparation failed because dungeon belongs to multiple npc groups", (ReadOnlySpan<(string, object)>)buffer);
								result = false;
								goto end_IL_0007;
								IL_010d:
								Log instance2 = Log.Instance;
								_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
								buffer2[0] = ("InstanceId", boardId);
								buffer2[1] = ("ActivityId", num5);
								buffer2[2] = ("NpcId", current.NpcId);
								ref(string, object) reference = ref buffer2[3];
								int num6;
								if (!npc.HasValue)
								{
									num6 = 0;
								}
								else
								{
									val2 = npc.GetValueOrDefault();
									num6 = val2.ActivityId;
								}
								reference = ("NpcActivityId", num6);
								instance2.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] open preparation failed because dungeon group owner is invalid", (ReadOnlySpan<(string, object)>)buffer2);
								result = false;
								goto end_IL_0007;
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
					if (num2 > 0 && num3 > 0)
					{
						val = DiceGameEntryController.TryEnterFromSystemBoardAsync(num2, num3, boardId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteOpenView_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_0385;
					}
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] open preparation failed because dungeon group is unavailable", new ReadOnlySpan<(string, object)>(("InstanceId", (object)boardId)));
					result = false;
				}
				goto end_IL_0007;
				IL_0385:
				result = val.GetResult();
				end_IL_0007:;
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

	public OpenSystemDiceBattle(LevelEventOpenSystem eventBase)
		: base(eventBase)
	{
	}

	public override EUiViewName? GetViewName(OpenSystemBoard? inParams = null, GeneralContext? context = null)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CExecuteOpenView_003Ed__2))]
	public override UniTask<bool> ExecuteOpenView(OpenSystemBoard inParams, GeneralContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteOpenView_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.inParams = inParams;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteOpenView_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
