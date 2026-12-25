using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Render.RuntimeBP.RenderData;
using CSharpScript.Core.Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.UnopenedArea;
using CSharpScript.Game.Manager;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.Module.DataLayerSwitch;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Module.ResManager.Model;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Controller;
using CSharpScript.Game.World.StepSequence;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Module.InstanceDungeon;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[TickController(0)]
public class GameModeController : ControllerBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CLoad_003Eb__35_12_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			private Awaiter<bool[]> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00de: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_007b: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				bool result;
				try
				{
					Awaiter<bool[]> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00fa;
					}
					List<(string, CustomPromise<bool>)> list = ControllerManager.Instance.Preload();
					if (list.Count != 0)
					{
						List<UniTask<bool>> list2 = new List<UniTask<bool>>();
						List<(string, CustomPromise<bool>)>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								(string, CustomPromise<bool>) current = enumerator.Current;
								var (name, val2) = current;
								UniTaskExtensions.ContinueWith<bool>(val2.Promise, (Action<bool>)((bool flag) =>
								{
									if (!flag)
									{
										Log.Instance.Error((ELogModule)84, (ELogAuthor)3, "加载场景:执行Controller预加载失败", new ReadOnlySpan<(string, object)>(("Name", (object)name)));
									}
								}));
								list2.Add(val2.Promise);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003C_003CLoad_003Eb__35_12_003Ed>(ref val, ref this);
							return;
						}
						goto IL_00fa;
					}
					result = true;
					goto end_IL_0007;
					IL_00fa:
					val.GetResult();
					result = true;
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

		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CLoad_003Eb__35_9_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				bool result;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						bool isSeamlessTravel = SeamlessTravelModel.Instance.IsSeamlessTravel;
						val = BattleUiControl.Instance.PreloadBattleViewFromLoading(isSeamlessTravel).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__35_9_003Ed>(ref val, ref this);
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

		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__35_1;

		public static Action<bool> _003C_003E9__35_14;

		public static Func<UniTask<bool>> _003C_003E9__35_9;

		public static Func<UniTask<bool>> _003C_003E9__35_12;

		public static SequenceStep _003C_003E9__53_3;

		public static Comparison<(string, int)> _003C_003E9__63_0;

		public static TTimerAction _003C_003E9__63_2;

		public static Action<IMessage?, CallbackStatus?> _003C_003E9__74_0;

		public static Action<IMessage?, CallbackStatus?> _003C_003E9__89_1;

		public static Action _003C_003E9__89_0;

		internal void _003CLoad_003Eb__35_1(float _)
		{
			WorldController.Instance.ManuallyGarbageCollection(EGarbageCollectionReason.InLoading);
			WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
		}

		internal void _003CLoad_003Eb__35_14(bool _)
		{
			WorldModel.Instance.SetMapDone(value: true);
			GameModeModel.Instance.RemoveLoadMapHandle("GameModeController.Load");
			EventSystem.Instance.Emit(EEventName.AfterLoadMap);
		}

		[AsyncStateMachine(typeof(_003C_003CLoad_003Eb__35_9_003Ed))]
		internal UniTask<bool> _003CLoad_003Eb__35_9()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CLoad_003Eb__35_9_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CLoad_003Eb__35_9_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CLoad_003Eb__35_12_003Ed))]
		internal UniTask<bool> _003CLoad_003Eb__35_12()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CLoad_003Eb__35_12_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CLoad_003Eb__35_12_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		internal UniTask _003CNormalSwitchDataLayerInternal_003Eb__53_3(SequenceContext _)
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:步骤-创建待生成实体", default(ReadOnlySpan<(string, object)>));
			CreatureController.Instance.CreateEntityFromPending((EAddEntityType)1);
			return UniTask.CompletedTask;
		}

		internal int _003CPrintLoadDetail_003Eb__63_0((string, int) a, (string, int) b)
		{
			return b.Item2.CompareTo(a.Item2);
		}

		internal void _003CPrintLoadDetail_003Eb__63_2(float _)
		{
			FThinkingAnalyticsForCSharp.Flush(21);
		}

		internal void _003CChangeDataLayerFinishRequest_003Eb__74_0(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			ChangeDataLayerFinishResponse val = (ChangeDataLayerFinishResponse)msg;
			if ((int)val.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 29509);
			}
		}

		internal void _003COpenLoading_003Eb__89_0()
		{
			TeleportFlowEndRequest val = TeleportFlowEndRequest.Create();
			val.FlowName = GameModeModel.Instance.TravelMp4Path ?? "";
			Net.Instance.Call((ERequestMessageId)25361, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				TeleportFlowEndResponse val2 = (TeleportFlowEndResponse)msg;
				if (val2 == null || (int)val2.Code != 0)
				{
					Log instance = Log.Instance;
					(string, object) reference = ("ErrorCode", (val2 != null) ? new Nullable(val2.Code) : ((Nullable)null));
					instance.Info((ELogModule)203, (ELogAuthor)46, "播放CG完成请求失败", new ReadOnlySpan<(string, object)>(in reference));
				}
				GameModeModel.Instance.VideoStartPromise.SetResult(value: true);
			}), 0);
		}

		internal void _003COpenLoading_003Eb__89_1(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			TeleportFlowEndResponse val = (TeleportFlowEndResponse)msg;
			if (val == null || (int)val.Code != 0)
			{
				Log instance = Log.Instance;
				(string, object) reference = ("ErrorCode", (val != null) ? new Nullable(val.Code) : ((Nullable)null));
				instance.Info((ELogModule)203, (ELogAuthor)46, "播放CG完成请求失败", new ReadOnlySpan<(string, object)>(in reference));
			}
			GameModeModel.Instance.VideoStartPromise.SetResult(value: true);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public int index;

		public int timeout;

		public UniTaskCompletionSource timeoutSource;

		internal void _003CExecuteBlockerWithTimeout_003Eb__0(float _)
		{
			Log.Instance.Warn((ELogModule)84, (ELogAuthor)32, $"WorldDone 阻塞器 [{index}] 执行超时 ({timeout}ms)，强制继续", default(ReadOnlySpan<(string, object)>));
			timeoutSource.TrySetResult();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass35_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CLoad_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass35_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter _003C_003Eu__2;

			private bool _003CisLoadingMode_003E5__2;

			private void MoveNext()
			{
				//IL_014f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0154: Unknown result type (might be due to invalid IL or missing references)
				//IL_015c: Unknown result type (might be due to invalid IL or missing references)
				//IL_027d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0282: Unknown result type (might be due to invalid IL or missing references)
				//IL_028a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0321: Unknown result type (might be due to invalid IL or missing references)
				//IL_0326: Unknown result type (might be due to invalid IL or missing references)
				//IL_032e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0425: Unknown result type (might be due to invalid IL or missing references)
				//IL_042a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0432: Unknown result type (might be due to invalid IL or missing references)
				//IL_0498: Unknown result type (might be due to invalid IL or missing references)
				//IL_049d: Unknown result type (might be due to invalid IL or missing references)
				//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_065e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0663: Unknown result type (might be due to invalid IL or missing references)
				//IL_066b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0725: Unknown result type (might be due to invalid IL or missing references)
				//IL_072a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0732: Unknown result type (might be due to invalid IL or missing references)
				//IL_07bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
				//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
				//IL_0870: Unknown result type (might be due to invalid IL or missing references)
				//IL_0875: Unknown result type (might be due to invalid IL or missing references)
				//IL_087d: Unknown result type (might be due to invalid IL or missing references)
				//IL_099f: Unknown result type (might be due to invalid IL or missing references)
				//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_0c13: Unknown result type (might be due to invalid IL or missing references)
				//IL_0c18: Unknown result type (might be due to invalid IL or missing references)
				//IL_0c20: Unknown result type (might be due to invalid IL or missing references)
				//IL_0dda: Unknown result type (might be due to invalid IL or missing references)
				//IL_0ddf: Unknown result type (might be due to invalid IL or missing references)
				//IL_0de7: Unknown result type (might be due to invalid IL or missing references)
				//IL_0f68: Unknown result type (might be due to invalid IL or missing references)
				//IL_0f6d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0f75: Unknown result type (might be due to invalid IL or missing references)
				//IL_105b: Unknown result type (might be due to invalid IL or missing references)
				//IL_1060: Unknown result type (might be due to invalid IL or missing references)
				//IL_1068: Unknown result type (might be due to invalid IL or missing references)
				//IL_1128: Unknown result type (might be due to invalid IL or missing references)
				//IL_112d: Unknown result type (might be due to invalid IL or missing references)
				//IL_1135: Unknown result type (might be due to invalid IL or missing references)
				//IL_12b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_12b5: Unknown result type (might be due to invalid IL or missing references)
				//IL_12bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_139c: Unknown result type (might be due to invalid IL or missing references)
				//IL_13a1: Unknown result type (might be due to invalid IL or missing references)
				//IL_13a9: Unknown result type (might be due to invalid IL or missing references)
				//IL_145d: Unknown result type (might be due to invalid IL or missing references)
				//IL_1462: Unknown result type (might be due to invalid IL or missing references)
				//IL_146a: Unknown result type (might be due to invalid IL or missing references)
				//IL_155b: Unknown result type (might be due to invalid IL or missing references)
				//IL_1560: Unknown result type (might be due to invalid IL or missing references)
				//IL_1568: Unknown result type (might be due to invalid IL or missing references)
				//IL_1793: Unknown result type (might be due to invalid IL or missing references)
				//IL_1798: Unknown result type (might be due to invalid IL or missing references)
				//IL_17a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_1841: Unknown result type (might be due to invalid IL or missing references)
				//IL_1846: Unknown result type (might be due to invalid IL or missing references)
				//IL_184e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1987: Unknown result type (might be due to invalid IL or missing references)
				//IL_198c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1994: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a2a: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a2f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a37: Unknown result type (might be due to invalid IL or missing references)
				//IL_1aa1: Unknown result type (might be due to invalid IL or missing references)
				//IL_1aa6: Unknown result type (might be due to invalid IL or missing references)
				//IL_1aae: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b7b: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b80: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b88: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c0f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c14: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c1c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ca7: Unknown result type (might be due to invalid IL or missing references)
				//IL_1cac: Unknown result type (might be due to invalid IL or missing references)
				//IL_1cb4: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d78: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d7d: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d85: Unknown result type (might be due to invalid IL or missing references)
				//IL_1deb: Unknown result type (might be due to invalid IL or missing references)
				//IL_1df0: Unknown result type (might be due to invalid IL or missing references)
				//IL_1df8: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ec6: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ecb: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ed3: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f33: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f38: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f40: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f9a: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f9f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1fa7: Unknown result type (might be due to invalid IL or missing references)
				//IL_208e: Unknown result type (might be due to invalid IL or missing references)
				//IL_2093: Unknown result type (might be due to invalid IL or missing references)
				//IL_209b: Unknown result type (might be due to invalid IL or missing references)
				//IL_20fd: Unknown result type (might be due to invalid IL or missing references)
				//IL_2102: Unknown result type (might be due to invalid IL or missing references)
				//IL_210a: Unknown result type (might be due to invalid IL or missing references)
				//IL_21c8: Unknown result type (might be due to invalid IL or missing references)
				//IL_21cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_21d5: Unknown result type (might be due to invalid IL or missing references)
				//IL_229f: Unknown result type (might be due to invalid IL or missing references)
				//IL_22a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_22ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_0111: Unknown result type (might be due to invalid IL or missing references)
				//IL_0116: Unknown result type (might be due to invalid IL or missing references)
				//IL_011a: Unknown result type (might be due to invalid IL or missing references)
				//IL_011f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0d9b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0da0: Unknown result type (might be due to invalid IL or missing references)
				//IL_0da4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0da9: Unknown result type (might be due to invalid IL or missing references)
				//IL_0efd: Unknown result type (might be due to invalid IL or missing references)
				//IL_0f29: Unknown result type (might be due to invalid IL or missing references)
				//IL_0f2e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0f32: Unknown result type (might be due to invalid IL or missing references)
				//IL_0f37: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a62: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a67: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a6b: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a70: Unknown result type (might be due to invalid IL or missing references)
				//IL_1dac: Unknown result type (might be due to invalid IL or missing references)
				//IL_1db1: Unknown result type (might be due to invalid IL or missing references)
				//IL_1db5: Unknown result type (might be due to invalid IL or missing references)
				//IL_1dba: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ef4: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ef9: Unknown result type (might be due to invalid IL or missing references)
				//IL_1efd: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f02: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f5b: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f60: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f64: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f69: Unknown result type (might be due to invalid IL or missing references)
				//IL_22fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_2301: Unknown result type (might be due to invalid IL or missing references)
				//IL_231a: Unknown result type (might be due to invalid IL or missing references)
				//IL_231f: Unknown result type (might be due to invalid IL or missing references)
				//IL_2339: Unknown result type (might be due to invalid IL or missing references)
				//IL_0134: Unknown result type (might be due to invalid IL or missing references)
				//IL_0136: Unknown result type (might be due to invalid IL or missing references)
				//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
				//IL_045a: Unknown result type (might be due to invalid IL or missing references)
				//IL_045f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0463: Unknown result type (might be due to invalid IL or missing references)
				//IL_0468: Unknown result type (might be due to invalid IL or missing references)
				//IL_0806: Unknown result type (might be due to invalid IL or missing references)
				//IL_0832: Unknown result type (might be due to invalid IL or missing references)
				//IL_0837: Unknown result type (might be due to invalid IL or missing references)
				//IL_083b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0840: Unknown result type (might be due to invalid IL or missing references)
				//IL_077e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0783: Unknown result type (might be due to invalid IL or missing references)
				//IL_0787: Unknown result type (might be due to invalid IL or missing references)
				//IL_078c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0960: Unknown result type (might be due to invalid IL or missing references)
				//IL_0965: Unknown result type (might be due to invalid IL or missing references)
				//IL_0969: Unknown result type (might be due to invalid IL or missing references)
				//IL_096e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0dbf: Unknown result type (might be due to invalid IL or missing references)
				//IL_0dc1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0f4d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0f4f: Unknown result type (might be due to invalid IL or missing references)
				//IL_10e9: Unknown result type (might be due to invalid IL or missing references)
				//IL_10ee: Unknown result type (might be due to invalid IL or missing references)
				//IL_10f2: Unknown result type (might be due to invalid IL or missing references)
				//IL_10f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_101c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1021: Unknown result type (might be due to invalid IL or missing references)
				//IL_1025: Unknown result type (might be due to invalid IL or missing references)
				//IL_102a: Unknown result type (might be due to invalid IL or missing references)
				//IL_141e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1417: Unknown result type (might be due to invalid IL or missing references)
				//IL_1511: Unknown result type (might be due to invalid IL or missing references)
				//IL_151c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1521: Unknown result type (might be due to invalid IL or missing references)
				//IL_1525: Unknown result type (might be due to invalid IL or missing references)
				//IL_152a: Unknown result type (might be due to invalid IL or missing references)
				//IL_2260: Unknown result type (might be due to invalid IL or missing references)
				//IL_2265: Unknown result type (might be due to invalid IL or missing references)
				//IL_2269: Unknown result type (might be due to invalid IL or missing references)
				//IL_226e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a86: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a88: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c68: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c6d: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c71: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c76: Unknown result type (might be due to invalid IL or missing references)
				//IL_1bd0: Unknown result type (might be due to invalid IL or missing references)
				//IL_1bd5: Unknown result type (might be due to invalid IL or missing references)
				//IL_1bd9: Unknown result type (might be due to invalid IL or missing references)
				//IL_1bde: Unknown result type (might be due to invalid IL or missing references)
				//IL_1dd0: Unknown result type (might be due to invalid IL or missing references)
				//IL_1dd2: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f18: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f1a: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f7f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f81: Unknown result type (might be due to invalid IL or missing references)
				//IL_20be: Unknown result type (might be due to invalid IL or missing references)
				//IL_20c3: Unknown result type (might be due to invalid IL or missing references)
				//IL_20c7: Unknown result type (might be due to invalid IL or missing references)
				//IL_20cc: Unknown result type (might be due to invalid IL or missing references)
				//IL_2397: Unknown result type (might be due to invalid IL or missing references)
				//IL_239c: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
				//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_047d: Unknown result type (might be due to invalid IL or missing references)
				//IL_047f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0855: Unknown result type (might be due to invalid IL or missing references)
				//IL_0857: Unknown result type (might be due to invalid IL or missing references)
				//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
				//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_0984: Unknown result type (might be due to invalid IL or missing references)
				//IL_0986: Unknown result type (might be due to invalid IL or missing references)
				//IL_110d: Unknown result type (might be due to invalid IL or missing references)
				//IL_110f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1040: Unknown result type (might be due to invalid IL or missing references)
				//IL_1042: Unknown result type (might be due to invalid IL or missing references)
				//IL_133a: Unknown result type (might be due to invalid IL or missing references)
				//IL_1271: Unknown result type (might be due to invalid IL or missing references)
				//IL_1276: Unknown result type (might be due to invalid IL or missing references)
				//IL_127a: Unknown result type (might be due to invalid IL or missing references)
				//IL_127f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1423: Unknown result type (might be due to invalid IL or missing references)
				//IL_1427: Unknown result type (might be due to invalid IL or missing references)
				//IL_142c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1540: Unknown result type (might be due to invalid IL or missing references)
				//IL_1542: Unknown result type (might be due to invalid IL or missing references)
				//IL_1608: Unknown result type (might be due to invalid IL or missing references)
				//IL_18a1: Unknown result type (might be due to invalid IL or missing references)
				//IL_1802: Unknown result type (might be due to invalid IL or missing references)
				//IL_1807: Unknown result type (might be due to invalid IL or missing references)
				//IL_180b: Unknown result type (might be due to invalid IL or missing references)
				//IL_1810: Unknown result type (might be due to invalid IL or missing references)
				//IL_2284: Unknown result type (might be due to invalid IL or missing references)
				//IL_2286: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c8c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c8e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1bf4: Unknown result type (might be due to invalid IL or missing references)
				//IL_1bf6: Unknown result type (might be due to invalid IL or missing references)
				//IL_20e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_20e4: Unknown result type (might be due to invalid IL or missing references)
				//IL_23f3: Unknown result type (might be due to invalid IL or missing references)
				//IL_23f8: Unknown result type (might be due to invalid IL or missing references)
				//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
				//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
				//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
				//IL_040a: Unknown result type (might be due to invalid IL or missing references)
				//IL_040c: Unknown result type (might be due to invalid IL or missing references)
				//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
				//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
				//IL_06bc: Expected Obj, but got Unknown
				//IL_1295: Unknown result type (might be due to invalid IL or missing references)
				//IL_1297: Unknown result type (might be due to invalid IL or missing references)
				//IL_1442: Unknown result type (might be due to invalid IL or missing references)
				//IL_1444: Unknown result type (might be due to invalid IL or missing references)
				//IL_1754: Unknown result type (might be due to invalid IL or missing references)
				//IL_1759: Unknown result type (might be due to invalid IL or missing references)
				//IL_175d: Unknown result type (might be due to invalid IL or missing references)
				//IL_1762: Unknown result type (might be due to invalid IL or missing references)
				//IL_1948: Unknown result type (might be due to invalid IL or missing references)
				//IL_194d: Unknown result type (might be due to invalid IL or missing references)
				//IL_1951: Unknown result type (might be due to invalid IL or missing references)
				//IL_1956: Unknown result type (might be due to invalid IL or missing references)
				//IL_1826: Unknown result type (might be due to invalid IL or missing references)
				//IL_1828: Unknown result type (might be due to invalid IL or missing references)
				//IL_0306: Unknown result type (might be due to invalid IL or missing references)
				//IL_0308: Unknown result type (might be due to invalid IL or missing references)
				//IL_070a: Unknown result type (might be due to invalid IL or missing references)
				//IL_070c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1358: Unknown result type (might be due to invalid IL or missing references)
				//IL_135d: Unknown result type (might be due to invalid IL or missing references)
				//IL_134f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1778: Unknown result type (might be due to invalid IL or missing references)
				//IL_177a: Unknown result type (might be due to invalid IL or missing references)
				//IL_19eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_19f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_19f4: Unknown result type (might be due to invalid IL or missing references)
				//IL_19f9: Unknown result type (might be due to invalid IL or missing references)
				//IL_196c: Unknown result type (might be due to invalid IL or missing references)
				//IL_196e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1362: Unknown result type (might be due to invalid IL or missing references)
				//IL_1366: Unknown result type (might be due to invalid IL or missing references)
				//IL_136b: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b3c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b41: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b45: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b4a: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a0f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a11: Unknown result type (might be due to invalid IL or missing references)
				//IL_023f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0244: Unknown result type (might be due to invalid IL or missing references)
				//IL_0248: Unknown result type (might be due to invalid IL or missing references)
				//IL_024d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0620: Unknown result type (might be due to invalid IL or missing references)
				//IL_0625: Unknown result type (might be due to invalid IL or missing references)
				//IL_0629: Unknown result type (might be due to invalid IL or missing references)
				//IL_062e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1381: Unknown result type (might be due to invalid IL or missing references)
				//IL_1383: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d39: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d3e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d42: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d47: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b60: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b62: Unknown result type (might be due to invalid IL or missing references)
				//IL_2521: Unknown result type (might be due to invalid IL or missing references)
				//IL_2518: Unknown result type (might be due to invalid IL or missing references)
				//IL_0262: Unknown result type (might be due to invalid IL or missing references)
				//IL_0264: Unknown result type (might be due to invalid IL or missing references)
				//IL_0643: Unknown result type (might be due to invalid IL or missing references)
				//IL_0645: Unknown result type (might be due to invalid IL or missing references)
				//IL_1e87: Unknown result type (might be due to invalid IL or missing references)
				//IL_1e8c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1e90: Unknown result type (might be due to invalid IL or missing references)
				//IL_1e95: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d5d: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d5f: Unknown result type (might be due to invalid IL or missing references)
				//IL_254e: Unknown result type (might be due to invalid IL or missing references)
				//IL_2553: Unknown result type (might be due to invalid IL or missing references)
				//IL_0bd4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0bd9: Unknown result type (might be due to invalid IL or missing references)
				//IL_0bdd: Unknown result type (might be due to invalid IL or missing references)
				//IL_0be2: Unknown result type (might be due to invalid IL or missing references)
				//IL_2189: Unknown result type (might be due to invalid IL or missing references)
				//IL_218e: Unknown result type (might be due to invalid IL or missing references)
				//IL_2192: Unknown result type (might be due to invalid IL or missing references)
				//IL_2197: Unknown result type (might be due to invalid IL or missing references)
				//IL_204f: Unknown result type (might be due to invalid IL or missing references)
				//IL_2054: Unknown result type (might be due to invalid IL or missing references)
				//IL_2058: Unknown result type (might be due to invalid IL or missing references)
				//IL_205d: Unknown result type (might be due to invalid IL or missing references)
				//IL_1eab: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ead: Unknown result type (might be due to invalid IL or missing references)
				//IL_0bf8: Unknown result type (might be due to invalid IL or missing references)
				//IL_0bfa: Unknown result type (might be due to invalid IL or missing references)
				//IL_21ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_21af: Unknown result type (might be due to invalid IL or missing references)
				//IL_2073: Unknown result type (might be due to invalid IL or missing references)
				//IL_2075: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass35_0 CS_0024_003C_003E8__locals133 = _003C_003E4__this;
				bool result;
				try
				{
					Awaiter val;
					Awaiter<bool> val2;
					Vector commonTempVector;
					Nullable bornLocation;
					UniTask val3;
					Nullable val4;
					_003C_003Ec__DisplayClass35_0 obj;
					LoadGroup loadGroup;
					int relativeProgress;
					bool flag;
					bool flag2;
					switch (num)
					{
					default:
						GameModeModel.Instance.OpenLoadingProfiler.Restart();
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.OpenLoadingStart;
						PerfSightController.Instance.StartPersistentOrDungeon();
						FKuroPerfSightHelper.BeginExtTag("Load");
						FKuroPerfSightHelper.BeginExtTag("Load.OpenLoading");
						LoadingController.Instance.SetProgress(0, null, 1, reset: true);
						WorldController.Instance.StartWorldOriginInLoadingMode("JoinScene");
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:OpenLoading Start");
						val2 = CS_0024_003C_003E8__locals133._003C_003E4__this.OpenLoading().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_016b;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016b;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0299;
					case 2:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_033d;
					case 3:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0441;
					case 4:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04b4;
					case 5:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_067a;
					case 6:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0741;
					case 7:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_07d8;
					case 8:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_088c;
					case 9:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_09bb;
					case 10:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0c2f;
					case 11:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0df6;
					case 12:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0f84;
					case 13:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1077;
					case 14:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1144;
					case 15:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_12cc;
					case 16:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_13b8;
					case 17:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1479;
					case 18:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1577;
					case 19:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_17af;
					case 20:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_185d;
					case 21:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_19a3;
					case 22:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1a46;
					case 23:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1abd;
					case 24:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1b97;
					case 25:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1c2b;
					case 26:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1cc3;
					case 27:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1d94;
					case 28:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1e07;
					case 29:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1ee2;
					case 30:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1f4f;
					case 31:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1fb6;
					case 32:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_20aa;
					case 33:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_2119;
					case 34:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_21e4;
					case 35:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_07d8:
						val2.GetResult();
						Log.Instance.Info((ELogModule)212, (ELogAuthor)51, "[无缝加载]等待进入目标场景(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_0800;
						IL_016b:
						val2.GetResult();
						BlackScreenController.Instance.RemoveBlackScreen("None", "LoginFinish");
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:OpenLoading End");
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.OpenLoadingEnd;
						FKuroPerfSightHelper.EndExtTag("Load.OpenLoading");
						GameModeModel.Instance.OpenLoadingProfiler.Stop();
						commonTempVector = MathUtils.Instance.CommonTempVector;
						bornLocation = CS_0024_003C_003E8__locals133.gameModeModel.BornLocation;
						commonTempVector.DeepCopy(bornLocation.HasValue ? Vector.op_Implicit(bornLocation.GetValueOrDefault()) : null);
						if (!TeleportMisc.BackToGameIfTargetPositionInvalid(MathUtils.Instance.CommonTempVector, "GameModeController.Load"))
						{
							if (!BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip())
							{
								if (ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
								{
									if (HotFixManager.LaunchSubPackageHttpData == null)
									{
										val3 = LoginController.Instance.GetSubPackageHttp();
										val = val3.GetAwaiter();
										if (!val.IsCompleted)
										{
											num = (_003C_003E1__state = 1);
											_003C_003Eu__2 = val;
											_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
											return;
										}
										goto IL_0299;
									}
									goto IL_02de;
								}
								goto IL_03b6;
							}
							goto IL_04d8;
						}
						result = false;
						goto end_IL_000e;
						IL_1a46:
						val.GetResult();
						val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.LoadingTeleport, "Loading");
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 23);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_1abd;
						IL_088c:
						val2.GetResult();
						if (CS_0024_003C_003E8__locals133.isSeamlessTravel)
						{
							SeamlessTravelController.Instance.PostLoadedLevel();
						}
						CreatureController.Instance.RegisterClientEntityStreamingStateChangedHandle();
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:OpenLevel End");
						UiManager.Instance.UnLockOpen();
						Log.Instance.Info((ELogModule)84, (ELogAuthor)10, "加载场景:恢复网络消息处理", default(ReadOnlySpan<(string, object)>));
						Net.Instance.ResumeAllNotifyCallback();
						LevelSequencePlayer.SetBanned(value: false);
						LguiEventSystemManager.Instance.RefreshCurrentInputModule();
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:加载地图(完成)", default(ReadOnlySpan<(string, object)>));
						LoadingController.Instance.SetProgress(30);
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.OpenLevelEnd;
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:等待AfterJoinSceneNotify(开始)", default(ReadOnlySpan<(string, object)>));
						val2 = CS_0024_003C_003E8__locals133.gameModeModel.AfterJoinSceneNotifyPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 9);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_09bb;
						IL_0800:
						ActorSystem.Instance.State = (EActorSystemState)1;
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:加载地图，BeginLoadMap完成", default(ReadOnlySpan<(string, object)>));
						val2 = CS_0024_003C_003E8__locals133.gameModeModel.OpenLevelPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 8);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_088c;
						IL_12cc:
						val2.GetResult();
						Log.Instance.Info((ELogModule)212, (ELogAuthor)51, "[无缝加载]等待地板消失(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_12f4;
						IL_1f4f:
						val.GetResult();
						val3 = LoadingController.Instance.GameModeCloseLoading();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 31);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_1fb6;
						IL_12f4:
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:加载编队(开始)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:LoadFormation Start");
						val4 = SceneTeamModel.Instance.LoadTeamPromise?.Promise;
						val3 = (val4.HasValue ? UniTask<bool>.op_Implicit(val4.GetValueOrDefault()) : UniTask.CompletedTask);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 16);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_13b8;
						IL_09bb:
						val2.GetResult();
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:等待AfterJoinSceneNotify(完成)", default(ReadOnlySpan<(string, object)>));
						FKuroPerfSightHelper.EndExtTag("Load.OpenLevel");
						CS_0024_003C_003E8__locals133.gameModeModel.OpenLevelProfiler.Stop();
						obj = CS_0024_003C_003E8__locals133;
						CS_0024_003C_003E8__locals133.gameModeModel.PreloadProfiler.Restart();
						FKuroPerfSightHelper.BeginExtTag("Load.Preload");
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.PreloadStart;
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:预加载(开始)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:Preload Start");
						loadGroup = new LoadGroup("Preload阶段");
						relativeProgress = 5;
						loadGroup.Add("应用MPC", () =>
						{
							Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:应用MPC(开始)", default(ReadOnlySpan<(string, object)>));
							CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:ApplyMaterialParameterCollection Start");
							CS_0024_003C_003E8__locals133.gameModeModel.PreloadApplyMaterialParameterCollectionProfiler.Restart();
							CS_0024_003C_003E8__locals133._003C_003E4__this.ApplyMaterialParameterCollection((IDictionary<int, int>)CS_0024_003C_003E8__locals133.sceneInformation.AreaMpc);
							return true;
						}, [AsyncStateMachine(typeof(_003C_003CLoad_003Eb__3_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0031: Unknown result type (might be due to invalid IL or missing references)
							_003C_003CLoad_003Eb__3_003Ed obj2 = default;
							obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
							obj2._003C_003E4__this = CS_0024_003C_003E8__locals133;
							obj2._003C_003E1__state = -1;
							obj2._003C_003Et__builder.Start<_003C_003CLoad_003Eb__3_003Ed>(ref obj2);
							return obj2._003C_003Et__builder.Task;
						}, (bool flag3) =>
						{
							if (flag3)
							{
								LoadingController.Instance.AddProgress((float)relativeProgress * 0.2f, 35);
							}
							obj.gameModeModel.PreloadApplyMaterialParameterCollectionProfiler.Stop();
							obj._003C_003E4__this.CreateStat("GameModeController.Load:ApplyMaterialParameterCollection End");
							Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:应用MPC(完成)", default(ReadOnlySpan<(string, object)>));
						});
						loadGroup.Add("预加载Common、Entity资源", () =>
						{
							Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:预加载公共资源、实体资源(开始)", default(ReadOnlySpan<(string, object)>));
							CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:CommonAndEntityAsset Start");
							CS_0024_003C_003E8__locals133.gameModeModel.PreloadCommonAndEntityProfiler.Restart();
							CS_0024_003C_003E8__locals133._003C_003E4__this.CheckPreload((bool _) =>
							{
								WorldModel.Instance.SetMapDone(value: true);
								GameModeModel.Instance.RemoveLoadMapHandle("GameModeController.Load");
								EventSystem.Instance.Emit(EEventName.AfterLoadMap);
							});
							return true;
						}, [AsyncStateMachine(typeof(_003C_003CLoad_003Eb__6_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0031: Unknown result type (might be due to invalid IL or missing references)
							_003C_003CLoad_003Eb__6_003Ed obj2 = default;
							obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
							obj2._003C_003E4__this = CS_0024_003C_003E8__locals133;
							obj2._003C_003E1__state = -1;
							obj2._003C_003Et__builder.Start<_003C_003CLoad_003Eb__6_003Ed>(ref obj2);
							return obj2._003C_003Et__builder.Task;
						}, (bool flag3) =>
						{
							if (flag3)
							{
								LoadingController.Instance.AddProgress((float)relativeProgress * 0.6f, 35);
							}
							obj.gameModeModel.PreloadCommonAndEntityProfiler.Stop();
							obj._003C_003E4__this.CreateStat("GameModeController.Load:CommonAndEntityAsset End");
							Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:预加载公共资源、实体资源(完成)", new ReadOnlySpan<(string, object)>(("结果", (object)flag3)));
						});
						loadGroup.Add("LoadBattleView", () =>
						{
							CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:PreloadBattleViewFromLoading Start");
							return true;
						}, [AsyncStateMachine(typeof(_003C_003Ec._003C_003CLoad_003Eb__35_9_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0029: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec._003C_003CLoad_003Eb__35_9_003Ed obj2 = default;
							obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
							obj2._003C_003E1__state = -1;
							obj2._003C_003Et__builder.Start<_003C_003Ec._003C_003CLoad_003Eb__35_9_003Ed>(ref obj2);
							return obj2._003C_003Et__builder.Task;
						}, (bool flag3) =>
						{
							if (flag3)
							{
								LoadingController.Instance.AddProgress((float)relativeProgress * 0.1f, 35);
							}
							obj._003C_003E4__this.CreateStat("GameModeController.Load:PreloadBattleViewFromLoading End");
						});
						loadGroup.Add("Controller Preload", () =>
						{
							CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:Controller Preload Start");
							CS_0024_003C_003E8__locals133.gameModeModel.PreloadControllerProfiler.Restart();
							return true;
						}, [AsyncStateMachine(typeof(_003C_003Ec._003C_003CLoad_003Eb__35_12_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0029: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec._003C_003CLoad_003Eb__35_12_003Ed obj2 = default;
							obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
							obj2._003C_003E1__state = -1;
							obj2._003C_003Et__builder.Start<_003C_003Ec._003C_003CLoad_003Eb__35_12_003Ed>(ref obj2);
							return obj2._003C_003Et__builder.Task;
						}, (bool flag3) =>
						{
							if (flag3)
							{
								LoadingController.Instance.AddProgress((float)relativeProgress * 0.1f, 35);
							}
							obj.gameModeModel.PreloadControllerProfiler.Stop();
							obj._003C_003E4__this.CreateStat("GameModeController.Load:Controller Preload End");
						});
						val2 = loadGroup.Run().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 10);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_0c2f;
						IL_1b97:
						val2.GetResult();
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:OpenBattleViewFromLoading Start");
						CS_0024_003C_003E8__locals133.gameModeModel.CloseLoadingPhaseOpenBattleViewProfiler.Restart();
						if (!SeamlessTravelModel.Instance.IsSeamlessTravel)
						{
							val2 = BattleUiControl.Instance.OpenBattleViewFromLoading().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 25);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_1c2b;
						}
						goto IL_1c33;
						IL_17af:
						val.GetResult();
						RoleAudioController.Instance.SetUpdateAudioDynamicTrace(force: true);
						if (!CS_0024_003C_003E8__locals133.gameModeModel.PlayTravelMp4)
						{
							CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:OpenBattleViewFromLoading Start");
							CS_0024_003C_003E8__locals133.gameModeModel.OpenBattleViewProfiler.Restart();
							if (!SeamlessTravelModel.Instance.IsSeamlessTravel)
							{
								val2 = BattleUiControl.Instance.OpenBattleViewFromLoading().GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 20);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
									return;
								}
								goto IL_185d;
							}
							goto IL_1865;
						}
						goto IL_1885;
						IL_0299:
						val.GetResult();
						HotFixManager.LaunchSubPackageHttpData = LoginController.Instance.GameSubPackageHttpData;
						ResourceDiffUpdaterManager.Instance.UpdatePlayerInfoFromHttpData(LoginController.Instance.GameSubPackageHttpData, LoginController.Instance.GameSubPackageHttpData?.UserId.ToString());
						goto IL_02de;
						IL_1fb6:
						val.GetResult();
						GameModeModel.Instance.PlayFlowPb = null;
						LoadingModel.Instance.SetIsLoading(isLoading: false);
						Log.Instance.Info((ELogModule)84, (ELogAuthor)75, "加载场景:关闭剧情过渡界面(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_2217;
						IL_21e4:
						val.GetResult();
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:CloseLoading End");
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:关闭Loading界面(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_2217;
						IL_2217:
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.CloseLoadingEnd;
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:通知服务端加载完成（开始）", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:SceneLoadingFinishRequest Start");
						val3 = CreatureController.Instance.SceneLoadingFinishRequest(CS_0024_003C_003E8__locals133.sceneInformation.SceneId);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 35);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						break;
						IL_02de:
						val3 = ResourceManagerController.Instance.InitSubPackageDownloader();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_033d;
						IL_185d:
						val2.GetResult();
						goto IL_1865;
						IL_033d:
						val.GetResult();
						if (!CS_0024_003C_003E8__locals133.gameModeModel.IsSameMapTraveling)
						{
							List<int> list = new List<int>();
							HashSet<int>.Enumerator enumerator = ResourceManagerModel.Instance.BlockNeedReOpenMap.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									int current = enumerator.Current;
									list.Add(current);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							SubPackageController.Instance.SceneBlockChangePush(list);
							ResourceManagerModel.Instance.BlockNeedReOpenMap.Clear();
						}
						goto IL_03b6;
						IL_13b8:
						val.GetResult();
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:LoadFormation End");
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:加载编队(完成)", default(ReadOnlySpan<(string, object)>));
						Log.Instance.Info((ELogModule)84, (ELogAuthor)17, "加载场景:等待场景战斗实体加载(开始)", default(ReadOnlySpan<(string, object)>));
						val2 = (BulletModel.Instance.WaitSceneBulletOwnerInit()?.Promise ?? UniTask.FromResult<bool>(true)).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 17);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_1479;
						IL_1865:
						CS_0024_003C_003E8__locals133.gameModeModel.OpenBattleViewProfiler.Stop();
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:OpenBattleViewFromLoading End");
						goto IL_1885;
						IL_03b6:
						if (VideoResUpdate.Instance.GetIsSeparateVideo())
						{
							Log.Instance.Info((ELogModule)107, (ELogAuthor)71, "加载场景:开始检查视频资源", default(ReadOnlySpan<(string, object)>));
							val2 = QuestResourceModel.Instance.CheckQuestData().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_0441;
						}
						goto IL_04d8;
						IL_1c2b:
						val2.GetResult();
						goto IL_1c33;
						IL_1c33:
						CS_0024_003C_003E8__locals133.gameModeModel.CloseLoadingPhaseOpenBattleViewProfiler.Stop();
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:OpenBattleViewFromLoading End");
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:CloseLoading Start");
						val3 = LoadingController.Instance.GameModeCloseLoading();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 26);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_1cc3;
						IL_0441:
						val2.GetResult();
						if (QuestResourceModel.Instance.NeedCheckQuestResource())
						{
							val3 = QuestResourceModel.Instance.CheckQuestResource();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_04b4;
						}
						goto IL_04bb;
						IL_2119:
						val.GetResult();
						goto IL_2120;
						IL_1885:
						if (!CS_0024_003C_003E8__locals133.isSeamlessTravel)
						{
							CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetArmLengthAndRotation(Rotator.ZeroRotator);
							CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetInitialCameraRotation();
						}
						LoadingController.Instance.SetProgress(90);
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.WorldDoneEnd;
						FKuroPerfSightHelper.EndExtTag("Load.WorldDone");
						CS_0024_003C_003E8__locals133.gameModeModel.WorldDoneProfiler.Stop();
						GameModeModel.Instance.CloseLoadingProfiler.Restart();
						FKuroPerfSightHelper.BeginExtTag("Load.CloseLoading");
						LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)8);
						WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.CloseLoadingStart;
						if (SeamlessTravelModel.Instance.IsSeamlessTravel)
						{
							val3 = SeamlessTravelController.Instance.EndSeamlessTravel();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 21);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_19a3;
						}
						if (GameModeModel.Instance.UseAsBlackScreen)
						{
							Log.Instance.Info((ELogModule)84, (ELogAuthor)46, "加载场景:关闭纯黑幕界面(开始)", default(ReadOnlySpan<(string, object)>));
							val3 = LoadingController.Instance.GameModeCloseLoading();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 22);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_1a46;
						}
						if (GameModeModel.Instance.PlayTravelMp4)
						{
							Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:等待CG结束(开始)", default(ReadOnlySpan<(string, object)>));
							val2 = GameModeModel.Instance.VideoStartPromise.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 24);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_1b97;
						}
						if (GameModeModel.Instance.UseShowCenterText)
						{
							Log.Instance.Info((ELogModule)84, (ELogAuthor)46, "加载场景:关闭黑幕白字界面(开始)", default(ReadOnlySpan<(string, object)>));
							val3 = LoadingController.Instance.GameModeCloseLoading();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 27);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_1d94;
						}
						if (GameModeModel.Instance.PlayFlowPb != null)
						{
							Log.Instance.Info((ELogModule)84, (ELogAuthor)75, "加载场景:关闭剧情过渡界面(开始)", default(ReadOnlySpan<(string, object)>));
							val2 = GameModeModel.Instance.PlayFlowEndPromise.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 29);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_1ee2;
						}
						if (GameModeModel.Instance.SpecialTransitionPb != null)
						{
							_003CisLoadingMode_003E5__2 = SpecialTransitionController.IsTeleportPbLoadingMode(GameModeModel.Instance.SpecialTransitionPb);
							Log.Instance.Info((ELogModule)84, (ELogAuthor)88, "加载场景:关闭特殊过渡界面(开始)", new ReadOnlySpan<(string, object)>(("isLoadingMode", (object)_003CisLoadingMode_003E5__2)));
							val3 = SpecialTransitionController.Instance.CloseSpecialTransitionLoading();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 32);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_20aa;
						}
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:关闭Loading界面(开始)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:CloseLoading Start");
						val3 = LoadingController.Instance.GameModeCloseLoading();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 34);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_21e4;
						IL_04b4:
						val.GetResult();
						goto IL_04bb;
						IL_04bb:
						Log.Instance.Info((ELogModule)107, (ELogAuthor)71, "加载场景:完成检查视频资源", default(ReadOnlySpan<(string, object)>));
						goto IL_04d8;
						IL_04d8:
						CS_0024_003C_003E8__locals133.gameModeModel.OpenLevelProfiler.Restart();
						FKuroPerfSightHelper.BeginExtTag("Load.OpenLevel");
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.OpenLevelStart;
						EventSystem.Instance.Emit(EEventName.BeforeLoadMap);
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:SetLoadModeInLoading Start");
						LoadModeManager.Instance.SetLoadModeByReason((ELoadMode)3, (ELoadModeReason)8);
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:SetLoadModeInLoading End");
						AActor.SetKuroNetMode((EKuroNetMode)1);
						Log.Instance.Info((ELogModule)84, (ELogAuthor)10, "加载场景:暂停网络消息处理并缓存", default(ReadOnlySpan<(string, object)>));
						Net.Instance.PauseAllNotifyCallback();
						UiManager.Instance.LockOpen();
						ALGUIManagerActor.ForceClearBatchDestroyUIBaseActors();
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:加载地图(开始)", default(ReadOnlySpan<(string, object)>));
						GameModeModel.Instance.AddLoadMapHandle("GameModeController.Load");
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:OpenLevel Start");
						flag = true;
						if (GameModeModel.Instance.IsSilentLogin)
						{
							if (GlobalData.IsRunWithEditorStartConfig())
							{
								WorldGlobal.OpenLevel(CS_0024_003C_003E8__locals133.mapConfig.MapPath);
								flag = false;
							}
							else
							{
								CS_0024_003C_003E8__locals133.gameModeModel.IsSilentLogin = false;
							}
						}
						if (flag)
						{
							if (CS_0024_003C_003E8__locals133.isSeamlessTravel)
							{
								SeamlessTravelController.Instance.PreOpenLevel();
							}
							WorldGlobal.OpenLevel(CS_0024_003C_003E8__locals133.mapConfig.MapPath);
							if (CS_0024_003C_003E8__locals133.isSeamlessTravel)
							{
								val2 = SeamlessTravelController.Instance.PostOpenLevel().GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 5);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
									return;
								}
								goto IL_067a;
							}
						}
						goto IL_0682;
						IL_1479:
						val2.GetResult();
						Log.Instance.Info((ELogModule)84, (ELogAuthor)17, "加载场景:等待场景战斗实体加载(完成)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals133.gameModeModel.CreateEntitiesProfiler.Stop();
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:CreateEntities End");
						LoadingController.Instance.SetProgress(80);
						FKuroPerfSightHelper.EndExtTag("Load.CreateEntity");
						FKuroPerfSightHelper.BeginExtTag("Load.CheckRenderAssets");
						CS_0024_003C_003E8__locals133.gameModeModel.WaitRenderAssetsProfiler.Restart();
						flag2 = true;
						if (flag2)
						{
							val2 = CS_0024_003C_003E8__locals133._003C_003E4__this.CheckRenderAssetsStreamingCompleted(CS_0024_003C_003E8__locals133.gameModeModel.BornLocation.Value, "加载场景:").GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 18);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_1577;
						}
						CS_0024_003C_003E8__locals133.gameModeModel.RenderAssetDone = true;
						Log.Instance.Info((ELogModule)83, (ELogAuthor)42, "加载场景:编辑器跳过等待Streaming阶段，加速进入场景。你可以在UGS勾选发布模式来恢复等待。", new ReadOnlySpan<(string, object)>(("DoWaitStreamingCompleted", (object)flag2)));
						goto IL_15b9;
						IL_1577:
						val2.GetResult();
						goto IL_15b9;
						IL_1cc3:
						val.GetResult();
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:CloseLoading End");
						CS_0024_003C_003E8__locals133._003C_003E4__this.SetTravelMp4(play: false);
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:等待CG结束(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_2217;
						IL_1e07:
						val.GetResult();
						GameModeModel.Instance.ShowCenterTextFlow = null;
						GameModeModel.Instance.UseShowCenterText = false;
						LoadingModel.Instance.SetIsLoading(isLoading: false);
						Log.Instance.Info((ELogModule)84, (ELogAuthor)46, "加载场景:关闭黑幕白字界面(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_2217;
						IL_19a3:
						val.GetResult();
						LoadingModel.Instance.SetIsLoading(isLoading: false);
						goto IL_2217;
						IL_15b9:
						CS_0024_003C_003E8__locals133.gameModeModel.WaitRenderAssetsProfiler.Stop();
						EventSystem.Instance.Emit(EEventName.FixBornLocation);
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:修正主控玩家地面位置(开始)", default(ReadOnlySpan<(string, object)>));
						if (CS_0024_003C_003E8__locals133.isSeamlessTravel)
						{
							SeamlessTravelController.Instance.SetCurrentEntityAction(CS_0024_003C_003E8__locals133.instanceDungeonConfig.Value);
							if (SeamlessTravelModel.Instance.UseKeepKite)
							{
								SeamlessTravelKeepKite? seamlessTravelKeepKite = SeamlessTravelModel.Instance.SeamlessTravelKeepKite;
								if (seamlessTravelKeepKite != null && seamlessTravelKeepKite.IsActive)
								{
									SeamlessTravelModel.Instance.SeamlessTravelKeepKite?.UpdateKeepKite();
								}
							}
						}
						else
						{
							CS_0024_003C_003E8__locals133._003C_003E4__this.FixBornLocation();
						}
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:修正主控玩家地面位置(完成)", default(ReadOnlySpan<(string, object)>));
						RoleTriggerController.Instance.UpdateTransform();
						CS_0024_003C_003E8__locals133.gameModeModel.AttachStreamingSourcesToActor(RoleTriggerController.Instance.GetMyRoleTriggerOrUndefined());
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.CreateEntityEnd;
						FKuroPerfSightHelper.EndExtTag("Load.CheckRenderAssets");
						CS_0024_003C_003E8__locals133.gameModeModel.WorldDoneProfiler.Restart();
						FKuroPerfSightHelper.BeginExtTag("Load.WorldDone");
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.WorldDoneStart;
						CS_0024_003C_003E8__locals133.gameModeModel.WorldDone = true;
						CreatureModel.Instance.SetIsLoadingScene(isLoading: false);
						InputController.Instance.SetMoveControlEnabled(bFront: true, bBack: true, bLeft: true, bRight: true);
						LevelEventLockInputState.Instance.Unlock();
						InputDistributeController.Instance.RefreshInputTag();
						GlobalData.BpEventManager.WorldDoneNotify.Broadcast();
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:派发WorldDone事件通知", default(ReadOnlySpan<(string, object)>));
						EventSystem.Instance.Emit(EEventName.WorldDone);
						val3 = CS_0024_003C_003E8__locals133._003C_003E4__this.ExecuteWorldDoneBlockers();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 19);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_17af;
						IL_0c2f:
						val2.GetResult();
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:Preload End");
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:预加载(完成)", default(ReadOnlySpan<(string, object)>));
						LoadingController.Instance.SetProgress(35);
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.PreloadEnd;
						FKuroPerfSightHelper.EndExtTag("Load.Preload");
						CS_0024_003C_003E8__locals133.gameModeModel.PreloadProfiler.Stop();
						CS_0024_003C_003E8__locals133.gameModeModel.LoadDataLayerAndSubLevelProfiler.Restart();
						FKuroPerfSightHelper.BeginExtTag("Load.SetDataLayerAndLoadSubLevel");
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.SetDataLayerAndLoadSubLevelStart;
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:检测加载DataLayer(开始)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:LoadDataLayer Start");
						CS_0024_003C_003E8__locals133.gameModeModel.LoadDataLayerProfiler.Restart();
						CS_0024_003C_003E8__locals133._003C_003E4__this.LoadDataLayers(CS_0024_003C_003E8__locals133.sceneInformation);
						CS_0024_003C_003E8__locals133.gameModeModel.LoadDataLayerProfiler.Stop();
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:LoadDataLayer End");
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:检测加载DataLayer(结束)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals133._003C_003E4__this.UpdateStreamingQualityLevel();
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:检测加载子关卡(开始)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:LoadSubLevel Start");
						CS_0024_003C_003E8__locals133.gameModeModel.LoadSubLevelProfiler.Start();
						val2 = SubLevelController.Instance.CheckLoadSubLevels(CS_0024_003C_003E8__locals133.sceneInformation).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 11);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_0df6;
						IL_0df6:
						val2.GetResult();
						CS_0024_003C_003E8__locals133.gameModeModel.LoadSubLevelProfiler.Stop();
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:LoadSubLevel End");
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:检测加载子关卡(结束)", default(ReadOnlySpan<(string, object)>));
						LoadingController.Instance.SetProgress(40);
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.SetDataLayerAndLoadSubLevelEnd;
						FKuroPerfSightHelper.EndExtTag("Load.SetDataLayerAndLoadSubLevel");
						CS_0024_003C_003E8__locals133.gameModeModel.LoadDataLayerAndSubLevelProfiler.Stop();
						CS_0024_003C_003E8__locals133.gameModeModel.CheckVoxelStreamingSourceProfiler.Restart();
						CS_0024_003C_003E8__locals133._003C_003E4__this.InitStreamingSources();
						ResourceManagerController.Instance.InitBlockDownloadState();
						CS_0024_003C_003E8__locals133.gameModeModel.StartIndependentStreaming();
						FKuroPerfSightHelper.BeginExtTag("Load.CheckVoxelStreaming");
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.CheckVoxelStreamingStart;
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:检测体素流送(开始)", default(ReadOnlySpan<(string, object)>));
						WorldController.Instance.ManuallyClearStreamingPool();
						CS_0024_003C_003E8__locals133._003C_003E4__this.AddOrRemoveRenderAssetsQueryViewInfo(CS_0024_003C_003E8__locals133.gameModeModel.BornLocation.Value, 42f);
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:CheckVoxelStreamingCompleted Start");
						val3 = CS_0024_003C_003E8__locals133._003C_003E4__this.CheckVoxelStreamingCompleted(10f, 50);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 12);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0f84;
						IL_1d94:
						val.GetResult();
						val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.LoadingTeleport);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 28);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_1e07;
						IL_067a:
						val2.GetResult();
						goto IL_0682;
						IL_0682:
						GameModeModel.Instance.ClearLoadMapControllerData();
						if (SeamlessTravelModel.Instance.IsSeamlessTravel)
						{
							TimerSystemInstance instance = TimerSystem.Instance;
							TTimerAction val5 = _003C_003Ec._003C_003E9__35_1;
							if (val5 == null)
							{
								TTimerAction val6 = (float _) =>
								{
									WorldController.Instance.ManuallyGarbageCollection(EGarbageCollectionReason.InLoading);
									WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
								};
								_003C_003Ec._003C_003E9__35_1 = val6;
								val5 = val6;
							}
							instance.Next(val5, (Stat)null, (string)null);
						}
						else
						{
							WorldController.Instance.ManuallyGarbageCollection(EGarbageCollectionReason.InLoading);
							WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
						}
						val2 = CS_0024_003C_003E8__locals133.gameModeModel.BeginLoadMapPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_0741;
						IL_20aa:
						val.GetResult();
						if (_003CisLoadingMode_003E5__2)
						{
							val3 = LoadingController.Instance.GameModeCloseLoading();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 33);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_2119;
						}
						goto IL_2120;
						IL_107e:
						CS_0024_003C_003E8__locals133._003C_003E4__this.RegisterDataLayerChange();
						CS_0024_003C_003E8__locals133.gameModeModel.CheckStreamingSourceProfiler.Restart();
						FKuroPerfSightHelper.BeginExtTag("Load.CheckStreaming");
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.CheckStreamingStart;
						Log.Instance.Info((ELogModule)84, (ELogAuthor)7, "加载场景:检测场景流送(开始)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:CheckStreamingCompleted Start");
						val3 = CS_0024_003C_003E8__locals133._003C_003E4__this.CheckStreamingCompleted(25f, 75);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 14);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_1144;
						IL_1077:
						val.GetResult();
						goto IL_107e;
						IL_1abd:
						val.GetResult();
						GameModeModel.Instance.UseAsBlackScreen = false;
						GameModeModel.Instance.BlackScreenColor = (EFadeInScreenShowType)1;
						LoadingModel.Instance.SetIsLoading(isLoading: false);
						Log.Instance.Info((ELogModule)84, (ELogAuthor)46, "加载场景:关闭纯黑幕界面(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_2217;
						IL_0f84:
						val.GetResult();
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:CheckVoxelStreamingCompleted End");
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:检测体素流送(完成)", default(ReadOnlySpan<(string, object)>));
						WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
						LoadingController.Instance.SetProgress(50);
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.CheckVoxelStreamingEnd;
						FKuroPerfSightHelper.EndExtTag("Load.CheckVoxelStreaming");
						CS_0024_003C_003E8__locals133.gameModeModel.CheckVoxelStreamingSourceProfiler.Stop();
						if (CS_0024_003C_003E8__locals133.gameModeModel.PreAwakeEntityDuringLoad)
						{
							CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:CreatePreAwakeEntity Start");
							val3 = CreatureController.Instance.PreAwakeEntitiesFromPending((EAddEntityType)0);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 13);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_1077;
						}
						goto IL_107e;
						IL_1ee2:
						val2.GetResult();
						val3 = TeleportTransitionHelper.WaitPlayFlowFadeOut(GameModeModel.Instance.PlayFlowPb);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 30);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_1f4f;
						IL_0741:
						val2.GetResult();
						if (CS_0024_003C_003E8__locals133.isSeamlessTravel)
						{
							Log.Instance.Info((ELogModule)212, (ELogAuthor)51, "[无缝加载]等待进入目标场景(开始)", default(ReadOnlySpan<(string, object)>));
							val2 = SeamlessTravelModel.Instance.EnterDestinationMapPromise.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 7);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_07d8;
						}
						goto IL_0800;
						IL_1144:
						val.GetResult();
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:CheckStreamingCompleted End");
						Log.Instance.Info((ELogModule)84, (ELogAuthor)7, "加载场景:检测场景流送(完成)", default(ReadOnlySpan<(string, object)>));
						WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
						WorldController.Instance.ManuallyResetStreamingPool();
						LoadingController.Instance.SetProgress(75);
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.CheckStreamingEnd;
						FKuroPerfSightHelper.EndExtTag("Load.CheckStreaming");
						CS_0024_003C_003E8__locals133.gameModeModel.StopIndependentStreaming();
						CS_0024_003C_003E8__locals133.gameModeModel.CheckStreamingSourceProfiler.Stop();
						CS_0024_003C_003E8__locals133.gameModeModel.CreateEntitiesProfiler.Restart();
						FKuroPerfSightHelper.BeginExtTag("Load.CreateEntity");
						CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.CreateEntityStart;
						CameraController.Instance.ReturnLockOnCameraMode(0f, (EViewTargetBlendFunction)0);
						CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:CreateEntities Start");
						CreatureController.Instance.CreateEntityFromPending((EAddEntityType)0);
						if (CS_0024_003C_003E8__locals133.isSeamlessTravel && SeamlessTravelModel.Instance.UseTreadmill)
						{
							Log.Instance.Info((ELogModule)212, (ELogAuthor)51, "[无缝加载]等待地板消失(开始)", default(ReadOnlySpan<(string, object)>));
							val2 = SeamlessTravelModel.Instance.TransitionFloorUnloadedPromise.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 15);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_12cc;
						}
						goto IL_12f4;
						IL_2120:
						LoadingModel.Instance.SetIsLoading(isLoading: false);
						GameModeModel.Instance.SpecialTransitionPb = null;
						Log.Instance.Info((ELogModule)84, (ELogAuthor)88, "加载场景:关闭特殊过渡界面(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_2217;
					}
					val.GetResult();
					CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load:SceneLoadingFinishRequest End");
					Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:通知服务端加载完成（完成）", default(ReadOnlySpan<(string, object)>));
					InstanceDungeon value = GameModeModel.Instance.InstanceDungeon.Value;
					int mapConfigId = value.MapConfigId;
					value = GameModeModel.Instance.InstanceDungeon.Value;
					int id = value.Id;
					Vector inputP = Vector.Create((IVector)(object)CS_0024_003C_003E8__locals133.gameModeModel.BornLocation.Value);
					if (!UnopenedAreaController.Instance.OnCheckUnopenedArea(inputP, mapConfigId, id))
					{
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:检测到处于未开放区域，请求传送", default(ReadOnlySpan<(string, object)>));
						UnOpenedAreaPullbackRequest val7 = UnOpenedAreaPullbackRequest.Create();
						Net.Instance.Call((ERequestMessageId)29247, (IMessage)(object)val7, (Action<IMessage, CallbackStatus>)null, 0);
					}
					AkiMapSource mapConfig = GameModeModel.Instance.MapConfig;
					if (mapConfig.IgnoreWorldOrigin != 0)
					{
						WorldController.Instance.SetEnableWorldOrigin(enableWorldOrigin: true);
						WorldController.Instance.EndWorldOriginInLoadingMode("JoinScene", in FVectorDouble.ZeroVector);
						WorldController.Instance.SetEnableWorldOrigin(enableWorldOrigin: false);
					}
					else
					{
						WorldController.Instance.SetEnableWorldOrigin(enableWorldOrigin: true);
						WorldController.Instance.EndWorldOriginInLoadingMode("JoinScene", GameModeModel.Instance.RoleLocation.ToUeVector(false));
					}
					PerfSightController.Instance.MarkLevelLoadCompleted();
					BlackScreenFadeController.Instance.NeedGuarantee = true;
					CS_0024_003C_003E8__locals133.gameModeModel.WorldDoneAndLoadingClosed = true;
					CS_0024_003C_003E8__locals133.gameModeModel.LoadingPhase = ELoadingPhase.Finished;
					EventSystem.Instance.Emit(EEventName.WorldDoneAndCloseLoading);
					EventSystem.Instance.Emit(EEventName.RestartHangingPreloadTask);
					CS_0024_003C_003E8__locals133.gameModeModel.ResetPromise();
					CS_0024_003C_003E8__locals133._003C_003E4__this.CreateStat("GameModeController.Load: End");
					Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:加载完成", default(ReadOnlySpan<(string, object)>));
					string s_device_type = "Unknown";
					FBasicInfo basicInfo = KuroSdkModel.Instance.GetBasicInfo();
					if ((UnrealScriptStructProxy)(object)basicInfo != (UnrealScriptStructProxy)null)
					{
						s_device_type = basicInfo.ModelName;
					}
					if (CloudGameManagerLauncher.Instance.IsPreLaunch)
					{
						Log.Instance.Info((ELogModule)84, (ELogAuthor)16, "CloudGame 进入游戏", default(ReadOnlySpan<(string, object)>));
						UKuroCloudGameWrapper.SendDataToPipeBinary("HotPatchEnterGame");
					}
					GameModeModel.Instance.CloseLoadingProfiler.Stop();
					GameModeModel.Instance.LoadWorldProfiler.Stop();
					CS_0024_003C_003E8__locals133._003C_003E4__this.PrintLoadDetail(CS_0024_003C_003E8__locals133.gameModeModel.BornLocation ?? new FVectorDouble());
					PlayerCommonLogData1 playerCommonLogData = new PlayerCommonLogData1
					{
						event_id = "3"
					};
					value = GameModeModel.Instance.InstanceDungeon.Value;
					playerCommonLogData.i_inst_id = value.Id.ToString();
					playerCommonLogData.i_cost_time = GameModeModel.Instance.LoadWorldProfiler.Time.ToString();
					playerCommonLogData.s_device_type = s_device_type;
					LogReportController.Instance.LogReport(playerCommonLogData);
					FKuroPerfSightHelper.EndExtTag("Load.CloseLoading");
					FKuroPerfSightHelper.EndExtTag("Load");
					GameModeModel.Instance.ForceClientTravel = false;
					result = true;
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
		private struct _003C_003CLoad_003Eb__3_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass35_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0021: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass35_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = obj.gameModeModel.ApplyMaterialParameterCollectionPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__3_003Ed>(ref val, ref this);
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
		private struct _003C_003CLoad_003Eb__6_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass35_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0021: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass35_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = obj.gameModeModel.PreloadPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__6_003Ed>(ref val, ref this);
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

		public GameModeModel gameModeModel;

		public GameModeController _003C_003E4__this;

		public AkiMapSource mapConfig;

		public bool isSeamlessTravel;

		public SceneInformation sceneInformation;

		public Nullable instanceDungeonConfig;

		public Func<bool> _003C_003E9__2;

		public Func<UniTask<bool>> _003C_003E9__3;

		public Func<bool> _003C_003E9__5;

		public Func<UniTask<bool>> _003C_003E9__6;

		public Func<bool> _003C_003E9__8;

		public Func<bool> _003C_003E9__11;

		[AsyncStateMachine(typeof(_003C_003CLoad_003Eb__0_003Ed))]
		internal UniTask<bool> _003CLoad_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CLoad_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CLoad_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		internal bool _003CLoad_003Eb__2()
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:应用MPC(开始)", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.CreateStat("GameModeController.Load:ApplyMaterialParameterCollection Start");
			gameModeModel.PreloadApplyMaterialParameterCollectionProfiler.Restart();
			_003C_003E4__this.ApplyMaterialParameterCollection((IDictionary<int, int>)sceneInformation.AreaMpc);
			return true;
		}

		[AsyncStateMachine(typeof(_003C_003CLoad_003Eb__3_003Ed))]
		internal UniTask<bool> _003CLoad_003Eb__3()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CLoad_003Eb__3_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CLoad_003Eb__3_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		internal bool _003CLoad_003Eb__5()
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:预加载公共资源、实体资源(开始)", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.CreateStat("GameModeController.Load:CommonAndEntityAsset Start");
			gameModeModel.PreloadCommonAndEntityProfiler.Restart();
			_003C_003E4__this.CheckPreload((bool _) =>
			{
				WorldModel.Instance.SetMapDone(value: true);
				GameModeModel.Instance.RemoveLoadMapHandle("GameModeController.Load");
				EventSystem.Instance.Emit(EEventName.AfterLoadMap);
			});
			return true;
		}

		[AsyncStateMachine(typeof(_003C_003CLoad_003Eb__6_003Ed))]
		internal UniTask<bool> _003CLoad_003Eb__6()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CLoad_003Eb__6_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CLoad_003Eb__6_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		internal bool _003CLoad_003Eb__8()
		{
			_003C_003E4__this.CreateStat("GameModeController.Load:PreloadBattleViewFromLoading Start");
			return true;
		}

		internal bool _003CLoad_003Eb__11()
		{
			_003C_003E4__this.CreateStat("GameModeController.Load:Controller Preload Start");
			gameModeModel.PreloadControllerProfiler.Restart();
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass37_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CChange_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass37_0 _003C_003E4__this;

			private LogProfiler _003CchangeModeProfiler_003E5__2;

			private LogProfiler _003CopenLoadingProfiler_003E5__3;

			private LogProfiler _003CcloseLoadingProfiler_003E5__4;

			private Awaiter _003C_003Eu__1;

			private Awaiter<bool> _003C_003Eu__2;

			private Awaiter<IMessage> _003C_003Eu__3;

			private Awaiter<(int winArgumentIndex, bool result)> _003C_003Eu__4;

			private void MoveNext()
			{
				//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
				//IL_0100: Unknown result type (might be due to invalid IL or missing references)
				//IL_0108: Unknown result type (might be due to invalid IL or missing references)
				//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
				//IL_01af: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
				//IL_0256: Unknown result type (might be due to invalid IL or missing references)
				//IL_025b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0263: Unknown result type (might be due to invalid IL or missing references)
				//IL_0366: Unknown result type (might be due to invalid IL or missing references)
				//IL_036b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0373: Unknown result type (might be due to invalid IL or missing references)
				//IL_048e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0493: Unknown result type (might be due to invalid IL or missing references)
				//IL_049b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0553: Unknown result type (might be due to invalid IL or missing references)
				//IL_0558: Unknown result type (might be due to invalid IL or missing references)
				//IL_0560: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Expected Obj, but got Unknown
				//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
				//IL_016c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0171: Unknown result type (might be due to invalid IL or missing references)
				//IL_0175: Unknown result type (might be due to invalid IL or missing references)
				//IL_017a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0218: Unknown result type (might be due to invalid IL or missing references)
				//IL_021d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0221: Unknown result type (might be due to invalid IL or missing references)
				//IL_0226: Unknown result type (might be due to invalid IL or missing references)
				//IL_0279: Unknown result type (might be due to invalid IL or missing references)
				//IL_0280: Expected Obj, but got Unknown
				//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_018f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0191: Unknown result type (might be due to invalid IL or missing references)
				//IL_023b: Unknown result type (might be due to invalid IL or missing references)
				//IL_023d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0286: Unknown result type (might be due to invalid IL or missing references)
				//IL_0515: Unknown result type (might be due to invalid IL or missing references)
				//IL_051a: Unknown result type (might be due to invalid IL or missing references)
				//IL_051e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0523: Unknown result type (might be due to invalid IL or missing references)
				//IL_0307: Unknown result type (might be due to invalid IL or missing references)
				//IL_030c: Unknown result type (might be due to invalid IL or missing references)
				//IL_031e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0323: Unknown result type (might be due to invalid IL or missing references)
				//IL_0328: Unknown result type (might be due to invalid IL or missing references)
				//IL_032d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0331: Unknown result type (might be due to invalid IL or missing references)
				//IL_0336: Unknown result type (might be due to invalid IL or missing references)
				//IL_0294: Unknown result type (might be due to invalid IL or missing references)
				//IL_0538: Unknown result type (might be due to invalid IL or missing references)
				//IL_053a: Unknown result type (might be due to invalid IL or missing references)
				//IL_034b: Unknown result type (might be due to invalid IL or missing references)
				//IL_034d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0401: Unknown result type (might be due to invalid IL or missing references)
				//IL_0450: Unknown result type (might be due to invalid IL or missing references)
				//IL_0455: Unknown result type (might be due to invalid IL or missing references)
				//IL_0459: Unknown result type (might be due to invalid IL or missing references)
				//IL_045e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0473: Unknown result type (might be due to invalid IL or missing references)
				//IL_0475: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass37_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					UniTask val5;
					Awaiter val;
					Awaiter<bool> val4;
					Awaiter<IMessage> val3;
					Awaiter<(int, bool)> val2;
					SceneModeChangeFinishRequest val6;
					SceneModeChangeFinishResponse val7;
					switch (num)
					{
					default:
						_003CchangeModeProfiler_003E5__2 = new LogProfiler("改变场景模式", false);
						_003CopenLoadingProfiler_003E5__3 = _003CchangeModeProfiler_003E5__2.CreateChild("打开Loading界面", false);
						_003CcloseLoadingProfiler_003E5__4 = _003CchangeModeProfiler_003E5__2.CreateChild("关闭Loading界面", false);
						_003CchangeModeProfiler_003E5__2.Start();
						LoadingController.Instance.SetProgress(0, null, 1, reset: true);
						obj._003C_003E4__this.PreventEntityFalling();
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "改变场景模式:打开Loading界面(开始)", default(ReadOnlySpan<(string, object)>));
						_003CopenLoadingProfiler_003E5__3.Restart();
						val5 = LoadingController.Instance.GameModeOpenLoading();
						val = val5.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CChange_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0117;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0117;
					case 1:
						val4 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01c6;
					case 2:
						val3 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0272;
					case 3:
						val2 = _003C_003Eu__4;
						_003C_003Eu__4 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0382;
					case 4:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04aa;
					case 5:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_03a7:
						if (obj.gameModeModel.UseWorldPartition)
						{
							AActor? streamingSource = obj.gameModeModel.StreamingSource;
							if (streamingSource != null && ((UnrealObject)streamingSource).IsValid())
							{
								Log instance = Log.Instance;
								AActor? streamingSource2 = obj.gameModeModel.StreamingSource;
								instance.Info((ELogModule)84, (ELogAuthor)71, "改变场景模式:检测场景流送(开始)", new ReadOnlySpan<(string, object)>(("流送源Pos", (object)((streamingSource2 != null) ? new Nullable(streamingSource2.D_K2_GetActorLocation()) : ((Nullable)null)))));
								obj._003C_003E4__this.CreateStat("GameModeController.Change:CheckStreaming Start");
								val5 = obj._003C_003E4__this.CheckWorldPartitionStreamingCompleted(obj.gameModeModel.ChangeSceneModeVoxelPromise, obj.gameModeModel.ChangeSceneModeStreamingPromise);
								val = val5.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 4);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CChange_003Eb__0_003Ed>(ref val, ref this);
									return;
								}
								goto IL_04aa;
							}
						}
						goto IL_04de;
						IL_0117:
						val.GetResult();
						_003CopenLoadingProfiler_003E5__3.Stop();
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "改变场景模式:打开Loading界面(完成)", default(ReadOnlySpan<(string, object)>));
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "改变场景模式:打开ChangeSceneModeEndNotify协议(开始)", default(ReadOnlySpan<(string, object)>));
						val4 = obj.gameModeModel.ChangeSceneModeEndNotifyPromise.Promise.GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CChange_003Eb__0_003Ed>(ref val4, ref this);
							return;
						}
						goto IL_01c6;
						IL_04de:
						obj._003C_003E4__this.EnableEntityFalling();
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "改变场景模式:关闭Loading界面(开始)", default(ReadOnlySpan<(string, object)>));
						_003CcloseLoadingProfiler_003E5__4.Start();
						val5 = LoadingController.Instance.GameModeCloseLoading();
						val = val5.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CChange_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						break;
						IL_01c6:
						val4.GetResult();
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "改变场景模式:打开ChangeSceneModeEndNotify协议(完成)", default(ReadOnlySpan<(string, object)>));
						Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "改变场景模式:请求服务器SceneModeChangeFinishRequest(开始)", default(ReadOnlySpan<(string, object)>));
						val6 = SceneModeChangeFinishRequest.Create();
						val3 = Net.Instance.CallAsync((ERequestMessageId)15487, (IMessage)(object)val6, 0).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003C_003CChange_003Eb__0_003Ed>(ref val3, ref this);
							return;
						}
						goto IL_0272;
						IL_04aa:
						val.GetResult();
						obj._003C_003E4__this.CreateStat("GameModeController.Change:CheckStreaming End");
						Log.Instance.Info((ELogModule)84, (ELogAuthor)71, "改变场景模式:检测场景流送(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_04de;
						IL_0272:
						val7 = (SceneModeChangeFinishResponse)val3.GetResult();
						if (val7 == null || (int)val7.ErrorCode == 0)
						{
							Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "改变场景模式:请求服务器SceneModeChangeFinishRequest(完成)", default(ReadOnlySpan<(string, object)>));
							if (SceneTeamModel.Instance.LoadTeamPromise != null)
							{
								Log.Instance.Info((ELogModule)84, (ELogAuthor)71, "改变场景模式:等待加载编队(开始)", default(ReadOnlySpan<(string, object)>));
								val2 = UniTask.WhenAny<bool>(new UniTask<bool>[2]
								{
									SceneTeamModel.Instance.LoadTeamPromise.Promise,
									obj.gameModeModel.ChangeSceneModePromise.Promise
								}).GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__4 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, bool)>, _003C_003CChange_003Eb__0_003Ed>(ref val2, ref this);
									return;
								}
								goto IL_0382;
							}
							goto IL_03a7;
						}
						ErrorCodeController.Instance.OpenErrorCodeTipView(val7.ErrorCode, 22755);
						result = false;
						goto end_IL_000e;
						IL_0382:
						val2.GetResult();
						Log.Instance.Info((ELogModule)84, (ELogAuthor)71, "改变场景模式:等待加载编队(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_03a7;
					}
					val.GetResult();
					_003CcloseLoadingProfiler_003E5__4.Stop();
					Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "改变场景模式:关闭Loading界面(完成)", default(ReadOnlySpan<(string, object)>));
					obj.gameModeModel.ResetChangeModePromise();
					obj.gameModeModel.ChangeModeState = false;
					_003CchangeModeProfiler_003E5__2.Stop();
					EventSystem.Instance.Emit(EEventName.ChangeModeFinish);
					Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "改变场景模式:完成", default(ReadOnlySpan<(string, object)>));
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("MapPath", GameModeModel.Instance.MapPath);
					buffer[1] = ("耗时", ((object)_003CchangeModeProfiler_003E5__2).ToString());
					instance2.Info((ELogModule)83, (ELogAuthor)3, "改变场景模式", (ReadOnlySpan<(string, object)>)buffer);
					result = true;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003CchangeModeProfiler_003E5__2 = null;
					_003CopenLoadingProfiler_003E5__3 = null;
					_003CcloseLoadingProfiler_003E5__4 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003CchangeModeProfiler_003E5__2 = null;
				_003CopenLoadingProfiler_003E5__3 = null;
				_003CcloseLoadingProfiler_003E5__4 = null;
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

		public GameModeController _003C_003E4__this;

		public GameModeModel gameModeModel;

		[AsyncStateMachine(typeof(_003C_003CChange_003Eb__0_003Ed))]
		internal UniTask<bool> _003CChange_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CChange_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CChange_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass47_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CCreateSwitchDataLayerTask_003Eb__3_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass47_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass47_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj.runner();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CCreateSwitchDataLayerTask_003Eb__3_003Ed>(ref val2, ref this);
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
					result = true;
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

		public GameModeController _003C_003E4__this;

		public IList<string> unloadDataLayers;

		public IList<string> activateDataLayers;

		public Action<bool> callback;

		public string sequencePath;

		public string sequenceMarkBeforeModifyMaterial;

		public string materialDataForLoadedLayers;

		public string materialDataForUnloadLayers;

		public Func<UniTask> runner;

		internal UniTask _003CCreateSwitchDataLayerTask_003Eb__0()
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			return _003C_003E4__this.RunMaterialSwitchTask(unloadDataLayers, activateDataLayers, callback, sequencePath, sequenceMarkBeforeModifyMaterial, materialDataForLoadedLayers, materialDataForUnloadLayers);
		}

		internal UniTask _003CCreateSwitchDataLayerTask_003Eb__1()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			return _003C_003E4__this.RunLevelSeqSwitchTask(unloadDataLayers, activateDataLayers, sequencePath, callback);
		}

		internal UniTask _003CCreateSwitchDataLayerTask_003Eb__2()
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			return _003C_003E4__this.RunNormalSwitchTask(unloadDataLayers, activateDataLayers, callback);
		}

		[AsyncStateMachine(typeof(_003C_003CCreateSwitchDataLayerTask_003Eb__3_003Ed))]
		internal UniTask<bool> _003CCreateSwitchDataLayerTask_003Eb__3()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CCreateSwitchDataLayerTask_003Eb__3_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CCreateSwitchDataLayerTask_003Eb__3_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass53_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CNormalSwitchDataLayerInternal_003Eb__2_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass53_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
				//IL_0091: Unknown result type (might be due to invalid IL or missing references)
				//IL_0096: Unknown result type (might be due to invalid IL or missing references)
				//IL_009a: Unknown result type (might be due to invalid IL or missing references)
				//IL_009f: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass53_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						Log.Instance.Info((ELogModule)84, (ELogAuthor)30, "切换DataLayer:检测场景流送(开始)", default(ReadOnlySpan<(string, object)>));
						obj._003C_003E4__this.CreateStat("GameModeController.SwitchDataLayer:CheckStreaming Start");
						if (obj.actorComponent == null)
						{
							goto IL_00f2;
						}
						_003C_003Ec__DisplayClass53_0 obj2 = obj;
						Vector startLocation = obj.actorComponent.ActorLocationProxy;
						UniTask val = obj._003C_003E4__this.CheckWorldPartitionStreamingCompleted(obj.switchCtx.DataLayerChangeVoxelPromise, obj.switchCtx.DataLayerChangeStreamingPromise, () =>
						{
							obj2.actorComponent.ActorLocationProxy.Subtraction(startLocation, obj2._003C_003E4__this.TmpLocation);
							bool flag = obj2.switchCtx.DataLayerSwitchAborted || obj2._003C_003E4__this.TmpLocation.SizeSquared() > 10000.0;
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer = default;
							buffer[0] = ("提前结束", flag);
							buffer[1] = ("距离变动", obj2._003C_003E4__this.TmpLocation.Size());
							buffer[2] = ("强制打断", obj2.switchCtx.DataLayerSwitchAborted);
							instance.Info((ELogModule)83, (ELogAuthor)80, "切换DataLayer:检测场景流送是否提前结束", (ReadOnlySpan<(string, object)>)buffer);
							return flag;
						});
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CNormalSwitchDataLayerInternal_003Eb__2_003Ed>(ref val2, ref this);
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
					goto IL_00f2;
					IL_00f2:
					obj._003C_003E4__this.CreateStat("GameModeController.SwitchDataLayer:CheckStreaming End");
					Log.Instance.Info((ELogModule)84, (ELogAuthor)30, "切换DataLayer:检测场景流送(完成)", default(ReadOnlySpan<(string, object)>));
					obj.cleanupLoadScaffold();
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
		private struct _003C_003CNormalSwitchDataLayerInternal_003Eb__4_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass53_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_006f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0085: Unknown result type (might be due to invalid IL or missing references)
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_008e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0093: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass53_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00dc;
					}
					_003C_003Ec__DisplayClass53_0 obj2 = obj;
					Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:步骤-等待渲染资源流送完成", default(ReadOnlySpan<(string, object)>));
					if (obj.bWaitingRenderAssetDone && obj.actorComponent != null)
					{
						Vector startLocation = obj.actorComponent.ActorLocationProxy;
						val = obj._003C_003E4__this.CheckRenderAssetsStreamingCompleted(obj.actorComponent.ActorLocation, "切换DataLayer", () =>
						{
							obj2.actorComponent.ActorLocationProxy.Subtraction(startLocation, obj2._003C_003E4__this.TmpLocation);
							bool flag = obj2.switchCtx.DataLayerSwitchAborted || obj2._003C_003E4__this.TmpLocation.SizeSquared() > 10000.0;
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer = default;
							buffer[0] = ("提前结束", flag);
							buffer[1] = ("距离变动", obj2._003C_003E4__this.TmpLocation.Size());
							buffer[2] = ("强制打断", obj2.switchCtx.DataLayerSwitchAborted);
							instance.Info((ELogModule)83, (ELogAuthor)80, "切换DataLayer:检测渲染资源流送是否提前结束", (ReadOnlySpan<(string, object)>)buffer);
							return flag;
						}).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CNormalSwitchDataLayerInternal_003Eb__4_003Ed>(ref val, ref this);
							return;
						}
						goto IL_00dc;
					}
					goto end_IL_000e;
					IL_00dc:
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

		public bool loadScaffoldCleaned;

		public bool bEnterLoadingMode;

		public IList<string> unloadDataLayers;

		public IList<string> activateDataLayers;

		public GameModeController _003C_003E4__this;

		public bool bWaitingRenderAssetDone;

		public GameModeModel gameModeModel;

		public CharacterActorComponent actorComponent;

		public DataLayerSwitchContext switchCtx;

		public Action cleanupLoadScaffold;

		internal void _003CNormalSwitchDataLayerInternal_003Eb__0()
		{
			if (!loadScaffoldCleaned)
			{
				loadScaffoldCleaned = true;
				Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:清理切换脚手架(LoadMode/LoadMapHandle)", default(ReadOnlySpan<(string, object)>));
				if (bEnterLoadingMode)
				{
					LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)9);
				}
				GameModeModel.Instance.RemoveLoadMapHandle("SwitchDataLayerInternal");
			}
		}

		internal UniTask _003CNormalSwitchDataLayerInternal_003Eb__1(SequenceContext _)
		{
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			IList<string> list = unloadDataLayers;
			if (list == null || list.Count <= 0)
			{
				IList<string> list2 = activateDataLayers;
				if (list2 == null || list2.Count <= 0)
				{
					goto IL_0051;
				}
			}
			EventSystem.Instance.Emit<ELevelEnvChangeType, Nullable, float?>(EEventName.OnLevelEnvChange, ELevelEnvChangeType.DataLayer, null, null);
			goto IL_0051;
			IL_0051:
			IList<string> list3 = unloadDataLayers;
			if (list3 != null && list3.Count > 0)
			{
				Log.Instance.Info((ELogModule)84, (ELogAuthor)30, "切换DataLayer:卸载DataLayer(开始)", default(ReadOnlySpan<(string, object)>));
				for (int i = 0; i < unloadDataLayers.Count; i++)
				{
					string dataLayerPath = unloadDataLayers[i];
					_003C_003E4__this.UnloadDataLayer(dataLayerPath);
				}
				Log.Instance.Info((ELogModule)84, (ELogAuthor)30, "切换DataLayer:卸载DataLayer(完成)", default(ReadOnlySpan<(string, object)>));
			}
			IList<string> list4 = activateDataLayers;
			if (list4 != null && list4.Count > 0)
			{
				Log.Instance.Info((ELogModule)84, (ELogAuthor)30, "切换DataLayer:加载DataLayer(开始)", default(ReadOnlySpan<(string, object)>));
				for (int j = 0; j < activateDataLayers.Count; j++)
				{
					string dataLayerPath2 = activateDataLayers[j];
					_003C_003E4__this.ActivateDataLayer(dataLayerPath2);
				}
				Log.Instance.Info((ELogModule)84, (ELogAuthor)30, "切换DataLayer:加载DataLayer(完成)", default(ReadOnlySpan<(string, object)>));
			}
			if (bWaitingRenderAssetDone)
			{
				gameModeModel.RenderAssetDone = false;
			}
			return UniTask.CompletedTask;
		}

		[AsyncStateMachine(typeof(_003C_003CNormalSwitchDataLayerInternal_003Eb__2_003Ed))]
		internal UniTask _003CNormalSwitchDataLayerInternal_003Eb__2(SequenceContext _)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CNormalSwitchDataLayerInternal_003Eb__2_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CNormalSwitchDataLayerInternal_003Eb__2_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CNormalSwitchDataLayerInternal_003Eb__4_003Ed))]
		internal UniTask _003CNormalSwitchDataLayerInternal_003Eb__4(SequenceContext _)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CNormalSwitchDataLayerInternal_003Eb__4_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CNormalSwitchDataLayerInternal_003Eb__4_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		internal UniTask _003CNormalSwitchDataLayerInternal_003Eb__5(SequenceContext _)
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (bWaitingRenderAssetDone && actorComponent != null)
			{
				EventSystem.Instance.Emit(EEventName.FixBornLocation);
			}
			switchCtx.ClearDataLayerStreamingData();
			Log.Instance.Info((ELogModule)84, (ELogAuthor)30, "切换DataLayer:(完成)", default(ReadOnlySpan<(string, object)>));
			return UniTask.CompletedTask;
		}

		internal void _003CNormalSwitchDataLayerInternal_003Eb__6()
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			IList<string> list = unloadDataLayers;
			reference = ("卸载的DataLayer", (list != null && list.Count > 0) ? string.Join(",", unloadDataLayers) : "");
			ref(string, object) reference2 = ref buffer[1];
			IList<string> list2 = activateDataLayers;
			reference2 = ("加载的DataLayer", (list2 != null && list2.Count > 0) ? string.Join(",", activateDataLayers) : "");
			instance.Info((ELogModule)84, (ELogAuthor)40, "切换DataLayer:被打断，强制收到终态", (ReadOnlySpan<(string, object)>)buffer);
			IList<string> list3 = unloadDataLayers;
			if (list3 != null && list3.Count > 0)
			{
				for (int i = 0; i < unloadDataLayers.Count; i++)
				{
					string dataLayerPath = unloadDataLayers[i];
					_003C_003E4__this.UnloadDataLayer(dataLayerPath);
				}
			}
			IList<string> list4 = activateDataLayers;
			if (list4 != null && list4.Count > 0)
			{
				for (int j = 0; j < activateDataLayers.Count; j++)
				{
					string dataLayerPath2 = activateDataLayers[j];
					_003C_003E4__this.ActivateDataLayer(dataLayerPath2);
				}
			}
			switchCtx.ClearDataLayerStreamingData();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAwaitSwitchDataLayer_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IList<string> unloadDataLayers;

		public IList<string> activateDataLayers;

		public string sequencePath;

		public GameModeController _003C_003E4__this;

		public Action<bool> callback;

		public string sequenceMarkBeforeModifyMaterial;

		public string materialDataForLoadedLayers;

		public string materialDataForUnloadLayers;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (TeleportModel.Instance.IsTeleport || GameModeModel.Instance.Loading)
					{
						Log.Instance.Warn((ELogModule)84, (ELogAuthor)40, "切换DataLayer时正在传送/加载中，会被TaskSystem按序延后处理", default(ReadOnlySpan<(string, object)>));
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("卸载", string.Join(",", unloadDataLayers ?? Array.Empty<string>()));
					buffer[1] = ("加载", string.Join(",", activateDataLayers ?? Array.Empty<string>()));
					buffer[2] = ("sequencePath", sequencePath ?? "");
					instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:请求切换DataLayer", (ReadOnlySpan<(string, object)>)buffer);
					AsyncTask asyncTask = gameModeController.CreateSwitchDataLayerTask(unloadDataLayers, activateDataLayers, callback, sequencePath, sequenceMarkBeforeModifyMaterial, materialDataForLoadedLayers, materialDataForUnloadLayers);
					TaskSystem.Instance.AddTask(asyncTask);
					TaskSystem.Instance.Run();
					val = asyncTask.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAwaitSwitchDataLayer_003Ed__46>(ref val, ref this);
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
	private struct _003CChange_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameModeController _003C_003E4__this;

		public ChangeSceneModeNotify data;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Invalid comparison between Unknown and I4
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003C_003Ec__DisplayClass37_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass37_0();
					CS_0024_003C_003E8__locals9._003C_003E4__this = _003C_003E4__this;
					SceneMode mode = data.Mode;
					CS_0024_003C_003E8__locals9.gameModeModel = GameModeModel.Instance;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("SceneMode", mode);
					ref(string, object) reference = ref buffer[1];
					InstanceDungeon value = CS_0024_003C_003E8__locals9.gameModeModel.InstanceDungeon.Value;
					reference = ("副本Id", value.Id);
					ref(string, object) reference2 = ref buffer[2];
					AkiMapSource mapConfig = CS_0024_003C_003E8__locals9.gameModeModel.MapConfig;
					reference2 = ("地图", mapConfig.MapId);
					ref(string, object) reference3 = ref buffer[3];
					mapConfig = CS_0024_003C_003E8__locals9.gameModeModel.MapConfig;
					reference3 = ("MapPath", mapConfig.MapPath);
					instance.Info((ELogModule)84, (ELogAuthor)3, "改变场景模式:开始", (ReadOnlySpan<(string, object)>)buffer);
					CS_0024_003C_003E8__locals9.gameModeModel.ChangeModeState = true;
					CS_0024_003C_003E8__locals9.gameModeModel.IsMulti = (int)mode == 1;
					CreatureModel.Instance.SetSceneId(data.SceneId);
					gameModeController.ChangeGameMode();
					EventSystem.Instance.Emit(EEventName.ChangeMode);
					CS_0024_003C_003E8__locals9.gameModeModel.CreateChangeModePromise();
					AsyncTask task = new AsyncTask("GameModeController.Change", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass37_0._003C_003CChange_003Eb__0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass37_0._003C_003CChange_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals9;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass37_0._003C_003CChange_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}, null, null, new TaskInterruptOptions(ETaskPriority.High));
					TaskSystem.Instance.AddTask(task);
					val = TaskSystem.Instance.Run().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CChange_003Ed__37>(ref val, ref this);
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
	private struct _003CCheckRenderAssetsStreamingCompleted_003Ed__87 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string reason;

		public FVectorDouble viewOrigin;

		public GameModeController _003C_003E4__this;

		public Func<bool> abortCheckCondition;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Expected Obj, but got Unknown
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Expected Obj, but got Unknown
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Expected Obj, but got Unknown
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_025e;
				}
				string reason = this.reason;
				FVectorDouble viewOrigin = this.viewOrigin;
				GameModeController gameModeController2 = _003C_003E4__this;
				Func<bool> abortCheckCondition = this.abortCheckCondition;
				GameModeModel gameModeModel = GameModeModel.Instance;
				if (UObjectGlobals.GetWorld((UObject)(object)GlobalData.World).K2_GetWorldSettings().bEnableWorldPartition)
				{
					UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass()));
					UWorldPartitionSubsystem worldPartitionSubsystem = (UWorldPartitionSubsystem)(object)((subsystem is UWorldPartitionSubsystem) ? subsystem : null);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Reason", reason);
					buffer[1] = ("坐标", viewOrigin);
					instance.Info((ELogModule)83, (ELogAuthor)3, "检查渲染资源(开始)", (ReadOnlySpan<(string, object)>)buffer);
					FWorldPartitionStreamingQuerySource querySource = new FWorldPartitionStreamingQuerySource
					{
						Location = FVectorDouble.op_Implicit(ref viewOrigin),
						Radius = 7000f,
						bUseGridLoadingRange = false,
						bEnableDataLayerTest = false,
						bDataLayersOnly = false,
						bSpatialQuery = true
					};
					gameModeController.ResetRenderAssetsQuery(worldPartitionSubsystem, querySource, raiseError: true);
					TimerHandle? checkRenderAssetsTimeoutId = gameModeModel.CheckRenderAssetsTimeoutId;
					if (checkRenderAssetsTimeoutId != null && checkRenderAssetsTimeoutId.Valid())
					{
						TimerSystem.Instance.Remove(gameModeModel.CheckRenderAssetsTimeoutId);
						gameModeModel.CheckRenderAssetsTimeoutId = null;
					}
					GameModePromise renderAssetsCompletedInternal = new GameModePromise();
					bool ignoreQuerySource = false;
					gameModeModel.CheckRenderAssetsTimeoutId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						//IL_005d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0131: Unknown result type (might be due to invalid IL or missing references)
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
						buffer2[0] = ("Reason", reason);
						buffer2[1] = ("是否超时", true);
						buffer2[2] = ("坐标", viewOrigin);
						buffer2[3] = ("画质", GameSettingsDeviceRender.Instance.GameQualitySettingLevel);
						buffer2[4] = ("相机位置", ((object)CameraController.Instance.MainModel.CameraLocation).ToString());
						buffer2[5] = ("相机旋转", ((object)CameraController.Instance.MainModel.CameraRotator).ToString());
						instance2.Error((ELogModule)83, (ELogAuthor)3, "检查渲染资源(完成)", (ReadOnlySpan<(string, object)>)buffer2);
						gameModeController2.ResetRenderAssetsQuery(worldPartitionSubsystem, querySource);
						gameModeModel.RenderAssetDone = true;
						renderAssetsCompletedInternal.SetResult(value: true);
						gameModeController2.AddOrRemoveRenderAssetsQueryViewInfo(viewOrigin, 0f);
					}), 40000f, (Stat)null, "GameModeController.CheckRenderAssetsStreamingCompleted", false, 1f);
					gameModeModel.CheckRenderAssetsStreamingCompletedTimerId = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
					{
						//IL_012d: Unknown result type (might be due to invalid IL or missing references)
						Func<bool> func = abortCheckCondition;
						if (func != null && func())
						{
							Log.Instance.Info((ELogModule)83, (ELogAuthor)80, "检查渲染资源提前结束", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							bool flag = worldPartitionSubsystem.IsRenderAssetsStreamingCompleted(ref querySource, ignoreQuerySource, false, false);
							ignoreQuerySource = true;
							if (!flag)
							{
								return;
							}
						}
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("Reason", reason);
						buffer2[1] = ("是否超时", false);
						instance2.Info((ELogModule)83, (ELogAuthor)3, "检查渲染资源(完成)", (ReadOnlySpan<(string, object)>)buffer2);
						TimerHandle? checkRenderAssetsTimeoutId2 = gameModeModel.CheckRenderAssetsTimeoutId;
						if (checkRenderAssetsTimeoutId2 != null && checkRenderAssetsTimeoutId2.Valid())
						{
							TimerSystem.Instance.Remove(gameModeModel.CheckRenderAssetsTimeoutId);
							gameModeModel.CheckRenderAssetsTimeoutId = null;
						}
						TimerSystem.Instance.Remove(gameModeModel.CheckRenderAssetsStreamingCompletedTimerId);
						gameModeModel.CheckRenderAssetsStreamingCompletedTimerId = null;
						gameModeModel.RenderAssetDone = true;
						renderAssetsCompletedInternal.SetResult(value: true);
						gameModeController2.AddOrRemoveRenderAssetsQueryViewInfo(viewOrigin, 0f);
					}), 100f, 1f, (Stat)null, (string)null, true);
					val = renderAssetsCompletedInternal.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckRenderAssetsStreamingCompleted_003Ed__87>(ref val, ref this);
						return;
					}
					goto IL_025e;
				}
				gameModeModel.RenderAssetDone = true;
				result = true;
				goto end_IL_000e;
				IL_025e:
				result = val.GetResult();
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
	private struct _003CCheckStreamingCompleted_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float relativeProgress;

		public int maxProgress;

		public GameModeController _003C_003E4__this;

		private GameModeModel _003CgameModeModel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02bf;
				}
				float relativeProgress = this.relativeProgress;
				int maxProgress = this.maxProgress;
				_003CgameModeModel_003E5__2 = GameModeModel.Instance;
				WorldModel.Instance.CurEnvironmentInfo?.ResetInfo();
				if (!_003CgameModeModel_003E5__2.UseWorldPartition)
				{
					LoadingController.Instance.AddProgress(relativeProgress, maxProgress);
					_003CgameModeModel_003E5__2.StreamingCompleted.SetResult(value: true);
				}
				else
				{
					Nullable bornLocation = _003CgameModeModel_003E5__2.BornLocation;
					if (bornLocation.HasValue)
					{
						FVectorDouble valueOrDefault = bornLocation.GetValueOrDefault();
						Log.Instance.Info((ELogModule)83, (ELogAuthor)7, "[SoloGameMode.CheckStreamingCompleted] 玩家出生点。", new ReadOnlySpan<(string, object)>(("Location", (object)valueOrDefault)));
						UActorComponent componentByClass = GameModeModel.Instance.StreamingSource.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
						UWorldPartitionStreamingSourceComponent val2 = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass is UWorldPartitionStreamingSourceComponent) ? componentByClass : null);
						val2.EnableStreamingSource();
						TArray<FName> val3 = new TArray<FName>();
						Nullable val4 = WorldController.Instance.EnvironmentInfoUpdate(valueOrDefault, isRole: true, isTeleport: true);
						if (val4.HasValue)
						{
							val3.Add(val4.Value);
						}
						else
						{
							bool flag = true;
							Log.Instance.Info((ELogModule)83, (ELogAuthor)42, "Wait HLOD data layers in loading", new ReadOnlySpan<(string, object)>(("DoWaitHLODDataLayers", (object)flag)));
							if (flag)
							{
								string[] dataLayerRuntimeHLOD = WorldDefine.dataLayerRuntimeHLOD;
								for (int i = 0; i < dataLayerRuntimeHLOD.Length; i++)
								{
									val3.Add(FNameUtil.GetDynamicFName(dataLayerRuntimeHLOD[i]).Value);
								}
							}
						}
						gameModeController.AppendAllBaseDatalayers(val3);
						GameModePromise streamingCompleted = _003CgameModeModel_003E5__2.StreamingCompleted;
						_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId = gameModeController.CheckTargetStreamingCompleted(val2, OneOf<CustomPromise<bool>, GameModePromise>.op_Implicit(streamingCompleted), val3, (double progress) =>
						{
							LoadingController.Instance.AddProgress((float)Math.Min(progress * (double)relativeProgress, relativeProgress), maxProgress);
						}, checkPhysics: true);
						val = streamingCompleted.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckStreamingCompleted_003Ed__84>(ref val, ref this);
							return;
						}
						goto IL_02bf;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					ref(string, object) reference = ref buffer[0];
					AkiMapSource mapConfig = _003CgameModeModel_003E5__2.MapConfig;
					reference = ("地图Id", mapConfig.MapId);
					ref(string, object) reference2 = ref buffer[1];
					InstanceDungeon value = _003CgameModeModel_003E5__2.InstanceDungeon.Value;
					reference2 = ("副本Id", value.Id);
					instance.Error((ELogModule)84, (ELogAuthor)3, "[SoloGameMode.CheckStreamingCompleted] 无法找到出生点。", (ReadOnlySpan<(string, object)>)buffer);
				}
				goto end_IL_000e;
				IL_02bf:
				val.GetResult();
				_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId = null;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgameModeModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgameModeModel_003E5__2 = null;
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
	private struct _003CCheckVoxelStreamingCompleted_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float relativeProgress;

		public int maxProgress;

		public GameModeController _003C_003E4__this;

		private GameModeModel _003CgameModeModel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0220;
				}
				float relativeProgress = this.relativeProgress;
				int maxProgress = this.maxProgress;
				_003CgameModeModel_003E5__2 = GameModeModel.Instance;
				if (!UObjectGlobals.GetWorld((UObject)(object)GlobalData.World).K2_GetWorldSettings().bEnableWorldPartition)
				{
					_003CgameModeModel_003E5__2.UseWorldPartition = false;
					_003CgameModeModel_003E5__2.VoxelStreamingCompleted.SetResult(value: true);
					LoadingController.Instance.AddProgress(relativeProgress, maxProgress);
				}
				else
				{
					_003CgameModeModel_003E5__2.UseWorldPartition = true;
					Nullable bornLocation = _003CgameModeModel_003E5__2.BornLocation;
					if (bornLocation.HasValue)
					{
						Log.Instance.Info((ELogModule)83, (ELogAuthor)3, "[SoloGameMode.CheckVoxelStreamingCompleted] 玩家出生点。", new ReadOnlySpan<(string, object)>(("Location", (object)bornLocation)));
						UActorComponent componentByClass = GameModeModel.Instance.VoxelStreamingSource.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
						UWorldPartitionStreamingSourceComponent val2 = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass is UWorldPartitionStreamingSourceComponent) ? componentByClass : null);
						val2.EnableStreamingSource();
						GameModePromise voxelStreamingCompleted = _003CgameModeModel_003E5__2.VoxelStreamingCompleted;
						_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId = gameModeController.CheckTargetStreamingCompleted(val2, OneOf<CustomPromise<bool>, GameModePromise>.op_Implicit(voxelStreamingCompleted), null, (double progress) =>
						{
							LoadingController.Instance.AddProgress((float)Math.Min(progress * (double)relativeProgress, relativeProgress), maxProgress);
						});
						val = voxelStreamingCompleted.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckVoxelStreamingCompleted_003Ed__82>(ref val, ref this);
							return;
						}
						goto IL_0220;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					ref(string, object) reference = ref buffer[0];
					AkiMapSource mapConfig = _003CgameModeModel_003E5__2.MapConfig;
					reference = ("地图Id", mapConfig.MapId);
					ref(string, object) reference2 = ref buffer[1];
					InstanceDungeon value = _003CgameModeModel_003E5__2.InstanceDungeon.Value;
					reference2 = ("副本Id", value.Id);
					instance.Error((ELogModule)84, (ELogAuthor)3, "[SoloGameMode.CheckVoxelStreamingCompleted] 无法找到出生点。", (ReadOnlySpan<(string, object)>)buffer);
				}
				goto end_IL_000e;
				IL_0220:
				val.GetResult();
				_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId = null;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgameModeModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgameModeModel_003E5__2 = null;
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
	private struct _003CCheckWorldPartitionStreamingCompleted_003Ed__79 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameModeController _003C_003E4__this;

		public CustomPromise<bool> voxelPromise;

		public Func<bool> abortCheckCondition;

		public CustomPromise<bool> streamingPromise;

		private GameModeModel _003CgameModeModel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0188;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0232;
				}
				_003CgameModeModel_003E5__2 = GameModeModel.Instance;
				UWorldPartitionStreamingSourceComponent streamingSourceComponent;
				if (TimerSystem.Instance.Has(_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					ref(string, object) reference = ref buffer[0];
					AkiMapSource mapConfig = _003CgameModeModel_003E5__2.MapConfig;
					reference = ("地图Id", mapConfig.MapId);
					ref(string, object) reference2 = ref buffer[1];
					InstanceDungeon value = _003CgameModeModel_003E5__2.InstanceDungeon.Value;
					reference2 = ("副本Id", value.Id);
					instance.Error((ELogModule)84, (ELogAuthor)30, "[CheckWorldPartitionStreamingCompleted] 重复检查场景流送", (ReadOnlySpan<(string, object)>)buffer);
				}
				else if (_003CgameModeModel_003E5__2.UseWorldPartition)
				{
					UActorComponent componentByClass = GameModeModel.Instance.VoxelStreamingSource.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
					streamingSourceComponent = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass is UWorldPartitionStreamingSourceComponent) ? componentByClass : null);
					_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId = gameModeController.CheckTargetStreamingCompleted(streamingSourceComponent, OneOf<CustomPromise<bool>, GameModePromise>.op_Implicit(voxelPromise), null, null, checkPhysics: false, abortCheckCondition);
					val = voxelPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckWorldPartitionStreamingCompleted_003Ed__79>(ref val, ref this);
						return;
					}
					goto IL_0188;
				}
				goto end_IL_000e;
				IL_0232:
				val.GetResult();
				_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId = null;
				goto end_IL_000e;
				IL_0188:
				val.GetResult();
				UActorComponent componentByClass2 = GameModeModel.Instance.StreamingSource.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
				streamingSourceComponent = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass2 is UWorldPartitionStreamingSourceComponent) ? componentByClass2 : null);
				_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId = gameModeController.CheckTargetStreamingCompleted(streamingSourceComponent, OneOf<CustomPromise<bool>, GameModePromise>.op_Implicit(streamingPromise), null, null, checkPhysics: false, abortCheckCondition);
				val = streamingPromise.Promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckWorldPartitionStreamingCompleted_003Ed__79>(ref val, ref this);
					return;
				}
				goto IL_0232;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgameModeModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgameModeModel_003E5__2 = null;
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
	private struct _003CExecuteBlockerWithErrorHandler_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Func<UniTask> blocker;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = blocker();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteBlockerWithErrorHandler_003Ed__25>(ref val2, ref this);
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
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)84, (ELogAuthor)32, $"WorldDone 阻塞器 [{index}] 执行失败", new ReadOnlySpan<(string, object)>(("Error", (object)ex.ToString())));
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
	private struct _003CExecuteBlockerWithTimeout_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int index;

		public int timeout;

		public GameModeController _003C_003E4__this;

		public Func<UniTask> blocker;

		private TimerHandle _003CtimerHandle_003E5__2;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected Obj, but got Unknown
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Expected Obj, but got Unknown
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			try
			{
				_003C_003Ec__DisplayClass24_0 obj = default;
				UniTask val = default;
				if (num != 0)
				{
					obj = new _003C_003Ec__DisplayClass24_0();
					obj.index = index;
					obj.timeout = timeout;
					_003CtimerHandle_003E5__2 = null;
					val = gameModeController.ExecuteBlockerWithErrorHandler(blocker, obj.index);
					obj.timeoutSource = new UniTaskCompletionSource();
					_003CtimerHandle_003E5__2 = TimerSystem.Instance.Delay((TTimerAction)obj._003CExecuteBlockerWithTimeout_003Eb__0, (float)obj.timeout, (Stat)null, (string)null, true, 1f);
				}
				try
				{
					Awaiter<int> val2;
					if (num != 0)
					{
						val2 = UniTask.WhenAny(new UniTask[2]
						{
							val,
							obj.timeoutSource.Task
						}).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CExecuteBlockerWithTimeout_003Ed__24>(ref val2, ref this);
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
					if (num < 0 && _003CtimerHandle_003E5__2 != null)
					{
						TimerSystem.Instance.Remove(_003CtimerHandle_003E5__2);
						_003CtimerHandle_003E5__2 = null;
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtimerHandle_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtimerHandle_003E5__2 = null;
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
	private struct _003CExecuteWorldDoneBlockers_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameModeController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012e;
				}
				gameModeController.IsWorldDoneBlockersExecuted = true;
				if (gameModeController.WorldDoneBlockers.Count != 0)
				{
					List<(Func<UniTask>, int)> list = new List<(Func<UniTask>, int)>(gameModeController.WorldDoneBlockers);
					gameModeController.WorldDoneBlockers.Clear();
					Log.Instance.Info((ELogModule)84, (ELogAuthor)32, $"开始执行 WorldDone 阻塞器，共 {list.Count} 个", default(ReadOnlySpan<(string, object)>));
					List<UniTask> list2 = new List<UniTask>();
					for (int i = 0; i < list.Count; i++)
					{
						var (blocker, timeout) = list[i];
						list2.Add(gameModeController.ExecuteBlockerWithTimeout(blocker, timeout, i));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteWorldDoneBlockers_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_012e;
				}
				goto end_IL_000e;
				IL_012e:
				val.GetResult();
				Log.Instance.Info((ELogModule)84, (ELogAuthor)32, "所有 WorldDone 阻塞器执行完毕", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CLoad_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameModeController _003C_003E4__this;

		public SceneInformation sceneInformation;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_030b;
				}
				_003C_003Ec__DisplayClass35_0 CS_0024_003C_003E8__locals23 = new _003C_003Ec__DisplayClass35_0();
				CS_0024_003C_003E8__locals23._003C_003E4__this = _003C_003E4__this;
				CS_0024_003C_003E8__locals23.sceneInformation = sceneInformation;
				gameModeController.IsWorldDoneBlockersExecuted = false;
				CS_0024_003C_003E8__locals23.gameModeModel = GameModeModel.Instance;
				Nullable mode = CS_0024_003C_003E8__locals23.gameModeModel.Mode;
				CS_0024_003C_003E8__locals23.instanceDungeonConfig = CS_0024_003C_003E8__locals23.gameModeModel.InstanceDungeon;
				CS_0024_003C_003E8__locals23.mapConfig = CS_0024_003C_003E8__locals23.gameModeModel.MapConfig;
				CS_0024_003C_003E8__locals23.gameModeModel.RenderAssetDone = false;
				gameModeController.InterruptDataLayerSwitch();
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray7<(string, object)> buffer = default;
				buffer[0] = ("SceneMode", mode);
				ref(string, object) reference = ref buffer[1];
				InstanceDungeon value = CS_0024_003C_003E8__locals23.instanceDungeonConfig.Value;
				reference = ("副本Id", value.Id);
				buffer[2] = ("地图", CS_0024_003C_003E8__locals23.mapConfig.MapId);
				buffer[3] = ("MapPath", CS_0024_003C_003E8__locals23.mapConfig.MapPath);
				buffer[4] = ("出生点位置", CS_0024_003C_003E8__locals23.gameModeModel.BornLocation);
				buffer[5] = ("出生点旋转", CS_0024_003C_003E8__locals23.gameModeModel.BornRotator);
				buffer[6] = ("LoadingPhase", CS_0024_003C_003E8__locals23.gameModeModel.LoadingPhase);
				instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:开始", (ReadOnlySpan<(string, object)>)buffer);
				if (!CS_0024_003C_003E8__locals23.gameModeModel.BornLocation.HasValue)
				{
					Log.Instance.Error((ELogModule)84, (ELogAuthor)3, "加载场景:出生点坐标无效", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (CS_0024_003C_003E8__locals23.gameModeModel.BornRotator.HasValue)
					{
						value = CS_0024_003C_003E8__locals23.instanceDungeonConfig.Value;
						gameModeController.ForceLowMemDeviceStreamingLowIfSanWangFengInstance(value.Id == 1550);
						gameModeController.CreateStat("GameModeController.Load: Start");
						CS_0024_003C_003E8__locals23.gameModeModel.LoadWorldProfiler.Restart();
						CS_0024_003C_003E8__locals23.gameModeModel.CreatePromise();
						CS_0024_003C_003E8__locals23.gameModeModel.SkipChangeSceneModeWait();
						CS_0024_003C_003E8__locals23.isSeamlessTravel = SeamlessTravelModel.Instance.IsSeamlessTravel;
						AsyncTask task = new AsyncTask("GameModeController.Load", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass35_0._003C_003CLoad_003Eb__0_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0031: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec__DisplayClass35_0._003C_003CLoad_003Eb__0_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
							obj._003C_003E4__this = CS_0024_003C_003E8__locals23;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass35_0._003C_003CLoad_003Eb__0_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						}, null, null, new TaskInterruptOptions(ETaskPriority.High));
						TaskSystem.Instance.AddTask(task);
						val = TaskSystem.Instance.Run().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoad_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_030b;
					}
					Log.Instance.Error((ELogModule)84, (ELogAuthor)3, "加载场景:出生点旋转无效", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_030b:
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
	private struct _003CNormalSwitchDataLayerInternal_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool bEnterLoadingMode;

		public IList<string> unloadDataLayers;

		public IList<string> activateDataLayers;

		public GameModeController _003C_003E4__this;

		public bool bWaitingRenderAssetDone;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003Ec__DisplayClass53_0 CS_0024_003C_003E8__locals51 = new _003C_003Ec__DisplayClass53_0();
					CS_0024_003C_003E8__locals51.bEnterLoadingMode = bEnterLoadingMode;
					CS_0024_003C_003E8__locals51.unloadDataLayers = unloadDataLayers;
					CS_0024_003C_003E8__locals51.activateDataLayers = activateDataLayers;
					CS_0024_003C_003E8__locals51._003C_003E4__this = _003C_003E4__this;
					CS_0024_003C_003E8__locals51.bWaitingRenderAssetDone = bWaitingRenderAssetDone;
					CS_0024_003C_003E8__locals51.gameModeModel = GameModeModel.Instance;
					CS_0024_003C_003E8__locals51.switchCtx = CS_0024_003C_003E8__locals51.gameModeModel.SwitchDataLayerContext;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					ref(string, object) reference = ref buffer[0];
					IList<string> list = CS_0024_003C_003E8__locals51.unloadDataLayers;
					reference = ("卸载的DataLayer", (list != null && list.Count > 0) ? string.Join(",", CS_0024_003C_003E8__locals51.unloadDataLayers) : "");
					ref(string, object) reference2 = ref buffer[1];
					IList<string> list2 = CS_0024_003C_003E8__locals51.activateDataLayers;
					reference2 = ("加载的DataLayer", (list2 != null && list2.Count > 0) ? string.Join(",", CS_0024_003C_003E8__locals51.activateDataLayers) : "");
					instance.Info((ELogModule)84, (ELogAuthor)30, "切换DataLayer:(开始)", (ReadOnlySpan<(string, object)>)buffer);
					CS_0024_003C_003E8__locals51.switchCtx.InitDataLayerStreamingData();
					GameModeModel.Instance.AddLoadMapHandle("SwitchDataLayerInternal");
					if (CS_0024_003C_003E8__locals51.bEnterLoadingMode)
					{
						LoadModeManager.Instance.SetLoadModeByReason((ELoadMode)3, (ELoadModeReason)9);
					}
					CS_0024_003C_003E8__locals51.actorComponent = Global.BaseCharacter?.CharacterActorComponent;
					CS_0024_003C_003E8__locals51.loadScaffoldCleaned = false;
					CS_0024_003C_003E8__locals51.cleanupLoadScaffold = () =>
					{
						if (!CS_0024_003C_003E8__locals51.loadScaffoldCleaned)
						{
							CS_0024_003C_003E8__locals51.loadScaffoldCleaned = true;
							Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:清理切换脚手架(LoadMode/LoadMapHandle)", default(ReadOnlySpan<(string, object)>));
							if (CS_0024_003C_003E8__locals51.bEnterLoadingMode)
							{
								LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)9);
							}
							GameModeModel.Instance.RemoveLoadMapHandle("SwitchDataLayerInternal");
						}
					};
					UniTask val = new StepSequence().AddStep((SequenceContext _) =>
					{
						//IL_016a: Unknown result type (might be due to invalid IL or missing references)
						IList<string> list3 = CS_0024_003C_003E8__locals51.unloadDataLayers;
						if (list3 == null || list3.Count <= 0)
						{
							IList<string> list4 = CS_0024_003C_003E8__locals51.activateDataLayers;
							if (list4 == null || list4.Count <= 0)
							{
								goto IL_0051;
							}
						}
						EventSystem.Instance.Emit<ELevelEnvChangeType, Nullable, float?>(EEventName.OnLevelEnvChange, ELevelEnvChangeType.DataLayer, null, null);
						goto IL_0051;
						IL_0051:
						IList<string> list5 = CS_0024_003C_003E8__locals51.unloadDataLayers;
						if (list5 != null && list5.Count > 0)
						{
							Log.Instance.Info((ELogModule)84, (ELogAuthor)30, "切换DataLayer:卸载DataLayer(开始)", default(ReadOnlySpan<(string, object)>));
							for (int i = 0; i < CS_0024_003C_003E8__locals51.unloadDataLayers.Count; i++)
							{
								string dataLayerPath = CS_0024_003C_003E8__locals51.unloadDataLayers[i];
								CS_0024_003C_003E8__locals51._003C_003E4__this.UnloadDataLayer(dataLayerPath);
							}
							Log.Instance.Info((ELogModule)84, (ELogAuthor)30, "切换DataLayer:卸载DataLayer(完成)", default(ReadOnlySpan<(string, object)>));
						}
						IList<string> list6 = CS_0024_003C_003E8__locals51.activateDataLayers;
						if (list6 != null && list6.Count > 0)
						{
							Log.Instance.Info((ELogModule)84, (ELogAuthor)30, "切换DataLayer:加载DataLayer(开始)", default(ReadOnlySpan<(string, object)>));
							for (int j = 0; j < CS_0024_003C_003E8__locals51.activateDataLayers.Count; j++)
							{
								string dataLayerPath2 = CS_0024_003C_003E8__locals51.activateDataLayers[j];
								CS_0024_003C_003E8__locals51._003C_003E4__this.ActivateDataLayer(dataLayerPath2);
							}
							Log.Instance.Info((ELogModule)84, (ELogAuthor)30, "切换DataLayer:加载DataLayer(完成)", default(ReadOnlySpan<(string, object)>));
						}
						if (CS_0024_003C_003E8__locals51.bWaitingRenderAssetDone)
						{
							CS_0024_003C_003E8__locals51.gameModeModel.RenderAssetDone = false;
						}
						return UniTask.CompletedTask;
					}).AddStep([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass53_0._003C_003CNormalSwitchDataLayerInternal_003Eb__2_003Ed))] (SequenceContext _) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass53_0._003C_003CNormalSwitchDataLayerInternal_003Eb__2_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals51;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass53_0._003C_003CNormalSwitchDataLayerInternal_003Eb__2_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}).AddStep((SequenceContext _) =>
					{
						//IL_0027: Unknown result type (might be due to invalid IL or missing references)
						Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:步骤-创建待生成实体", default(ReadOnlySpan<(string, object)>));
						CreatureController.Instance.CreateEntityFromPending((EAddEntityType)1);
						return UniTask.CompletedTask;
					})
						.AddStep([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass53_0._003C_003CNormalSwitchDataLayerInternal_003Eb__4_003Ed))] (SequenceContext _) =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0031: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec__DisplayClass53_0._003C_003CNormalSwitchDataLayerInternal_003Eb__4_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
							obj._003C_003E4__this = CS_0024_003C_003E8__locals51;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass53_0._003C_003CNormalSwitchDataLayerInternal_003Eb__4_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						})
						.AddStep((SequenceContext _) =>
						{
							//IL_0047: Unknown result type (might be due to invalid IL or missing references)
							if (CS_0024_003C_003E8__locals51.bWaitingRenderAssetDone && CS_0024_003C_003E8__locals51.actorComponent != null)
							{
								EventSystem.Instance.Emit(EEventName.FixBornLocation);
							}
							CS_0024_003C_003E8__locals51.switchCtx.ClearDataLayerStreamingData();
							Log.Instance.Info((ELogModule)84, (ELogAuthor)30, "切换DataLayer:(完成)", default(ReadOnlySpan<(string, object)>));
							return UniTask.CompletedTask;
						})
						.SetOnAbort(() =>
						{
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
							ref(string, object) reference3 = ref buffer2[0];
							IList<string> list3 = CS_0024_003C_003E8__locals51.unloadDataLayers;
							reference3 = ("卸载的DataLayer", (list3 != null && list3.Count > 0) ? string.Join(",", CS_0024_003C_003E8__locals51.unloadDataLayers) : "");
							ref(string, object) reference4 = ref buffer2[1];
							IList<string> list4 = CS_0024_003C_003E8__locals51.activateDataLayers;
							reference4 = ("加载的DataLayer", (list4 != null && list4.Count > 0) ? string.Join(",", CS_0024_003C_003E8__locals51.activateDataLayers) : "");
							instance2.Info((ELogModule)84, (ELogAuthor)40, "切换DataLayer:被打断，强制收到终态", (ReadOnlySpan<(string, object)>)buffer2);
							IList<string> list5 = CS_0024_003C_003E8__locals51.unloadDataLayers;
							if (list5 != null && list5.Count > 0)
							{
								for (int i = 0; i < CS_0024_003C_003E8__locals51.unloadDataLayers.Count; i++)
								{
									string dataLayerPath = CS_0024_003C_003E8__locals51.unloadDataLayers[i];
									CS_0024_003C_003E8__locals51._003C_003E4__this.UnloadDataLayer(dataLayerPath);
								}
							}
							IList<string> list6 = CS_0024_003C_003E8__locals51.activateDataLayers;
							if (list6 != null && list6.Count > 0)
							{
								for (int j = 0; j < CS_0024_003C_003E8__locals51.activateDataLayers.Count; j++)
								{
									string dataLayerPath2 = CS_0024_003C_003E8__locals51.activateDataLayers[j];
									CS_0024_003C_003E8__locals51._003C_003E4__this.ActivateDataLayer(dataLayerPath2);
								}
							}
							CS_0024_003C_003E8__locals51.switchCtx.ClearDataLayerStreamingData();
						})
						.SetFinally(CS_0024_003C_003E8__locals51.cleanupLoadScaffold)
						.Run(new DataLayerSwitchAbortSignal());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNormalSwitchDataLayerInternal_003Ed__53>(ref val2, ref this);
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
	private struct _003COpenLoading_003Ed__89 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private GameModePromise _003Cpromise_003E5__2;

		private GameModeModel _003CgameModel_003E5__3;

		private TransitionWithSpineLoadingPb _003CspecialTransitionPb_003E5__4;

		private bool _003CisSpecialTransitionLoadingMode_003E5__5;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0407: Unknown result type (might be due to invalid IL or missing references)
			//IL_04be: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0570: Unknown result type (might be due to invalid IL or missing references)
			//IL_0575: Unknown result type (might be due to invalid IL or missing references)
			//IL_057d: Unknown result type (might be due to invalid IL or missing references)
			//IL_062a: Unknown result type (might be due to invalid IL or missing references)
			//IL_062f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0637: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0704: Unknown result type (might be due to invalid IL or missing references)
			//IL_070c: Unknown result type (might be due to invalid IL or missing references)
			//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_08b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0962: Unknown result type (might be due to invalid IL or missing references)
			//IL_0967: Unknown result type (might be due to invalid IL or missing references)
			//IL_096f: Unknown result type (might be due to invalid IL or missing references)
			//IL_09ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_09f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a8f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0480: Unknown result type (might be due to invalid IL or missing references)
			//IL_0485: Unknown result type (might be due to invalid IL or missing references)
			//IL_0489: Unknown result type (might be due to invalid IL or missing references)
			//IL_048e: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0923: Unknown result type (might be due to invalid IL or missing references)
			//IL_0928: Unknown result type (might be due to invalid IL or missing references)
			//IL_092c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0931: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a53: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a5c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_060f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0611: Unknown result type (might be due to invalid IL or missing references)
			//IL_0791: Unknown result type (might be due to invalid IL or missing references)
			//IL_0796: Unknown result type (might be due to invalid IL or missing references)
			//IL_079a: Unknown result type (might be due to invalid IL or missing references)
			//IL_079f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0947: Unknown result type (might be due to invalid IL or missing references)
			//IL_0949: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a72: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_09ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_09b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0868: Unknown result type (might be due to invalid IL or missing references)
			//IL_086d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0871: Unknown result type (might be due to invalid IL or missing references)
			//IL_0876: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_09d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_09d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_088c: Unknown result type (might be due to invalid IL or missing references)
			//IL_088e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0532: Unknown result type (might be due to invalid IL or missing references)
			//IL_0537: Unknown result type (might be due to invalid IL or missing references)
			//IL_053b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0540: Unknown result type (might be due to invalid IL or missing references)
			//IL_03df: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0555: Unknown result type (might be due to invalid IL or missing references)
			//IL_0557: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				TransitionPlayFlowPb playFlowPb;
				switch (num)
				{
				default:
					_003Cpromise_003E5__2 = new GameModePromise();
					_003CgameModel_003E5__3 = GameModeModel.Instance;
					if (_003CgameModel_003E5__3 == null)
					{
						_003Cpromise_003E5__2.SetResult(value: true);
						val = _003Cpromise_003E5__2.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__89>(ref val, ref this);
							return;
						}
						goto IL_00cf;
					}
					if (SeamlessTravelModel.Instance.IsSeamlessTravel)
					{
						LoadingModel.Instance.SetIsLoading(isLoading: true);
						_003Cpromise_003E5__2.SetResult(value: true);
						_003CgameModel_003E5__3.OpenLoadingEnd.SetResult(value: true);
						val = _003Cpromise_003E5__2.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__89>(ref val, ref this);
							return;
						}
						goto IL_0173;
					}
					if (GameModeModel.Instance.PlayTravelMp4)
					{
						Log.Instance.Info((ELogModule)84, (ELogAuthor)46, "加载场景:播放CG(开始)", default(ReadOnlySpan<(string, object)>));
						val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.CG, ELoadingPerform.CG, null, GameModeModel.Instance.TravelMp4Path, (Action)(() =>
						{
							TeleportFlowEndRequest val4 = TeleportFlowEndRequest.Create();
							val4.FlowName = GameModeModel.Instance.TravelMp4Path ?? "";
							Net.Instance.Call((ERequestMessageId)25361, (IMessage)(object)val4, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
							{
								//IL_0001: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Expected Obj, but got Unknown
								//IL_000b: Unknown result type (might be due to invalid IL or missing references)
								//IL_0039: Unknown result type (might be due to invalid IL or missing references)
								TeleportFlowEndResponse val5 = (TeleportFlowEndResponse)msg;
								if (val5 == null || (int)val5.Code != 0)
								{
									Log instance = Log.Instance;
									(string, object) reference = ("ErrorCode", (val5 != null) ? new Nullable(val5.Code) : ((Nullable)null));
									instance.Info((ELogModule)203, (ELogAuthor)46, "播放CG完成请求失败", new ReadOnlySpan<(string, object)>(in reference));
								}
								GameModeModel.Instance.VideoStartPromise.SetResult(value: true);
							}), 0);
						}), false);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoading_003Ed__89>(ref val2, ref this);
							return;
						}
						goto IL_024d;
					}
					if (GameModeModel.Instance.UseAsBlackScreen)
					{
						Log.Instance.Info((ELogModule)84, (ELogAuthor)46, "加载场景:打开纯黑幕界面(开始)", default(ReadOnlySpan<(string, object)>));
						LoadingModel.Instance.SetIsLoading(isLoading: true);
						bool isBanMapSound = InstanceDungeonEntranceModel.Instance.IsBanMapSound;
						InstanceDungeonEntranceModel.Instance.IsBanMapSound = false;
						val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.LoadingTeleport, ELoadingPerform.CameraFade, "Loading", 1.0, GameModeModel.Instance.BlackScreenColor, false, false, null, true, isBanMapSound);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoading_003Ed__89>(ref val2, ref this);
							return;
						}
						goto IL_0416;
					}
					if (GameModeModel.Instance.UseShowCenterText)
					{
						Log.Instance.Info((ELogModule)84, (ELogAuthor)46, "加载场景:打开黑幕白字界面(开始)", default(ReadOnlySpan<(string, object)>));
						LoadingModel.Instance.SetIsLoading(isLoading: true);
						val3 = TeleportTransitionHelper.PlayTransitionCenterText(GameModeModel.Instance.ShowCenterTextFlow);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoading_003Ed__89>(ref val2, ref this);
							return;
						}
						goto IL_058c;
					}
					_003CspecialTransitionPb_003E5__4 = GameModeModel.Instance.SpecialTransitionPb;
					_003CisSpecialTransitionLoadingMode_003E5__5 = false;
					if (_003CspecialTransitionPb_003E5__4 != null)
					{
						_003CisSpecialTransitionLoadingMode_003E5__5 = SpecialTransitionController.IsTeleportPbLoadingMode(_003CspecialTransitionPb_003E5__4);
						Log.Instance.Info((ELogModule)84, (ELogAuthor)88, "加载场景:打开特殊过渡界面(开始)", new ReadOnlySpan<(string, object)>(("isLoadingMode", (object)_003CisSpecialTransitionLoadingMode_003E5__5)));
						val3 = TeleportTransitionHelper.PlayTransitionSpecial(_003CspecialTransitionPb_003E5__4, "GameModeController");
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 8);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoading_003Ed__89>(ref val2, ref this);
							return;
						}
						goto IL_071b;
					}
					goto IL_0809;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cf;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0173;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_024d;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0307;
				case 4:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0416;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04da;
				case 6:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_058c;
				case 7:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0646;
				case 8:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_071b;
				case 9:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_07ec;
				case 10:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_08c3;
				case 11:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_097e;
				case 12:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0a08;
				case 13:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0307:
					result = val.GetResult();
					goto end_IL_0007;
					IL_0809:
					playFlowPb = GameModeModel.Instance.PlayFlowPb;
					if (playFlowPb != null)
					{
						Log.Instance.Info((ELogModule)84, (ELogAuthor)75, "加载场景:打开剧情过渡界面(开始)", default(ReadOnlySpan<(string, object)>));
						LoadingModel.Instance.SetIsLoading(isLoading: true);
						GameModePromise playFlowEndPromise = GameModeModel.Instance.PlayFlowEndPromise;
						val3 = TeleportTransitionHelper.PlayTransitionWithPlayFlow(playFlowPb, () =>
						{
							playFlowEndPromise?.SetResult(value: true);
						});
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 10);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoading_003Ed__89>(ref val2, ref this);
							return;
						}
						goto IL_08c3;
					}
					Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:打开Loading界面(开始)", default(ReadOnlySpan<(string, object)>));
					val3 = LoadingController.Instance.GameModeOpenLoading();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 12);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoading_003Ed__89>(ref val2, ref this);
						return;
					}
					goto IL_0a08;
					IL_00cf:
					result = val.GetResult();
					goto end_IL_0007;
					IL_0646:
					result = val.GetResult();
					goto end_IL_0007;
					IL_08c3:
					val2.GetResult();
					BlackScreenController.Instance.RemoveBlackScreen("None", "LeaveScene");
					Log.Instance.Info((ELogModule)84, (ELogAuthor)75, "加载场景:打开剧情过渡界面(完成)", default(ReadOnlySpan<(string, object)>));
					_003Cpromise_003E5__2.SetResult(value: true);
					_003CgameModel_003E5__3.OpenLoadingEnd.SetResult(value: true);
					val = _003Cpromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 11);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__89>(ref val, ref this);
						return;
					}
					goto IL_097e;
					IL_097e:
					result = val.GetResult();
					goto end_IL_0007;
					IL_0173:
					result = val.GetResult();
					goto end_IL_0007;
					IL_0416:
					val2.GetResult();
					BlackScreenController.Instance.RemoveBlackScreen("None", "LeaveScene");
					LevelLoadingController.Instance.ReleaseMuteForLeaveScene();
					Log.Instance.Info((ELogModule)84, (ELogAuthor)46, "加载场景:打开纯黑幕界面(完成)", default(ReadOnlySpan<(string, object)>));
					_003Cpromise_003E5__2.SetResult(value: true);
					_003CgameModel_003E5__3.OpenLoadingEnd.SetResult(value: true);
					val = _003Cpromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__89>(ref val, ref this);
						return;
					}
					goto IL_04da;
					IL_04da:
					result = val.GetResult();
					goto end_IL_0007;
					IL_071b:
					val2.GetResult();
					Log.Instance.Info((ELogModule)84, (ELogAuthor)88, "加载场景:打开特殊过渡界面(完成)", default(ReadOnlySpan<(string, object)>));
					if (!_003CisSpecialTransitionLoadingMode_003E5__5)
					{
						BlackScreenController.Instance.RemoveBlackScreen("None", "LeaveScene");
						LoadingModel.Instance.SetIsLoading(isLoading: true);
						_003Cpromise_003E5__2.SetResult(value: true);
						_003CgameModel_003E5__3.OpenLoadingEnd.SetResult(value: true);
						val = _003Cpromise_003E5__2.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 9);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__89>(ref val, ref this);
							return;
						}
						goto IL_07ec;
					}
					SpecialTransitionController.Instance.CloseFadeInEffectAfterOpeningLoading(_003CspecialTransitionPb_003E5__4);
					goto IL_0809;
					IL_0a08:
					val2.GetResult();
					Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:打开Loading界面(完成)", default(ReadOnlySpan<(string, object)>));
					_003Cpromise_003E5__2.SetResult(value: true);
					_003CgameModel_003E5__3.OpenLoadingEnd.SetResult(value: true);
					val = _003Cpromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 13);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__89>(ref val, ref this);
						return;
					}
					break;
					IL_058c:
					val2.GetResult();
					BlackScreenController.Instance.RemoveBlackScreen("None", "LeaveScene");
					Log.Instance.Info((ELogModule)84, (ELogAuthor)46, "加载场景:打开黑幕白字界面(完成)", default(ReadOnlySpan<(string, object)>));
					_003Cpromise_003E5__2.SetResult(value: true);
					_003CgameModel_003E5__3.OpenLoadingEnd.SetResult(value: true);
					val = _003Cpromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__89>(ref val, ref this);
						return;
					}
					goto IL_0646;
					IL_024d:
					val2.GetResult();
					_003CgameModel_003E5__3.OpenLoadingEnd.SetResult(value: true);
					BlackScreenController.Instance.RemoveBlackScreen("None", "LeaveScene");
					Log.Instance.Info((ELogModule)84, (ELogAuthor)46, "加载场景:播放CG(完成)", default(ReadOnlySpan<(string, object)>));
					_003Cpromise_003E5__2.SetResult(value: true);
					val = _003Cpromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__89>(ref val, ref this);
						return;
					}
					goto IL_0307;
					IL_07ec:
					result = val.GetResult();
					goto end_IL_0007;
				}
				result = val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromise_003E5__2 = null;
				_003CgameModel_003E5__3 = null;
				_003CspecialTransitionPb_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromise_003E5__2 = null;
			_003CgameModel_003E5__3 = null;
			_003CspecialTransitionPb_003E5__4 = null;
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
	private struct _003CResetStreamingSourceAttachment_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameModeController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					AActor myRoleTriggerOrUndefined = RoleTriggerController.Instance.GetMyRoleTriggerOrUndefined();
					if (myRoleTriggerOrUndefined == null)
					{
						Log.Instance.Error((ELogModule)84, (ELogAuthor)62, "重置流送源异常，MyRoleTrigger为空", default(ReadOnlySpan<(string, object)>));
						goto IL_00a4;
					}
					val = gameModeController.SwitchStreamingSource(myRoleTriggerOrUndefined, waitForStreaming: true, bLockMovementDuringStreaming: true, EMovementLockMode.None).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CResetStreamingSourceAttachment_003Ed__78>(ref val, ref this);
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
				goto IL_00a4;
				IL_00a4:
				MovementLockController.Instance.Unlock();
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
	private struct _003CRunLevelSeqSwitchTask_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string sequencePath;

		public GameModeController _003C_003E4__this;

		public IList<string> unloadDataLayers;

		public IList<string> activateDataLayers;

		public Action<bool> callback;

		private DataLayerSwitchContext _003Cctx_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Expected Obj, but got Unknown
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_023a;
				}
				Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:执行序列切换Task", new ReadOnlySpan<(string, object)>(("sequencePath", (object)sequencePath)));
				gameModeController.PrepareSwitchDataLayer();
				if (!gameModeController.CheckAndTryFakeSwitchDataLayer(unloadDataLayers, activateDataLayers, callback))
				{
					_003Cctx_003E5__2 = GameModeModel.Instance.SwitchDataLayerContext;
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					DataLayersTransitionTask dataLayersTransitionTask = new DataLayersTransitionTask
					{
						ToActivateDataLayerNames = new HashSet<FName>()
					};
					IEnumerator<string> enumerator = activateDataLayers.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							dataLayersTransitionTask.ToActivateDataLayerNames.Add(new FName(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					dataLayersTransitionTask.ToDeactivateDataLayerNames = new HashSet<FName>();
					enumerator = unloadDataLayers.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current2 = enumerator.Current;
							dataLayersTransitionTask.ToDeactivateDataLayerNames.Add(new FName(current2));
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					dataLayersTransitionTask.SeqPath = sequencePath;
					dataLayersTransitionTask.IsServerControlledDataLayer = true;
					dataLayersTransitionTask.ShouldWaitDataLayersActivateFinish = false;
					dataLayersTransitionTask.ShouldWaitDataLayersDeactivateFinish = true;
					dataLayersTransitionTask.ShouldConsiderVoxelDuringWaitDataLayersDeactivateFinish = true;
					dataLayersTransitionTask.WaitDataLayerStreamingRadius = 7000f;
					dataLayersTransitionTask.ShouldCheckRenderAssets = true;
					dataLayersTransitionTask.ShouldClearCustomCullFlag = true;
					dataLayersTransitionTask.ShouldEmitFixBornLocation = true;
					dataLayersTransitionTask.ShouldAbortOnPlayerDrift = true;
					dataLayersTransitionTask.DriftAbortDistanceSquare = 10000f;
					dataLayersTransitionTask.TaskFinishCallback = (DataLayersTransitionTask _, bool _) =>
					{
						tcs.TrySetResult();
					};
					dataLayersTransitionTask.AbortSignal = new DataLayerSwitchAbortSignal();
					Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:序列切换transitionTask启动", default(ReadOnlySpan<(string, object)>));
					dataLayersTransitionTask.StartTask();
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLevelSeqSwitchTask_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_023a;
				}
				goto end_IL_000e;
				IL_023a:
				val.GetResult();
				gameModeController.ChangeDataLayerFinishRequest(_003Cctx_003E5__2.CurrentSwitchInstId);
				_003Cctx_003E5__2.FinishDataLayerSwitch();
				callback?.Invoke(obj: true);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cctx_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cctx_003E5__2 = null;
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
	private struct _003CRunMaterialSwitchTask_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string materialDataForLoadedLayers;

		public string materialDataForUnloadLayers;

		public GameModeController _003C_003E4__this;

		public IList<string> unloadDataLayers;

		public IList<string> activateDataLayers;

		public Action<bool> callback;

		public string sequenceMarkBeforeModifyMaterial;

		public string sequencePath;

		private DataLayerSwitchContext _003Cctx_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Expected Obj, but got Unknown
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_025d;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("MatPathForActivating", materialDataForLoadedLayers ?? "");
				buffer[1] = ("MatPathForDeactivating", materialDataForUnloadLayers ?? "");
				instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:执行材质过渡切换Task", (ReadOnlySpan<(string, object)>)buffer);
				gameModeController.PrepareSwitchDataLayer();
				if (!gameModeController.CheckAndTryFakeSwitchDataLayer(unloadDataLayers, activateDataLayers, callback))
				{
					_003Cctx_003E5__2 = GameModeModel.Instance.SwitchDataLayerContext;
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					DataLayersTransitionTask dataLayersTransitionTask = new DataLayersTransitionTask
					{
						ToActivateDataLayerNames = new HashSet<FName>()
					};
					IEnumerator<string> enumerator = activateDataLayers.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							dataLayersTransitionTask.ToActivateDataLayerNames.Add(new FName(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					dataLayersTransitionTask.ToDeactivateDataLayerNames = new HashSet<FName>();
					enumerator = unloadDataLayers.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current2 = enumerator.Current;
							dataLayersTransitionTask.ToDeactivateDataLayerNames.Add(new FName(current2));
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					dataLayersTransitionTask.MatPathForActivating = materialDataForLoadedLayers;
					dataLayersTransitionTask.MatPathForDeactivating = materialDataForUnloadLayers;
					dataLayersTransitionTask.SeqMarkBeforeModifyMat = sequenceMarkBeforeModifyMaterial;
					dataLayersTransitionTask.SeqPath = sequencePath;
					dataLayersTransitionTask.IsServerControlledDataLayer = true;
					dataLayersTransitionTask.ShouldWaitDataLayersActivateFinish = true;
					dataLayersTransitionTask.TaskFinishCallback = (DataLayersTransitionTask _, bool _) =>
					{
						tcs.TrySetResult();
					};
					dataLayersTransitionTask.AbortSignal = new DataLayerSwitchAbortSignal();
					Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:材质过渡切换transitionTask启动", default(ReadOnlySpan<(string, object)>));
					dataLayersTransitionTask.StartTask();
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunMaterialSwitchTask_003Ed__52>(ref val, ref this);
						return;
					}
					goto IL_025d;
				}
				goto end_IL_000e;
				IL_025d:
				val.GetResult();
				gameModeController.ChangeDataLayerFinishRequest(_003Cctx_003E5__2.CurrentSwitchInstId);
				_003Cctx_003E5__2.FinishDataLayerSwitch();
				callback?.Invoke(obj: true);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cctx_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cctx_003E5__2 = null;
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
	private struct _003CRunNormalSwitchTask_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action<bool> callback;

		public GameModeController _003C_003E4__this;

		public IList<string> unloadDataLayers;

		public IList<string> activateDataLayers;

		private DataLayerSwitchContext _003CswitchCtx_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010b;
				}
				Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:执行普通切换Task", default(ReadOnlySpan<(string, object)>));
				_003CswitchCtx_003E5__2 = GameModeModel.Instance.SwitchDataLayerContext;
				if (_003CswitchCtx_003E5__2.DataLayerStreaming)
				{
					Log.Instance.Error((ELogModule)84, (ELogAuthor)30, "当前正在切换DataLayer", default(ReadOnlySpan<(string, object)>));
					callback?.Invoke(obj: false);
				}
				else
				{
					gameModeController.PrepareSwitchDataLayer();
					if (!gameModeController.CheckAndTryFakeSwitchDataLayer(unloadDataLayers, activateDataLayers, callback))
					{
						UniTask val2 = gameModeController.NormalSwitchDataLayerInternal(unloadDataLayers, activateDataLayers);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunNormalSwitchTask_003Ed__50>(ref val, ref this);
							return;
						}
						goto IL_010b;
					}
				}
				goto end_IL_000e;
				IL_010b:
				val.GetResult();
				gameModeController.ChangeDataLayerFinishRequest(_003CswitchCtx_003E5__2.CurrentSwitchInstId);
				_003CswitchCtx_003E5__2.FinishDataLayerSwitch();
				callback?.Invoke(obj: true);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CswitchCtx_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CswitchCtx_003E5__2 = null;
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
	private struct _003CSwitchStreamingSource_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public AActor actor;

		public bool waitForStreaming;

		public bool bLockMovementDuringStreaming;

		public GameModeController _003C_003E4__this;

		public EMovementLockMode? movementLockModeAfterStreaming;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameModeController gameModeController = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_007d;
				}
				if (actor == null)
				{
					Log.Instance.Info((ELogModule)84, (ELogAuthor)62, "SwitchStreamingSource：Actor为空", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					if (GameModeModel.Instance.AttachStreamingSourcesToActor(actor))
					{
						if (waitForStreaming)
						{
							goto IL_007d;
						}
						goto IL_0152;
					}
					Log.Instance.Info((ELogModule)84, (ELogAuthor)62, "SwitchStreamingSource：AttachStreamingSourcesToActor异常", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				goto end_IL_000e;
				IL_007d:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						if (bLockMovementDuringStreaming)
						{
							MovementLockController.Instance.Lock(EMovementLockMode.All);
						}
						CustomPromise<bool> voxelPromise = new CustomPromise<bool>();
						CustomPromise<bool> streamingPromise = new CustomPromise<bool>();
						UniTask val = gameModeController.CheckWorldPartitionStreamingCompleted(voxelPromise, streamingPromise);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchStreamingSource_003Ed__77>(ref val2, ref this);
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
					if (bLockMovementDuringStreaming)
					{
						MovementLockController.Instance.Unlock();
					}
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)84, (ELogAuthor)62, "SwitchStreamingSource：等待流送源流送，发生异常", ex, default(ReadOnlySpan<(string, object)>));
					if (bLockMovementDuringStreaming)
					{
						MovementLockController.Instance.Unlock();
					}
					result = true;
					goto end_IL_000e;
				}
				goto IL_0152;
				IL_0152:
				if (movementLockModeAfterStreaming.HasValue)
				{
					EMovementLockMode valueOrDefault = movementLockModeAfterStreaming.GetValueOrDefault();
					MovementLockController.Instance.Lock(valueOrDefault);
				}
				result = true;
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

	public const int TOP_CONSUMING_COUNT = 20;

	private const int ONE_SECOND = 1000;

	private const int GAME_MODE_CTRL_THINKING_INDEX = 21;

	private bool IsApplicationDeactivated;

	private const int SANWANGFENG_INSTANCEID = 1550;

	public const int LOG_STREAMING_STUCK_INTERVAL = 60000;

	private const int RENDER_ASSET_ABORT_CHECK_DISTANCE_SQUARE = 10000;

	private float cellProgress;

	private bool HasOverrideQuality;

	private int LastGameQualityLevel = -1;

	private readonly Vector TmpLocation = Vector.Create();

	private const int DEFAULT_BLOCKER_TIMEOUT = 60000;

	private readonly List<(Func<UniTask> blocker, int timeout)> WorldDoneBlockers = new List<(Func<UniTask>, int)>();

	private bool IsWorldDoneBlockersExecuted;

	private static GameModeController? _Instance;

	public float? NetworkGlobalTimeDilation { get; private set; }

	public static GameModeController Instance => _Instance;

	public void SetNetworkGlobalTimeDilation(float? timeDilation)
	{
		NetworkGlobalTimeDilation = timeDilation;
		SyncTimeDilation();
	}

	public float GetTimeCheckDilation()
	{
		_ = NetworkGlobalTimeDilation.HasValue;
		return GetNetworkTimeDilation();
	}

	private float GetNetworkTimeDilation()
	{
		if (NetworkGlobalTimeDilation.HasValue)
		{
			if (!IsApplicationDeactivated)
			{
				return Time.Instance.TimeDilation * NetworkGlobalTimeDilation.Value;
			}
			return 0f;
		}
		return Time.Instance.TimeDilation;
	}

	private void SyncTimeDilation()
	{
		TimeStopPush val = TimeStopPush.Create();
		val.TimeDilation = GetNetworkTimeDilation();
		Net.Instance.Send((EPushMessageId)23501, (IMessage)(object)val);
	}

	public void AddWorldDoneBlocker(Func<UniTask> blocker, int timeout = 60000)
	{
		if (IsWorldDoneBlockersExecuted)
		{
			Log.Instance.Warn((ELogModule)84, (ELogAuthor)32, "'WorldDoneBlockers 已经执行完毕，新注册的 Blocker 将不会被执行！请检查调用时机", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			WorldDoneBlockers.Add((blocker, timeout));
		}
	}

	[AsyncStateMachine(typeof(_003CExecuteWorldDoneBlockers_003Ed__23))]
	private UniTask ExecuteWorldDoneBlockers()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteWorldDoneBlockers_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteWorldDoneBlockers_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteBlockerWithTimeout_003Ed__24))]
	private UniTask ExecuteBlockerWithTimeout(Func<UniTask> blocker, int timeout, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteBlockerWithTimeout_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.blocker = blocker;
		obj.timeout = timeout;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteBlockerWithTimeout_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteBlockerWithErrorHandler_003Ed__25))]
	private UniTask ExecuteBlockerWithErrorHandler(Func<UniTask> blocker, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteBlockerWithErrorHandler_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.blocker = blocker;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteBlockerWithErrorHandler_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override bool OnInit()
	{
		if (Info.Instance.IsMobilePlatform() || Info.Instance.IsGamepadPlatform())
		{
			Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)0, (Action)ApplicationHasDeactivated);
			Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)1, (Action)ApplicationHasReactivated);
		}
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Add(EEventName.SlowStreamingBySoar, (Delegate)new Action<bool>(OnSlowStreamingBySoar));
		if (UKuroStaticLibrary.IsWithEditor())
		{
			InitDataReport();
		}
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		return true;
	}

	private void ApplicationHasDeactivated()
	{
		IsApplicationDeactivated = true;
		if (Net.Instance.IsServerConnected())
		{
			TimeStopPush val = TimeStopPush.Create();
			val.TimeDilation = 0f;
			Net.Instance.Send((EPushMessageId)23501, (IMessage)(object)val);
			Log.Instance.Info((ELogModule)84, (ELogAuthor)55, "ApplicationHasDeactivated 发生时停协议", new ReadOnlySpan<(string, object)>(("TimeDilation", (object)Time.Instance.TimeDilation)));
		}
	}

	private void ApplicationHasReactivated()
	{
		IsApplicationDeactivated = false;
		if (Net.Instance.IsServerConnected())
		{
			SyncTimeDilation();
			Log.Instance.Info((ELogModule)84, (ELogAuthor)55, "ApplicationHasReactivated 发生时停协议", new ReadOnlySpan<(string, object)>(("TimeDilation", (object)Time.Instance.TimeDilation)));
		}
	}

	protected override bool OnClear()
	{
		NetworkGlobalTimeDilation = null;
		IsApplicationDeactivated = false;
		if (Info.Instance.IsMobilePlatform() || Info.Instance.IsGamepadPlatform())
		{
			Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)0, (Action)ApplicationHasDeactivated);
			Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)1, (Action)ApplicationHasReactivated);
		}
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Remove(EEventName.SlowStreamingBySoar, (Delegate)new Action<bool>(OnSlowStreamingBySoar));
		ResetRenderAssetsQuery();
		return true;
	}

	private void OnClearWorld()
	{
		GameModeModel.Instance.RenderAssetDone = false;
	}

	private void ForceLowMemDeviceStreamingLowIfSanWangFengInstance(bool isSet)
	{
		if (!UKuroStaticLibrary.IsLowMemoryDevice())
		{
			return;
		}
		if (isSet)
		{
			HasOverrideQuality = true;
			LastGameQualityLevel = UKismetSystemLibrary.GetConsoleVariableIntValue("sg.KuroRenderQuality");
			if (LastGameQualityLevel > 1)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "sg.KuroRenderQuality 1", (APlayerController)null);
			}
			if (!GameSettingsDeviceRender.Instance.IsTargetBaseProfile("IPad", fullMatch: false))
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Streaming.RuntimeLODBiasDeviceMappingIndices 274432", (APlayerController)null);
			}
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.DepthOfFieldQuality 0", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ScreenSizeCullRatioFactor 85.0", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.StaticMeshLODDistanceScale 2.5", (APlayerController)null);
		}
		else if (HasOverrideQuality)
		{
			HasOverrideQuality = false;
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"sg.KuroRenderQuality ${LastGameQualityLevel}", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Streaming.RuntimeLODBiasDeviceMappingIndices 274960", (APlayerController)null);
		}
	}

	public bool SetGameModeData(int id, SceneMode sceneMode)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Invalid comparison between Unknown and I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		GameModeModel instance = GameModeModel.Instance;
		Nullable config = ConfigInstanceDungeonById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)3, "[GameModeController.InitGameModeData] 不存在副本表id:", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return false;
		}
		WorldMapConfig instance2 = WorldMapConfig.Instance;
		InstanceDungeon value = config.Value;
		Nullable akiMapSourceConfig = instance2.GetAkiMapSourceConfig(value.MapConfigId);
		if (!akiMapSourceConfig.HasValue)
		{
			Log instance3 = Log.Instance;
			value = config.Value;
			(string, object) reference = ("MapConfigId", value.MapConfigId);
			instance3.Error((ELogModule)83, (ELogAuthor)3, "[WorldGlobal.LoadMapFromInstanceDungeon] 不存在Id", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		instance.HasGameModeData = true;
		AkiMapSource value2 = akiMapSourceConfig.Value;
		instance.MapPath = value2.MapPath.ToString();
		instance.IsMulti = (int)sceneMode == 1;
		instance.Mode = sceneMode;
		value = config.Value;
		instance.InstanceType = (InstanceType)value.InstType;
		instance.MapConfig = akiMapSourceConfig.Value;
		value = config.Value;
		instance.MapId = value.MapConfigId;
		value2 = akiMapSourceConfig.Value;
		instance.LoadMapMode = (ELoadMapMode)value2.LoadMapMode;
		instance.SetInstanceDungeon(id);
		CreatureModel.Instance.EnableEntityLog = (int)instance.InstanceType != 1;
		EventSystem.Instance.Emit(EEventName.OnSetGameModeDataDone);
		return true;
	}

	public bool CheckIsSameMapTravel(int targetDungeonId)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigInstanceDungeonById.GetConfig(targetDungeonId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)19, "[GameModeController.CheckIsSameMapTravel] 不存在副本表id:", new ReadOnlySpan<(string, object)>(("id", (object)targetDungeonId)));
			return false;
		}
		WorldMapConfig instance = WorldMapConfig.Instance;
		InstanceDungeon value = config.Value;
		Nullable akiMapSourceConfig = instance.GetAkiMapSourceConfig(value.MapConfigId);
		if (!akiMapSourceConfig.HasValue)
		{
			Log instance2 = Log.Instance;
			value = config.Value;
			(string, object) reference = ("MapConfigId", value.MapConfigId);
			instance2.Error((ELogModule)83, (ELogAuthor)3, "[GameModeController.CheckIsSameMapTravel] 不存在Id", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		string mapPath = GameModeModel.Instance.MapPath;
		AkiMapSource value2 = akiMapSourceConfig.Value;
		return mapPath == value2.MapPath;
	}

	[AsyncStateMachine(typeof(_003CLoad_003Ed__35))]
	public UniTask Load(SceneInformation sceneInformation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoad_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sceneInformation = sceneInformation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoad_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateStat(string name)
	{
		Stat.CreateNoFlameGraph(name, "", "");
	}

	[AsyncStateMachine(typeof(_003CChange_003Ed__37))]
	public UniTask Change(ChangeSceneModeNotify data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CChange_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChange_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RegisterDataLayerChange()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeModel.Instance.UseWorldPartition)
		{
			return;
		}
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UDataLayerSubsystem.StaticClass()));
		UDataLayerSubsystem val = (UDataLayerSubsystem)(object)((subsystem is UDataLayerSubsystem) ? subsystem : null);
		if (val != null)
		{
			if (!GameModeModel.Instance.HasDataLayer(((object)WorldDefine.SpecificVolumeDatalayer1/*cast due to constrained. prefix*/).ToString()))
			{
				RenderModuleController.Instance.SetWorldPartitionDataLayerState(((object)WorldDefine.SpecificVolumeDatalayer1/*cast due to constrained. prefix*/).ToString(), isEnable: false);
			}
			if (!GameModeModel.Instance.HasDataLayer(((object)WorldDefine.SpecificVolumeDatalayer2/*cast due to constrained. prefix*/).ToString()))
			{
				RenderModuleController.Instance.SetWorldPartitionDataLayerState(((object)WorldDefine.SpecificVolumeDatalayer2/*cast due to constrained. prefix*/).ToString(), isEnable: false);
			}
			val.OnGlobalDataLayerActivationStateChanged.Add((Action<FName, bool>)OnDatalayerChange);
			Log.Instance.Info((ELogModule)84, (ELogAuthor)71, "注册DataLayer变化监听", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Log.Instance.Error((ELogModule)84, (ELogAuthor)71, "注册DataLayer变化监听失败", new ReadOnlySpan<(string, object)>(("DatalayerSubSystem", (object)val)));
		}
	}

	private void OnDatalayerChange(FName datalayerLabel, bool bIsActive)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (bIsActive && datalayerLabel != FName.NAME_None && (datalayerLabel == WorldDefine.SpecificVolumeDatalayer1 || datalayerLabel == WorldDefine.SpecificVolumeDatalayer2) && !GameModeModel.Instance.HasDataLayer(((object)datalayerLabel/*cast due to constrained. prefix*/).ToString()))
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)71, "DataLayer在业务端未激活", new ReadOnlySpan<(string, object)>(("Datalayer", (object)datalayerLabel)));
			RenderModuleController.Instance.SetWorldPartitionDataLayerState(((object)datalayerLabel/*cast due to constrained. prefix*/).ToString(), isEnable: false);
		}
	}

	public void PreventEntityFalling()
	{
		DeadReviveModel.Instance.SetSkipFallInjure(ESkipFallInjureReason.GameMode, skip: true);
		CharacterTeleportLockHelper.Lock(ECharacterTeleportLockReason.ChangeMode);
	}

	public void EnableEntityFalling()
	{
		DeadReviveModel.Instance.SetSkipFallInjure(ESkipFallInjureReason.GameMode, skip: false);
		CharacterTeleportLockHelper.Unlock(ECharacterTeleportLockReason.ChangeMode);
	}

	public void PrintWorldPartitionDebugInfo(UWorldPartitionStreamingSourceComponent streamingSourceComponent, TArray<FName>? inDataLayerLabels, bool bUseGridLoadingRange, float radius, bool bRequirePhysics)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (streamingSourceComponent == null)
		{
			Log.Instance.Error((ELogModule)84, (ELogAuthor)71, "WorldPartitionStreamingSourceComponent不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!(UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass())) is UWorldPartitionSubsystem))
		{
			Log.Instance.Error((ELogModule)84, (ELogAuthor)71, "WorldPartitionSubsystem不存在", default(ReadOnlySpan<(string, object)>));
		}
		streamingSourceComponent.LogStreamingStuckInfo2(inDataLayerLabels ?? new TArray<FName>(), bUseGridLoadingRange, radius, bRequirePhysics);
	}

	public void SwitchDataLayer(IList<string> unloadDataLayers, IList<string> activateDataLayers, Action<bool>? callback = null, string? sequencePath = null, string? sequenceMarkBeforeModifyMaterial = null, string? materialDataForLoadedLayers = null, string? materialDataForUnloadLayers = null)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		AwaitSwitchDataLayer(unloadDataLayers, activateDataLayers, callback, sequencePath, sequenceMarkBeforeModifyMaterial, materialDataForLoadedLayers, materialDataForUnloadLayers);
	}

	private void OnInterruptDataLayerSwitchTask()
	{
		Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:Task被打断,触发OnInterrupt收尾", default(ReadOnlySpan<(string, object)>));
		InterruptDataLayerSwitch();
	}

	public void InterruptDataLayerSwitch()
	{
		Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:打断DataLayer切换(InterruptDataLayerSwitch)", default(ReadOnlySpan<(string, object)>));
		GameModeModel.Instance?.SwitchDataLayerContext.AbortDataLayerSwitch();
	}

	[AsyncStateMachine(typeof(_003CAwaitSwitchDataLayer_003Ed__46))]
	public UniTask AwaitSwitchDataLayer(IList<string> unloadDataLayers, IList<string> activateDataLayers, Action<bool>? callback = null, string? sequencePath = null, string? sequenceMarkBeforeModifyMaterial = null, string? materialDataForLoadedLayers = null, string? materialDataForUnloadLayers = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		_003CAwaitSwitchDataLayer_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.unloadDataLayers = unloadDataLayers;
		obj.activateDataLayers = activateDataLayers;
		obj.callback = callback;
		obj.sequencePath = sequencePath;
		obj.sequenceMarkBeforeModifyMaterial = sequenceMarkBeforeModifyMaterial;
		obj.materialDataForLoadedLayers = materialDataForLoadedLayers;
		obj.materialDataForUnloadLayers = materialDataForUnloadLayers;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAwaitSwitchDataLayer_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private AsyncTask CreateSwitchDataLayerTask(IList<string> unloadDataLayers, IList<string> activateDataLayers, Action<bool>? callback = null, string? sequencePath = null, string? sequenceMarkBeforeModifyMaterial = null, string? materialDataForLoadedLayers = null, string? materialDataForUnloadLayers = null)
	{
		_003C_003Ec__DisplayClass47_0 CS_0024_003C_003E8__locals32 = new _003C_003Ec__DisplayClass47_0();
		CS_0024_003C_003E8__locals32._003C_003E4__this = this;
		CS_0024_003C_003E8__locals32.unloadDataLayers = unloadDataLayers;
		CS_0024_003C_003E8__locals32.activateDataLayers = activateDataLayers;
		CS_0024_003C_003E8__locals32.callback = callback;
		CS_0024_003C_003E8__locals32.sequencePath = sequencePath;
		CS_0024_003C_003E8__locals32.sequenceMarkBeforeModifyMaterial = sequenceMarkBeforeModifyMaterial;
		CS_0024_003C_003E8__locals32.materialDataForLoadedLayers = materialDataForLoadedLayers;
		CS_0024_003C_003E8__locals32.materialDataForUnloadLayers = materialDataForUnloadLayers;
		if (!StringUtils.IsBlank(CS_0024_003C_003E8__locals32.materialDataForLoadedLayers) || !StringUtils.IsBlank(CS_0024_003C_003E8__locals32.materialDataForUnloadLayers))
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:选择材质过渡切换模式", default(ReadOnlySpan<(string, object)>));
			CS_0024_003C_003E8__locals32.runner = () =>
			{
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				return CS_0024_003C_003E8__locals32._003C_003E4__this.RunMaterialSwitchTask(CS_0024_003C_003E8__locals32.unloadDataLayers, CS_0024_003C_003E8__locals32.activateDataLayers, CS_0024_003C_003E8__locals32.callback, CS_0024_003C_003E8__locals32.sequencePath, CS_0024_003C_003E8__locals32.sequenceMarkBeforeModifyMaterial, CS_0024_003C_003E8__locals32.materialDataForLoadedLayers, CS_0024_003C_003E8__locals32.materialDataForUnloadLayers);
			};
		}
		else if (!StringUtils.IsBlank(CS_0024_003C_003E8__locals32.sequencePath))
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:选择序列切换模式", default(ReadOnlySpan<(string, object)>));
			CS_0024_003C_003E8__locals32.runner = () =>
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				return CS_0024_003C_003E8__locals32._003C_003E4__this.RunLevelSeqSwitchTask(CS_0024_003C_003E8__locals32.unloadDataLayers, CS_0024_003C_003E8__locals32.activateDataLayers, CS_0024_003C_003E8__locals32.sequencePath, CS_0024_003C_003E8__locals32.callback);
			};
		}
		else
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:选择普通切换模式", default(ReadOnlySpan<(string, object)>));
			CS_0024_003C_003E8__locals32.runner = () =>
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				return CS_0024_003C_003E8__locals32._003C_003E4__this.RunNormalSwitchTask(CS_0024_003C_003E8__locals32.unloadDataLayers, CS_0024_003C_003E8__locals32.activateDataLayers, CS_0024_003C_003E8__locals32.callback);
			};
		}
		return new AsyncTask("SwitchDataLayer", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass47_0._003C_003CCreateSwitchDataLayerTask_003Eb__3_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass47_0._003C_003CCreateSwitchDataLayerTask_003Eb__3_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals32;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass47_0._003C_003CCreateSwitchDataLayerTask_003Eb__3_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}, null, null, new TaskInterruptOptions(ETaskPriority.Normal, interruptible: true, OnInterruptDataLayerSwitchTask));
	}

	private void PrepareSwitchDataLayer()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int num;
		InstanceDungeon valueOrDefault;
		if (!instanceDungeon.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = instanceDungeon.GetValueOrDefault();
			num = valueOrDefault.Id;
		}
		(string, object) reference = ("InstId", num);
		instance.Info((ELogModule)84, (ELogAuthor)40, "GameMode:准备切换DataLayer", new ReadOnlySpan<(string, object)>(in reference));
		instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int? num2;
		if (!instanceDungeon.HasValue)
		{
			num2 = null;
		}
		else
		{
			valueOrDefault = instanceDungeon.GetValueOrDefault();
			num2 = valueOrDefault.Id;
		}
		int? num3 = num2;
		if ((!num3.HasValue || num3.GetValueOrDefault() == 0) ? true : false)
		{
			Log instance2 = Log.Instance;
			instanceDungeon = GameModeModel.Instance.InstanceDungeon;
			int? num4;
			if (!instanceDungeon.HasValue)
			{
				num4 = null;
			}
			else
			{
				valueOrDefault = instanceDungeon.GetValueOrDefault();
				num4 = valueOrDefault.Id;
			}
			(string, object) reference2 = ("InstId", num4);
			instance2.Error((ELogModule)84, (ELogAuthor)40, "切换DataLayer:InstId为0或空", new ReadOnlySpan<(string, object)>(in reference2));
		}
		DataLayerSwitchContext switchDataLayerContext = GameModeModel.Instance.SwitchDataLayerContext;
		switchDataLayerContext.ResetDataLayerSwitchAbort();
		instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int currentSwitchInstId;
		if (!instanceDungeon.HasValue)
		{
			currentSwitchInstId = 0;
		}
		else
		{
			valueOrDefault = instanceDungeon.GetValueOrDefault();
			currentSwitchInstId = valueOrDefault.Id;
		}
		switchDataLayerContext.BeginDataLayerSwitch(currentSwitchInstId);
	}

	private bool CheckAndTryFakeSwitchDataLayer(IList<string> unloadDataLayers, IList<string> activateDataLayers, Action<bool>? callback = null)
	{
		AutoRunModel instance = AutoRunModel.Instance;
		if (instance != null && instance.IsInLogicTreeGmMode())
		{
			FakeSwitchDataLayerInternal(unloadDataLayers, activateDataLayers, GameModeModel.Instance.SwitchDataLayerContext.CurrentSwitchInstId, callback);
			return true;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CRunNormalSwitchTask_003Ed__50))]
	private UniTask RunNormalSwitchTask(IList<string> unloadDataLayers, IList<string> activateDataLayers, Action<bool>? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRunNormalSwitchTask_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.unloadDataLayers = unloadDataLayers;
		obj.activateDataLayers = activateDataLayers;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunNormalSwitchTask_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunLevelSeqSwitchTask_003Ed__51))]
	private UniTask RunLevelSeqSwitchTask(IList<string> unloadDataLayers, IList<string> activateDataLayers, string sequencePath, Action<bool>? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CRunLevelSeqSwitchTask_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.unloadDataLayers = unloadDataLayers;
		obj.activateDataLayers = activateDataLayers;
		obj.sequencePath = sequencePath;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunLevelSeqSwitchTask_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunMaterialSwitchTask_003Ed__52))]
	private UniTask RunMaterialSwitchTask(IList<string> unloadDataLayers, IList<string> activateDataLayers, Action<bool>? callback = null, string? sequencePath = null, string? sequenceMarkBeforeModifyMaterial = null, string? materialDataForLoadedLayers = null, string? materialDataForUnloadLayers = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		_003CRunMaterialSwitchTask_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.unloadDataLayers = unloadDataLayers;
		obj.activateDataLayers = activateDataLayers;
		obj.callback = callback;
		obj.sequencePath = sequencePath;
		obj.sequenceMarkBeforeModifyMaterial = sequenceMarkBeforeModifyMaterial;
		obj.materialDataForLoadedLayers = materialDataForLoadedLayers;
		obj.materialDataForUnloadLayers = materialDataForUnloadLayers;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunMaterialSwitchTask_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNormalSwitchDataLayerInternal_003Ed__53))]
	private UniTask NormalSwitchDataLayerInternal(IList<string> unloadDataLayers, IList<string> activateDataLayers, bool bEnterLoadingMode = true, bool bWaitingRenderAssetDone = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CNormalSwitchDataLayerInternal_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.unloadDataLayers = unloadDataLayers;
		obj.activateDataLayers = activateDataLayers;
		obj.bEnterLoadingMode = bEnterLoadingMode;
		obj.bWaitingRenderAssetDone = bWaitingRenderAssetDone;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNormalSwitchDataLayerInternal_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FakeSwitchDataLayerInternal(IList<string> unloadDataLayers, IList<string> activateDataLayers, int instId, Action<bool>? callback = null)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("卸载的DataLayer", (unloadDataLayers != null && unloadDataLayers.Count > 0) ? string.Join(",", unloadDataLayers) : "");
		buffer[1] = ("加载的DataLayer", (activateDataLayers != null && activateDataLayers.Count > 0) ? string.Join(",", activateDataLayers) : "");
		instance.Info((ELogModule)84, (ELogAuthor)30, "伪切换DataLayer:(开始)", (ReadOnlySpan<(string, object)>)buffer);
		Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "伪切换DataLayer:更新缓存的DataLayer变更信息", default(ReadOnlySpan<(string, object)>));
		AutoRunModel.Instance.UpdateCachedDataLayerInfo(activateDataLayers, unloadDataLayers);
		Log.Instance.Info((ELogModule)84, (ELogAuthor)40, "伪切换DataLayer:通知服务器切换完成", default(ReadOnlySpan<(string, object)>));
		ChangeDataLayerFinishRequest(instId);
		Log.Instance.Info((ELogModule)84, (ELogAuthor)30, "伪切换DataLayer:(完成)", default(ReadOnlySpan<(string, object)>));
		GameModeModel.Instance?.SwitchDataLayerContext.FinishDataLayerSwitch();
		callback?.Invoke(obj: true);
	}

	public bool IsInInstance()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		return (int)GameModeModel.Instance.InstanceType >= 2;
	}

	public bool CanLoadEntity()
	{
		GameModeModel instance = GameModeModel.Instance;
		if (instance.WorldDone && !instance.IsTeleport)
		{
			return !instance.ChangeModeState;
		}
		return false;
	}

	public void BeforeLoadMap()
	{
		GameModeModel.Instance.BeginLoadMapPromise.SetResult(value: true);
	}

	public void InitAllPlayerStarts()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		TArray<AActor> val = new TArray<AActor>();
		UGameplayStatics.GetAllActorsOfClass((UObject)(object)GlobalData.World, TSubclassOf<AActor>.op_Implicit(APlayerStart.StaticClass()), ref val);
		GameModeModel.Instance.ClearPlayerStart();
		if (val.Num() > 0)
		{
			for (int i = 0; i < val.Num(); i++)
			{
				GameModeModel instance = GameModeModel.Instance;
				AActor val2 = val.Get(i);
				instance.AddPlayerStart((APlayerStart)(object)((val2 is APlayerStart) ? val2 : null));
			}
		}
	}

	public void AfterLoadMap()
	{
		InitAllPlayerStarts();
		GameModeModel.Instance.OpenLevelPromise.SetResult(value: true);
	}

	protected override void OnTick(float delta)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeModel.Instance.IsMulti || CombatMessageModel.Instance.AnyEntityInFight)
		{
			Heartbeat.Instance.SetHeartBeatMode(HeartbeatDefine.EHeartBeatType.BattleHeartBeat);
		}
		else
		{
			Heartbeat.Instance.SetHeartBeatMode(HeartbeatDefine.EHeartBeatType.NormalHeartBeat);
		}
		if (GameModeModel.Instance.UseWorldPartition && GameModeModel.Instance.WorldDone && !GameModeModel.Instance.IsTeleport)
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			if (baseCharacter != null && ((UnrealObject)baseCharacter).IsValid())
			{
				FTransformDouble val = ((AActor)Global.BaseCharacter).D_GetTransform();
				GameModeModel.Instance.UpdateBornLocation(val.GetLocation());
			}
		}
	}

	public void AfterTick(float delta)
	{
		ITimeDilationData cacheTimeDilationValue = GameModeModel.Instance.GetCacheTimeDilationValue();
		if (cacheTimeDilationValue != null)
		{
			BroadcastTimeDilation(cacheTimeDilationValue.TimeDilation);
		}
	}

	private void OnSlowStreamingBySoar(bool bSlow)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, bSlow ? "wp.Runtime.EnableGridBlackList true" : "wp.Runtime.EnableGridBlackList false", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, bSlow ? "r.CLV.Freeze 1" : "r.CLV.Freeze 0", (APlayerController)null);
	}

	public void PrintLoadDetail(FVectorDouble bornLocation)
	{
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected Obj, but got Unknown
		LogProfiler loadWorldProfiler = GameModeModel.Instance.LoadWorldProfiler;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("MapPath", GameModeModel.Instance.MapPath);
		buffer[1] = ("耗时", ((object)loadWorldProfiler).ToString());
		instance.Info((ELogModule)83, (ELogAuthor)3, "加载详情", (ReadOnlySpan<(string, object)>)buffer);
		List<(string, int)> resourcesLoadTime = PreloadModelNew.Instance.ResourcesLoadTime;
		resourcesLoadTime.Sort(((string, int) a, (string, int) b) => b.Item2.CompareTo(a.Item2));
		if (UKuroStaticLibrary.IsWithEditor())
		{
			float pIEStartTimeInSeconds = UKuroStaticLibrary.GetPIEStartTimeInSeconds();
			float platformTimeInSeconds = UKuroStaticLibrary.GetPlatformTimeInSeconds();
			Log.Instance.Info((ELogModule)84, (ELogAuthor)110, "[LoadPhase] LoadingTime Start", new ReadOnlySpan<(string, object)>(("time", (object)pIEStartTimeInSeconds)));
			Log.Instance.Info((ELogModule)84, (ELogAuthor)110, "[LoadPhase] LoadingTime End", new ReadOnlySpan<(string, object)>(("time", (object)platformTimeInSeconds)));
			string commandLine = UKismetSystemLibrary.GetCommandLine();
			string value = GetCmdValue(commandLine, "-KuroPipelineTag=");
			string value2 = GetCmdValue(commandLine, "-KuroTsSilentLoginTestFile=").Replace('/', '\\').Split('\\')[^1];
			string text = Json.Stringify((object)new Dictionary<string, object>
			{
				["Version"] = BaseConfigController.Instance.GetVersionString(),
				["LoadingTime"] = platformTimeInSeconds - pIEStartTimeInSeconds,
				["MapPath"] = GameModeModel.Instance.MapPath,
				["BornLocation"] = ((object)bornLocation/*cast due to constrained. prefix*/).ToString(),
				["TestName"] = value2,
				["PipelineTag"] = value
			}, (JsonSerializerOptions)null);
			Log.Instance.Info((ELogModule)84, (ELogAuthor)77, "UE_TraceProfile_Event", new ReadOnlySpan<(string, object)>(("value", (object)text)));
			if (FThinkingAnalyticsForCSharp.Track("UE_TraceProfile_Event", text, 21))
			{
				TimerSystemInstance instance2 = TimerSystem.Instance;
				TTimerAction val = _003C_003Ec._003C_003E9__63_2;
				if (val == null)
				{
					TTimerAction val2 = (float _) =>
					{
						FThinkingAnalyticsForCSharp.Flush(21);
					};
					_003C_003Ec._003C_003E9__63_2 = val2;
					val = val2;
				}
				instance2.Next(val, (Stat)null, (string)null);
			}
			else
			{
				Log.Instance.Warn((ELogModule)84, (ELogAuthor)77, "TraceProfile report fail", default(ReadOnlySpan<(string, object)>));
			}
		}
		if (PreloadModelNew.Instance.LoadAssetOneByOneState)
		{
			for (int num = 0; num < 20 && num < resourcesLoadTime.Count; num++)
			{
				(string, int) tuple = resourcesLoadTime[num];
				int item = tuple.Item2;
				string item2 = ((item >= 1000) ? $"{item / 1000} s" : $"{item} ms");
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("耗时", item2);
				buffer2[1] = ("资源路径", tuple.Item1);
				instance3.Info((ELogModule)83, (ELogAuthor)3, "资源耗时Top20", (ReadOnlySpan<(string, object)>)buffer2);
			}
			PreloadModelNew.Instance.ClearResourcesLoadTime();
		}
		static string GetCmdValue(string text2, string startStr)
		{
			int num2 = text2.IndexOf(startStr);
			if (num2 != -1)
			{
				int num3 = text2.IndexOf(' ', num2 + startStr.Length);
				return text2.Substring(num2 + startStr.Length, (num3 == -1) ? (text2.Length - num2 - startStr.Length) : (num3 - num2 - startStr.Length));
			}
			return "";
		}
	}

	private void InitDataReport()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		ITDConfig obj = BaseConfigModel.Instance.EntryJson?.TDCfg;
		string serverUrl = obj?.URL ?? "https://cn-datareceiver.aki-game.com";
		string appId = obj?.AppID ?? "0d45e80772374d95a961daf5316265e3";
		if (obj == null)
		{
			Log.Instance.Warn((ELogModule)84, (ELogAuthor)77, "Thinking Analytics init fail, TDCfg is empty", default(ReadOnlySpan<(string, object)>));
		}
		int maxNumInBatch = 1000;
		if (!UThinkingAnalytics.HasInstanceInitialized(21))
		{
			FCreateInstanceParam val = new FCreateInstanceParam
			{
				Index = 21,
				ServerUrl = serverUrl,
				AppId = appId,
				DistinctId = UThinkingAnalytics.GetMachineID(),
				AccountId = "",
				LogDisplayName = "GameController",
				SaveDBPath = "",
				MaxNumInBatch = maxNumInBatch,
				Mode = (TAMode)0,
				SaveMode = (ESaveMode)0,
				FlushTimeInterval = 0f,
				bUseUtf8 = true,
				bLogInitEnable = false,
				bImmediateSave = false,
				bRuntimeInstance = true,
				ExitWaitTime = 1f,
				MaxPendingLog = 1000,
				SendHttpTimeout = 10000f,
				bExitFlush = true,
				CalibrateIntervalTime = 10f,
				bCalibratedStopTimer = true,
				bEnableCompressPlusOneLen = true
			};
			if (!UThinkingAnalytics.CreateSimpleInstance(ref val))
			{
				Log.Instance.Warn((ELogModule)84, (ELogAuthor)77, "Thinking Analytics instance create fail", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	public bool SetGamePaused(bool bPaused, string reason, float unPausedTimeDilation = 1f)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		Time.Instance.OriginTimeDilation = unPausedTimeDilation;
		HashSet<string> gamePausedReasons = GameModeModel.Instance.GamePausedReasons;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("bPaused", bPaused);
		buffer[1] = ("reason", reason);
		buffer[2] = ("unPausedTimeDilation", unPausedTimeDilation);
		instance.Info((ELogModule)84, (ELogAuthor)55, "时停:调用真时停", (ReadOnlySpan<(string, object)>)buffer);
		if (GameModeModel.Instance.ForceDisableGamePaused)
		{
			Log.Instance.Info((ELogModule)84, (ELogAuthor)55, "时停:缓存真时停:由于强制设置时停", default(ReadOnlySpan<(string, object)>));
			if (!bPaused)
			{
				if (gamePausedReasons.Contains(reason))
				{
					gamePausedReasons.Remove(reason);
				}
				return false;
			}
			if (!gamePausedReasons.Contains(reason))
			{
				gamePausedReasons.Add(reason);
			}
		}
		UWorldSubsystem worldSubsystem = USubsystemBlueprintLibrary.GetWorldSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroGameBudgetSubSystem.StaticClass()));
		UKuroGameBudgetSubSystem val = (UKuroGameBudgetSubSystem)(object)((worldSubsystem is UKuroGameBudgetSubSystem) ? worldSubsystem : null);
		if (bPaused)
		{
			if (gamePausedReasons.Contains(reason))
			{
				Log.Instance.Info((ELogModule)84, (ELogAuthor)55, "时停:已存在该时停", default(ReadOnlySpan<(string, object)>));
				return true;
			}
			gamePausedReasons.Add(reason);
			TickSystem.Instance.IsPaused = true;
			EventSystem.Instance.Emit(EEventName.TsSyncTickPauseState, TickSystem.Instance.IsSetPaused);
			UKuroGameBudgetAllocatorCSharpInterface.SetPauseFrame((ulong)UKismetSystemLibrary.GetFrameCount());
			SetTimeDilation(0f, ETimeDilationType.Pause);
			Time.Instance.LastPauseTimeFrame = Time.Instance.Frame;
			Log.Instance.Info((ELogModule)84, (ELogAuthor)55, "时停:执行真时停", default(ReadOnlySpan<(string, object)>));
			EventSystem.Instance.Emit(EEventName.OnSetGamePaused, p1: true);
			if (val != null)
			{
				val.SetGamePaused(bPaused);
			}
			return UGameplayStatics.SetGamePaused((UObject)(object)GlobalData.World, true);
		}
		if (gamePausedReasons.Contains(reason))
		{
			gamePausedReasons.Remove(reason);
		}
		if (gamePausedReasons.Count == 0)
		{
			TickSystem.Instance.IsPaused = false;
			EventSystem.Instance.Emit(EEventName.TsSyncTickPauseState, TickSystem.Instance.IsSetPaused);
			SetTimeDilation(unPausedTimeDilation, ETimeDilationType.Pause);
			Time.Instance.LastResumeTimeFrame = Time.Instance.Frame;
			Log.Instance.Info((ELogModule)84, (ELogAuthor)55, "时停:解除真时停", default(ReadOnlySpan<(string, object)>));
			EventSystem.Instance.Emit(EEventName.OnSetGamePaused, p1: false);
			if (val != null)
			{
				val.SetGamePaused(bPaused);
			}
			return UGameplayStatics.SetGamePaused((UObject)(object)GlobalData.World, false);
		}
		return true;
	}

	public void CheckAndUpdateGamePaused()
	{
		HashSet<string> gamePausedReasons = GameModeModel.Instance.GamePausedReasons;
		Log.Instance.Info((ELogModule)84, (ELogAuthor)46, "时停:调用真时停检查", default(ReadOnlySpan<(string, object)>));
		if (gamePausedReasons.Count == 0)
		{
			TickSystem.Instance.IsPaused = false;
			EventSystem.Instance.Emit(EEventName.TsSyncTickPauseState, TickSystem.Instance.IsSetPaused);
			SetTimeDilation(1f, ETimeDilationType.Pause);
			Time.Instance.LastResumeTimeFrame = Time.Instance.Frame;
			Log.Instance.Info((ELogModule)84, (ELogAuthor)55, "时停:gamePausedReasons = 0,解除真时停", default(ReadOnlySpan<(string, object)>));
			EventSystem.Instance.Emit(EEventName.OnSetGamePaused, p1: false);
			UGameplayStatics.SetGamePaused((UObject)(object)GlobalData.World, false);
		}
	}

	public void ForceDisableGamePaused(bool value)
	{
		if (value)
		{
			GameModeModel.Instance.ForceDisableGamePaused = true;
			TickSystem.Instance.IsPaused = false;
			EventSystem.Instance.Emit(EEventName.TsSyncTickPauseState, TickSystem.Instance.IsSetPaused);
			SetTimeDilation(1f, ETimeDilationType.Teleport);
			Time.Instance.LastResumeTimeFrame = Time.Instance.Frame;
			Log.Instance.Info((ELogModule)84, (ELogAuthor)55, "时停:强制解除真时停", new ReadOnlySpan<(string, object)>(("timeDilation", (object)Time.Instance.OriginTimeDilation)));
			EventSystem.Instance.Emit(EEventName.OnSetGamePaused, p1: false);
			UGameplayStatics.SetGamePaused((UObject)(object)GlobalData.World, false);
			return;
		}
		GameModeModel.Instance.ForceDisableGamePaused = false;
		if (GameModeModel.Instance.GamePausedReasons.Count > 0)
		{
			TickSystem.Instance.IsPaused = true;
			EventSystem.Instance.Emit(EEventName.TsSyncTickPauseState, TickSystem.Instance.IsSetPaused);
			UKuroGameBudgetAllocatorCSharpInterface.SetPauseFrame((ulong)UKismetSystemLibrary.GetFrameCount());
			SetTimeDilation(1f, ETimeDilationType.Teleport);
			Time.Instance.LastPauseTimeFrame = Time.Instance.Frame;
			Log.Instance.Info((ELogModule)84, (ELogAuthor)55, "时停:恢复强制解除, Set中存在reason, 执行真时停", default(ReadOnlySpan<(string, object)>));
			EventSystem.Instance.Emit(EEventName.OnSetGamePaused, p1: true);
			UGameplayStatics.SetGamePaused((UObject)(object)GlobalData.World, true);
		}
		else
		{
			SetTimeDilation(1f, ETimeDilationType.Teleport);
			Instance.CheckAndUpdateGamePaused();
			Log.Instance.Info((ELogModule)84, (ELogAuthor)55, "时停:恢复强制解除, Set中不存在reason, 不执行真时停", new ReadOnlySpan<(string, object)>(("timeDilation", (object)Time.Instance.OriginTimeDilation)));
		}
	}

	public void SetTimeDilation(float timeDilation, ETimeDilationType timeDilationType = ETimeDilationType.Default)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("timeDilation", timeDilation);
		buffer[1] = ("timeDilationType", timeDilationType);
		instance.Info((ELogModule)84, (ELogAuthor)55, "时停:调用假时停", (ReadOnlySpan<(string, object)>)buffer);
		Dictionary<ETimeDilationType, float> timeDilationMap = GameModeModel.Instance.TimeDilationMap;
		if (timeDilation == 1f)
		{
			timeDilationMap.Remove(timeDilationType);
		}
		else
		{
			timeDilationMap[timeDilationType] = timeDilation;
		}
		if (GameModeModel.Instance.ForceDisableGamePaused)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("timeDilation", timeDilation);
			buffer2[1] = ("timeDilationType", timeDilationType);
			instance2.Info((ELogModule)84, (ELogAuthor)46, "时停:由于在传送过程中，不执行假时停，只保存", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		float num = 1f;
		float num2 = 1f;
		foreach (KeyValuePair<ETimeDilationType, float> item in timeDilationMap)
		{
			num *= item.Value;
			if ((item.Key & ETimeDilationType.PhantomBattleArena) == 0)
			{
				num2 *= item.Value;
			}
		}
		if ((double)num < 1E-08)
		{
			num = 0f;
		}
		if ((double)num2 < 1E-08)
		{
			num2 = 0f;
		}
		if ((timeDilationType & ETimeDilationType.PhantomBattleArena) == 0)
		{
			Time.Instance.OriginTimeDilation = num2;
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
		buffer3[0] = ("finalDilation", num);
		buffer3[1] = ("finalDilationWithoutPause", num2);
		buffer3[2] = ("Time.OriginTimeDilation", Time.Instance.OriginTimeDilation);
		instance3.Info((ELogModule)84, (ELogAuthor)55, "时停:假时停计算后的值", (ReadOnlySpan<(string, object)>)buffer3);
		if (TickSystem.Instance.IsSetPaused && !TickSystem.Instance.IsPaused)
		{
			GameModeModel.Instance.SetCacheTimeDilationValue(num);
		}
		else
		{
			BroadcastTimeDilation(num);
		}
	}

	private void BroadcastTimeDilation(float finalDilation)
	{
		GameModeModel.Instance.ClearCacheTimeDilationValue();
		Time.Instance.SetTimeDilation(finalDilation);
		TimeOfDayController.Instance.ChangeTimeScale(finalDilation);
		CharacterController.Instance.SetTimeDilation(finalDilation);
		FormationDataController.Instance.SetTimeDilation(finalDilation);
		BulletController.Instance.SetTimeDilation(finalDilation);
		CameraController.Instance.SetTimeDilation(finalDilation);
		ComponentForceTickController.Instance.SetTimeDilation(finalDilation);
		EffectEnvironment.Instance.GlobalTimeScale = finalDilation;
		SyncTimeDilation();
		if (finalDilation == 0f)
		{
			EventSystem.Instance.Emit(EEventName.PauseGame, 1);
		}
		if (finalDilation == 1f)
		{
			EventSystem.Instance.Emit(EEventName.PauseGame, 0);
		}
		EventSystem.Instance.Emit(EEventName.TriggerUiTimeDilation);
	}

	public void FixBornLocation(Vector? target = null, bool resetMovementMode = true)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (Global.BaseCharacter == null)
		{
			return;
		}
		CharacterActorComponent? characterActorComponent = Global.BaseCharacter.CharacterActorComponent;
		RoleDriveVehicleComponent obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<RoleDriveVehicleComponent>() : null);
		if (obj != null && obj.IsOnVehicle)
		{
			return;
		}
		if (target != null)
		{
			Global.BaseCharacter.CharacterActorComponent.TeleportAndFindStandLocation(target);
		}
		else
		{
			Global.BaseCharacter.CharacterActorComponent.FixBornLocation("主控玩家.修正地面");
		}
		if (resetMovementMode)
		{
			Global.BaseCharacter.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)1,
				Context = "[GameModeController.FixBornLocation]"
			});
		}
		Entity entity = ((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity;
		CharacterAnimationComponent component = entity.GetComponent<CharacterAnimationComponent>();
		if (component != null)
		{
			UAnimInstance? mainAnimInstance = component.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.SyncAnimStates((UAnimInstance)null);
			}
		}
		entity.GetComponent<CharacterMoveComponent>()?.StopAllAddMove();
		entity.GetComponent<CharacterUnifiedStateComponent>()?.ResetCharState();
	}

	public void LoadDataLayers(SceneInformation sceneInformation)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		RenderModuleController.Instance.SetWorldPartitionDataLayerState("DatalayerRuntime_HideInLowMemDevice", !UKuroStaticLibrary.IsLowMemoryDevice());
		if (((sceneInformation != null) ? sceneInformation.DataLayers : null) == null)
		{
			return;
		}
		List<string> list = new List<string>(GameModeModel.Instance.GetAllDataLayers());
		foreach (int dataLayer2 in sceneInformation.DataLayers)
		{
			Nullable config = ConfigDataLayerConfigById.GetConfig(dataLayer2, true);
			if (!config.HasValue)
			{
				Log.Instance.Error((ELogModule)84, (ELogAuthor)3, "加载场景:加载DataLayer失败,不存在的配置Id", new ReadOnlySpan<(string, object)>(("DataLayerId", (object)dataLayer2)));
				continue;
			}
			DataLayerConfig value = config.Value;
			string dataLayer = value.DataLayer;
			if (GameModeModel.Instance.HasDataLayer(dataLayer))
			{
				list.Remove(dataLayer);
				continue;
			}
			Log.Instance.Info((ELogModule)84, (ELogAuthor)3, "加载场景:加载DataLayer", new ReadOnlySpan<(string, object)>(("DataLayer", (object)dataLayer)));
			Instance.ActivateDataLayer(dataLayer);
		}
		foreach (string item in list)
		{
			Instance.UnloadDataLayer(item);
		}
	}

	private void ActivateDataLayer(string dataLayerPath)
	{
		GameModeModel.Instance.AddDataLayer(dataLayerPath);
		RenderModuleController.Instance.SetWorldPartitionDataLayerState(dataLayerPath, isEnable: true);
	}

	private void UnloadDataLayer(string dataLayerPath)
	{
		GameModeModel.Instance.RemoveDataLayer(dataLayerPath);
		RenderModuleController.Instance.SetWorldPartitionDataLayerState(dataLayerPath, isEnable: false);
	}

	private void ChangeDataLayerFinishRequest(int instId)
	{
		ChangeDataLayerFinishRequest val = ChangeDataLayerFinishRequest.Create();
		val.InstId = instId;
		Net.Instance.Call((ERequestMessageId)21449, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			ChangeDataLayerFinishResponse val2 = (ChangeDataLayerFinishResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29509);
			}
		}), 0);
	}

	public void ApplyMaterialParameterCollection(IDictionary<int, int> protoAreaMpc)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		GameModeModel.Instance.MaterialParameterCollectionMap.Clear();
		foreach (KeyValuePair<int, int> item in protoAreaMpc)
		{
			int key = item.Key;
			AreaMpc value = ConfigAreaMpcById.GetConfig(item.Value, true).Value;
			string mpcData = value.MpcData;
			if (string.IsNullOrEmpty(mpcData) || mpcData == "None" || mpcData == "Empty")
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("AreaId", key);
				buffer[1] = ("MpcData", mpcData);
				instance.Error((ELogModule)84, (ELogAuthor)30, "加载场景: 未配置对应区域的MPCData", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				GameModeModel.Instance.MaterialParameterCollectionMap[mpcData] = false;
			}
		}
		if (GameModeModel.Instance.MaterialParameterCollectionMap.Count == 0)
		{
			GameModeModel.Instance.ApplyMaterialParameterCollectionPromise.SetResult(value: true);
			return;
		}
		foreach (string inPath in GameModeModel.Instance.MaterialParameterCollectionMap.Keys)
		{
			ResourceSystem.Instance.LoadAsync<ItemMaterialControllerMPCData_C>(inPath, (Action<ItemMaterialControllerMPCData_C, string>)((ItemMaterialControllerMPCData_C? data, string _) =>
			{
				if (data == null || !((UnrealObject)data).IsValid())
				{
					Log.Instance.Error((ELogModule)84, (ELogAuthor)30, "加载场景: MPCData无效", default(ReadOnlySpan<(string, object)>));
					GameModeModel.Instance.MaterialParameterCollectionMap[inPath] = true;
					Instance.CheckMaterialParameterCollectionLoaded();
				}
				else
				{
					RenderModuleModel.Instance.UpdateItemMaterialParameterCollection(data);
					GameModeModel.Instance.MaterialParameterCollectionMap[inPath] = true;
					Instance.CheckMaterialParameterCollectionLoaded();
				}
			}), 100, "js_undefined");
		}
	}

	private void CheckMaterialParameterCollectionLoaded()
	{
		bool flag = true;
		foreach (bool value in GameModeModel.Instance.MaterialParameterCollectionMap.Values)
		{
			flag = value & flag;
		}
		if (flag)
		{
			GameModeModel.Instance.ApplyMaterialParameterCollectionPromise.SetResult(value: true);
		}
	}

	[AsyncStateMachine(typeof(_003CSwitchStreamingSource_003Ed__77))]
	public UniTask<bool> SwitchStreamingSource(AActor actor, bool waitForStreaming, bool bLockMovementDuringStreaming, EMovementLockMode? movementLockModeAfterStreaming)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchStreamingSource_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj.waitForStreaming = waitForStreaming;
		obj.bLockMovementDuringStreaming = bLockMovementDuringStreaming;
		obj.movementLockModeAfterStreaming = movementLockModeAfterStreaming;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchStreamingSource_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CResetStreamingSourceAttachment_003Ed__78))]
	public UniTask ResetStreamingSourceAttachment()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CResetStreamingSourceAttachment_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetStreamingSourceAttachment_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckWorldPartitionStreamingCompleted_003Ed__79))]
	private UniTask CheckWorldPartitionStreamingCompleted(CustomPromise<bool> voxelPromise, CustomPromise<bool> streamingPromise, Func<bool>? abortCheckCondition = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckWorldPartitionStreamingCompleted_003Ed__79 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.voxelPromise = voxelPromise;
		obj.streamingPromise = streamingPromise;
		obj.abortCheckCondition = abortCheckCondition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckWorldPartitionStreamingCompleted_003Ed__79>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TimerHandle CheckTargetStreamingCompleted(UWorldPartitionStreamingSourceComponent streamingSourceComponent, OneOf<CustomPromise<bool>, GameModePromise> completedPromise, TArray<FName>? dataLayerLabels = null, Action<double>? progressUpdated = null, bool checkPhysics = false, Func<bool>? abortCheckCondition = null)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected Obj, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> targetGrids = streamingSourceComponent.TargetGrids;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("dataLayers", (dataLayerLabels != null && dataLayerLabels.Num() > 0) ? ((object)dataLayerLabels.Get(0)/*cast due to constrained. prefix*/).ToString() : null);
		buffer[1] = ("targetGrids", (targetGrids != null && targetGrids.Num() > 0) ? ((object)targetGrids.Get(0)/*cast due to constrained. prefix*/).ToString() : null);
		instance.Info((ELogModule)83, (ELogAuthor)61, "[CheckTargetStreamingCompleted] 检测参数", (ReadOnlySpan<(string, object)>)buffer);
		bool isCheckingPhysics = false;
		int streamingStuckLogInternal = 0;
		TimerHandle timerId = null;
		timerId = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			Func<bool>? func = abortCheckCondition;
			if (func != null && func())
			{
				Log.Instance.Info((ELogModule)83, (ELogAuthor)80, "检查加载场景提前结束", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				if (!isCheckingPhysics)
				{
					bool flag = streamingSourceComponent.IsStreamingCompletedForLayers2(dataLayerLabels ?? new TArray<FName>(), false, 7000f, true, ref cellProgress, false);
					progressUpdated?.Invoke(cellProgress);
					if (!flag)
					{
						TimerStreamingStuckLog(isCheckingPhysics);
						return;
					}
					isCheckingPhysics = checkPhysics;
					if (isCheckingPhysics)
					{
						Log.Instance.Info((ELogModule)84, (ELogAuthor)61, "加载场景:检测场景物理体(开始)", default(ReadOnlySpan<(string, object)>));
					}
				}
				if (isCheckingPhysics)
				{
					if (!streamingSourceComponent.IsStreamingCompletedForLayers2(dataLayerLabels ?? new TArray<FName>(), false, 7000f, false, ref cellProgress, true))
					{
						TimerStreamingStuckLog(isCheckingPhysics);
						return;
					}
					Log.Instance.Info((ELogModule)84, (ELogAuthor)61, "加载场景:检测场景物理体(结束)", default(ReadOnlySpan<(string, object)>));
				}
			}
			TimerSystem.Instance.Remove(timerId);
			if (completedPromise.IsT1)
			{
				completedPromise.AsT1.SetResult(true);
			}
			else if (completedPromise.IsT2)
			{
				completedPromise.AsT2.SetResult(value: true);
			}
		}), 100f, 1f, (Stat)null, (string)null, true);
		return timerId;
		void TimerStreamingStuckLog(bool bRequirePhysics = false)
		{
			streamingStuckLogInternal += 100;
			if (streamingStuckLogInternal >= 60000)
			{
				PrintWorldPartitionDebugInfo(streamingSourceComponent, dataLayerLabels ?? new TArray<FName>(), bUseGridLoadingRange: false, 7000f, bRequirePhysics);
				streamingStuckLogInternal = 0;
			}
		}
	}

	public void InitStreamingSources()
	{
		GameModeModel instance = GameModeModel.Instance;
		if (UObjectGlobals.GetWorld((UObject)(object)GlobalData.World).K2_GetWorldSettings().bEnableWorldPartition && instance.BornLocation.HasValue)
		{
			instance.InitStreamingSources();
		}
	}

	[AsyncStateMachine(typeof(_003CCheckVoxelStreamingCompleted_003Ed__82))]
	public UniTask CheckVoxelStreamingCompleted(float relativeProgress, int maxProgress)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckVoxelStreamingCompleted_003Ed__82 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.relativeProgress = relativeProgress;
		obj.maxProgress = maxProgress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckVoxelStreamingCompleted_003Ed__82>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void AppendAllBaseDatalayers(TArray<FName> dataLayerLabels)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		FName[] allBaseDataLayers = WorldDefine.allBaseDataLayers;
		foreach (FName val in allBaseDataLayers)
		{
			dataLayerLabels.Add(val);
		}
	}

	[AsyncStateMachine(typeof(_003CCheckStreamingCompleted_003Ed__84))]
	public UniTask CheckStreamingCompleted(float relativeProgress, int maxProgress)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckStreamingCompleted_003Ed__84 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.relativeProgress = relativeProgress;
		obj.maxProgress = maxProgress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckStreamingCompleted_003Ed__84>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void AddOrRemoveRenderAssetsQueryViewInfo(FVectorDouble viewOrigin, float duration)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (UObjectGlobals.GetWorld((UObject)(object)GlobalData.World).K2_GetWorldSettings().bEnableWorldPartition)
		{
			UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass()));
			UWorldPartitionSubsystem val = (UWorldPartitionSubsystem)(object)((subsystem is UWorldPartitionSubsystem) ? subsystem : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				val.D_AddOrRemoveRenderAssetsQueryViewInfo(ref viewOrigin, duration, 1.2f);
			}
		}
	}

	private void ResetRenderAssetsQuery(UWorldPartitionSubsystem? worldPartitionSubsystem = null, FWorldPartitionStreamingQuerySource? querySource = null, bool raiseError = false)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		GameModeModel instance = GameModeModel.Instance;
		TimerHandle? checkRenderAssetsStreamingCompletedTimerId = instance.CheckRenderAssetsStreamingCompletedTimerId;
		if (checkRenderAssetsStreamingCompletedTimerId != null && checkRenderAssetsStreamingCompletedTimerId.Valid())
		{
			TimerSystem.Instance.Remove(instance.CheckRenderAssetsStreamingCompletedTimerId);
			instance.CheckRenderAssetsStreamingCompletedTimerId = null;
			if (worldPartitionSubsystem == null)
			{
				UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass()));
				worldPartitionSubsystem = (UWorldPartitionSubsystem?)(object)((subsystem is UWorldPartitionSubsystem) ? subsystem : null);
			}
			if ((UnrealScriptStructProxy)(object)querySource == (UnrealScriptStructProxy)null)
			{
				querySource = new FWorldPartitionStreamingQuerySource();
			}
			worldPartitionSubsystem.IsRenderAssetsStreamingCompleted(ref querySource, false, false, true);
			if (raiseError)
			{
				Log.Instance.Error((ELogModule)83, (ELogAuthor)61, "检查渲染资源(异常结束)", new ReadOnlySpan<(string, object)>(("是否超时", (object)false)));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCheckRenderAssetsStreamingCompleted_003Ed__87))]
	public UniTask<bool> CheckRenderAssetsStreamingCompleted(FVectorDouble viewOrigin, string reason, Func<bool> abortCheckCondition = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckRenderAssetsStreamingCompleted_003Ed__87 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewOrigin = viewOrigin;
		obj.reason = reason;
		obj.abortCheckCondition = abortCheckCondition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckRenderAssetsStreamingCompleted_003Ed__87>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CheckPreload(Action<bool> commonCallback, Action<bool>? callback = null)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(PreloadControllerNew.Instance.DoPreload((bool commonResult) =>
		{
			commonCallback?.Invoke(commonResult);
		}), (Action<bool>)((bool result) =>
		{
			GameModeModel.Instance.PreloadPromise.SetResult(result);
			callback?.Invoke(result);
		}));
	}

	[AsyncStateMachine(typeof(_003COpenLoading_003Ed__89))]
	public UniTask<bool> OpenLoading()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenLoading_003Ed__89 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenLoading_003Ed__89>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetTravelMp4(bool play, string? path = null)
	{
		if (!play || !string.IsNullOrEmpty(path))
		{
			GameModeModel.Instance.PlayTravelMp4 = play;
			GameModeModel.Instance.TravelMp4Path = path;
		}
	}

	public void ChangeGameMode()
	{
		Log.Instance.Info((ELogModule)83, (ELogAuthor)3, "[Game.ChangeMode] ChangeMode", default(ReadOnlySpan<(string, object)>));
		try
		{
			ControllerManager.Instance.ChangeMode();
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)23, (ELogAuthor)3, "[Game.ChangeMode] 调用ControllerManager.ChangeMode异常。", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
		}
		try
		{
			ModelManager.Instance.ChangeMode();
		}
		catch (Exception ex2)
		{
			Log.Instance.ErrorWithStack((ELogModule)23, (ELogAuthor)3, "[Game.ChangeMode] 调用ModelManager.ChangeMode异常。", ex2, new ReadOnlySpan<(string, object)>(("error", (object)ex2.Message)));
		}
	}

	public void UpdateFoliageDataLayer()
	{
		AWorldSettings val = UObjectGlobals.GetWorld((UObject)(object)GlobalData.World).K2_GetWorldSettings();
		if (val != null && val.bEnableWorldPartition)
		{
			EGameQualitySettingLevel gameQualitySettingLevel = GameSettingsDeviceRender.Instance.GameQualitySettingLevel;
			UKuroRenderingRuntimeBPPluginBPLibrary.UpdateFoliageDataLayer((UObject)(object)GlobalData.World, (int)((gameQualitySettingLevel < EGameQualitySettingLevel.VeryLow) ? EGameQualitySettingLevel.Low : gameQualitySettingLevel));
		}
	}

	public void UpdateStreamingQualityLevel()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		AWorldSettings val = UObjectGlobals.GetWorld((UObject)(object)GlobalData.World).K2_GetWorldSettings();
		DeviceRenderFeature valueOrDefault;
		Nullable currentDeviceRenderFeature;
		if (val == null || !val.bEnableWorldPartition)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("bEnableWorldPartition", false);
			ref(string, object) reference = ref buffer[1];
			currentDeviceRenderFeature = GameSettingsDeviceRender.Instance.GetCurrentDeviceRenderFeature();
			int? num;
			if (!currentDeviceRenderFeature.HasValue)
			{
				num = null;
			}
			else
			{
				valueOrDefault = currentDeviceRenderFeature.GetValueOrDefault();
				num = valueOrDefault.StreamLevel;
			}
			reference = ("streamLevel", num);
			instance.Info((ELogModule)83, (ELogAuthor)3, "UpdateStreamingQualityLevel", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		currentDeviceRenderFeature = GameSettingsDeviceRender.Instance.GetCurrentDeviceRenderFeature();
		int num2;
		if (!currentDeviceRenderFeature.HasValue)
		{
			num2 = 0;
		}
		else
		{
			valueOrDefault = currentDeviceRenderFeature.GetValueOrDefault();
			num2 = valueOrDefault.StreamLevel;
		}
		int num3 = num2;
		string text = $"wp.Runtime.ModifyQualityLevelStreamingValue {((num3 == 0) ? 0.8 : 1.0)}";
		string text2 = $"wp.Runtime.CurStreamingQualityLevel {num3}";
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, text, (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, text2, (APlayerController)null);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("bEnableWorldPartition", true);
		buffer2[1] = ("modifyQualityLevelStreamingValue", text);
		buffer2[2] = ("curStreamingQualityLevel", text2);
		buffer2[3] = ("streamLevel", num3);
		instance2.Info((ELogModule)83, (ELogAuthor)3, "UpdateStreamingQualityLevel", (ReadOnlySpan<(string, object)>)buffer2);
	}

	public static GameModeController GetOrCreateInstance()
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
		_Instance = new GameModeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GameModeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
