using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.SubLevelLoading;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Controller;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

[Controller(0)]
public class RoverlikeController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CPlayMainViewUnlockFlow_003Eb__17_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeController roverlikeController = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = roverlikeController.CacheAndDiffUnlockLoots();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayMainViewUnlockFlow_003Eb__17_0_003Ed>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						roverlikeController.IsLootUnlockReady = true;
						if (!roverlikeController.IsRoleUnlockShowing && roverlikeController.RoleUnlockQueue.Count == 0)
						{
							roverlikeController.TryShowLootUnlockView();
						}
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

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__26_0;

		public static Action _003C_003E9__44_0;

		internal void _003COnRoverRogueRoomInfoNotify_003Eb__26_0(float _)
		{
			UiManager.Instance.OpenView(EUiViewName.RoverlikeLevelTipsView);
		}

		internal void _003CAddMainViewSplashTask_003Eb__44_0()
		{
			RoverlikeActivityData currentActivityData = RoverlikeActivityController.Instance.GetCurrentActivityData();
			if (currentActivityData == null)
			{
				SplashScreenController.Instance.FinishCurTask();
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.RoverlikeMainView, currentActivityData);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass37_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass37_0 _003C_003E4__this;

			private _003C_003Ec__DisplayClass37_1 _003C_003E8__1;

			private Vector _003Cpos_003E5__2;

			private Rotator _003Crotation_003E5__3;

			private Awaiter _003C_003Eu__1;

			private Awaiter<bool> _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
				//IL_0107: Unknown result type (might be due to invalid IL or missing references)
				//IL_0161: Unknown result type (might be due to invalid IL or missing references)
				//IL_0166: Unknown result type (might be due to invalid IL or missing references)
				//IL_016e: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
				//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
				//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
				//IL_02af: Unknown result type (might be due to invalid IL or missing references)
				//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
				//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_036b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0370: Unknown result type (might be due to invalid IL or missing references)
				//IL_0378: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
				//IL_0447: Unknown result type (might be due to invalid IL or missing references)
				//IL_044c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0454: Unknown result type (might be due to invalid IL or missing references)
				//IL_0123: Unknown result type (might be due to invalid IL or missing references)
				//IL_0128: Unknown result type (might be due to invalid IL or missing references)
				//IL_012c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0131: Unknown result type (might be due to invalid IL or missing references)
				//IL_019a: Unknown result type (might be due to invalid IL or missing references)
				//IL_019f: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
				//IL_032d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0332: Unknown result type (might be due to invalid IL or missing references)
				//IL_0336: Unknown result type (might be due to invalid IL or missing references)
				//IL_033b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0395: Unknown result type (might be due to invalid IL or missing references)
				//IL_039a: Unknown result type (might be due to invalid IL or missing references)
				//IL_039e: Unknown result type (might be due to invalid IL or missing references)
				//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_040c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0411: Unknown result type (might be due to invalid IL or missing references)
				//IL_0415: Unknown result type (might be due to invalid IL or missing references)
				//IL_041a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0247: Unknown result type (might be due to invalid IL or missing references)
				//IL_0251: Expected Obj, but got Unknown
				//IL_0271: Unknown result type (might be due to invalid IL or missing references)
				//IL_0276: Unknown result type (might be due to invalid IL or missing references)
				//IL_027a: Unknown result type (might be due to invalid IL or missing references)
				//IL_027f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0146: Unknown result type (might be due to invalid IL or missing references)
				//IL_0148: Unknown result type (might be due to invalid IL or missing references)
				//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
				//IL_0350: Unknown result type (might be due to invalid IL or missing references)
				//IL_0352: Unknown result type (might be due to invalid IL or missing references)
				//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
				//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
				//IL_042f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0431: Unknown result type (might be due to invalid IL or missing references)
				//IL_0294: Unknown result type (might be due to invalid IL or missing references)
				//IL_0296: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
				//IL_00df: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass37_0 obj = _003C_003E4__this;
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
						_003C_003E8__1 = new _003C_003Ec__DisplayClass37_1();
						SubLevelLoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectBlack;
						(string[], string[]) tuple = obj._003C_003E4__this.FilterSameSubLevel(obj.notify);
						_003C_003E8__1.unloads = tuple.Item1;
						_003C_003E8__1.newLoads = tuple.Item2;
						if (_003C_003E8__1.unloads.Length == 0 && _003C_003E8__1.newLoads.Length == 0)
						{
							val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.RoverSubLevelLoading, ELoadingPerform.CameraFade, "RoverlikeSubLevelNotify", 0f);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_0116;
						}
						_003Cpos_003E5__2 = Vector.Create((double)obj.notify.X, (double)obj.notify.Y, (double)obj.notify.Z);
						_003Crotation_003E5__3 = new Rotator(0f, obj.notify.A, 0f);
						val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.RoverSubLevelLoading, ELoadingPerform.CameraFade, "RoverlikeSubLevelNotify", 0f);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_02cb;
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
						goto IL_017d;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01f4;
					case 3:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02cb;
					case 4:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0387;
					case 5:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03ef;
					case 6:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_01f4:
						val.GetResult();
						result = true;
						goto end_IL_000e;
						IL_0387:
						val2.GetResult();
						val3 = obj._003C_003E4__this.RoverRogueGotoNextRoomCommitAsync();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_03ef;
						IL_02cb:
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
								instance.Error((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] 副本子关卡加载失败", (ReadOnlySpan<(string, object)>)buffer);
								_003C_003E8__1.promise.SetResult(true);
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_0387;
						IL_0116:
						val.GetResult();
						val3 = obj._003C_003E4__this.RoverRogueGotoNextRoomCommitAsync();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_017d;
						IL_03ef:
						val.GetResult();
						val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.RoverSubLevelLoading, "RoverlikeSubLevelNotify", 1f);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						break;
						IL_017d:
						val.GetResult();
						val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.RoverSubLevelLoading, "RoverlikeSubLevelNotify", 1f);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_01f4;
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

		public RoverlikeController _003C_003E4__this;

		public RoverRogueSubLevelNotify notify;

		[AsyncStateMachine(typeof(_003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed))]
		internal UniTask<bool> _003COnRoverRogueSubLevelNotify_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass37_1
	{
		public string[] unloads;

		public string[] newLoads;

		public CustomPromise<bool> promise;

		internal void _003COnRoverRogueSubLevelNotify_003Eb__1(bool result)
		{
			if (!result)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("unloads", unloads);
				buffer[1] = ("newLoads", newLoads);
				instance.Error((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] 副本子关卡加载失败", (ReadOnlySpan<(string, object)>)buffer);
				promise.SetResult(true);
			}
			else
			{
				promise.SetResult(true);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCacheAndDiffUnlockLoots_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeController _003C_003E4__this;

		private Awaiter<List<RoverRogueGainEntry>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeController roverlikeController = _003C_003E4__this;
			try
			{
				Awaiter<List<RoverRogueGainEntry>> val;
				if (num != 0)
				{
					val = roverlikeController.RefreshLootInfoCacheAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<RoverRogueGainEntry>>, _003CCacheAndDiffUnlockLoots_003Ed__20>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				List<RoverRogueGainEntry> result = val.GetResult();
				List<RoverRogueGainEntry> list = new List<RoverRogueGainEntry>();
				List<RoverRogueGainEntry>.Enumerator enumerator = result.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						RoverRogueGainEntry current = enumerator.Current;
						RoverRogueLootInfo lootInfo = current.LootInfo;
						if (lootInfo != null && lootInfo.Unlock)
						{
							list.Add(current);
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (!roverlikeController.IsLootCacheInited)
				{
					roverlikeController.IsLootCacheInited = true;
					roverlikeController.PendingUnlockLoots = new List<RoverRogueGainEntry>();
					enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RoverRogueGainEntry current2 = enumerator.Current;
							roverlikeController.KnownUnlockedLootIds.Add(current2.ConfigId);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				else
				{
					List<RoverRogueGainEntry> list2 = new List<RoverRogueGainEntry>();
					enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RoverRogueGainEntry current3 = enumerator.Current;
							if (!roverlikeController.KnownUnlockedLootIds.Contains(current3.ConfigId))
							{
								list2.Add(current3);
								roverlikeController.KnownUnlockedLootIds.Add(current3.ConfigId);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					roverlikeController.PendingUnlockLoots = list2;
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
	private struct _003CRefreshLootInfoCacheAsync_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<RoverRogueGainEntry>> _003C_003Et__builder;

		public RoverlikeController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected Obj, but got Unknown
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeController roverlikeController = _003C_003E4__this;
			List<RoverRogueGainEntry> cachedLootInfoList;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoverRogueLootInfoRequest val = RoverRogueLootInfoRequest.Create();
					val.ActivityId = RoverlikeActivityController.Instance.GetCurrentActivityData().Id;
					val2 = Net.Instance.CallAsync((ERequestMessageId)19483, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRefreshLootInfoCacheAsync_003Ed__73>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoverRogueLootInfoResponse val3 = (RoverRogueLootInfoResponse)val2.GetResult();
				if (val3 == null)
				{
					cachedLootInfoList = roverlikeController.CachedLootInfoList;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)17028);
					cachedLootInfoList = roverlikeController.CachedLootInfoList;
				}
				else
				{
					roverlikeController.CachedLootInfoList = roverlikeController.MergeLootWithConfig((IReadOnlyList<RoverRogueGainEntry>)val3.Loots);
					EventSystem.Instance.Emit(EEventName.RoverlikeLootInfoUpdate);
					cachedLootInfoList = roverlikeController.CachedLootInfoList;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(cachedLootInfoList);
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
	private struct _003CRoverRogueGotoNextRoomCommitAsync_003Ed__39 : IAsyncStateMachine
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
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoverRogueGotoNextRoomCommitRequest val = RoverRogueGotoNextRoomCommitRequest.Create();
					val.ActivityId = RoverlikeActivityController.Instance.GetCurrentActivityData().Id;
					val2 = Net.Instance.CallAsync((ERequestMessageId)21542, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoverRogueGotoNextRoomCommitAsync_003Ed__39>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoverRogueGotoNextRoomCommitResponse val3 = (RoverRogueGotoNextRoomCommitResponse)val2.GetResult();
				if (val3 == null || (int)val3.ErrorCode != 0)
				{
					Log.Instance.Error((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] 进入下个房间失败", default(ReadOnlySpan<(string, object)>));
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

	private const int REVIVE_EFFECT_BUFF_ID = 1502000501;

	private readonly List<int> RoleUnlockQueue = new List<int>();

	private bool IsRoleUnlockShowing;

	private readonly HashSet<int> KnownUnlockedLootIds = new HashSet<int>();

	private bool IsLootCacheInited;

	private List<RoverRogueGainEntry> PendingUnlockLoots = new List<RoverRogueGainEntry>();

	private bool IsLootUnlockReady;

	private List<RoverRogueGainEntry> CachedLootInfoList = new List<RoverRogueGainEntry>();

	private TimerHandle? DeathAnimTimer;

	private bool IsRoleDeathEnded;

	private static RoverlikeController? _Instance;

	public static RoverlikeController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)16398, (Action<IMessage, CallbackStatus>)OnRoverRogueInfoNotify);
		Net.Instance.Register((ENotifyMessageId)25772, (Action<IMessage, CallbackStatus>)OnRoverRogueRoomInfoNotify);
		Net.Instance.Register((ENotifyMessageId)17268, (Action<IMessage, CallbackStatus>)OnRoverRogueChooseDataNotify);
		Net.Instance.Register((ENotifyMessageId)15783, (Action<IMessage, CallbackStatus>)OnRoverRogueSubLevelNotify);
		Net.Instance.Register((ENotifyMessageId)19486, (Action<IMessage, CallbackStatus>)OnRoverRogueResultNotify);
		Net.Instance.Register((ENotifyMessageId)23276, (Action<IMessage, CallbackStatus>)OnRoverRogueCurrencyNotify);
		Net.Instance.Register((ENotifyMessageId)18551, (Action<IMessage, CallbackStatus>)OnRoverRogueGainDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)18904, (Action<IMessage, CallbackStatus>)OnRoverRogueShopUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)23170, (Action<IMessage, CallbackStatus>)OnRoverRogueShopInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)26853, (Action<IMessage, CallbackStatus>)OnRoverRogueGainGetOrLoseNotify);
		Net.Instance.Register((ENotifyMessageId)23210, (Action<IMessage, CallbackStatus>)OnRoverRogueBlessGroupSelectNotify);
		Net.Instance.Register((ENotifyMessageId)16943, (Action<IMessage, CallbackStatus>)OnRoverRogueEventNotify);
		Net.Instance.Register((ENotifyMessageId)22228, (Action<IMessage, CallbackStatus>)OnRoverRogueLootChangeNotify);
		Net.Instance.Register((ENotifyMessageId)15569, (Action<IMessage, CallbackStatus>)OnRoverRogueUpdateReviveTimesNotify);
		Net.Instance.Register((ENotifyMessageId)24427, (Action<IMessage, CallbackStatus>)OnRoverRogueTalentUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)27960, (Action<IMessage, CallbackStatus>)OnRoverRogueResourcesUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)16398);
		Net.Instance.UnRegister((ENotifyMessageId)25772);
		Net.Instance.UnRegister((ENotifyMessageId)17268);
		Net.Instance.UnRegister((ENotifyMessageId)15783);
		Net.Instance.UnRegister((ENotifyMessageId)19486);
		Net.Instance.UnRegister((ENotifyMessageId)23276);
		Net.Instance.UnRegister((ENotifyMessageId)18551);
		Net.Instance.UnRegister((ENotifyMessageId)18904);
		Net.Instance.UnRegister((ENotifyMessageId)23170);
		Net.Instance.UnRegister((ENotifyMessageId)26853);
		Net.Instance.UnRegister((ENotifyMessageId)23210);
		Net.Instance.UnRegister((ENotifyMessageId)16943);
		Net.Instance.UnRegister((ENotifyMessageId)22228);
		Net.Instance.UnRegister((ENotifyMessageId)15569);
		Net.Instance.UnRegister((ENotifyMessageId)24427);
		Net.Instance.UnRegister((ENotifyMessageId)27960);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
	}

	protected override (string, CustomPromise<bool>)? OnPreload()
	{
		if (CheckInRoverlike())
		{
			EventSystem.Instance.Add<Entity>(EEventName.OnRevive, OnRevive);
		}
		return null;
	}

	protected override bool OnLeaveLevel()
	{
		if (EventSystem.Instance.Has<Entity>(EEventName.OnRevive, OnRevive))
		{
			EventSystem.Instance.Remove<Entity>(EEventName.OnRevive, OnRevive);
		}
		ClearDeathAnimTimer();
		return true;
	}

	private void OnWorldDone()
	{
		if (RoverlikeModel.Instance.NeedOpenMainView)
		{
			AddMainViewSplashTask();
		}
	}

	private void EnqueueRoleUnlockByInstId(int instId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoverRogueBlessRole> blessRoleConfigListByUnlockInsId = RoverlikeConfig.Instance.GetBlessRoleConfigListByUnlockInsId(instId);
		if (blessRoleConfigListByUnlockInsId == null)
		{
			return;
		}
		foreach (RoverRogueBlessRole item in blessRoleConfigListByUnlockInsId)
		{
			RoverRogueBlessRole current = item;
			if (!RoleUnlockQueue.Contains(current.Id))
			{
				RoleUnlockQueue.Add(current.Id);
			}
		}
	}

	public void PlayMainViewUnlockFlow()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		IsLootUnlockReady = false;
		UniTaskExtensions.Forget(UniTask.Create((Func<UniTask>)([AsyncStateMachine(typeof(_003C_003CPlayMainViewUnlockFlow_003Eb__17_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPlayMainViewUnlockFlow_003Eb__17_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPlayMainViewUnlockFlow_003Eb__17_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		})));
		PlayRoleUnlockQueue();
	}

	public void PlayRoleUnlockQueue()
	{
		TryShowNextRoleUnlock();
	}

	private void TryShowNextRoleUnlock()
	{
		if (IsRoleUnlockShowing)
		{
			return;
		}
		if (RoleUnlockQueue.Count == 0)
		{
			if (IsLootUnlockReady)
			{
				TryShowLootUnlockView();
			}
			return;
		}
		int blessRoleId = RoleUnlockQueue[0];
		RoleUnlockQueue.RemoveAt(0);
		IsRoleUnlockShowing = true;
		RoverlikeRoleUnlockViewParam param = new RoverlikeRoleUnlockViewParam
		{
			BlessRoleId = blessRoleId,
			OnClosed = () =>
			{
				IsRoleUnlockShowing = false;
				TryShowNextRoleUnlock();
			}
		};
		UiManager.Instance.OpenView(EUiViewName.RoverlikeRoleUnlockView, param);
	}

	[AsyncStateMachine(typeof(_003CCacheAndDiffUnlockLoots_003Ed__20))]
	private UniTask CacheAndDiffUnlockLoots()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCacheAndDiffUnlockLoots_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCacheAndDiffUnlockLoots_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TryShowLootUnlockView()
	{
		List<RoverRogueGainEntry> pendingUnlockLoots = PendingUnlockLoots;
		PendingUnlockLoots = new List<RoverRogueGainEntry>();
		if (pendingUnlockLoots.Count == 0)
		{
			NotifyUnlockFlowEnd();
			return;
		}
		RoverlikeLootUnlockViewOpenParam param = new RoverlikeLootUnlockViewOpenParam
		{
			Loots = pendingUnlockLoots,
			OnClosed = NotifyUnlockFlowEnd
		};
		UiManager.Instance.OpenView(EUiViewName.RoverlikeLootUnlockView, param);
	}

	private void NotifyUnlockFlowEnd()
	{
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RoverlikeUnlockShowEnd");
	}

	private void OnRoverRogueTalentUnlockNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoverRogueTalentUnlockNotify val = (RoverRogueTalentUnlockNotify)msg;
		RoverlikeActivityData currentActivityData = RoverlikeActivityController.Instance.GetCurrentActivityData();
		if (currentActivityData != null)
		{
			currentActivityData.TalentTreeData.UpdateUnlockTalentIds((IReadOnlyList<int>)val.TalentIds);
			EventSystem.Instance.Emit(EEventName.RoverlikeTalentUnlockDataUpdate);
		}
	}

	private void OnRoverRogueInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoverRogueInfoNotify val = (RoverRogueInfoNotify)msg;
		RoverlikeModel instance = RoverlikeModel.Instance;
		instance.CreateInstanceData();
		instance.CreateActionData();
		instance.InstanceData.InitFromNotify(val);
		instance.UpdateCurrency((IReadOnlyList<RoverRogueItemCurrencyData>?)val.ItemData);
		HudUnitController.Instance.TryCreateHud(EHudUnitType.RoverlikeMonsterCursor);
		BattleViewDynamicUIController.Instance.TryCreateDynamicUI(EBattleViewDynamicUIType.RoverlikeBattleInfo);
		BattleUiModel.Instance.RegisterTopPanelHook(new RoverlikeTopHudHook());
		CameraController.Instance.MainModel.FightCamera?.LogicComponent?.CameraCollision?.SetCameraCollisionMode(ECameraCollisionMode.InPlaceProbe);
		InputDistributeController.Instance.BindAction("大招", OnInputAction);
	}

	private void ClearRoverRogueInstance()
	{
		RoverlikeModel.Instance.ClearInstanceData();
		RoverlikeActivityData currentActivityData = RoverlikeActivityController.Instance.GetCurrentActivityData();
		if (currentActivityData != null && currentActivityData.CheckIfInOpenTime())
		{
			RoverlikeModel.Instance.HasNewSettle = true;
		}
		CameraController.Instance.MainModel.FightCamera?.LogicComponent?.CameraCollision?.SetCameraCollisionMode(ECameraCollisionMode.Default);
		InputDistributeController.Instance.UnBindAction("大招", OnInputAction);
	}

	private void OnRoverRogueRoomInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		RoverRogueRoomInfoNotify val = (RoverRogueRoomInfoNotify)msg;
		RoverlikeModel.Instance.InstanceData?.UpdateRoomUpdateInfo(val);
		Nullable roomConfig = RoverlikeConfig.Instance.GetRoomConfig(val.RoomId);
		Nullable roomTypeConfig = RoverlikeConfig.Instance.GetRoomTypeConfig(val.RoomTypeId);
		object obj;
		RoverRogueRoom valueOrDefault;
		if (!roomConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = roomConfig.GetValueOrDefault();
			obj = valueOrDefault.MusicState;
		}
		if (!StringUtils.IsEmpty((string)obj))
		{
			RoverlikeModel instance = RoverlikeModel.Instance;
			object curRoomMusicState;
			if (!roomConfig.HasValue)
			{
				curRoomMusicState = null;
			}
			else
			{
				valueOrDefault = roomConfig.GetValueOrDefault();
				curRoomMusicState = valueOrDefault.MusicState;
			}
			instance.CurRoomMusicState = (string)curRoomMusicState;
		}
		else
		{
			RoverlikeModel instance2 = RoverlikeModel.Instance;
			object curRoomMusicState2;
			if (!roomTypeConfig.HasValue)
			{
				curRoomMusicState2 = null;
			}
			else
			{
				RoverRogueRoomType valueOrDefault2 = roomTypeConfig.GetValueOrDefault();
				curRoomMusicState2 = valueOrDefault2.MusicState;
			}
			instance2.CurRoomMusicState = (string)curRoomMusicState2;
		}
		TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
		TTimerAction val2 = _003C_003Ec._003C_003E9__26_0;
		if (val2 == null)
		{
			TTimerAction val3 = (float num) =>
			{
				UiManager.Instance.OpenView(EUiViewName.RoverlikeLevelTipsView);
			};
			_003C_003Ec._003C_003E9__26_0 = val3;
			val2 = val3;
		}
		gameplayTimeInstance.Delay(val2, 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void OnRoverRogueResultNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		RoverRogueResultNotify val = (RoverRogueResultNotify)msg;
		RoverRogueResultInfo resultInfo = val.ResultInfo;
		if (resultInfo == null || TryExitRoverRogueWithoutResultView(resultInfo))
		{
			return;
		}
		if (resultInfo.IsDeadTrigger)
		{
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float num) =>
			{
				UiManager.Instance.OpenView(EUiViewName.RoverlikeResultView, resultInfo);
			}), 3000f, (Stat)null, (string)null, true, 1f);
			return;
		}
		RoverlikeModel.Instance.SaveLastPassRoleTypeId();
		RoverlikeLevelSelectData roverlikeLevelSelectData = RoverlikeActivityController.Instance?.GetCurrentActivityData()?.LevelSelectData;
		if (roverlikeLevelSelectData == null || !roverlikeLevelSelectData.IsPassed(resultInfo.InstId))
		{
			EnqueueRoleUnlockByInstId(resultInfo.InstId);
		}
		UiManager.Instance.OpenView(EUiViewName.RoverlikeResultView, resultInfo);
	}

	private void OnRoverRogueCurrencyNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoverRogueCurrencyNotify val = (RoverRogueCurrencyNotify)msg;
		RoverlikeModel.Instance.UpdateCurrency((IReadOnlyList<RoverRogueItemCurrencyData>?)val.ItemData);
		int num = (RoverlikeActivityController.Instance?.GetCurrentActivityData())?.TalentTreeData.TalentPointItemId ?? 0;
		if (num <= 0)
		{
			return;
		}
		foreach (RoverRogueItemCurrencyData item in val.ItemData ?? new RepeatedField<RoverRogueItemCurrencyData>())
		{
			if (item.ItemId == num)
			{
				EventSystem.Instance.Emit(EEventName.RoverlikeTalentUnlockDataUpdate);
			}
		}
	}

	private void OnRoverRogueGainDataUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoverRogueGainDataUpdateNotify notify = (RoverRogueGainDataUpdateNotify)msg;
		if (RoverlikeModel.Instance.InstanceData != null)
		{
			RoverlikeModel.Instance.InstanceData.ApplyGainDataUpdate(notify);
		}
	}

	private void OnRoverRogueResourcesUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoverRogueResourcesUpdateNotify notify = (RoverRogueResourcesUpdateNotify)msg;
		List<IRoverlikeFloatTextData> list = BuildResourcesFloatTextList(notify);
		if (list.Count != 0)
		{
			ShowResourcesFloatText(list);
		}
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		EInputState state = ((actionType == InputDistributeDefine.EActionType.Press) ? EInputState.Press : EInputState.Release);
		InputController.Instance.InputAction(CSharpScript.Game.Input.EInputAction.幻象2, state);
	}

	private List<IRoverlikeFloatTextData> BuildResourcesFloatTextList(RoverRogueResourcesUpdateNotify notify)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		List<IRoverlikeFloatTextData> list = new List<IRoverlikeFloatTextData>();
		int effectId = notify.EffectId;
		if (effectId > 0)
		{
			Nullable effectConfig = RoverlikeConfig.Instance.GetEffectConfig(effectId);
			if (effectConfig.HasValue)
			{
				RoverRogueEffect value = effectConfig.Value;
				if (value.ClientDisplay)
				{
					goto IL_0039;
				}
			}
			return list;
		}
		goto IL_0039;
		IL_0039:
		PushFloatTextIfAny(list, ERoverlikeFloatTextType.HpMax, notify.HpMax);
		PushFloatTextIfAny(list, ERoverlikeFloatTextType.Coin, notify.Coin);
		PushFloatTextIfAny(list, ERoverlikeFloatTextType.TalentPoint, notify.TalentPoint);
		PushFloatTextIfAny(list, ERoverlikeFloatTextType.GoldEfficiency, (double)notify.GoldEfficiency / 100.0);
		foreach (RoverRogueResourcesItem item in notify.Item ?? new RepeatedField<RoverRogueResourcesItem>())
		{
			Nullable itemConfig = RoverlikeConfig.Instance.GetItemConfig(item.ConfId);
			if (itemConfig.HasValue)
			{
				RoverRogueItem value2 = itemConfig.Value;
				string text = ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null) ?? string.Empty;
				PushFloatTextIfAny(list, ERoverlikeFloatTextType.ItemRound, item.RoundNum, new string[2]
				{
					text,
					item.RoundNum.ToString()
				});
			}
		}
		foreach (RoverRogueAttChange item2 in notify.AttChange ?? new RepeatedField<RoverRogueAttChange>())
		{
			int attId = item2.AttId;
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(attId);
			if (propertyIndexInfo.HasValue)
			{
				RoverlikeActivityData roverlikeActivityData = RoverlikeActivityController.Instance?.GetCurrentActivityData();
				string priorityAttributeName = GetPriorityAttributeName(roverlikeActivityData.GetParamConfig().Value, attId);
				string empty = string.Empty;
				PropertyIndex value3;
				if (!StringUtils.IsEmpty(priorityAttributeName))
				{
					empty = ConfigMultiTextLang.GetLocalTextNew(priorityAttributeName, (string)null) ?? string.Empty;
				}
				else
				{
					value3 = propertyIndexInfo.Value;
					empty = ConfigMultiTextLang.GetLocalTextNew(value3.Name, (string)null) ?? string.Empty;
				}
				AttributeModel instance = AttributeModel.Instance;
				double value4 = item2.ChangeAttValue;
				value3 = propertyIndexInfo.Value;
				string formatAttributeValueString = instance.GetFormatAttributeValueString(attId, value4, value3.IsPercent);
				PushFloatTextIfAny(list, ERoverlikeFloatTextType.Attr, item2.ChangeAttValue, new string[2] { empty, formatAttributeValueString });
			}
		}
		return list;
	}

	private string? GetPriorityAttributeName(RoverRogueActivity activityConfig, int attrId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < activityConfig.AttributeNameLength; i++)
		{
			Nullable val = activityConfig.AttributeName(i);
			if (val.HasValue)
			{
				DicIntString val2 = val.GetValueOrDefault();
				if (val2.Key == attrId)
				{
					val2 = val.Value;
					return val2.Value;
				}
			}
		}
		return null;
	}

	private void PushFloatTextIfAny(List<IRoverlikeFloatTextData> floatTextList, ERoverlikeFloatTextType type, double value, string[]? param = null)
	{
		if (value != 0.0)
		{
			RoverlikeFloatTextKeyPair roverlikeFloatTextKeyPair = RoverlikeFloatTextKeyMap.Map[type];
			RoverlikeFloatTextData roverlikeFloatTextData = new RoverlikeFloatTextData();
			roverlikeFloatTextData.Type = type;
			roverlikeFloatTextData.TextKey = ((value > 0.0) ? roverlikeFloatTextKeyPair.Increment : roverlikeFloatTextKeyPair.Decrements);
			roverlikeFloatTextData.TextParam = param ?? new string[1] { value.ToString() };
			RoverlikeFloatTextData item = roverlikeFloatTextData;
			floatTextList.Add(item);
		}
	}

	private void ShowResourcesFloatText(List<IRoverlikeFloatTextData> floatTextList)
	{
		RoverlikeModel.Instance.EnqueueFloatText(floatTextList);
		TryOpenFloatTipsView();
	}

	private void TryOpenFloatTipsView()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.RoverlikeInfoTipsView) && !RoverlikeModel.Instance.IsFloatTextEmpty)
		{
			UiManager.Instance.OpenView(EUiViewName.RoverlikeInfoTipsView);
		}
	}

	private void OnRoverRogueSubLevelNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass37_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass37_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.notify = (RoverRogueSubLevelNotify)msg;
		AsyncTask task = new AsyncTask("RoverlikeSubLevelChangeTask", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass37_0._003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass37_0._003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass37_0._003C_003COnRoverRogueSubLevelNotify_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		TaskSystem.Instance.AddTask(task);
		TaskSystem.Instance.Run();
	}

	private (string[], string[]) FilterSameSubLevel(RoverRogueSubLevelNotify notify)
	{
		HashSet<string> loadSet = new HashSet<string>((IEnumerable<string>)notify.LoadSubLevels, StringComparer.Ordinal);
		HashSet<string> unloadSet = new HashSet<string>((IEnumerable<string>)notify.UnLoadSubLevels, StringComparer.Ordinal);
		return (NoLinq.WhereToArray<string>((IEnumerable<string>)notify.UnLoadSubLevels, (Func<string, bool>)((string item) => !loadSet.Contains(item))), NoLinq.WhereToArray<string>((IEnumerable<string>)notify.LoadSubLevels, (Func<string, bool>)((string item) => !unloadSet.Contains(item))));
	}

	[AsyncStateMachine(typeof(_003CRoverRogueGotoNextRoomCommitAsync_003Ed__39))]
	private UniTask RoverRogueGotoNextRoomCommitAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRoverRogueGotoNextRoomCommitAsync_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoverRogueGotoNextRoomCommitAsync_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool TryExitRoverRogueWithoutResultView(RoverRogueResultInfo resultInfo)
	{
		if (resultInfo.InstId != 0)
		{
			return false;
		}
		if (CheckInRoverlike())
		{
			RoverRogueExitRequest();
		}
		return true;
	}

	public void OpenRoverRogueLootViewRequest()
	{
		RoverlikeActivityData? roverlikeActivityData = RoverlikeActivityController.Instance?.GetCurrentActivityData();
		bool flag = roverlikeActivityData?.HasSaveProgress() ?? false;
		int num = roverlikeActivityData?.GetEquippedLootId() ?? 0;
		IRoverlikeLootViewOpenParam param = new RoverlikeLootViewOpenParam
		{
			IsInGame = false,
			Loots = new List<RoverRogueGainEntry>(CachedLootInfoList),
			EnableUse = !flag,
			EquippedLootIds = ((num > 0) ? new List<int> { num } : new List<int>())
		};
		UiManager.Instance.OpenView(EUiViewName.RoverlikeLootView, param);
	}

	public void OpenRoverRogueLootSelectView(int defaultLootId, Action<int, int> onConfirm)
	{
		int num = (RoverlikeActivityController.Instance?.GetCurrentActivityData())?.GetEquippedLootId() ?? 0;
		IRoverlikeLootViewOpenParam param = new RoverlikeLootViewOpenParam
		{
			IsInGame = false,
			Loots = new List<RoverRogueGainEntry>(CachedLootInfoList),
			EnableUse = true,
			EquippedLootIds = ((num > 0) ? new List<int> { num } : new List<int>()),
			DefaultSelectedLootId = defaultLootId,
			OnConfirmSelect = onConfirm
		};
		UiManager.Instance.OpenView(EUiViewName.RoverlikeLootView, param);
	}

	public void OpenGameInfoView(EUiTabViewName? viewName = null)
	{
		UiManager.Instance.OpenView(EUiViewName.RoverlikeDetailView, viewName);
	}

	private void AddMainViewSplashTask()
	{
		SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.None, ESplashScreenType.Other, () =>
		{
			RoverlikeActivityData currentActivityData = RoverlikeActivityController.Instance.GetCurrentActivityData();
			if (currentActivityData == null)
			{
				SplashScreenController.Instance.FinishCurTask();
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.RoverlikeMainView, currentActivityData);
			}
		});
		SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask);
	}

	public void RequestInsList(Action? callback = null)
	{
		RoverlikeActivityData activityData = RoverlikeActivityController.Instance?.GetCurrentActivityData();
		if (activityData == null)
		{
			return;
		}
		int id = activityData.Id;
		RoverRogueInsListRequest val = RoverRogueInsListRequest.Create();
		val.ActivityId = id;
		Net.Instance.Call((ERequestMessageId)29791, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueInsListResponse val2 = (RoverRogueInsListResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)27005);
				}
				else
				{
					HandleInsListResponse(activityData, val2, callback);
				}
			}
		}), 0);
	}

	private void HandleInsListResponse(RoverlikeActivityData activityData, RoverRogueInsListResponse response, Action? callback = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)response.ErrorCode != 0)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, (EResponseMessageId)27005);
			return;
		}
		activityData.LevelSelectData.UpdateEntries((IReadOnlyList<RoverRogueInsEntry>)response.List);
		activityData.RefreshNewLevelUnlockRedDot();
		callback?.Invoke();
	}

	public void RequestUnlockTalentNode(int talentHeadId, Action? callback = null)
	{
		RoverlikeActivityData activityData = RoverlikeActivityController.Instance?.GetCurrentActivityData();
		if (activityData == null)
		{
			return;
		}
		RoverlikeTalentNodeData nodeData = activityData.TalentTreeData.GetNodeData(talentHeadId);
		if (nodeData == null || !activityData.TalentTreeData.IsTalentCanUnlock(nodeData))
		{
			return;
		}
		int nextLevelId = nodeData.NextLevelId;
		if (nextLevelId <= 0)
		{
			return;
		}
		int id = activityData.Id;
		RoverRogueTalentUnlockRequest val = RoverRogueTalentUnlockRequest.Create();
		val.ActivityId = id;
		val.TalentId = nextLevelId;
		Net.Instance.Call((ERequestMessageId)16548, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueTalentUnlockResponse val2 = (RoverRogueTalentUnlockResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)15025);
				}
				else
				{
					HandleTalentUnlockResponse(activityData, val2, talentHeadId, callback);
				}
			}
		}), 0);
	}

	private void HandleTalentUnlockResponse(RoverlikeActivityData activityData, RoverRogueTalentUnlockResponse response, int talentHeadId, Action? callback = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)response.ErrorCode != 0)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, (EResponseMessageId)15025);
		}
		else if (activityData.TalentTreeData.LocalUnlockNextTalentLevel(talentHeadId))
		{
			callback?.Invoke();
		}
	}

	public void RoverRogueStartRequest(int instId, int roleId, int roleType, bool continueLastProgress, int lootId, Action<bool>? callback = null)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		RoverRogueInsCtx val = new RoverRogueInsCtx();
		val.RoverId = roleId;
		val.ContinueLastProgress = continueLastProgress;
		val.EquippedLootIds.AddRange((IEnumerable<int>)((lootId > 0) ? new List<int> { lootId } : new List<int>()));
		val.RoverRoleType = roleType;
		InstanceDungeonModel.Instance.InstanceContinue = continueLastProgress;
		InstanceDungeonModel.Instance.InstanceEnterContentText.RoverRogueInsCtx = val;
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(InstanceDungeonController.Instance.PrewarTeamFightRequest(instId, new List<int> { roleId }), (Action<bool>)((bool success) =>
		{
			callback?.Invoke(success);
		})));
	}

	public void RoverRogueReChallengeRequest(int instId, Action<bool>? callback = null)
	{
		int mainRoleId = RoverlikeModel.Instance.GetMainRoleId();
		RoverRogueStartRequest(instId, mainRoleId, 0, continueLastProgress: true, 0, callback);
	}

	public void RoverRogueQuitRequest(int activityId, Action<bool>? callback = null)
	{
		RoverRogueQuitRequest val = RoverRogueQuitRequest.Create();
		val.ActivityId = activityId;
		Net.Instance.Call((ERequestMessageId)27391, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueQuitResponse val2 = (RoverRogueQuitResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)16168);
					callback?.Invoke(obj: false);
				}
				else
				{
					ClearRoverRogueInstance();
					callback?.Invoke(obj: true);
				}
			}
		}), 0);
	}

	public void RoverRogueResultRequest(int activityId, int instId, Action<bool>? callback = null)
	{
		RoverRogueResultRequest val = RoverRogueResultRequest.Create();
		val.ActivityId = activityId;
		val.InstId = instId;
		Net.Instance.Call((ERequestMessageId)28320, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueResultResponse val2 = (RoverRogueResultResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)20710);
					callback?.Invoke(obj: false);
				}
				else
				{
					RoverRogueResultInfo val3 = ((val2 != null) ? val2.ResultInfo : null);
					if (val3 == null || TryExitRoverRogueWithoutResultView(val3))
					{
						callback?.Invoke(obj: false);
					}
					else
					{
						callback?.Invoke(obj: true);
						UiManager.Instance.OpenView(EUiViewName.RoverlikeResultView, val3);
					}
				}
			}
		}), 0);
	}

	public void RoverRogueExitRequest()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckInRoverlike())
		{
			UiManager.Instance.CloseView(EUiViewName.RoverlikeResultView);
			ClearRoverRogueInstance();
		}
		else
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon(), (Action<bool>)((bool _) =>
			{
				ClearRoverRogueInstance();
			})));
		}
	}

	private void OnRoverRogueShopUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RoverRogueShopSnapshot snapshot = ((RoverRogueShopUpdateNotify)msg).Snapshot;
		if (snapshot != null && !UiManager.Instance.IsViewOpen(EUiViewName.RoverlikeGameShopView))
		{
			UiManager.Instance.OpenView(EUiViewName.RoverlikeGameShopView, snapshot);
		}
	}

	private void OnRoverRogueShopInfoUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RoverRogueShopSnapshot snapshot = ((RoverRogueShopInfoUpdateNotify)msg).Snapshot;
		if (snapshot != null)
		{
			EventSystem.Instance.Emit<RoverRogueShopSnapshot>(EEventName.RoverlikeShopInfoUpdate, snapshot);
		}
	}

	private void OnRoverRogueGainGetOrLoseNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		RoverRogueGainGetOrLoseNotify val = (RoverRogueGainGetOrLoseNotify)msg;
		bool flag = false;
		foreach (RoverRogueGetOrLoseData datum in val.Data)
		{
			int effectId = datum.EffectId;
			bool flag2 = true;
			if (effectId > 0)
			{
				Nullable effectConfig = RoverlikeConfig.Instance.GetEffectConfig(effectId);
				if (!effectConfig.HasValue)
				{
					continue;
				}
				RoverRogueEffect value = effectConfig.Value;
				if (!value.ClientDisplay)
				{
					continue;
				}
				value = effectConfig.Value;
				string type = value.Type;
				Nullable val2 = RoverlikeActivityController.Instance?.GetCurrentActivityData()?.GetParamConfig();
				if (val2.HasValue)
				{
					RoverRogueActivity value2 = val2.Value;
					flag2 = Array.IndexOf(value2.IgnoreLoseEffectType(), type) < 0;
				}
			}
			if (flag2 && PushObtainIfAny((IList<RoverRogueGainEntry>)datum.RoverRogueGainEntryIncIdLose, isLose: true))
			{
				flag = true;
			}
			if (PushObtainIfAny((IList<RoverRogueGainEntry>)datum.RoverRogueGainEntryIncIdGet, isLose: false))
			{
				flag = true;
			}
		}
		if (flag)
		{
			OpenRoverlikeGeneralObtainViewIfNeeded();
		}
	}

	public void OpenRoverlikeGeneralObtainView(IRoverlikeGeneralObtainParam param)
	{
		if (PushObtainParam(param))
		{
			OpenRoverlikeGeneralObtainViewIfNeeded();
		}
	}

	private void OpenRoverlikeGeneralObtainViewIfNeeded()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.RoverlikeGeneralObtainView))
		{
			UiManager.Instance.OpenView(EUiViewName.RoverlikeGeneralObtainView);
		}
	}

	private bool PushObtainParam(IRoverlikeGeneralObtainParam param)
	{
		RoverlikeActionData actionData = RoverlikeModel.Instance.ActionData;
		if (actionData == null)
		{
			return false;
		}
		if (param.Entries.Count == 0)
		{
			Log.Instance.Error((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] 打开通用获得界面失败，Entries为空", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		IRoverlikeGeneralObtainParam param2 = new RoverlikeGeneralObtainParam
		{
			Entries = new List<RoverlikeGainEntry>(param.Entries),
			IsLose = param.IsLose
		};
		actionData.PushObtainParam(param2);
		return true;
	}

	private bool PushObtainIfAny(IList<RoverRogueGainEntry> protoEntries, bool isLose)
	{
		if (protoEntries == null || protoEntries.Count == 0)
		{
			return false;
		}
		List<RoverlikeGainEntry> list = new List<RoverlikeGainEntry>();
		foreach (RoverRogueGainEntry protoEntry in protoEntries)
		{
			list.Add(new RoverlikeGainEntry(protoEntry));
		}
		IRoverlikeGeneralObtainParam param = new RoverlikeGeneralObtainParam
		{
			Entries = list,
			IsLose = isLose
		};
		return PushObtainParam(param);
	}

	private void OnRoverRogueBlessGroupSelectNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<RoverRogueBlessGroupData> blessGroupData = ((RoverRogueBlessGroupSelectNotify)msg).BlessGroupData;
		List<IRoverlikeBlessingSuitData> list = new List<IRoverlikeBlessingSuitData>();
		if (blessGroupData != null)
		{
			foreach (RoverRogueBlessGroupData item2 in blessGroupData)
			{
				IRoverlikeBlessingSuitData item = new RoverlikeBlessingSuitData
				{
					SuitId = item2.BlessGroupId,
					BlessingIdList = ((item2.BlessIdList != null) ? new List<int>((IEnumerable<int>)item2.BlessIdList) : new List<int>())
				};
				list.Add(item);
			}
		}
		OpenActionSubView(ERoverActionSubViewType.BlessingSuitPreview, list);
	}

	private void OnRoverRogueChooseDataNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoverRogueChooseDataNotify val = (RoverRogueChooseDataNotify)msg;
		if (val.ChooseData != null && RoverlikeModel.Instance.ActionData != null)
		{
			RoverlikeModel.Instance.ActionData.SetChooseData(val.ChooseData);
		}
	}

	private void OnRoverRogueEventNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoverRogueEventNotify val = (RoverRogueEventNotify)msg;
		IRoverlikeEventOpenParam openParam = new RoverlikeEventOpenParam
		{
			EventIncId = val.EventIncId,
			ChoiceList = ((val.ChoiceList != null) ? new List<int>((IEnumerable<int>)val.ChoiceList) : new List<int>())
		};
		OpenActionSubView(ERoverActionSubViewType.SelectEvent, openParam);
	}

	private void OnRoverRogueUpdateReviveTimesNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoverRogueUpdateReviveTimesNotify val = (RoverRogueUpdateReviveTimesNotify)msg;
		RoverlikeModel.Instance.UpdateReviveTimes(val.ReviveTimes, val.ReviveTimesMax);
		EventSystem.Instance.Emit(EEventName.RoverlikeReviveTimesUpdate, val.ReviveTimes, val.ReviveTimesMax);
	}

	public void RoverRogueChooseDataResultRequest(int bindId, int incId, Action<bool>? callback = null)
	{
		RoverlikeActionData actionData = RoverlikeModel.Instance.ActionData;
		if (actionData == null)
		{
			callback?.Invoke(obj: false);
			return;
		}
		RoverRogueChooseDataResultRequest val = RoverRogueChooseDataResultRequest.Create();
		val.BindId = bindId;
		val.IncId = incId;
		Net.Instance.Call((ERequestMessageId)29940, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueChooseDataResultResponse val2 = (RoverRogueChooseDataResultResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)20137);
					callback?.Invoke(obj: false);
				}
				else
				{
					actionData.RemoveChooseData(bindId);
					callback?.Invoke(obj: true);
				}
			}
		}), 0);
	}

	public void RoverRogueRefreshGainRequest(int bindId, Action<bool>? callback = null)
	{
		RoverlikeActionData actionData = RoverlikeModel.Instance.ActionData;
		if (actionData == null)
		{
			callback?.Invoke(obj: false);
			return;
		}
		RoverRogueRefreshGainRequest val = RoverRogueRefreshGainRequest.Create();
		val.BindId = bindId;
		Net.Instance.Call((ERequestMessageId)29906, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueRefreshGainResponse val2 = (RoverRogueRefreshGainResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)21110);
					callback?.Invoke(obj: false);
				}
				else
				{
					if (val2.ChooseData != null)
					{
						actionData.SetChooseData(val2.ChooseData);
					}
					callback?.Invoke(obj: true);
					ScrollingTipsController.Instance.ShowTipsByTextId("RoverRogue_RefreshSuccess");
				}
			}
		}), 0);
	}

	public void RoverRogueGiveUpGainRequest(int bindId, Action<bool>? callback = null)
	{
		RoverlikeActionData actionData = RoverlikeModel.Instance.ActionData;
		if (actionData == null)
		{
			callback?.Invoke(obj: false);
			return;
		}
		RoverRogueGiveUpGainRequest val = RoverRogueGiveUpGainRequest.Create();
		val.BindId = bindId;
		Net.Instance.Call((ERequestMessageId)28315, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueGiveUpGainResponse val2 = (RoverRogueGiveUpGainResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)19016);
					callback?.Invoke(obj: false);
				}
				else
				{
					actionData.RemoveChooseData(bindId);
					callback?.Invoke(obj: true);
				}
			}
		}), 0);
	}

	public void RoverRogueShopBuyRequest(int activityId, int goodIncId, Action<bool>? callback = null)
	{
		RoverRogueShopBuyRequest val = RoverRogueShopBuyRequest.Create();
		val.ActivityId = activityId;
		val.GoodIncId = goodIncId;
		Net.Instance.Call((ERequestMessageId)15194, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueShopBuyResponse val2 = (RoverRogueShopBuyResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)29518);
					callback?.Invoke(obj: false);
				}
				else
				{
					callback?.Invoke(obj: true);
				}
			}
		}), 0);
	}

	public void RoverRogueShopRefreshRequest(int activityId, Action<RoverRogueShopSnapshot?>? callback = null)
	{
		RoverRogueShopRefreshRequest val = RoverRogueShopRefreshRequest.Create();
		val.ActivityId = activityId;
		Net.Instance.Call((ERequestMessageId)21321, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueShopRefreshResponse val2 = (RoverRogueShopRefreshResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)21963);
					callback?.Invoke(null);
				}
				else
				{
					callback?.Invoke(val2.Snapshot);
					ScrollingTipsController.Instance.ShowTipsByTextId("RoverRogue_RefreshSuccess");
				}
			}
		}), 0);
	}

	public void RoverRogueBlessGroupSelectRequest(int activityId, int blessGroupId, Action<bool>? callback = null)
	{
		RoverRogueBlessGroupSelectRequest val = RoverRogueBlessGroupSelectRequest.Create();
		val.ActivityId = activityId;
		val.BlessGroupId = blessGroupId;
		Net.Instance.Call((ERequestMessageId)25277, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueBlessGroupSelectResponse val2 = (RoverRogueBlessGroupSelectResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)16971);
					callback?.Invoke(obj: false);
				}
				else
				{
					callback?.Invoke(obj: true);
				}
			}
		}), 0);
	}

	public void RoverRogueEventSelectRequest(int eventIncId, int choiceId, Action<bool>? callback = null)
	{
		RoverRogueEventSelectRequest val = RoverRogueEventSelectRequest.Create();
		val.EventIncId = eventIncId;
		val.ChoiceId = choiceId;
		Net.Instance.Call((ERequestMessageId)25790, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueEventSelectResponse val2 = (RoverRogueEventSelectResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)18651);
					callback?.Invoke(obj: false);
				}
				else
				{
					callback?.Invoke(obj: true);
				}
			}
		}), 0);
	}

	private void OnRoverRogueLootChangeNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoverRogueLootChangeNotify val = (RoverRogueLootChangeNotify)msg;
		List<int> list = new List<int>();
		foreach (RoverlikeLootGainEntry item in RoverlikeModel.Instance.InstanceData?.GetLootItemList() ?? new List<RoverlikeLootGainEntry>())
		{
			list.Add(item.ConfigId);
		}
		IRoverlikeLootViewOpenParam param = new RoverlikeLootViewOpenParam
		{
			IsInGame = true,
			Loots = new List<RoverRogueGainEntry>((IEnumerable<RoverRogueGainEntry>)val.LootData),
			EnableUse = val.EnableUse,
			EquippedLootIds = list,
			DefaultSelectedLootId = ((list.Count > 0) ? list[0] : 0)
		};
		UiManager.Instance.OpenView(EUiViewName.RoverlikeLootView, param);
	}

	[AsyncStateMachine(typeof(_003CRefreshLootInfoCacheAsync_003Ed__73))]
	private UniTask<List<RoverRogueGainEntry>> RefreshLootInfoCacheAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshLootInfoCacheAsync_003Ed__73 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<RoverRogueGainEntry>>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshLootInfoCacheAsync_003Ed__73>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int GetEquippedLootLevel()
	{
		int num = (RoverlikeActivityController.Instance?.GetCurrentActivityData())?.GetEquippedLootId() ?? 0;
		if (num <= 0)
		{
			return 0;
		}
		RoverRogueGainEntry val = null;
		foreach (RoverRogueGainEntry cachedLootInfo in CachedLootInfoList)
		{
			if (cachedLootInfo.ConfigId == num)
			{
				val = cachedLootInfo;
				break;
			}
		}
		int? num2;
		if (val == null)
		{
			num2 = null;
		}
		else
		{
			RoverRogueLootInfo lootInfo = val.LootInfo;
			num2 = ((lootInfo != null) ? new int?(lootInfo.LootLv) : ((int?)null));
		}
		int? num3 = num2;
		return num3.GetValueOrDefault();
	}

	private List<RoverRogueGainEntry> MergeLootWithConfig(IReadOnlyList<RoverRogueGainEntry> serverLoots)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		int valueOrDefault = (RoverlikeActivityController.Instance?.GetCurrentActivityData()?.Id).GetValueOrDefault();
		IReadOnlyList<RoverRogueLoot> lootConfigListByActivityId = RoverlikeConfig.Instance.GetLootConfigListByActivityId(valueOrDefault);
		if (lootConfigListByActivityId.Count == 0)
		{
			return new List<RoverRogueGainEntry>(serverLoots);
		}
		Dictionary<int, RoverRogueGainEntry> dictionary = new Dictionary<int, RoverRogueGainEntry>();
		foreach (RoverRogueGainEntry serverLoot in serverLoots)
		{
			dictionary[serverLoot.ConfigId] = serverLoot;
		}
		List<RoverRogueGainEntry> list = new List<RoverRogueGainEntry>();
		foreach (RoverRogueLoot item in lootConfigListByActivityId)
		{
			RoverRogueLoot current2 = item;
			list.Add((RoverRogueGainEntry)(dictionary.TryGetValue(current2.Id, out var value) ? ((object)value) : ((object)CreateLockedLootEntry(current2.Id))));
		}
		return list;
	}

	private RoverRogueGainEntry CreateLockedLootEntry(int configId)
	{
		RoverRogueGainEntry val = RoverRogueGainEntry.Create();
		val.Type = (RoverRogueGainDataType)3;
		val.ConfigId = configId;
		val.LootInfo = RoverRogueLootInfo.Create();
		val.LootInfo.Unlock = false;
		return val;
	}

	public void RoverRogueLootChangeRequest(int lootId, Action<bool>? callback = null)
	{
		RoverRogueLootChangeRequest val = RoverRogueLootChangeRequest.Create();
		val.ActivityId = RoverlikeActivityController.Instance.GetCurrentActivityData().Id;
		val.LootId = lootId;
		Net.Instance.Call((ERequestMessageId)22152, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueLootChangeResponse val2 = (RoverRogueLootChangeResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)28188);
					callback?.Invoke(obj: false);
				}
				else
				{
					callback?.Invoke(obj: true);
				}
			}
		}), 0);
	}

	public void RoverRogueOutGameLootChangeRequest(int lootId, int lootLv, Action<bool>? callback = null)
	{
		RoverRogueLootChangeRequest(lootId, (bool success) =>
		{
			if (success)
			{
				RoverlikeActivityData roverlikeActivityData = RoverlikeActivityController.Instance?.GetCurrentActivityData();
				roverlikeActivityData?.SetEquippedLoot(lootId);
				if (roverlikeActivityData?.LevelSelectData != null)
				{
					roverlikeActivityData.LevelSelectData.SelectedLootLv = lootLv;
				}
			}
			callback?.Invoke(success);
		});
	}

	public void UpdateActionSubView(int incId)
	{
		RoverlikeActionSubViewManager actionSubViewManager = RoverlikeModel.Instance.ActionSubViewManager;
		if (actionSubViewManager == null)
		{
			Log.Instance.Error((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] ActionSubViewManager不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RoverlikeActionSubViewBase subViewByIncId = actionSubViewManager.GetSubViewByIncId(incId);
		if (subViewByIncId == null)
		{
			Log.Instance.Error((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] ActionSubView不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
		}
		else
		{
			subViewByIncId.OnRefreshSubView();
		}
	}

	public int OpenActionSubView(ERoverActionSubViewType type, object? openParam = null)
	{
		RoverlikeActionSubViewManager actionSubViewManager = RoverlikeModel.Instance.ActionSubViewManager;
		if (actionSubViewManager == null || actionSubViewManager.IsDisposed)
		{
			Log.Instance.Error((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] ActionSubViewManager不存在", default(ReadOnlySpan<(string, object)>));
			return -1;
		}
		if (!actionSubViewManager.HostReady)
		{
			if (UiManager.Instance.GetViewByName(EUiViewName.RoverlikeGeneralActionView) != null)
			{
				UiManager.Instance.CloseAndOpenView(EUiViewName.RoverlikeGeneralActionView, EUiViewName.RoverlikeGeneralActionView);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.RoverlikeGeneralActionView);
			}
		}
		return actionSubViewManager.AddSubView(type, openParam);
	}

	public void FinishActionSubView(int incId)
	{
		RoverlikeModel.Instance.ActionSubViewManager?.FinishSubView(incId);
	}

	public bool CheckInRoverlike()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			int instanceId = CreatureModel.Instance.GetInstanceId();
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
			if (config.HasValue)
			{
				InstanceDungeon value = config.Value;
				return value.InstSubType == 59;
			}
			return false;
		}
		return false;
	}

	public void RequestTaskRewardTake(List<int> taskIds, Action<bool>? callback = null)
	{
		RoverlikeActivityData activityData = RoverlikeActivityController.Instance?.GetCurrentActivityData();
		if (activityData == null)
		{
			callback?.Invoke(obj: false);
			return;
		}
		if (taskIds.Count == 0)
		{
			callback?.Invoke(obj: false);
			return;
		}
		RoverRogueTaskRewardTakeRequest val = RoverRogueTaskRewardTakeRequest.Create();
		val.ActivityId = activityData.Id;
		val.RewardIds.AddRange((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)29942, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueTaskRewardTakeResponse val2 = (RoverRogueTaskRewardTakeResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)15438);
				callback?.Invoke(obj: false);
			}
			else
			{
				foreach (int successRewardId in val2.SuccessRewardIds)
				{
					activityData.QuestData.MarkTaken(successRewardId);
				}
				EventSystem.Instance.Emit(EEventName.RoverlikeQuestTaskUpdate);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	public void RoleDeathStart(Entity entity)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		if (component == null || !component.IsRoleAndCtrlByMe)
		{
			return;
		}
		IsRoleDeathEnded = false;
		ClearDeathAnimTimer();
		DeathAnimTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			ClearDeathAnimTimer();
			DeadReviveModel.Instance.BlockAllInput = false;
			InputDistributeController.Instance.RefreshInputTag();
			if (CheckInRoverlike())
			{
				RoleDeathEnded(entity);
			}
		}), 3000f, (Stat)null, (string)null, true, 1f);
	}

	private void ClearDeathAnimTimer()
	{
		if (DeathAnimTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(DeathAnimTimer);
			DeathAnimTimer = null;
		}
	}

	public void RoleDeathEnded(Entity entity)
	{
		if (IsRoleDeathEnded)
		{
			return;
		}
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		if (component != null && component.IsRoleAndCtrlByMe)
		{
			IsRoleDeathEnded = true;
			ClearDeathAnimTimer();
			bool flag = RoverlikeModel.Instance.ConsumeReviveTimes();
			if (!flag)
			{
				entity.DisableByKey((EEntityDisableKey)10, true);
			}
			DeadReviveController.Instance.DoDeadFinish(flag);
		}
	}

	private void OnRevive(Entity entity)
	{
		if (!CheckInRoverlike())
		{
			return;
		}
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		if (component != null && component.IsRoleAndCtrlByMe)
		{
			IsRoleDeathEnded = false;
			if (entity.HasDisableKey((EEntityDisableKey)10))
			{
				entity.EnableByKey((EEntityDisableKey)10, true);
			}
			BaseBuffComponent component2 = entity.GetComponent<BaseBuffComponent>();
			component2?.AddBuff(1502000501L, new AddBuffParam
			{
				InstigatorId = component2.CreatureDataId,
				Reason = "Roverlike角色复活效果"
			});
		}
	}

	public static RoverlikeController GetOrCreateInstance()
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
		_Instance = new RoverlikeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoverlikeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
