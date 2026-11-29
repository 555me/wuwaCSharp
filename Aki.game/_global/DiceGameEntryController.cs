using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Sharphereal.UniTaskExtensions.Threading.Tasks;

public sealed class DiceGameEntryController : IStaticVariableResetter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public bool requestCompleted;

		internal bool _003CEnterAsync_003Eb__0()
		{
			return requestCompleted;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiceGameEntryContext context;

		private _003C_003Ec__DisplayClass22_0 _003C_003E8__1;

		private int _003Cgeneration_003E5__2;

		private DiceGameEntryContext _003Cprevious_003E5__3;

		private bool _003Caccepted_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Expected Obj, but got Unknown
			//IL_0234: Expected Obj, but got Unknown
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0196;
				}
				DiceGameActivityData activityData = default;
				List<int> list = default;
				if (EnterPending)
				{
					result = false;
				}
				else
				{
					activityData = DiceGameController.Instance.GetActivityData(context.ActivityId);
					if (activityData == null || !activityData.CheckIfInOpenTime() || !activityData.IsUnLock())
					{
						result = false;
					}
					else
					{
						DiceGamePrepareView diceGamePrepareView = new DiceGamePrepareView();
						diceGamePrepareView.Initialize(DiceGameModel.Instance.GetViewData(context.ActivityId), new DiceGamePrepareOpenParam
						{
							ActivityId = context.ActivityId,
							NpcId = context.NpcId,
							InstanceId = context.InstanceId,
							LoadoutIndex = context.LoadoutIndex,
							BetAmount = context.BetAmount
						});
						DiceGameEntryContext diceGameEntryContext = diceGamePrepareView.CreateEntryContext();
						if (diceGameEntryContext == null || diceGameEntryContext.InstanceId != context.InstanceId || diceGameEntryContext.BetAmount != context.BetAmount || diceGameEntryContext.LoadoutIndex != context.LoadoutIndex)
						{
							result = false;
						}
						else
						{
							context = diceGameEntryContext;
							list = FormationModel.Instance?.CurrentFormationData?.RoleIdList;
							if (list != null && list.Count != 0)
							{
								EnterPending = true;
								_003Cgeneration_003E5__2 = Generation;
								_003Cprevious_003E5__3 = DiceGameEntryState.Current;
								_003Caccepted_003E5__4 = false;
								goto IL_0196;
							}
							Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] current formation is empty", default(ReadOnlySpan<(string, object)>));
							result = false;
						}
					}
				}
				goto end_IL_0007;
				IL_0196:
				try
				{
					if (num == 0)
					{
						goto IL_026d;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass22_0();
					DiceGameEntryState.Current = context;
					if (_003Cgeneration_003E5__2 == Generation && DiceGameController.Instance.GetActivityData(context.ActivityId) == activityData && activityData.CheckIfInOpenTime() && activityData.IsUnLock())
					{
						DiceGameMatchController.Instance.ResetForNewMatch();
						InstanceDungeonModel.Instance.InstanceEnterContentText = new EnterInstContext
						{
							DiceGameInsCtx = new DiceGameInstanceContext
							{
								BetAmount = context.BetAmount,
								LoadoutIndex = context.LoadoutIndex
							}
						};
						_003C_003E8__1.requestCompleted = false;
						UniTaskExtensions.Forget(WatchEnterRequestAsync(context.InstanceId, _003Cgeneration_003E5__2, () => _003C_003E8__1.requestCompleted));
						goto IL_026d;
					}
					result = false;
					goto end_IL_0196;
					IL_026d:
					try
					{
						Awaiter<bool> val;
						if (num != 0)
						{
							val = InstanceDungeonController.Instance.PrewarTeamFightRequest(context.InstanceId, new List<int>(list), 0, 0, null, null, 30000).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterAsync_003Ed__22>(ref val, ref this);
								return;
							}
						}
						else
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						bool result2 = val.GetResult();
						_003Caccepted_003E5__4 = result2;
					}
					finally
					{
						if (num < 0)
						{
							_003C_003E8__1.requestCompleted = true;
						}
					}
					if (_003Cgeneration_003E5__2 != Generation)
					{
						result = false;
					}
					else
					{
						if (_003Caccepted_003E5__4)
						{
							UiManager.Instance.CloseView(EUiViewName.DiceGamePrepareWarView);
							UiManager.Instance.CloseView(EUiViewName.DiceGameNpcSelectView);
							UiManager.Instance.CloseView(EUiViewName.DiceGameLoadoutSelectView);
						}
						result = _003Caccepted_003E5__4;
					}
					end_IL_0196:;
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] enter battle failed instance={context.InstanceId} error={ex.Message}", default(ReadOnlySpan<(string, object)>));
					ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("DiceGame_EnterFailed", (string)null) ?? string.Empty);
					result = false;
				}
				finally
				{
					if (num < 0 && _003Cgeneration_003E5__2 == Generation)
					{
						EnterPending = false;
						if (!_003Caccepted_003E5__4)
						{
							DiceGameEntryState.Current = _003Cprevious_003E5__3;
							InstanceDungeonModel.Instance?.ClearInstanceEnterContentText();
						}
					}
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cprevious_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cprevious_003E5__3 = null;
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
	private struct _003CRefreshActivityAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DiceGameViewData> _003C_003Et__builder;

		public int activityId;

		private DiceGameActivityData _003Cowner_003E5__2;

		private int _003Cgeneration_003E5__3;

		private int _003CrequestSerial_003E5__4;

		private Awaiter<IMessage?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Expected Obj, but got Unknown
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameViewData result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cc;
				}
				_003Cowner_003E5__2 = DiceGameController.Instance.GetActivityData(activityId);
				if (activityId > 0 && _003Cowner_003E5__2 != null)
				{
					_003Cgeneration_003E5__3 = Generation;
					_003CrequestSerial_003E5__4 = ++RefreshSerial;
					val = WaitForEntryResponseAsync((ERequestMessageId)23711, (IMessage)new DiceGameActivityDataRequest
					{
						ActivityId = activityId
					}, _003Cgeneration_003E5__3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRefreshActivityAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00cc;
				}
				result = null;
				goto end_IL_0007;
				IL_00cc:
				IMessage result2 = val.GetResult();
				DiceGameActivityDataResponse val2 = (DiceGameActivityDataResponse)(object)((result2 is DiceGameActivityDataResponse) ? result2 : null);
				if (_003Cgeneration_003E5__3 != Generation || _003CrequestSerial_003E5__4 != RefreshSerial || DiceGameController.Instance.GetActivityData(activityId) != _003Cowner_003E5__2)
				{
					result = null;
				}
				else if (val2 == null || (int)val2.ErrorCode != 0 || val2.Data == null || val2.Data.ActivityId != activityId)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] activity refresh failed activity={activityId} code={((val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null))}", default(ReadOnlySpan<(string, object)>));
					if (val2 != null && (int)val2.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)27911);
					}
					result = null;
				}
				else
				{
					_003Cowner_003E5__2.ApplyActivityInfo(val2.Data);
					result = _003Cowner_003E5__2.GetViewData();
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cowner_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cowner_003E5__2 = null;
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
	private struct _003CRefreshNpcListAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DiceGameViewData> _003C_003Et__builder;

		public int activityId;

		private DiceGameActivityData _003Cowner_003E5__2;

		private int _003Cgeneration_003E5__3;

		private int _003CrequestSerial_003E5__4;

		private Awaiter<IMessage?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Expected Obj, but got Unknown
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameViewData result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cf;
				}
				_003Cowner_003E5__2 = DiceGameController.Instance.GetActivityData(activityId);
				if (activityId > 0 && _003Cowner_003E5__2 != null)
				{
					_003Cgeneration_003E5__3 = Generation;
					_003CrequestSerial_003E5__4 = ++NpcListSerial;
					val = WaitForEntryResponseAsync((ERequestMessageId)21069, (IMessage)new DiceGameNpcListRequest
					{
						ActivityId = activityId
					}, _003Cgeneration_003E5__3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRefreshNpcListAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_00cf;
				}
				result = null;
				goto end_IL_0007;
				IL_00cf:
				IMessage result2 = val.GetResult();
				DiceGameNpcListResponse val2 = (DiceGameNpcListResponse)(object)((result2 is DiceGameNpcListResponse) ? result2 : null);
				if (_003Cgeneration_003E5__3 != Generation || _003CrequestSerial_003E5__4 != NpcListSerial || DiceGameController.Instance.GetActivityData(activityId) != _003Cowner_003E5__2)
				{
					result = null;
				}
				else if (val2 == null || (int)val2.ErrorCode != 0)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] npc list refresh failed activity={activityId} code={((val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null))}", default(ReadOnlySpan<(string, object)>));
					if (val2 != null && (int)val2.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)18161);
					}
					result = null;
				}
				else
				{
					DiceGameViewData viewData = _003Cowner_003E5__2.GetViewData();
					if (viewData == null)
					{
						result = null;
					}
					else
					{
						DiceGameViewData diceGameViewData = viewData.WithNpcList((IEnumerable<DiceGameNpcEntry>)val2.NpcList);
						_003Cowner_003E5__2.SetViewData(diceGameViewData);
						result = diceGameViewData;
					}
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cowner_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cowner_003E5__2 = null;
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
	private struct _003CSwitchLoadoutAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		public int loadoutIndex;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = DiceGameOutgameController.SwitchLoadoutAsync(activityId, loadoutIndex).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSwitchLoadoutAsync_003Ed__19>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CWaitForEntryResponseAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IMessage> _003C_003Et__builder;

		public ERequestMessageId requestId;

		public IMessage request;

		public int generation;

		private Awaiter<(bool hasResultLeft, IMessage result)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IMessage result;
			try
			{
				Awaiter<(bool, IMessage)> val;
				if (num != 0)
				{
					val = UniTask.WhenAny<IMessage>(Net.Instance.CallAsync(requestId, request, 30000), UniTaskEx.Delay(30000, true, (PlayerLoopTiming)0, default(CancellationToken), false)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, IMessage)>, _003CWaitForEntryResponseAsync_003Ed__20>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				var (flag, val2) = val.GetResult();
				if (generation != Generation)
				{
					result = null;
				}
				else if (flag)
				{
					result = val2;
				}
				else
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] entry request timed out request={requestId} timeout={30000}", default(ReadOnlySpan<(string, object)>));
					result = null;
				}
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
	private struct _003CWatchEnterRequestAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int generation;

		public Func<bool> completed;

		public int instanceId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.Delay(30000, true, (PlayerLoopTiming)0, default(CancellationToken), false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWatchEnterRequestAsync_003Ed__21>(ref val2, ref this);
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
				if (generation == Generation && !completed())
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] enter request still pending instance={instanceId} timeout={30000}", default(ReadOnlySpan<(string, object)>));
					ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("DiceGame_EnterTimeout", (string)null) ?? string.Empty);
				}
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

	private static bool EnterPending;

	private static int Generation;

	private static int RefreshSerial;

	private static int NpcListSerial;

	private const int RequestTimeoutMs = 30000;

	public static bool IsEntering => EnterPending;

	static DiceGameEntryController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		EnterPending = false;
		Generation = 0;
		RefreshSerial = 0;
		NpcListSerial = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		EnterPending = false;
		Generation++;
		RefreshSerial++;
		NpcListSerial++;
	}

	public static void Reset()
	{
		Generation++;
		EnterPending = false;
	}

	public static bool CheckActivityId(int activityId, string source)
	{
		if (activityId > 0)
		{
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Source", source);
		buffer[1] = ("ActivityId", activityId);
		instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] 缺少活动Id", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	public static void OpenPrepare(int activityId, int npcId = 0, int instanceId = 0)
	{
		if (CheckActivityId(activityId, "OpenPrepare"))
		{
			DiceGameEntryContext current = DiceGameEntryState.Current;
			UiManager.Instance.OpenView(EUiViewName.DiceGamePrepareWarView, new DiceGamePrepareOpenParam
			{
				ActivityId = activityId,
				NpcId = npcId,
				InstanceId = instanceId,
				BetAmount = ((current != null && current.ActivityId == activityId && current.NpcId == npcId) ? new int?(current.BetAmount) : ((int?)null))
			});
		}
	}

	public static int FindNextNpcId(DiceGameEntryContext context)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(context.ActivityId);
		if (viewData == null)
		{
			return 0;
		}
		foreach (DiceGameNpcSnapshot npc in viewData.NpcList)
		{
			if (npc.NpcId == context.NpcId)
			{
				continue;
			}
			foreach (DiceGameNpcDungeonSnapshot item in npc.DungeonInfo)
			{
				if ((int)item.ChallengeStatus == 0)
				{
					return npc.NpcId;
				}
			}
		}
		return 0;
	}

	public static void OpenNextOpponent(DiceGameEntryContext context)
	{
		int npcId = FindNextNpcId(context);
		OpenNpcMap(context.ActivityId, npcId, EDiceGameMapOpenSource.InstanceSettlement);
	}

	public static void OpenRetryPrepare(DiceGameEntryContext context)
	{
		UiManager.Instance.OpenView(EUiViewName.DiceGamePrepareWarView, new DiceGamePrepareOpenParam
		{
			ActivityId = context.ActivityId,
			NpcId = context.NpcId,
			InstanceId = context.InstanceId,
			LoadoutIndex = context.LoadoutIndex,
			BetAmount = context.BetAmount,
			LeaveInstanceOnClose = true
		});
	}

	public static void OpenNpcMap(int activityId, int npcId, EDiceGameMapOpenSource source, Nullable challengeType = null)
	{
		if (CheckActivityId(activityId, "OpenNpcMap"))
		{
			DiceGameMapNpcData defaultMapNpc = DiceGameModel.Instance.GetDefaultMapNpc(activityId, npcId);
			int npcId2 = ((source != EDiceGameMapOpenSource.Main || npcId != 0) ? (defaultMapNpc?.NpcId ?? npcId) : 0);
			DiceGameMapEntrancePanelParam diceGameMapEntrancePanelParam = new DiceGameMapEntrancePanelParam
			{
				ActivityId = activityId,
				NpcId = npcId2,
				Source = source,
				ChallengeType = challengeType
			};
			int mapId = DiceGameMapUtil.GetMapId(defaultMapNpc, DiceGameConfig.Instance.GetNpcParams());
			WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams
			{
				MarkId = (defaultMapNpc?.MarkId ?? 0),
				MarkType = EMarkType.DiceGameNpc,
				MapId = mapId,
				IsNotFocal = true,
				IsNotFocusTween = true,
				SkipToExtraUiName = EWorldMapExtraUiPanelName.DiceGameMap,
				SkipToExtraUiParam = diceGameMapEntrancePanelParam
			};
			if (defaultMapNpc == null || defaultMapNpc.MarkId == 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ActivityId", activityId);
				buffer[1] = ("NpcId", npcId);
				instance.Error((ELogModule)202, (ELogAuthor)59, "骰子地图找不到可用的NPC标记", (ReadOnlySpan<(string, object)>)buffer);
				WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, worldMapViewOpenParams);
			}
			else
			{
				WorldMapController.Instance.OpenExtraUi(EWorldMapExtraUiPanelName.DiceGameMap, worldMapViewOpenParams, diceGameMapEntrancePanelParam);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshActivityAsync_003Ed__17))]
	public static UniTask<DiceGameViewData?> RefreshActivityAsync(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshActivityAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DiceGameViewData>.Create();
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshActivityAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshNpcListAsync_003Ed__18))]
	public static UniTask<DiceGameViewData?> RefreshNpcListAsync(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNpcListAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DiceGameViewData>.Create();
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNpcListAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSwitchLoadoutAsync_003Ed__19))]
	public static UniTask<bool> SwitchLoadoutAsync(int activityId, int loadoutIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchLoadoutAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj.loadoutIndex = loadoutIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchLoadoutAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForEntryResponseAsync_003Ed__20))]
	private static UniTask<IMessage?> WaitForEntryResponseAsync(ERequestMessageId requestId, IMessage request, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForEntryResponseAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IMessage>.Create();
		obj.requestId = requestId;
		obj.request = request;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForEntryResponseAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWatchEnterRequestAsync_003Ed__21))]
	private static UniTask WatchEnterRequestAsync(int instanceId, int generation, Func<bool> completed)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWatchEnterRequestAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.instanceId = instanceId;
		obj.generation = generation;
		obj.completed = completed;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWatchEnterRequestAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnterAsync_003Ed__22))]
	public static UniTask<bool> EnterAsync(DiceGameEntryContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static Nullable GetChallengeGroup(int npcId, DiceGameNpcDungeonSnapshot challenge)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between I4 and Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		foreach (DiceGameDungeonGroup dungeonGroup in DiceGameConfig.Instance.GetDungeonGroups())
		{
			DiceGameDungeonGroup current = dungeonGroup;
			if (current.NpcId == npcId && current.ChallengeType == (int)challenge.ChallengeType)
			{
				return current;
			}
		}
		return null;
	}

	public static int ResolveInstanceId(int npcId, DiceGameNpcDungeonSnapshot challenge)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Nullable challengeGroup = GetChallengeGroup(npcId, challenge);
		if (!challengeGroup.HasValue)
		{
			return 0;
		}
		int num = 0;
		DiceGameDungeonGroup value;
		while (true)
		{
			int num2 = num;
			value = challengeGroup.Value;
			if (num2 >= value.InsListLength)
			{
				break;
			}
			value = challengeGroup.Value;
			int num3 = value.InsList(num);
			if (num3 == challenge.Id || num3 == challenge.RankLevel)
			{
				return num3;
			}
			num++;
		}
		value = challengeGroup.Value;
		if (value.InsListLength == 1)
		{
			value = challengeGroup.Value;
			return value.InsList(0);
		}
		return 0;
	}

	public static int GetSparringRankLevel(int npcId, DiceGameNpcDungeonSnapshot challenge, int playerRank)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Nullable challengeGroup = GetChallengeGroup(npcId, challenge);
		if (!challengeGroup.HasValue)
		{
			return playerRank;
		}
		int num = int.MaxValue;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			DiceGameDungeonGroup value = challengeGroup.Value;
			if (num3 >= value.InsListLength)
			{
				break;
			}
			DiceGameConfig instance = DiceGameConfig.Instance;
			value = challengeGroup.Value;
			Nullable dungeon = instance.GetDungeon(value.InsList(num2));
			int num4;
			if (!dungeon.HasValue)
			{
				num4 = 0;
			}
			else
			{
				DiceGameDungeon valueOrDefault = dungeon.GetValueOrDefault();
				num4 = valueOrDefault.Rank;
			}
			int num5 = num4;
			if (num5 > 0)
			{
				num = Math.Min(num, num5);
			}
			num2++;
		}
		if (num != int.MaxValue)
		{
			return Math.Max(num, playerRank);
		}
		return playerRank;
	}

	public static int GetUnlockedBadgeSlots(int activityId, int rankLevel)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Nullable activity = DiceGameConfig.Instance.GetActivity(activityId);
		int num;
		if (!activity.HasValue)
		{
			num = 0;
		}
		else
		{
			DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
			num = valueOrDefault.BadgeEquipMaxCount;
		}
		int num2 = num;
		if (num2 <= 0)
		{
			return 0;
		}
		int val = 1;
		foreach (DiceGameRank rank in DiceGameConfig.Instance.GetRanks(activityId))
		{
			DiceGameRank current = rank;
			if (current.Obtainable && current.RankLevel <= rankLevel)
			{
				val = Math.Max(val, current.UnlockBadgeSlot);
			}
		}
		return Math.Min(val, num2);
	}

	public static Nullable GetRankConfig(int activityId, int rankLevel)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		foreach (DiceGameRank rank in DiceGameConfig.Instance.GetRanks(activityId))
		{
			DiceGameRank current = rank;
			if (current.RankLevel == rankLevel)
			{
				return current;
			}
		}
		return null;
	}

	public static string GetChallengeName(DiceGameChallengeType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (int)type switch
		{
			0 => ConfigMultiTextLang.GetLocalTextNew("FateDice_Preparation_Easy", (string)null) ?? string.Empty, 
			1 => ConfigMultiTextLang.GetLocalTextNew("FateDice_Preparation_Hard", (string)null) ?? string.Empty, 
			2 => ConfigMultiTextLang.GetLocalTextNew("FateDice_Preparation_Sparring", (string)null) ?? string.Empty, 
			_ => ConfigMultiTextLang.GetLocalTextNew("DiceGame_Challenge", (string)null) ?? string.Empty, 
		};
	}

	public static bool IsRankChallenge(bool isBoss, Nullable type, bool firstClear)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return (isBoss && type == (Nullable)0) & firstClear;
	}

	public static string GetNpcName(int npcId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable npc = DiceGameConfig.Instance.GetNpc(npcId);
		object obj;
		if (!npc.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameNpc valueOrDefault = npc.GetValueOrDefault();
			obj = valueOrDefault.NpcName;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return ConfigMultiTextLang.GetLocalTextNew((string)obj, (string)null) ?? string.Empty;
	}
}
