using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.SubLevelLoading;
using CSharpScript.Game.Module.Weather;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Controller;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

public class WeeklyRogueController : ActivityControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass18_0 _003C_003E4__this;

			private _003C_003Ec__DisplayClass18_1 _003C_003E8__1;

			private Vector _003Cpos_003E5__2;

			private Rotator _003Crotation_003E5__3;

			private Awaiter _003C_003Eu__1;

			private Awaiter<bool> _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
				//IL_0107: Unknown result type (might be due to invalid IL or missing references)
				//IL_0162: Unknown result type (might be due to invalid IL or missing references)
				//IL_0167: Unknown result type (might be due to invalid IL or missing references)
				//IL_016f: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
				//IL_01de: Unknown result type (might be due to invalid IL or missing references)
				//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
				//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
				//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_036c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0371: Unknown result type (might be due to invalid IL or missing references)
				//IL_0379: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03da: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_0449: Unknown result type (might be due to invalid IL or missing references)
				//IL_044e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0456: Unknown result type (might be due to invalid IL or missing references)
				//IL_0124: Unknown result type (might be due to invalid IL or missing references)
				//IL_0129: Unknown result type (might be due to invalid IL or missing references)
				//IL_012d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0132: Unknown result type (might be due to invalid IL or missing references)
				//IL_019b: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
				//IL_032e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0333: Unknown result type (might be due to invalid IL or missing references)
				//IL_0337: Unknown result type (might be due to invalid IL or missing references)
				//IL_033c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0397: Unknown result type (might be due to invalid IL or missing references)
				//IL_039c: Unknown result type (might be due to invalid IL or missing references)
				//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_040e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0413: Unknown result type (might be due to invalid IL or missing references)
				//IL_0417: Unknown result type (might be due to invalid IL or missing references)
				//IL_041c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0248: Unknown result type (might be due to invalid IL or missing references)
				//IL_0252: Expected Obj, but got Unknown
				//IL_0272: Unknown result type (might be due to invalid IL or missing references)
				//IL_0277: Unknown result type (might be due to invalid IL or missing references)
				//IL_027b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0280: Unknown result type (might be due to invalid IL or missing references)
				//IL_0147: Unknown result type (might be due to invalid IL or missing references)
				//IL_0149: Unknown result type (might be due to invalid IL or missing references)
				//IL_01be: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
				//IL_0351: Unknown result type (might be due to invalid IL or missing references)
				//IL_0353: Unknown result type (might be due to invalid IL or missing references)
				//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
				//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_0431: Unknown result type (might be due to invalid IL or missing references)
				//IL_0433: Unknown result type (might be due to invalid IL or missing references)
				//IL_0295: Unknown result type (might be due to invalid IL or missing references)
				//IL_0297: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
				//IL_00df: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass18_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					UniTask val3;
					Awaiter val;
					Awaiter<bool> val2;
					switch (num)
					{
					default:
					{
						_003C_003E8__1 = new _003C_003Ec__DisplayClass18_1();
						SubLevelLoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectBlack;
						(string[], string[]) tuple = obj._003C_003E4__this.FilterSameSubLevel(obj.notify);
						_003C_003E8__1.unloads = tuple.Item1;
						_003C_003E8__1.newLoads = tuple.Item2;
						if (_003C_003E8__1.unloads.Length == 0 && _003C_003E8__1.newLoads.Length == 0)
						{
							val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.RogueSubLevelLoading, ELoadingPerform.CameraFade, "WeeklyRogueController_SubLevelNotify", 0f);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed>(ref val, ref this);
								return;
							}
							goto IL_0116;
						}
						_003Cpos_003E5__2 = Vector.Create((double)obj.notify.X, (double)obj.notify.Y, (double)obj.notify.Z);
						_003Crotation_003E5__3 = new Rotator(0f, obj.notify.A, 0f);
						val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.RogueSubLevelLoading, ELoadingPerform.CameraFade, "WeeklyRogueController_SubLevelNotify", 0f);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed>(ref val, ref this);
							return;
						}
						goto IL_02cc;
					}
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0116;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_017e;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01f5;
					case 3:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02cc;
					case 4:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0388;
					case 5:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03f1;
					case 6:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_01f5:
						val.GetResult();
						result = true;
						goto end_IL_000e;
						IL_0388:
						val2.GetResult();
						val3 = obj._003C_003E4__this.GotoNextRoomRequest();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed>(ref val, ref this);
							return;
						}
						goto IL_03f1;
						IL_02cc:
						val.GetResult();
						_003C_003E8__1.promise = new CustomPromise<bool>();
						SubLevelController.Instance.ChangeSubLevel(_003C_003E8__1.unloads, _003C_003E8__1.newLoads, EScreenEffectType.ScreenEffectNone, _003Cpos_003E5__2, _003Crotation_003E5__3, (bool flag) =>
						{
							if (!flag)
							{
								Log instance = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("unloads", _003C_003E8__1.unloads);
								buffer[1] = ("newLoads", _003C_003E8__1.newLoads);
								instance.Error((ELogModule)262, (ELogAuthor)35, "周常肉鸽子关卡加载失败", (ReadOnlySpan<(string, object)>)buffer);
							}
							else
							{
								_003C_003E8__1.promise.SetResult(true);
							}
						});
						val2 = _003C_003E8__1.promise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_0388;
						IL_0116:
						val.GetResult();
						val3 = obj._003C_003E4__this.GotoNextRoomRequest();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed>(ref val, ref this);
							return;
						}
						goto IL_017e;
						IL_03f1:
						val.GetResult();
						val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.RogueSubLevelLoading, "WeeklyRogueController_SubLevelNotify", 1f);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed>(ref val, ref this);
							return;
						}
						break;
						IL_017e:
						val.GetResult();
						val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.RogueSubLevelLoading, "WeeklyRogueController_SubLevelNotify", 1f);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed>(ref val, ref this);
							return;
						}
						goto IL_01f5;
					}
					val.GetResult();
					result = true;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003Cpos_003E5__2 = null;
					_003Crotation_003E5__3 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cpos_003E5__2 = null;
				_003Crotation_003E5__3 = null;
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

		public WeeklyRogueController _003C_003E4__this;

		public RogueWeeklySubLevelNotify notify;

		public Func<UniTask<bool>> _003C_003E9__2;

		internal void _003COnRogueWeeklySubLevelNotify_003Eb__0()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(_003C_003E4__this.GotoNextRoomRequest(confirmEnter: false));
		}

		internal void _003COnRogueWeeklySubLevelNotify_003Eb__1()
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			AsyncTask task = new AsyncTask("WeeklyRoguelikeSubLevelChangeTask", [AsyncStateMachine(typeof(_003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			TaskSystem.Instance.AddTask(task);
			UniTaskExtensions.Forget<bool>(TaskSystem.Instance.Run());
		}

		[AsyncStateMachine(typeof(_003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed))]
		internal UniTask<bool> _003COnRogueWeeklySubLevelNotify_003Eb__2()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_1
	{
		public string[] unloads;

		public string[] newLoads;

		public CustomPromise<bool> promise;

		internal void _003COnRogueWeeklySubLevelNotify_003Eb__3(bool result)
		{
			if (!result)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("unloads", unloads);
				buffer[1] = ("newLoads", newLoads);
				instance.Error((ELogModule)262, (ELogAuthor)35, "周常肉鸽子关卡加载失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				promise.SetResult(true);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGotoNextRoomRequest_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool confirmEnter;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RogueWeeklyGotoNextRoomRequest val = RogueWeeklyGotoNextRoomRequest.Create();
					val.Confirm = confirmEnter;
					val2 = Net.Instance.CallAsync((ERequestMessageId)24488, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CGotoNextRoomRequest_003Ed__25>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueWeeklyGotoNextRoomResponse val3 = (RogueWeeklyGotoNextRoomResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 24488);
					}
					else if (WeeklyRogueModel.Instance.CheckIsInWeeklyRogue())
					{
						GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.RoguelikePrompt);
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenTokenSelectViewById_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int boardId;

		public WeeklyRogueController _003C_003E4__this;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueController weeklyRogueController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				}
				WeeklyRogueModel.Instance.CurrentBindId = boardId;
				RogueWeeklyOption optionByBindId = WeeklyRogueModel.Instance.GetOptionByBindId(boardId);
				if (optionByBindId == null)
				{
					Log.Instance.Error((ELogModule)262, (ELogAuthor)35, "获取选项数据失败", new ReadOnlySpan<(string, object)>(("boardId", (object)boardId)));
					result = false;
				}
				else
				{
					EUiViewName? viewNameByType = weeklyRogueController.GetViewNameByType(optionByBindId.Type);
					if (viewNameByType.HasValue)
					{
						val = UiManager.Instance.OpenViewAsync(viewNameByType.Value, optionByBindId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenTokenSelectViewById_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_0133;
					}
					Log.Instance.Error((ELogModule)262, (ELogAuthor)35, "获取视图名失败", new ReadOnlySpan<(string, object)>(("boardId", (object)boardId)));
					result = false;
				}
				goto end_IL_000e;
				IL_0133:
				result = val.GetResult().HasValue;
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
	private struct _003CRogueWeeklyArtifactSelectStartRequest_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected Obj, but got Unknown
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<int?> val;
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0125;
					}
					RogueWeeklyArtifactInfoRequest val2 = RogueWeeklyArtifactInfoRequest.Create();
					val3 = Net.Instance.CallAsync((ERequestMessageId)27043, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRogueWeeklyArtifactSelectStartRequest_003Ed__28>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueWeeklyArtifactInfoResponse val4 = (RogueWeeklyArtifactInfoResponse)val3.GetResult();
				if (val4 != null)
				{
					if ((int)val4.ErrorCode == 0)
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.WeeklyRogueSelectArtifactView, val4.RogueWeeklyEntrys).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CRogueWeeklyArtifactSelectStartRequest_003Ed__28>(ref val, ref this);
							return;
						}
						goto IL_0125;
					}
					ErrorCodeController.Instance.OpenErrorCodeTipView(val4.ErrorCode, 27043);
				}
				goto end_IL_0007;
				IL_0125:
				val.GetResult();
				end_IL_0007:;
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
	private struct _003CRogueWeeklyLastInfoRequest_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Expected Obj, but got Unknown
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RogueWeeklyLastInfoRequest val = RogueWeeklyLastInfoRequest.Create();
					val.ActivityId = WeeklyRogueModel.Instance.ActivityData.Id;
					val2 = Net.Instance.CallAsync((ERequestMessageId)27120, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRogueWeeklyLastInfoRequest_003Ed__30>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueWeeklyLastInfoResponse val3 = (RogueWeeklyLastInfoResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 27120);
					}
					else
					{
						WeeklyRogueModel.Instance.ActivityData.LastInstInfo = val3.RogueWeeklyLastInfo;
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSelectArtifactRequest_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Expected Obj, but got Unknown
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RogueWeeklyArtifactSelectRequest val = RogueWeeklyArtifactSelectRequest.Create();
					val.CycleId = WeeklyRogueModel.Instance.CycleId;
					val.Index = WeeklyRogueModel.Instance.SelectEntry.Index;
					val2 = Net.Instance.CallAsync((ERequestMessageId)22776, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSelectArtifactRequest_003Ed__23>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueWeeklyArtifactSelectResponse val3 = (RogueWeeklyArtifactSelectResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 22776);
					result = false;
				}
				else
				{
					result = true;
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

	public bool IsNeedShowDailyActivityWeekly;

	public ENewLinkStage NewLinkStage;

	private List<long>? CurrentLinkBurstBuffs;

	private static WeeklyRogueController? _Instance;

	public static WeeklyRogueController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.WeeklyRogueActivityView, EWeeklyRogueOpenWay.UI);
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityRogue21";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new WeeklyRogueSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new WeeklyRogueData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		throw new SystemException("Method not implemented.");
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason _)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		WeeklyRogueModel.Instance.ActivityDataNew?.OnQuestStateChange(questId, state);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
		EventSystem.Instance.Add<ENewLinkStatus>(EEventName.OnNewLinkStatusChanged, OnNewLinkStatusChanged);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
		EventSystem.Instance.Remove<ENewLinkStatus>(EEventName.OnNewLinkStatusChanged, OnNewLinkStatusChanged);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
	}

	public void MarkAutoOpenDailyActivityWeekly()
	{
		bool isOpenedViewByWorld = WeeklyRogueModel.Instance.IsOpenedViewByWorld;
		WeeklyRogueModel.Instance.IsOpenedViewByWorld = false;
		IsNeedShowDailyActivityWeekly = !isOpenedViewByWorld;
	}

	private void OnWorldDone()
	{
		if (!IsNeedShowDailyActivityWeekly)
		{
			return;
		}
		IsNeedShowDailyActivityWeekly = false;
		SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.None, ESplashScreenType.Other, () =>
		{
			AdventureGuideController.Instance.OpenGuideView(EUiTabViewName.DailyActivityTabView, 2, (bool success, int _) =>
			{
				SplashScreenController.Instance.FinishCurTask();
			});
		});
		SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)18827, (Action<IMessage, CallbackStatus>)OnRogueWeeklyRoomInfoNotify);
		Net.Instance.Register((ENotifyMessageId)19127, (Action<IMessage, CallbackStatus>)OnRogueWeeklyResultNotify);
		Net.Instance.Register((ENotifyMessageId)21204, (Action<IMessage, CallbackStatus>)OnRogueWeeklySubLevelNotify);
		Net.Instance.Register((ENotifyMessageId)15788, (Action<IMessage, CallbackStatus>)OnRogueWeeklyInstInfoNotify);
		Net.Instance.Register((ENotifyMessageId)22410, (Action<IMessage, CallbackStatus>)OnRogueWeeklyBlackFlowerNotify);
		Net.Instance.Register((ENotifyMessageId)25282, (Action<IMessage, CallbackStatus>)OnRogueWeeklyCurrencyNotify);
		Net.Instance.Register((ENotifyMessageId)15390, (Action<IMessage, CallbackStatus>)OnRogueWeeklyCurrencyUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)25625, (Action<IMessage, CallbackStatus>)OnRogueWeeklyInteractionResultNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)18827);
		Net.Instance.UnRegister((ENotifyMessageId)19127);
		Net.Instance.UnRegister((ENotifyMessageId)21204);
		Net.Instance.UnRegister((ENotifyMessageId)15788);
		Net.Instance.UnRegister((ENotifyMessageId)22410);
		Net.Instance.UnRegister((ENotifyMessageId)25282);
		Net.Instance.UnRegister((ENotifyMessageId)15390);
		Net.Instance.UnRegister((ENotifyMessageId)25625);
	}

	private void OnRogueWeeklyRoomInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		RogueWeeklyRoomInfoNotify val = (RogueWeeklyRoomInfoNotify)msg;
		WeeklyRogueModel.Instance.CurrentLayer = val.CurLayer;
		WeeklyRogueModel.Instance.MaxLayer = val.MaxLayer;
		Nullable roomPoolConfig = WeeklyRogueConfig.Instance.GetRoomPoolConfig(val.RoguelikeRoomId);
		RogueWeeklyRoomType value = WeeklyRogueConfig.Instance.GetRogueWeeklyRoomType(val.RoguelikeRoomTypeId).Value;
		WeeklyRogueModel.Instance.CurrentRoomTypeId = value.RoomType;
		WeeklyRogueModel.Instance.CurrentRoomId = val.RoguelikeRoomId;
		WeeklyRogueModel.Instance.CurrentScore = val.Score;
		object obj;
		RogueWeeklyRoomPool val2;
		if (!roomPoolConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			val2 = roomPoolConfig.GetValueOrDefault();
			obj = val2.RoomsMusicState;
		}
		if (!StringUtils.IsEmpty((string)obj))
		{
			WeeklyRogueModel instance = WeeklyRogueModel.Instance;
			val2 = roomPoolConfig.Value;
			instance.CurrentRoomMusicState = val2.RoomsMusicState;
		}
		else
		{
			WeeklyRogueModel.Instance.CurrentRoomMusicState = value.RoomsMusicState;
		}
		if (val.SkyBoxId != 0)
		{
			WeatherModel.Instance.GetWorldWeatherActor().ChangeWeather(val.SkyBoxId, 0f);
		}
		else
		{
			WeatherController.Instance.StopWeather();
		}
	}

	private void OnRogueWeeklyInteractionResultNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueWeeklyInteractionResultNotify val = (RogueWeeklyInteractionResultNotify)msg;
		WeeklyRogueResultCheckData param = new WeeklyRogueResultCheckData
		{
			CurrentInGameScore = val.CurScore,
			MaxInGameScore = val.MaxScore
		};
		UiManager.Instance.OpenView(EUiViewName.WeeklyRogueResultCheckView, param);
	}

	private void OnRogueWeeklyCurrencyNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RogueWeeklyCurrencyNotify val = (RogueWeeklyCurrencyNotify)msg;
		WeeklyRogueModel.Instance.CurrencyDictMap.Clear();
		foreach (KeyValuePair<int, int> item in val.CurrencyDict)
		{
			int key = item.Key;
			int value = item.Value;
			WeeklyRogueModel.Instance.SetCurrency(key, value);
			EventSystem.Instance.Emit(EEventName.OnPlayerCurrencyChange, key);
		}
	}

	private void OnRogueWeeklyCurrencyUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<int, int> item in ((RogueWeeklyCurrencyUpdateNotify)msg).CurrencyDict)
		{
			int key = item.Key;
			int currency = WeeklyRogueModel.Instance.GetCurrency(key);
			int value = item.Value;
			int count = currency + value;
			if (value > 0)
			{
				ItemHintController.Instance.AddRoguelikeItemList(key, value);
			}
			WeeklyRogueModel.Instance.SetCurrency(key, count);
			EventSystem.Instance.Emit(EEventName.OnPlayerCurrencyChange, key);
		}
	}

	private void OnRogueWeeklyResultNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueWeeklyResultNotify param = (RogueWeeklyResultNotify)msg;
		UiManager.Instance.OpenView(EUiViewName.WeeklyRogueSettleView, param);
	}

	private void OnRogueWeeklySubLevelNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		_003C_003Ec__DisplayClass18_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass18_0();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.notify = (RogueWeeklySubLevelNotify)msg;
		Action cancelFunc = () =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(CS_0024_003C_003E8__locals7._003C_003E4__this.GotoNextRoomRequest(confirmEnter: false));
		};
		Action action = () =>
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			AsyncTask task = new AsyncTask("WeeklyRoguelikeSubLevelChangeTask", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass18_0._003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass18_0._003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals7;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass18_0._003C_003COnRogueWeeklySubLevelNotify_003Eb__2_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			TaskSystem.Instance.AddTask(task);
			UniTaskExtensions.Forget<bool>(TaskSystem.Instance.Run());
		};
		if (CS_0024_003C_003E8__locals7.notify.IsExtra && LocalStorage.GetPlayer(ELocalStoragePlayerKey.WeeklyRogueExtraEnterTips, defaultValue: true))
		{
			ExtraRoomTipsData param = new ExtraRoomTipsData
			{
				CurScore = CS_0024_003C_003E8__locals7.notify.CurScore,
				MaxScore = CS_0024_003C_003E8__locals7.notify.MaxScore,
				ConfirmFunc = action,
				CancelFunc = cancelFunc
			};
			UiManager.Instance.OpenView(EUiViewName.WeeklyRogueExtraRoomConfirmView, param);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.WeeklyRogueExtraEnterTips, value: false);
		}
		else
		{
			action();
		}
	}

	private void OnRogueWeeklyBlackFlowerNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		RogueWeeklyBlackFlowerNotify data = (RogueWeeklyBlackFlowerNotify)msg;
		int cycleBlackFlowerCost = WeeklyRogueModel.Instance.ActivityData.GetCycleBlackFlowerCost();
		bool isReceive = false;
		WeeklyRogueRewardPopViewData param = new WeeklyRogueRewardPopViewData
		{
			SinglePowerCost = cycleBlackFlowerCost,
			RewardCallBack = (int count, int silentId) =>
			{
				isReceive = true;
				BlackFlowerRewardRequest(data.EntityConfigId, isReceive: true, count == 2, silentId);
			},
			CloseCallBack = () =>
			{
				if (!isReceive)
				{
					BlackFlowerRewardRequest(data.EntityConfigId, isReceive: false, isDouble: false, -1);
				}
			},
			AvailableSilentArea = new List<int>((IEnumerable<int>)data.SilentAreaIds),
			FreeCount = WeeklyRogueModel.Instance.ActivityData.FreeCount,
			FreeMax = WeeklyRogueModel.Instance.ActivityData.FreeCountMax
		};
		UiManager.Instance.OpenView(EUiViewName.WeeklyRoguePhantomRewardView, param);
	}

	private (string[], string[]) FilterSameSubLevel(RogueWeeklySubLevelNotify notify)
	{
		List<string> list = new List<string>();
		foreach (string unLoadSubLevel in notify.UnLoadSubLevels)
		{
			if (notify.LoadSubLevels.IndexOf(unLoadSubLevel) < 0)
			{
				list.Add(unLoadSubLevel);
			}
		}
		List<string> list2 = new List<string>();
		foreach (string loadSubLevel in notify.LoadSubLevels)
		{
			if (notify.UnLoadSubLevels.IndexOf(loadSubLevel) < 0)
			{
				list2.Add(loadSubLevel);
			}
		}
		return (list.ToArray(), list2.ToArray());
	}

	private void OnRogueWeeklyInstInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueWeeklyInstInfoNotify data = (RogueWeeklyInstInfoNotify)msg;
		WeeklyRogueModel.Instance.UpdateInstInfo(data);
		EventSystem.Instance.Emit(EEventName.WeeklyRogueInstDataUpdate);
	}

	public void SelectOptionRequest(Action<bool>? callback = null)
	{
		RogueWeeklyOptionSelectRequest val = RogueWeeklyOptionSelectRequest.Create();
		val.BindId = WeeklyRogueModel.Instance.CurrentBindId;
		val.Index = WeeklyRogueModel.Instance.SelectEntry.Index;
		Net.Instance.Call((ERequestMessageId)19544, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			RogueWeeklyOptionSelectResponse val2 = (RogueWeeklyOptionSelectResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19544, (IReadOnlyList<string>?)val2.ErrorParams);
				callback?.Invoke(obj: false);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.WeeklyRogueSelectOption);
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CSelectArtifactRequest_003Ed__23))]
	public UniTask<bool> SelectArtifactRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectArtifactRequest_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectArtifactRequest_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void InstanceSettleRequest(Action<bool>? callback = null)
	{
		RogueWeeklyResultRequest val = RogueWeeklyResultRequest.Create();
		Net.Instance.Call((ERequestMessageId)28144, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			RogueWeeklyResultResponse val2 = (RogueWeeklyResultResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28144);
				callback?.Invoke(obj: false);
			}
			else
			{
				if (WeeklyRogueModel.Instance.HasLastInfo())
				{
					WeeklyRogueModel.Instance.ActivityData.LastInstInfo = null;
				}
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CGotoNextRoomRequest_003Ed__25))]
	public UniTask GotoNextRoomRequest(bool confirmEnter = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGotoNextRoomRequest_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.confirmEnter = confirmEnter;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGotoNextRoomRequest_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void BlackFlowerRewardRequest(int entityId, bool isReceive, bool isDouble, int areaId)
	{
		RogueWeeklyBlackFlowerRequest val = RogueWeeklyBlackFlowerRequest.Create();
		val.EntityConfigId = entityId;
		val.IsDouble = isDouble;
		val.Ret = isReceive;
		val.SilentAreaId = areaId;
		Net.Instance.Call((ERequestMessageId)21004, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RogueWeeklyBlackFlowerResponse val2 = (RogueWeeklyBlackFlowerResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21004);
			}
			else if (isReceive)
			{
				WeeklyRogueModel.Instance.ActivityData.FreeCount = val2.MaxFreeCount - val2.UseFreeCount;
				WeeklyRogueModel.Instance.ActivityData.FreeCountMax = val2.MaxFreeCount;
			}
		}), 0);
	}

	public void RogueWeeklyStartRequest(List<int> roleList)
	{
		RogueWeeklyStartRequest val = RogueWeeklyStartRequest.Create();
		val.CycleId = WeeklyRogueModel.Instance.CycleId;
		val.Roles.AddRange((IEnumerable<int>)roleList);
		Net.Instance.Call((ERequestMessageId)28012, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RogueWeeklyStartResponse val2 = (RogueWeeklyStartResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28012);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRogueWeeklyArtifactSelectStartRequest_003Ed__28))]
	public UniTask RogueWeeklyArtifactSelectStartRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRogueWeeklyArtifactSelectStartRequest_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRogueWeeklyArtifactSelectStartRequest_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void MultiRogueWeeklyRewardRequest()
	{
		MulRogueWeeklyRewardRequest val = MulRogueWeeklyRewardRequest.Create();
		val.ActivityId = WeeklyRogueModel.Instance.ActivityData.Id;
		List<IActivityRewardData> dataList = WeeklyRogueModel.Instance.GetScoreRewardData().DataPageList[0].DataList;
		List<int> configIds = new List<int>();
		foreach (IActivityRewardData item in dataList)
		{
			if (item.RewardState == EActivityRewardState.Enable && item.Id.HasValue)
			{
				configIds.Add(item.Id.Value);
			}
		}
		if (configIds.Count == 0)
		{
			return;
		}
		val.ConfigId.AddRange((IEnumerable<int>)configIds);
		Net.Instance.Call((ERequestMessageId)16599, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			MulRogueWeeklyRewardResponse val2 = (MulRogueWeeklyRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16599);
			}
			else
			{
				foreach (int item2 in configIds)
				{
					WeeklyRogueModel.Instance.ActivityData.SetScoreRewardState(item2, (SignState)2);
				}
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, WeeklyRogueModel.Instance.GetScoreRewardData());
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, WeeklyRogueModel.Instance.ActivityData.Id);
				EventSystem.Instance.Emit(EEventName.WeeklyRogueRedDotInfoRefresh);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRogueWeeklyLastInfoRequest_003Ed__30))]
	public UniTask RogueWeeklyLastInfoRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRogueWeeklyLastInfoRequest_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRogueWeeklyLastInfoRequest_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenTokenSelectViewById_003Ed__31))]
	public UniTask<bool> OpenTokenSelectViewById(int boardId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenTokenSelectViewById_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.boardId = boardId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenTokenSelectViewById_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public EUiViewName? GetViewNameByType(RogueWeeklyEntryType optionType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if ((int)optionType != 0)
		{
			if ((int)optionType != 2)
			{
				if ((int)optionType == 9)
				{
					return EUiViewName.WeeklyRogueSelectToken;
				}
				Log.Instance.Error((ELogModule)262, (ELogAuthor)35, "未知选项类型", new ReadOnlySpan<(string, object)>(("optionType", (object)optionType)));
				return null;
			}
			return EUiViewName.WeeklyRogueShop;
		}
		return null;
	}

	private void OnNewLinkStatusChanged(ENewLinkStatus stage)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		NewLinkStage = (ENewLinkStage)stage;
		if ((int)NewLinkStage == 4)
		{
			AddLinkBuffAndBullet();
		}
		else
		{
			ClearLinkBurstBuffs();
		}
	}

	public bool RequestNewLinkBurst()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)NewLinkStage != 3)
		{
			return false;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity == null)
		{
			return false;
		}
		CombatNet.Instance.Send((EPushMessageId)28450, (Entity)(object)worldEntity, (IMessage)(object)NewLinkBurstPush.Create());
		return true;
	}

	private void AddLinkBuffAndBullet()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		if (!WeeklyRogueModel.Instance.CheckIsInWeeklyRogue())
		{
			return;
		}
		WorldEntity entity = SceneTeamModel.Instance.GetCurrentEntity.Entity;
		CharacterBuffComponent component = ((Entity)entity).GetComponent<CharacterBuffComponent>();
		Nullable cycleConfig = WeeklyRogueModel.Instance.ActivityData.GetCycleConfig();
		int? num;
		if (!cycleConfig.HasValue)
		{
			num = null;
		}
		else
		{
			RogueWeeklyCycle valueOrDefault = cycleConfig.GetValueOrDefault();
			num = valueOrDefault.LinkId;
		}
		int? num2 = num;
		if (!num2.HasValue)
		{
			return;
		}
		Nullable val = BattleLinkConfig.Instance?.GetLinkDataConfig(num2.Value);
		if (!val.HasValue)
		{
			return;
		}
		long? messageId = BattleLinkController.Instance.GetMessageId();
		if (!messageId.HasValue)
		{
			return;
		}
		long value = MathUtils.Instance.LongToBigInt(messageId.Value);
		LinkData value2 = val.Value;
		long[] array = value2.BuffIdsInBrust();
		foreach (long num3 in array)
		{
			component.AddBuff(num3, new AddBuffParam
			{
				InstigatorId = component.CreatureDataId,
				Reason = "周常肉鸽link增加buff",
				PreMessageId = value
			});
			if (CurrentLinkBurstBuffs == null)
			{
				CurrentLinkBurstBuffs = new List<long>();
			}
			CurrentLinkBurstBuffs.Add(num3);
		}
		value2 = val.Value;
		array = value2.BulletIdsInBrust();
		foreach (long num4 in array)
		{
			BulletController.Instance.CreateBulletCustomTarget((Entity?)(object)entity, num4.ToString(), null, null, value);
		}
	}

	private void ClearLinkBurstBuffs()
	{
		if (CurrentLinkBurstBuffs == null || CurrentLinkBurstBuffs.Count == 0)
		{
			return;
		}
		if (!WeeklyRogueModel.Instance.CheckIsInWeeklyRogue())
		{
			CurrentLinkBurstBuffs.Clear();
			return;
		}
		WorldEntity? worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		CharacterBuffComponent characterBuffComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterBuffComponent>() : null);
		if (characterBuffComponent != null)
		{
			foreach (long currentLinkBurstBuff in CurrentLinkBurstBuffs)
			{
				characterBuffComponent.RemoveBuff(currentLinkBurstBuff, -1, "周常肉鸽离开Link爆发状态");
			}
		}
		CurrentLinkBurstBuffs.Clear();
	}

	public static WeeklyRogueController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new WeeklyRogueController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeeklyRogueController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
