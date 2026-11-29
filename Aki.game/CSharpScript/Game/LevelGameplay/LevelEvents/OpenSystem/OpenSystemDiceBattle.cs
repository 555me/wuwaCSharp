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

		private int _003CinstanceId_003E5__2;

		private int _003CactivityId_003E5__3;

		private int _003CnpcId_003E5__4;

		private Awaiter<DiceGameViewData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0442: Unknown result type (might be due to invalid IL or missing references)
			//IL_0447: Unknown result type (might be due to invalid IL or missing references)
			//IL_044f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0404: Unknown result type (might be due to invalid IL or missing references)
			//IL_0409: Unknown result type (might be due to invalid IL or missing references)
			//IL_040d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0412: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_0429: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<DiceGameViewData> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03ee;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_045e;
				}
				_003CinstanceId_003E5__2 = inParams.BoardId;
				if (_003CinstanceId_003E5__2 <= 0 || !DiceGameConfig.Instance.GetDungeon(_003CinstanceId_003E5__2).HasValue)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] open preparation failed because dungeon config is unavailable", new ReadOnlySpan<(string, object)>(("InstanceId", (object)_003CinstanceId_003E5__2)));
					result = false;
				}
				else
				{
					_003CactivityId_003E5__3 = 0;
					_003CnpcId_003E5__4 = 0;
					IEnumerator<DiceGameDungeonGroup> enumerator = DiceGameConfig.Instance.GetDungeonGroups().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DiceGameDungeonGroup current = enumerator.Current;
							for (int i = 0; i < current.InsListLength; i++)
							{
								if (current.InsList(i) != _003CinstanceId_003E5__2)
								{
									continue;
								}
								Nullable npc = DiceGameConfig.Instance.GetNpc(current.NpcId);
								int num2;
								DiceGameNpc val2;
								if (current.ActivityId <= 0)
								{
									if (!npc.HasValue)
									{
										num2 = 0;
									}
									else
									{
										val2 = npc.GetValueOrDefault();
										num2 = val2.ActivityId;
									}
								}
								else
								{
									num2 = current.ActivityId;
								}
								int num3 = num2;
								if (!npc.HasValue || num3 <= 0)
								{
									goto IL_0136;
								}
								val2 = npc.Value;
								if (val2.ActivityId != num3)
								{
									goto IL_0136;
								}
								if (_003CactivityId_003E5__3 <= 0 || (_003CactivityId_003E5__3 == num3 && _003CnpcId_003E5__4 == current.NpcId))
								{
									_003CactivityId_003E5__3 = num3;
									_003CnpcId_003E5__4 = current.NpcId;
									continue;
								}
								Log instance = Log.Instance;
								_003C_003Ey__InlineArray5<(string, object)> buffer = default;
								buffer[0] = ("InstanceId", _003CinstanceId_003E5__2);
								buffer[1] = ("ActivityId", _003CactivityId_003E5__3);
								buffer[2] = ("NpcId", _003CnpcId_003E5__4);
								buffer[3] = ("ConflictActivityId", num3);
								buffer[4] = ("ConflictNpcId", current.NpcId);
								instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] open preparation failed because dungeon belongs to multiple npc groups", (ReadOnlySpan<(string, object)>)buffer);
								result = false;
								goto end_IL_0007;
								IL_0136:
								Log instance2 = Log.Instance;
								_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
								buffer2[0] = ("InstanceId", _003CinstanceId_003E5__2);
								buffer2[1] = ("ActivityId", num3);
								buffer2[2] = ("NpcId", current.NpcId);
								ref(string, object) reference = ref buffer2[3];
								int num4;
								if (!npc.HasValue)
								{
									num4 = 0;
								}
								else
								{
									val2 = npc.GetValueOrDefault();
									num4 = val2.ActivityId;
								}
								reference = ("NpcActivityId", num4);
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
					if (_003CactivityId_003E5__3 > 0 && _003CnpcId_003E5__4 > 0)
					{
						val = DiceGameEntryController.RefreshActivityAsync(_003CactivityId_003E5__3).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CExecuteOpenView_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_03ee;
					}
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] open preparation failed because dungeon group is unavailable", new ReadOnlySpan<(string, object)>(("InstanceId", (object)_003CinstanceId_003E5__2)));
					result = false;
				}
				goto end_IL_0007;
				IL_045e:
				DiceGameViewData result2 = val.GetResult();
				if (result2 == null)
				{
					result = false;
				}
				else
				{
					DiceGamePrepareView diceGamePrepareView = new DiceGamePrepareView();
					diceGamePrepareView.Initialize(result2, new DiceGamePrepareOpenParam
					{
						ActivityId = _003CactivityId_003E5__3,
						NpcId = _003CnpcId_003E5__4,
						InstanceId = _003CinstanceId_003E5__2,
						LoadoutIndex = result2.CurLoadoutIndex
					});
					DiceGameEntryContext diceGameEntryContext = diceGamePrepareView.CreateEntryContext();
					if (diceGameEntryContext == null)
					{
						ScrollingTipsController.Instance.ShowTipsByText(diceGamePrepareView.ValidationMessage);
						result = false;
					}
					else
					{
						UniTaskExtensions.Forget<bool>(DiceGameEntryController.EnterAsync(diceGameEntryContext));
						result = true;
					}
				}
				goto end_IL_0007;
				IL_03ee:
				if (val.GetResult() != null)
				{
					val = DiceGameEntryController.RefreshNpcListAsync(_003CactivityId_003E5__3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CExecuteOpenView_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_045e;
				}
				result = false;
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
