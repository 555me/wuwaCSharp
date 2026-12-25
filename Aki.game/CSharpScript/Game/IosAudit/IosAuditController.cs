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
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.UnopenedArea;
using CSharpScript.Game.Manager;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.DataLayerSwitch;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Controller;
using CSharpScript.Game.World.StepSequence;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using CSharpScript.Module.InstanceDungeon;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.IosAudit;

[Controller(0)]
public class IosAuditController : ControllerBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CLoad_003Eb__23_12_003Ed : IAsyncStateMachine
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003C_003CLoad_003Eb__23_12_003Ed>(ref val, ref this);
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
		private struct _003C_003CLoad_003Eb__23_9_003Ed : IAsyncStateMachine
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__23_9_003Ed>(ref val, ref this);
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

		public static TTimerAction _003C_003E9__23_1;

		public static Action<bool> _003C_003E9__23_14;

		public static Func<UniTask<bool>> _003C_003E9__23_9;

		public static Func<UniTask<bool>> _003C_003E9__23_12;

		public static SequenceStep _003C_003E9__40_3;

		public static Comparison<(string, int)> _003C_003E9__45_0;

		public static TTimerAction _003C_003E9__45_2;

		public static Action<IMessage?, CallbackStatus?> _003C_003E9__52_0;

		public static Action<IMessage?, CallbackStatus?> _003C_003E9__66_1;

		public static Action _003C_003E9__66_0;

		internal void _003CLoad_003Eb__23_1(float _)
		{
			WorldController.Instance.ManuallyGarbageCollection(EGarbageCollectionReason.InLoading);
			WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
		}

		internal void _003CLoad_003Eb__23_14(bool _)
		{
			WorldModel.Instance.SetMapDone(value: true);
			GameModeModel.Instance.RemoveLoadMapHandle("IosAuditController.Load");
			EventSystem.Instance.Emit(EEventName.AfterLoadMap);
		}

		[AsyncStateMachine(typeof(_003C_003CLoad_003Eb__23_9_003Ed))]
		internal UniTask<bool> _003CLoad_003Eb__23_9()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CLoad_003Eb__23_9_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CLoad_003Eb__23_9_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CLoad_003Eb__23_12_003Ed))]
		internal UniTask<bool> _003CLoad_003Eb__23_12()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CLoad_003Eb__23_12_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CLoad_003Eb__23_12_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		internal UniTask _003CNormalSwitchDataLayerInternal_003Eb__40_3(SequenceContext _)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:步骤-创建待生成实体", default(ReadOnlySpan<(string, object)>));
			CreatureController.Instance.CreateEntityFromPending((EAddEntityType)1);
			return UniTask.CompletedTask;
		}

		internal int _003CPrintLoadDetail_003Eb__45_0((string, int) a, (string, int) b)
		{
			return b.Item2 - a.Item2;
		}

		internal void _003CPrintLoadDetail_003Eb__45_2(float _)
		{
			FThinkingAnalyticsForCSharp.Flush(21);
		}

		internal void _003CChangeDataLayerFinishRequest_003Eb__52_0(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			ChangeDataLayerFinishResponse val = (ChangeDataLayerFinishResponse)msg;
			if ((int)val.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, (EResponseMessageId)29509);
			}
		}

		internal void _003COpenLoading_003Eb__66_0()
		{
			TeleportFlowEndRequest val = TeleportFlowEndRequest.Create();
			val.FlowName = GameModeModel.Instance.TravelMp4Path ?? "";
			Net.Instance.Call((ERequestMessageId)25361, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				TeleportFlowEndResponse val2 = (TeleportFlowEndResponse)msg;
				if (val2 == null || (int)val2.Code != 0)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)46, "播放CG完成请求失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val2.Code)));
				}
				GameModeModel.Instance.VideoStartPromise.SetResult(value: true);
			}), 0);
		}

		internal void _003COpenLoading_003Eb__66_1(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			TeleportFlowEndResponse val = (TeleportFlowEndResponse)msg;
			if (val == null || (int)val.Code != 0)
			{
				Log.Instance.Info((ELogModule)203, (ELogAuthor)46, "播放CG完成请求失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val.Code)));
			}
			GameModeModel.Instance.VideoStartPromise.SetResult(value: true);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CLoad_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass23_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_013b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0140: Unknown result type (might be due to invalid IL or missing references)
				//IL_0148: Unknown result type (might be due to invalid IL or missing references)
				//IL_038a: Unknown result type (might be due to invalid IL or missing references)
				//IL_038f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0397: Unknown result type (might be due to invalid IL or missing references)
				//IL_0451: Unknown result type (might be due to invalid IL or missing references)
				//IL_0456: Unknown result type (might be due to invalid IL or missing references)
				//IL_045e: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
				//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_059f: Unknown result type (might be due to invalid IL or missing references)
				//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
				//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
				//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
				//IL_0949: Unknown result type (might be due to invalid IL or missing references)
				//IL_094e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0956: Unknown result type (might be due to invalid IL or missing references)
				//IL_0b1b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0b20: Unknown result type (might be due to invalid IL or missing references)
				//IL_0b28: Unknown result type (might be due to invalid IL or missing references)
				//IL_0cae: Unknown result type (might be due to invalid IL or missing references)
				//IL_0cb3: Unknown result type (might be due to invalid IL or missing references)
				//IL_0cbb: Unknown result type (might be due to invalid IL or missing references)
				//IL_0da4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0da9: Unknown result type (might be due to invalid IL or missing references)
				//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0e74: Unknown result type (might be due to invalid IL or missing references)
				//IL_0e79: Unknown result type (might be due to invalid IL or missing references)
				//IL_0e81: Unknown result type (might be due to invalid IL or missing references)
				//IL_0fff: Unknown result type (might be due to invalid IL or missing references)
				//IL_1004: Unknown result type (might be due to invalid IL or missing references)
				//IL_100c: Unknown result type (might be due to invalid IL or missing references)
				//IL_10bb: Unknown result type (might be due to invalid IL or missing references)
				//IL_10c0: Unknown result type (might be due to invalid IL or missing references)
				//IL_10c8: Unknown result type (might be due to invalid IL or missing references)
				//IL_117f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1184: Unknown result type (might be due to invalid IL or missing references)
				//IL_118c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1280: Unknown result type (might be due to invalid IL or missing references)
				//IL_1285: Unknown result type (might be due to invalid IL or missing references)
				//IL_128d: Unknown result type (might be due to invalid IL or missing references)
				//IL_14c0: Unknown result type (might be due to invalid IL or missing references)
				//IL_14c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_14cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_156e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1573: Unknown result type (might be due to invalid IL or missing references)
				//IL_157b: Unknown result type (might be due to invalid IL or missing references)
				//IL_16b4: Unknown result type (might be due to invalid IL or missing references)
				//IL_16b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_16c1: Unknown result type (might be due to invalid IL or missing references)
				//IL_175a: Unknown result type (might be due to invalid IL or missing references)
				//IL_175f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1767: Unknown result type (might be due to invalid IL or missing references)
				//IL_17d1: Unknown result type (might be due to invalid IL or missing references)
				//IL_17d6: Unknown result type (might be due to invalid IL or missing references)
				//IL_17de: Unknown result type (might be due to invalid IL or missing references)
				//IL_18b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_18b6: Unknown result type (might be due to invalid IL or missing references)
				//IL_18be: Unknown result type (might be due to invalid IL or missing references)
				//IL_1945: Unknown result type (might be due to invalid IL or missing references)
				//IL_194a: Unknown result type (might be due to invalid IL or missing references)
				//IL_1952: Unknown result type (might be due to invalid IL or missing references)
				//IL_19dd: Unknown result type (might be due to invalid IL or missing references)
				//IL_19e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_19ea: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ab4: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ab9: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ac1: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b27: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b2c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b34: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c08: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c0d: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c15: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c75: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c7a: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c82: Unknown result type (might be due to invalid IL or missing references)
				//IL_1cdc: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ce1: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ce9: Unknown result type (might be due to invalid IL or missing references)
				//IL_1dad: Unknown result type (might be due to invalid IL or missing references)
				//IL_1db2: Unknown result type (might be due to invalid IL or missing references)
				//IL_1dba: Unknown result type (might be due to invalid IL or missing references)
				//IL_1e7e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1e83: Unknown result type (might be due to invalid IL or missing references)
				//IL_1e8b: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f5b: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f60: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f68: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
				//IL_0102: Unknown result type (might be due to invalid IL or missing references)
				//IL_0106: Unknown result type (might be due to invalid IL or missing references)
				//IL_010b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0add: Unknown result type (might be due to invalid IL or missing references)
				//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
				//IL_0ae6: Unknown result type (might be due to invalid IL or missing references)
				//IL_0aeb: Unknown result type (might be due to invalid IL or missing references)
				//IL_0c44: Unknown result type (might be due to invalid IL or missing references)
				//IL_0c70: Unknown result type (might be due to invalid IL or missing references)
				//IL_0c75: Unknown result type (might be due to invalid IL or missing references)
				//IL_0c79: Unknown result type (might be due to invalid IL or missing references)
				//IL_0c7e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1792: Unknown result type (might be due to invalid IL or missing references)
				//IL_1797: Unknown result type (might be due to invalid IL or missing references)
				//IL_179b: Unknown result type (might be due to invalid IL or missing references)
				//IL_17a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ae8: Unknown result type (might be due to invalid IL or missing references)
				//IL_1aed: Unknown result type (might be due to invalid IL or missing references)
				//IL_1af1: Unknown result type (might be due to invalid IL or missing references)
				//IL_1af6: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c36: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c3b: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c3f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c44: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c9d: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ca2: Unknown result type (might be due to invalid IL or missing references)
				//IL_1ca6: Unknown result type (might be due to invalid IL or missing references)
				//IL_1cab: Unknown result type (might be due to invalid IL or missing references)
				//IL_1fbb: Unknown result type (might be due to invalid IL or missing references)
				//IL_1fc0: Unknown result type (might be due to invalid IL or missing references)
				//IL_1fd9: Unknown result type (might be due to invalid IL or missing references)
				//IL_1fde: Unknown result type (might be due to invalid IL or missing references)
				//IL_0120: Unknown result type (might be due to invalid IL or missing references)
				//IL_0122: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_0532: Unknown result type (might be due to invalid IL or missing references)
				//IL_0561: Unknown result type (might be due to invalid IL or missing references)
				//IL_0566: Unknown result type (might be due to invalid IL or missing references)
				//IL_056a: Unknown result type (might be due to invalid IL or missing references)
				//IL_056f: Unknown result type (might be due to invalid IL or missing references)
				//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
				//IL_04af: Unknown result type (might be due to invalid IL or missing references)
				//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
				//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
				//IL_068e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0693: Unknown result type (might be due to invalid IL or missing references)
				//IL_0697: Unknown result type (might be due to invalid IL or missing references)
				//IL_069c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0b00: Unknown result type (might be due to invalid IL or missing references)
				//IL_0b02: Unknown result type (might be due to invalid IL or missing references)
				//IL_0c93: Unknown result type (might be due to invalid IL or missing references)
				//IL_0c95: Unknown result type (might be due to invalid IL or missing references)
				//IL_0e35: Unknown result type (might be due to invalid IL or missing references)
				//IL_0e3a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0e3e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0e43: Unknown result type (might be due to invalid IL or missing references)
				//IL_0d65: Unknown result type (might be due to invalid IL or missing references)
				//IL_0d6a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0d6e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0d73: Unknown result type (might be due to invalid IL or missing references)
				//IL_107c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1081: Unknown result type (might be due to invalid IL or missing references)
				//IL_1085: Unknown result type (might be due to invalid IL or missing references)
				//IL_108a: Unknown result type (might be due to invalid IL or missing references)
				//IL_1140: Unknown result type (might be due to invalid IL or missing references)
				//IL_1145: Unknown result type (might be due to invalid IL or missing references)
				//IL_1149: Unknown result type (might be due to invalid IL or missing references)
				//IL_114e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f1c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f21: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f25: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f2a: Unknown result type (might be due to invalid IL or missing references)
				//IL_17b6: Unknown result type (might be due to invalid IL or missing references)
				//IL_17b8: Unknown result type (might be due to invalid IL or missing references)
				//IL_199e: Unknown result type (might be due to invalid IL or missing references)
				//IL_19a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_19a7: Unknown result type (might be due to invalid IL or missing references)
				//IL_19ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_1906: Unknown result type (might be due to invalid IL or missing references)
				//IL_190b: Unknown result type (might be due to invalid IL or missing references)
				//IL_190f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1914: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b0c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1b0e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c5a: Unknown result type (might be due to invalid IL or missing references)
				//IL_1c5c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1cc1: Unknown result type (might be due to invalid IL or missing references)
				//IL_1cc3: Unknown result type (might be due to invalid IL or missing references)
				//IL_2050: Unknown result type (might be due to invalid IL or missing references)
				//IL_2055: Unknown result type (might be due to invalid IL or missing references)
				//IL_0584: Unknown result type (might be due to invalid IL or missing references)
				//IL_0586: Unknown result type (might be due to invalid IL or missing references)
				//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
				//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
				//IL_0e59: Unknown result type (might be due to invalid IL or missing references)
				//IL_0e5b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0d89: Unknown result type (might be due to invalid IL or missing references)
				//IL_0d8b: Unknown result type (might be due to invalid IL or missing references)
				//IL_10a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_10a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_0fc0: Unknown result type (might be due to invalid IL or missing references)
				//IL_0fc5: Unknown result type (might be due to invalid IL or missing references)
				//IL_0fc9: Unknown result type (might be due to invalid IL or missing references)
				//IL_0fce: Unknown result type (might be due to invalid IL or missing references)
				//IL_1236: Unknown result type (might be due to invalid IL or missing references)
				//IL_1241: Unknown result type (might be due to invalid IL or missing references)
				//IL_1246: Unknown result type (might be due to invalid IL or missing references)
				//IL_124a: Unknown result type (might be due to invalid IL or missing references)
				//IL_124f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1164: Unknown result type (might be due to invalid IL or missing references)
				//IL_1166: Unknown result type (might be due to invalid IL or missing references)
				//IL_1330: Unknown result type (might be due to invalid IL or missing references)
				//IL_15ce: Unknown result type (might be due to invalid IL or missing references)
				//IL_152f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1534: Unknown result type (might be due to invalid IL or missing references)
				//IL_1538: Unknown result type (might be due to invalid IL or missing references)
				//IL_153d: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f40: Unknown result type (might be due to invalid IL or missing references)
				//IL_1f42: Unknown result type (might be due to invalid IL or missing references)
				//IL_19c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_19c4: Unknown result type (might be due to invalid IL or missing references)
				//IL_192a: Unknown result type (might be due to invalid IL or missing references)
				//IL_192c: Unknown result type (might be due to invalid IL or missing references)
				//IL_20ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_20b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0413: Unknown result type (might be due to invalid IL or missing references)
				//IL_0418: Unknown result type (might be due to invalid IL or missing references)
				//IL_041c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0421: Unknown result type (might be due to invalid IL or missing references)
				//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_03e8: Expected Obj, but got Unknown
				//IL_0fe4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0fe6: Unknown result type (might be due to invalid IL or missing references)
				//IL_1265: Unknown result type (might be due to invalid IL or missing references)
				//IL_1267: Unknown result type (might be due to invalid IL or missing references)
				//IL_1481: Unknown result type (might be due to invalid IL or missing references)
				//IL_1486: Unknown result type (might be due to invalid IL or missing references)
				//IL_148a: Unknown result type (might be due to invalid IL or missing references)
				//IL_148f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1675: Unknown result type (might be due to invalid IL or missing references)
				//IL_167a: Unknown result type (might be due to invalid IL or missing references)
				//IL_167e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1683: Unknown result type (might be due to invalid IL or missing references)
				//IL_1553: Unknown result type (might be due to invalid IL or missing references)
				//IL_1555: Unknown result type (might be due to invalid IL or missing references)
				//IL_0436: Unknown result type (might be due to invalid IL or missing references)
				//IL_0438: Unknown result type (might be due to invalid IL or missing references)
				//IL_14a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_14a7: Unknown result type (might be due to invalid IL or missing references)
				//IL_171b: Unknown result type (might be due to invalid IL or missing references)
				//IL_1720: Unknown result type (might be due to invalid IL or missing references)
				//IL_1724: Unknown result type (might be due to invalid IL or missing references)
				//IL_1729: Unknown result type (might be due to invalid IL or missing references)
				//IL_1699: Unknown result type (might be due to invalid IL or missing references)
				//IL_169b: Unknown result type (might be due to invalid IL or missing references)
				//IL_1872: Unknown result type (might be due to invalid IL or missing references)
				//IL_1877: Unknown result type (might be due to invalid IL or missing references)
				//IL_187b: Unknown result type (might be due to invalid IL or missing references)
				//IL_1880: Unknown result type (might be due to invalid IL or missing references)
				//IL_173f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1741: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a75: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a7a: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a7e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a83: Unknown result type (might be due to invalid IL or missing references)
				//IL_1896: Unknown result type (might be due to invalid IL or missing references)
				//IL_1898: Unknown result type (might be due to invalid IL or missing references)
				//IL_21d0: Unknown result type (might be due to invalid IL or missing references)
				//IL_21c7: Unknown result type (might be due to invalid IL or missing references)
				//IL_034c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0351: Unknown result type (might be due to invalid IL or missing references)
				//IL_0355: Unknown result type (might be due to invalid IL or missing references)
				//IL_035a: Unknown result type (might be due to invalid IL or missing references)
				//IL_1bc9: Unknown result type (might be due to invalid IL or missing references)
				//IL_1bce: Unknown result type (might be due to invalid IL or missing references)
				//IL_1bd2: Unknown result type (might be due to invalid IL or missing references)
				//IL_1bd7: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a99: Unknown result type (might be due to invalid IL or missing references)
				//IL_1a9b: Unknown result type (might be due to invalid IL or missing references)
				//IL_21fd: Unknown result type (might be due to invalid IL or missing references)
				//IL_2202: Unknown result type (might be due to invalid IL or missing references)
				//IL_036f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0371: Unknown result type (might be due to invalid IL or missing references)
				//IL_090b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0910: Unknown result type (might be due to invalid IL or missing references)
				//IL_0914: Unknown result type (might be due to invalid IL or missing references)
				//IL_0919: Unknown result type (might be due to invalid IL or missing references)
				//IL_1e3f: Unknown result type (might be due to invalid IL or missing references)
				//IL_1e44: Unknown result type (might be due to invalid IL or missing references)
				//IL_1e48: Unknown result type (might be due to invalid IL or missing references)
				//IL_1e4d: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d6e: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d73: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d77: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d7c: Unknown result type (might be due to invalid IL or missing references)
				//IL_1bed: Unknown result type (might be due to invalid IL or missing references)
				//IL_1bef: Unknown result type (might be due to invalid IL or missing references)
				//IL_092e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0930: Unknown result type (might be due to invalid IL or missing references)
				//IL_1e63: Unknown result type (might be due to invalid IL or missing references)
				//IL_1e65: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d92: Unknown result type (might be due to invalid IL or missing references)
				//IL_1d94: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals132 = _003C_003E4__this;
				bool result;
				try
				{
					Awaiter val;
					Awaiter<bool> val2;
					Vector commonTempVector;
					Nullable bornLocation;
					bool flag2;
					UniTask val3;
					_003C_003Ec__DisplayClass23_0 obj;
					LoadGroup loadGroup;
					float relativeProgress;
					CustomPromise<bool> val6;
					switch (num)
					{
					default:
						GameModeModel.Instance.OpenLoadingProfiler.Restart();
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.OpenLoadingStart;
						PerfSightController.Instance.StartPersistentOrDungeon();
						FKuroPerfSightHelper.BeginExtTag("Load");
						FKuroPerfSightHelper.BeginExtTag("Load.OpenLoading");
						LoadingController.Instance.SetProgress(0, null, 1, reset: true);
						WorldController.Instance.StartWorldOriginInLoadingMode("JoinScene");
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:OpenLoading Start");
						val2 = CS_0024_003C_003E8__locals132._003C_003E4__this.OpenLoading().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_0157;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0157;
					case 1:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03a6;
					case 2:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_046d;
					case 3:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0504;
					case 4:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_05bb;
					case 5:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_06e8;
					case 6:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0965;
					case 7:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0b37;
					case 8:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0cca;
					case 9:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0dc0;
					case 10:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0e90;
					case 11:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_101b;
					case 12:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_10d7;
					case 13:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_119b;
					case 14:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_129c;
					case 15:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_14dc;
					case 16:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_158a;
					case 17:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_16d0;
					case 18:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1776;
					case 19:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_17ed;
					case 20:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_18cd;
					case 21:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1961;
					case 22:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_19f9;
					case 23:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1ad0;
					case 24:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1b43;
					case 25:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1c24;
					case 26:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1c91;
					case 27:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1cf8;
					case 28:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1dc9;
					case 29:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_1e9a;
					case 30:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_1dc9:
						val.GetResult();
						LoadingModel.Instance.SetIsLoading(isLoading: false);
						GameModeModel.Instance.SpecialTransitionPb = null;
						Log.Instance.Info((ELogModule)340, (ELogAuthor)88, "加载场景:关闭特殊过渡界面(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_1ed0;
						IL_0157:
						val2.GetResult();
						BlackScreenController.Instance.RemoveBlackScreen("None", "LoginFinish");
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:OpenLoading End");
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.OpenLoadingEnd;
						FKuroPerfSightHelper.EndExtTag("Load.OpenLoading");
						GameModeModel.Instance.OpenLoadingProfiler.Stop();
						commonTempVector = MathUtils.Instance.CommonTempVector;
						bornLocation = CS_0024_003C_003E8__locals132.gameModeModel.BornLocation;
						commonTempVector.DeepCopy(bornLocation.HasValue ? Vector.op_Implicit(bornLocation.GetValueOrDefault()) : null);
						if (!TeleportMisc.BackToGameIfTargetPositionInvalid(MathUtils.Instance.CommonTempVector, "IosAuditController.Load"))
						{
							CS_0024_003C_003E8__locals132.gameModeModel.OpenLevelProfiler.Restart();
							FKuroPerfSightHelper.BeginExtTag("Load.OpenLevel");
							CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.OpenLevelStart;
							EventSystem.Instance.Emit(EEventName.BeforeLoadMap);
							CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:SetLoadModeInLoading Start");
							LoadModeManager.Instance.SetLoadModeByReason((ELoadMode)3, (ELoadModeReason)8);
							CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:SetLoadModeInLoading End");
							AActor.SetKuroNetMode((EKuroNetMode)1);
							Log.Instance.Info((ELogModule)340, (ELogAuthor)10, "加载场景:暂停网络消息处理并缓存", default(ReadOnlySpan<(string, object)>));
							Net.Instance.PauseAllNotifyCallback();
							UiManager.Instance.LockOpen();
							ALGUIManagerActor.ForceClearBatchDestroyUIBaseActors();
							Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:加载地图(开始)", default(ReadOnlySpan<(string, object)>));
							GameModeModel.Instance.AddLoadMapHandle("IosAuditController.Load");
							CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:OpenLevel Start");
							bool flag = true;
							if (GameModeModel.Instance.IsSilentLogin)
							{
								if (GlobalData.IsRunWithEditorStartConfig())
								{
									WorldGlobal.OpenLevel(CS_0024_003C_003E8__locals132.mapConfig.MapPath);
									flag = false;
								}
								else
								{
									CS_0024_003C_003E8__locals132.gameModeModel.IsSilentLogin = false;
								}
							}
							if (flag)
							{
								if (CS_0024_003C_003E8__locals132.isSeamlessTravel)
								{
									SeamlessTravelController.Instance.PreOpenLevel();
								}
								WorldGlobal.OpenLevel(CS_0024_003C_003E8__locals132.mapConfig.MapPath);
								if (CS_0024_003C_003E8__locals132.isSeamlessTravel)
								{
									val2 = SeamlessTravelController.Instance.PostOpenLevel().GetAwaiter();
									if (!val2.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__1 = val2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
										return;
									}
									goto IL_03a6;
								}
							}
							goto IL_03ae;
						}
						result = false;
						goto end_IL_000e;
						IL_11a3:
						Log.Instance.Info((ELogModule)340, (ELogAuthor)17, "加载场景:等待场景战斗实体加载(完成)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals132.gameModeModel.CreateEntitiesProfiler.Stop();
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:CreateEntities End");
						LoadingController.Instance.SetProgress(80);
						FKuroPerfSightHelper.EndExtTag("Load.CreateEntity");
						FKuroPerfSightHelper.BeginExtTag("Load.CheckRenderAssets");
						CS_0024_003C_003E8__locals132.gameModeModel.WaitRenderAssetsProfiler.Restart();
						flag2 = true;
						if (flag2)
						{
							val2 = CS_0024_003C_003E8__locals132._003C_003E4__this.CheckRenderAssetsStreamingCompleted(CS_0024_003C_003E8__locals132.gameModeModel.BornLocation.Value, "加载场景:").GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 14);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_129c;
						}
						CS_0024_003C_003E8__locals132.gameModeModel.RenderAssetDone = true;
						Log.Instance.Info((ELogModule)83, (ELogAuthor)42, "加载场景:编辑器跳过等待Streaming阶段，加速进入场景。你可以在UGS勾选发布模式来恢复等待。", new ReadOnlySpan<(string, object)>(("DoWaitStreamingCompleted", (object)flag2)));
						goto IL_12de;
						IL_129c:
						val2.GetResult();
						goto IL_12de;
						IL_1cf8:
						val.GetResult();
						GameModeModel.Instance.PlayFlowPb = null;
						LoadingModel.Instance.SetIsLoading(isLoading: false);
						Log.Instance.Info((ELogModule)340, (ELogAuthor)75, "加载场景:关闭剧情过渡界面(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_1ed0;
						IL_1ed0:
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.CloseLoadingEnd;
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:通知服务端加载完成（开始）", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:SceneLoadingFinishRequest Start");
						val3 = CreatureController.Instance.SceneLoadingFinishRequest(CS_0024_003C_003E8__locals132.sceneInformation.SceneId);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 30);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						break;
						IL_12de:
						CS_0024_003C_003E8__locals132.gameModeModel.WaitRenderAssetsProfiler.Stop();
						EventSystem.Instance.Emit(EEventName.FixBornLocation);
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:修正主控玩家地面位置(开始)", default(ReadOnlySpan<(string, object)>));
						if (CS_0024_003C_003E8__locals132.isSeamlessTravel)
						{
							SeamlessTravelController.Instance.SetCurrentEntityAction(CS_0024_003C_003E8__locals132.instanceDungeonConfig.Value);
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
							CS_0024_003C_003E8__locals132._003C_003E4__this.FixBornLocation();
						}
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:修正主控玩家地面位置(完成)", default(ReadOnlySpan<(string, object)>));
						RoleTriggerController.Instance.UpdateTransform();
						CS_0024_003C_003E8__locals132.gameModeModel.AttachStreamingSourcesToActor(RoleTriggerController.Instance.GetMyRoleTriggerOrUndefined());
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.CreateEntityEnd;
						FKuroPerfSightHelper.EndExtTag("Load.CheckRenderAssets");
						CS_0024_003C_003E8__locals132.gameModeModel.WorldDoneProfiler.Restart();
						FKuroPerfSightHelper.BeginExtTag("Load.WorldDone");
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.WorldDoneStart;
						CS_0024_003C_003E8__locals132.gameModeModel.WorldDone = true;
						CreatureModel.Instance.SetIsLoadingScene(isLoading: false);
						InputController.Instance.SetMoveControlEnabled(bFront: true, bBack: true, bLeft: true, bRight: true);
						LevelEventLockInputState.Instance.Unlock();
						InputDistributeController.Instance.RefreshInputTag();
						GlobalData.BpEventManager.WorldDoneNotify.Broadcast();
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:派发WorldDone事件通知", default(ReadOnlySpan<(string, object)>));
						EventSystem.Instance.Emit(EEventName.WorldDone);
						val3 = CS_0024_003C_003E8__locals132._003C_003E4__this.ExecuteWorldDoneBlockers();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 15);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_14dc;
						IL_1b43:
						val.GetResult();
						GameModeModel.Instance.ShowCenterTextFlow = null;
						GameModeModel.Instance.UseShowCenterText = false;
						LoadingModel.Instance.SetIsLoading(isLoading: false);
						Log.Instance.Info((ELogModule)340, (ELogAuthor)46, "加载场景:关闭黑幕白字界面(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_1ed0;
						IL_1969:
						CS_0024_003C_003E8__locals132.gameModeModel.CloseLoadingPhaseOpenBattleViewProfiler.Stop();
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:OpenBattleViewFromLoading End");
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:CloseLoading Start");
						val3 = LoadingController.Instance.GameModeCloseLoading();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 22);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_19f9;
						IL_1c91:
						val.GetResult();
						val3 = LoadingController.Instance.GameModeCloseLoading();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 27);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_1cf8;
						IL_1961:
						val2.GetResult();
						goto IL_1969;
						IL_1776:
						val.GetResult();
						val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.LoadingTeleport, "Loading");
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 19);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_17ed;
						IL_0965:
						val2.GetResult();
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:Preload End");
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:预加载(完成)", default(ReadOnlySpan<(string, object)>));
						LoadingController.Instance.SetProgress(35);
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.PreloadEnd;
						FKuroPerfSightHelper.EndExtTag("Load.Preload");
						CS_0024_003C_003E8__locals132.gameModeModel.PreloadProfiler.Stop();
						CS_0024_003C_003E8__locals132.gameModeModel.LoadDataLayerAndSubLevelProfiler.Restart();
						FKuroPerfSightHelper.BeginExtTag("Load.SetDataLayerAndLoadSubLevel");
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.SetDataLayerAndLoadSubLevelStart;
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:检测加载DataLayer(开始)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:LoadDataLayer Start");
						CS_0024_003C_003E8__locals132.gameModeModel.LoadDataLayerProfiler.Restart();
						CS_0024_003C_003E8__locals132._003C_003E4__this.LoadDataLayers(CS_0024_003C_003E8__locals132.sceneInformation);
						CS_0024_003C_003E8__locals132.gameModeModel.LoadDataLayerProfiler.Stop();
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:LoadDataLayer End");
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:检测加载DataLayer(结束)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals132._003C_003E4__this.UpdateStreamingQualityLevel();
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:检测加载子关卡(开始)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:LoadSubLevel Start");
						CS_0024_003C_003E8__locals132.gameModeModel.LoadSubLevelProfiler.Start();
						val2 = SubLevelController.Instance.CheckLoadSubLevels(CS_0024_003C_003E8__locals132.sceneInformation).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 7);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_0b37;
						IL_17ed:
						val.GetResult();
						GameModeModel.Instance.UseAsBlackScreen = false;
						GameModeModel.Instance.BlackScreenColor = (EFadeInScreenShowType)1;
						LoadingModel.Instance.SetIsLoading(isLoading: false);
						Log.Instance.Info((ELogModule)340, (ELogAuthor)46, "加载场景:关闭纯黑幕界面(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_1ed0;
						IL_19f9:
						val.GetResult();
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:CloseLoading End");
						CS_0024_003C_003E8__locals132._003C_003E4__this.SetTravelMp4(play: false);
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:等待CG结束(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_1ed0;
						IL_0b37:
						val2.GetResult();
						CS_0024_003C_003E8__locals132.gameModeModel.LoadSubLevelProfiler.Stop();
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:LoadSubLevel End");
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:检测加载子关卡(结束)", default(ReadOnlySpan<(string, object)>));
						LoadingController.Instance.SetProgress(40);
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.SetDataLayerAndLoadSubLevelEnd;
						FKuroPerfSightHelper.EndExtTag("Load.SetDataLayerAndLoadSubLevel");
						CS_0024_003C_003E8__locals132.gameModeModel.LoadDataLayerAndSubLevelProfiler.Stop();
						CS_0024_003C_003E8__locals132.gameModeModel.CheckVoxelStreamingSourceProfiler.Restart();
						CS_0024_003C_003E8__locals132._003C_003E4__this.InitStreamingSources();
						ResourceManagerController.Instance.InitBlockDownloadState();
						CS_0024_003C_003E8__locals132.gameModeModel.StartIndependentStreaming();
						FKuroPerfSightHelper.BeginExtTag("Load.CheckVoxelStreaming");
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.CheckVoxelStreamingStart;
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:检测体素流送(开始)", default(ReadOnlySpan<(string, object)>));
						WorldController.Instance.ManuallyClearStreamingPool();
						CS_0024_003C_003E8__locals132._003C_003E4__this.AddOrRemoveRenderAssetsQueryViewInfo(CS_0024_003C_003E8__locals132.gameModeModel.BornLocation.Value, 42f);
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:CheckVoxelStreamingCompleted Start");
						val3 = CS_0024_003C_003E8__locals132._003C_003E4__this.CheckVoxelStreamingCompleted(10f, 50);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 8);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0cca;
						IL_03a6:
						val2.GetResult();
						goto IL_03ae;
						IL_03ae:
						GameModeModel.Instance.ClearLoadMapControllerData();
						if (SeamlessTravelModel.Instance.IsSeamlessTravel)
						{
							TimerSystemInstance instance = TimerSystem.Instance;
							TTimerAction val4 = _003C_003Ec._003C_003E9__23_1;
							if (val4 == null)
							{
								TTimerAction val5 = (float _) =>
								{
									WorldController.Instance.ManuallyGarbageCollection(EGarbageCollectionReason.InLoading);
									WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
								};
								_003C_003Ec._003C_003E9__23_1 = val5;
								val4 = val5;
							}
							instance.Next(val4, (Stat)null, (string)null);
						}
						else
						{
							WorldController.Instance.ManuallyGarbageCollection(EGarbageCollectionReason.InLoading);
							WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
						}
						val2 = CS_0024_003C_003E8__locals132.gameModeModel.BeginLoadMapPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_046d;
						IL_0cca:
						val.GetResult();
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:CheckVoxelStreamingCompleted End");
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:检测体素流送(完成)", default(ReadOnlySpan<(string, object)>));
						WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
						LoadingController.Instance.SetProgress(50);
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.CheckVoxelStreamingEnd;
						FKuroPerfSightHelper.EndExtTag("Load.CheckVoxelStreaming");
						CS_0024_003C_003E8__locals132.gameModeModel.CheckVoxelStreamingSourceProfiler.Stop();
						if (CS_0024_003C_003E8__locals132.gameModeModel.PreAwakeEntityDuringLoad)
						{
							CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:CreatePreAwakeEntity Start");
							val3 = CreatureController.Instance.PreAwakeEntitiesFromPending((EAddEntityType)0);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 9);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_0dc0;
						}
						goto IL_0dc7;
						IL_0dc0:
						val.GetResult();
						goto IL_0dc7;
						IL_14dc:
						val.GetResult();
						RoleAudioController.Instance.SetUpdateAudioDynamicTrace(force: true);
						if (!CS_0024_003C_003E8__locals132.gameModeModel.PlayTravelMp4)
						{
							CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:OpenBattleViewFromLoading Start");
							CS_0024_003C_003E8__locals132.gameModeModel.OpenBattleViewProfiler.Restart();
							if (!SeamlessTravelModel.Instance.IsSeamlessTravel)
							{
								val2 = BattleUiControl.Instance.OpenBattleViewFromLoading().GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 16);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
									return;
								}
								goto IL_158a;
							}
							goto IL_1592;
						}
						goto IL_15b2;
						IL_1ad0:
						val.GetResult();
						val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.LoadingTeleport);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 24);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_1b43;
						IL_16d0:
						val.GetResult();
						LoadingModel.Instance.SetIsLoading(isLoading: false);
						goto IL_1ed0;
						IL_0dc7:
						CS_0024_003C_003E8__locals132._003C_003E4__this.RegisterDataLayerChange();
						CS_0024_003C_003E8__locals132.gameModeModel.CheckStreamingSourceProfiler.Restart();
						FKuroPerfSightHelper.BeginExtTag("Load.CheckStreaming");
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.CheckStreamingStart;
						Log.Instance.Info((ELogModule)340, (ELogAuthor)7, "加载场景:检测场景流送(开始)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:CheckStreamingCompleted Start");
						val3 = CS_0024_003C_003E8__locals132._003C_003E4__this.CheckStreamingCompleted(25f, 75);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 10);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0e90;
						IL_046d:
						val2.GetResult();
						if (CS_0024_003C_003E8__locals132.isSeamlessTravel)
						{
							Log.Instance.Info((ELogModule)212, (ELogAuthor)51, "[无缝加载]等待进入目标场景(开始)", default(ReadOnlySpan<(string, object)>));
							val2 = SeamlessTravelModel.Instance.EnterDestinationMapPromise.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_0504;
						}
						goto IL_052c;
						IL_1e9a:
						val.GetResult();
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:CloseLoading End");
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:关闭Loading界面(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_1ed0;
						IL_0e90:
						val.GetResult();
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:CheckStreamingCompleted End");
						Log.Instance.Info((ELogModule)340, (ELogAuthor)7, "加载场景:检测场景流送(完成)", default(ReadOnlySpan<(string, object)>));
						WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
						WorldController.Instance.ManuallyResetStreamingPool();
						LoadingController.Instance.SetProgress(75);
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.CheckStreamingEnd;
						FKuroPerfSightHelper.EndExtTag("Load.CheckStreaming");
						CS_0024_003C_003E8__locals132.gameModeModel.StopIndependentStreaming();
						CS_0024_003C_003E8__locals132.gameModeModel.CheckStreamingSourceProfiler.Stop();
						CS_0024_003C_003E8__locals132.gameModeModel.CreateEntitiesProfiler.Restart();
						FKuroPerfSightHelper.BeginExtTag("Load.CreateEntity");
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.CreateEntityStart;
						CameraController.Instance.ReturnLockOnCameraMode(0f, (EViewTargetBlendFunction)0);
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:CreateEntities Start");
						CreatureController.Instance.CreateEntityFromPending((EAddEntityType)0);
						if (CS_0024_003C_003E8__locals132.isSeamlessTravel && SeamlessTravelModel.Instance.UseTreadmill)
						{
							Log.Instance.Info((ELogModule)212, (ELogAuthor)51, "[无缝加载]等待地板消失(开始)", default(ReadOnlySpan<(string, object)>));
							val2 = SeamlessTravelModel.Instance.TransitionFloorUnloadedPromise.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 11);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_101b;
						}
						goto IL_1043;
						IL_0504:
						val2.GetResult();
						Log.Instance.Info((ELogModule)212, (ELogAuthor)51, "[无缝加载]等待进入目标场景(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_052c;
						IL_052c:
						ActorSystem.Instance.State = (EActorSystemState)1;
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:加载地图，BeginLoadMap完成", default(ReadOnlySpan<(string, object)>));
						val2 = CS_0024_003C_003E8__locals132.gameModeModel.OpenLevelPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_05bb;
						IL_1c24:
						val2.GetResult();
						val3 = TeleportTransitionHelper.WaitPlayFlowFadeOut(GameModeModel.Instance.PlayFlowPb);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 26);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_1c91;
						IL_05bb:
						val2.GetResult();
						if (CS_0024_003C_003E8__locals132.isSeamlessTravel)
						{
							SeamlessTravelController.Instance.PostLoadedLevel();
						}
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:OpenLevel End");
						UiManager.Instance.UnLockOpen();
						Log.Instance.Info((ELogModule)340, (ELogAuthor)10, "加载场景:恢复网络消息处理", default(ReadOnlySpan<(string, object)>));
						Net.Instance.ResumeAllNotifyCallback();
						LevelSequencePlayer.SetBanned(value: false);
						LguiEventSystemManager.Instance.RefreshCurrentInputModule();
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:加载地图(完成)", default(ReadOnlySpan<(string, object)>));
						LoadingController.Instance.SetProgress(30);
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.OpenLevelEnd;
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:等待AfterJoinSceneNotify(开始)", default(ReadOnlySpan<(string, object)>));
						val2 = CS_0024_003C_003E8__locals132.gameModeModel.AfterJoinSceneNotifyPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_06e8;
						IL_158a:
						val2.GetResult();
						goto IL_1592;
						IL_18cd:
						val2.GetResult();
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:OpenBattleViewFromLoading Start");
						CS_0024_003C_003E8__locals132.gameModeModel.CloseLoadingPhaseOpenBattleViewProfiler.Restart();
						if (!SeamlessTravelModel.Instance.IsSeamlessTravel)
						{
							val2 = BattleUiControl.Instance.OpenBattleViewFromLoading().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 21);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_1961;
						}
						goto IL_1969;
						IL_101b:
						val2.GetResult();
						Log.Instance.Info((ELogModule)212, (ELogAuthor)51, "[无缝加载]等待地板消失(完成)", default(ReadOnlySpan<(string, object)>));
						goto IL_1043;
						IL_06e8:
						val2.GetResult();
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:等待AfterJoinSceneNotify(完成)", default(ReadOnlySpan<(string, object)>));
						FKuroPerfSightHelper.EndExtTag("Load.OpenLevel");
						CS_0024_003C_003E8__locals132.gameModeModel.OpenLevelProfiler.Stop();
						obj = CS_0024_003C_003E8__locals132;
						CS_0024_003C_003E8__locals132.gameModeModel.PreloadProfiler.Restart();
						FKuroPerfSightHelper.BeginExtTag("Load.Preload");
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.PreloadStart;
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:预加载(开始)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:Preload Start");
						loadGroup = new LoadGroup("Preload阶段");
						relativeProgress = 5f;
						loadGroup.Add("应用MPC", () =>
						{
							Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:应用MPC(开始)", default(ReadOnlySpan<(string, object)>));
							CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:ApplyMaterialParameterCollection Start");
							CS_0024_003C_003E8__locals132.gameModeModel.PreloadApplyMaterialParameterCollectionProfiler.Restart();
							CS_0024_003C_003E8__locals132._003C_003E4__this.ApplyMaterialParameterCollection((IDictionary<int, int>)CS_0024_003C_003E8__locals132.sceneInformation.AreaMpc);
							return true;
						}, [AsyncStateMachine(typeof(_003C_003CLoad_003Eb__3_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0031: Unknown result type (might be due to invalid IL or missing references)
							_003C_003CLoad_003Eb__3_003Ed obj2 = default;
							obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
							obj2._003C_003E4__this = CS_0024_003C_003E8__locals132;
							obj2._003C_003E1__state = -1;
							obj2._003C_003Et__builder.Start<_003C_003CLoad_003Eb__3_003Ed>(ref obj2);
							return obj2._003C_003Et__builder.Task;
						}, (bool flag3) =>
						{
							if (flag3)
							{
								LoadingController.Instance.AddProgress(relativeProgress * 0.2f, 35);
							}
							obj.gameModeModel.PreloadApplyMaterialParameterCollectionProfiler.Stop();
							obj._003C_003E4__this.CreateStat("IosAuditController.Load:ApplyMaterialParameterCollection End");
							Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:应用MPC(完成)", default(ReadOnlySpan<(string, object)>));
						});
						loadGroup.Add("预加载Common、Entity资源", () =>
						{
							Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:预加载公共资源、实体资源(开始)", default(ReadOnlySpan<(string, object)>));
							CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:CommonAndEntityAsset Start");
							CS_0024_003C_003E8__locals132.gameModeModel.PreloadCommonAndEntityProfiler.Restart();
							CS_0024_003C_003E8__locals132._003C_003E4__this.CheckPreload((bool _) =>
							{
								WorldModel.Instance.SetMapDone(value: true);
								GameModeModel.Instance.RemoveLoadMapHandle("IosAuditController.Load");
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
							obj2._003C_003E4__this = CS_0024_003C_003E8__locals132;
							obj2._003C_003E1__state = -1;
							obj2._003C_003Et__builder.Start<_003C_003CLoad_003Eb__6_003Ed>(ref obj2);
							return obj2._003C_003Et__builder.Task;
						}, (bool flag3) =>
						{
							if (flag3)
							{
								LoadingController.Instance.AddProgress(relativeProgress * 0.6f, 35);
							}
							obj.gameModeModel.PreloadCommonAndEntityProfiler.Stop();
							obj._003C_003E4__this.CreateStat("IosAuditController.Load:CommonAndEntityAsset End");
							Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:预加载公共资源、实体资源(完成)", new ReadOnlySpan<(string, object)>(("结果", (object)flag3)));
						});
						loadGroup.Add("LoadBattleView", () =>
						{
							CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:PreloadBattleViewFromLoading Start");
							return true;
						}, [AsyncStateMachine(typeof(_003C_003Ec._003C_003CLoad_003Eb__23_9_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0029: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec._003C_003CLoad_003Eb__23_9_003Ed obj2 = default;
							obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
							obj2._003C_003E1__state = -1;
							obj2._003C_003Et__builder.Start<_003C_003Ec._003C_003CLoad_003Eb__23_9_003Ed>(ref obj2);
							return obj2._003C_003Et__builder.Task;
						}, (bool flag3) =>
						{
							if (flag3)
							{
								LoadingController.Instance.AddProgress(relativeProgress * 0.1f, 35);
							}
							obj._003C_003E4__this.CreateStat("IosAuditController.Load:PreloadBattleViewFromLoading End");
						});
						loadGroup.Add("Controller Preload", () =>
						{
							CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:Controller Preload Start");
							CS_0024_003C_003E8__locals132.gameModeModel.PreloadControllerProfiler.Restart();
							return true;
						}, [AsyncStateMachine(typeof(_003C_003Ec._003C_003CLoad_003Eb__23_12_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0029: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec._003C_003CLoad_003Eb__23_12_003Ed obj2 = default;
							obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
							obj2._003C_003E1__state = -1;
							obj2._003C_003Et__builder.Start<_003C_003Ec._003C_003CLoad_003Eb__23_12_003Ed>(ref obj2);
							return obj2._003C_003Et__builder.Task;
						}, (bool flag3) =>
						{
							if (flag3)
							{
								LoadingController.Instance.AddProgress(relativeProgress * 0.1f, 35);
							}
							obj.gameModeModel.PreloadControllerProfiler.Stop();
							obj._003C_003E4__this.CreateStat("IosAuditController.Load:Controller Preload End");
						});
						val2 = loadGroup.Run().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_0965;
						IL_1592:
						CS_0024_003C_003E8__locals132.gameModeModel.OpenBattleViewProfiler.Stop();
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:OpenBattleViewFromLoading End");
						goto IL_15b2;
						IL_1043:
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:加载编队(开始)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:LoadFormation Start");
						val2 = SceneTeamModel.Instance.LoadTeamPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 12);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_10d7;
						IL_15b2:
						if (!CS_0024_003C_003E8__locals132.isSeamlessTravel)
						{
							CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetArmLengthAndRotation(Rotator.ZeroRotator);
							CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetInitialCameraRotation();
						}
						LoadingController.Instance.SetProgress(90);
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.WorldDoneEnd;
						FKuroPerfSightHelper.EndExtTag("Load.WorldDone");
						CS_0024_003C_003E8__locals132.gameModeModel.WorldDoneProfiler.Stop();
						GameModeModel.Instance.CloseLoadingProfiler.Restart();
						FKuroPerfSightHelper.BeginExtTag("Load.CloseLoading");
						LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)8);
						WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
						CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.CloseLoadingStart;
						if (SeamlessTravelModel.Instance.IsSeamlessTravel)
						{
							val3 = SeamlessTravelController.Instance.EndSeamlessTravel();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 17);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_16d0;
						}
						if (GameModeModel.Instance.UseAsBlackScreen)
						{
							Log.Instance.Info((ELogModule)340, (ELogAuthor)46, "加载场景:关闭纯黑幕界面(开始)", default(ReadOnlySpan<(string, object)>));
							val3 = LoadingController.Instance.GameModeCloseLoading();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 18);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_1776;
						}
						if (GameModeModel.Instance.PlayTravelMp4)
						{
							Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:等待CG结束(开始)", default(ReadOnlySpan<(string, object)>));
							val2 = GameModeModel.Instance.VideoStartPromise.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 20);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_18cd;
						}
						if (GameModeModel.Instance.UseShowCenterText)
						{
							Log.Instance.Info((ELogModule)340, (ELogAuthor)46, "加载场景:关闭黑幕白字界面(开始)", default(ReadOnlySpan<(string, object)>));
							val3 = LoadingController.Instance.GameModeCloseLoading();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 23);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_1ad0;
						}
						if (GameModeModel.Instance.PlayFlowPb != null)
						{
							Log.Instance.Info((ELogModule)340, (ELogAuthor)75, "加载场景:关闭剧情过渡界面(开始)", default(ReadOnlySpan<(string, object)>));
							val2 = GameModeModel.Instance.PlayFlowEndPromise.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 25);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_1c24;
						}
						if (GameModeModel.Instance.SpecialTransitionPb != null)
						{
							Log.Instance.Info((ELogModule)340, (ELogAuthor)88, "加载场景:关闭特殊过渡界面(开始)", default(ReadOnlySpan<(string, object)>));
							val3 = SpecialTransitionController.Instance.CloseSpecialTransitionLoading();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 28);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_1dc9;
						}
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:关闭Loading界面(开始)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:CloseLoading Start");
						val3 = LoadingController.Instance.GameModeCloseLoading();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 29);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoad_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_1e9a;
						IL_10d7:
						val2.GetResult();
						CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:LoadFormation End");
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:加载编队(完成)", default(ReadOnlySpan<(string, object)>));
						Log.Instance.Info((ELogModule)340, (ELogAuthor)17, "加载场景:等待场景战斗实体加载(开始)", default(ReadOnlySpan<(string, object)>));
						val6 = BulletModel.Instance.WaitSceneBulletOwnerInit();
						if (val6 != null)
						{
							val2 = val6.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 13);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoad_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_119b;
						}
						goto IL_11a3;
						IL_119b:
						val2.GetResult();
						goto IL_11a3;
					}
					val.GetResult();
					CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load:SceneLoadingFinishRequest End");
					Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:通知服务端加载完成（完成）", default(ReadOnlySpan<(string, object)>));
					InstanceDungeon value = GameModeModel.Instance.InstanceDungeon.Value;
					int mapConfigId = value.MapConfigId;
					value = GameModeModel.Instance.InstanceDungeon.Value;
					int id = value.Id;
					Vector inputP = Vector.Create((IVector)(object)CS_0024_003C_003E8__locals132.gameModeModel.BornLocation);
					if (!UnopenedAreaController.Instance.OnCheckUnopenedArea(inputP, mapConfigId, id))
					{
						Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:检测到处于未开放区域，请求传送", default(ReadOnlySpan<(string, object)>));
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
					CS_0024_003C_003E8__locals132.gameModeModel.WorldDoneAndLoadingClosed = true;
					CS_0024_003C_003E8__locals132.gameModeModel.LoadingPhase = ELoadingPhase.Finished;
					EventSystem.Instance.Emit(EEventName.WorldDoneAndCloseLoading);
					CS_0024_003C_003E8__locals132.gameModeModel.ResetPromise();
					CS_0024_003C_003E8__locals132._003C_003E4__this.CreateStat("IosAuditController.Load: End");
					Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:加载完成", default(ReadOnlySpan<(string, object)>));
					string s_device_type = "Unknown";
					FBasicInfo basicInfo = KuroSdkModel.Instance.GetBasicInfo();
					if ((UnrealScriptStructProxy)(object)basicInfo != (UnrealScriptStructProxy)null)
					{
						s_device_type = basicInfo.ModelName;
					}
					if (CloudGameManagerLauncher.Instance.IsPreLaunch)
					{
						Log.Instance.Info((ELogModule)340, (ELogAuthor)16, "CloudGame 进入游戏", default(ReadOnlySpan<(string, object)>));
						UKuroCloudGameWrapper.SendDataToPipeBinary("HotPatchEnterGame");
					}
					GameModeModel.Instance.CloseLoadingProfiler.Stop();
					GameModeModel.Instance.LoadWorldProfiler.Stop();
					CS_0024_003C_003E8__locals132._003C_003E4__this.PrintLoadDetail(CS_0024_003C_003E8__locals132.gameModeModel.BornLocation ?? new FVectorDouble());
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

			public _003C_003Ec__DisplayClass23_0 _003C_003E4__this;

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
				_003C_003Ec__DisplayClass23_0 obj = _003C_003E4__this;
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

			public _003C_003Ec__DisplayClass23_0 _003C_003E4__this;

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
				_003C_003Ec__DisplayClass23_0 obj = _003C_003E4__this;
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

		public IosAuditController _003C_003E4__this;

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
			Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:应用MPC(开始)", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.CreateStat("IosAuditController.Load:ApplyMaterialParameterCollection Start");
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
			Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:预加载公共资源、实体资源(开始)", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.CreateStat("IosAuditController.Load:CommonAndEntityAsset Start");
			gameModeModel.PreloadCommonAndEntityProfiler.Restart();
			_003C_003E4__this.CheckPreload((bool _) =>
			{
				WorldModel.Instance.SetMapDone(value: true);
				GameModeModel.Instance.RemoveLoadMapHandle("IosAuditController.Load");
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
			_003C_003E4__this.CreateStat("IosAuditController.Load:PreloadBattleViewFromLoading Start");
			return true;
		}

		internal bool _003CLoad_003Eb__11()
		{
			_003C_003E4__this.CreateStat("IosAuditController.Load:Controller Preload Start");
			gameModeModel.PreloadControllerProfiler.Restart();
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass34_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CCreateSwitchDataLayerTask_003Eb__3_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass34_0 _003C_003E4__this;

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
				_003C_003Ec__DisplayClass34_0 obj = _003C_003E4__this;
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

		public IosAuditController _003C_003E4__this;

		public string[] unloadDataLayers;

		public string[] activateDataLayers;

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
	private sealed class _003C_003Ec__DisplayClass40_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CNormalSwitchDataLayerInternal_003Eb__2_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass40_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0096: Unknown result type (might be due to invalid IL or missing references)
				//IL_009b: Unknown result type (might be due to invalid IL or missing references)
				//IL_009f: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass40_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f0;
					}
					_003C_003Ec__DisplayClass40_0 obj2 = obj;
					Log.Instance.Info((ELogModule)340, (ELogAuthor)30, "切换DataLayer:检测场景流送(开始)", default(ReadOnlySpan<(string, object)>));
					obj._003C_003E4__this.CreateStat("IosAuditController.SwitchDataLayer:CheckStreaming Start");
					if (obj.actorComponent != null)
					{
						Vector startLocation = obj.actorComponent.ActorLocationProxy;
						UniTask val2 = obj._003C_003E4__this.CheckWorldPartitionStreamingCompleted(obj.switchCtx.DataLayerChangeVoxelPromise, obj.switchCtx.DataLayerChangeStreamingPromise, () =>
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
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CNormalSwitchDataLayerInternal_003Eb__2_003Ed>(ref val, ref this);
							return;
						}
						goto IL_00f0;
					}
					goto end_IL_000e;
					IL_00f0:
					val.GetResult();
					obj._003C_003E4__this.CreateStat("IosAuditController.SwitchDataLayer:CheckStreaming End");
					Log.Instance.Info((ELogModule)340, (ELogAuthor)30, "切换DataLayer:检测场景流送(完成)", default(ReadOnlySpan<(string, object)>));
					obj.cleanupLoadScaffold();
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
		private struct _003C_003CNormalSwitchDataLayerInternal_003Eb__4_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass40_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_0088: Unknown result type (might be due to invalid IL or missing references)
				//IL_008d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0091: Unknown result type (might be due to invalid IL or missing references)
				//IL_0096: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass40_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00df;
					}
					_003C_003Ec__DisplayClass40_0 obj2 = obj;
					Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:步骤-等待渲染资源流送完成", default(ReadOnlySpan<(string, object)>));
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
						goto IL_00df;
					}
					goto end_IL_000e;
					IL_00df:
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

		public string[] unloadDataLayers;

		public string[] activateDataLayers;

		public IosAuditController _003C_003E4__this;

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
				Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:清理切换脚手架(LoadMode/LoadMapHandle)", default(ReadOnlySpan<(string, object)>));
				if (bEnterLoadingMode)
				{
					LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)9);
				}
				GameModeModel.Instance.RemoveLoadMapHandle("SwitchDataLayerInternal");
			}
		}

		internal UniTask _003CNormalSwitchDataLayerInternal_003Eb__1(SequenceContext _)
		{
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			string[] array = unloadDataLayers;
			if (array == null || array.Length == 0)
			{
				string[] array2 = activateDataLayers;
				if (array2 == null || array2.Length == 0)
				{
					goto IL_0045;
				}
			}
			EventSystem.Instance.Emit<ELevelEnvChangeType, Nullable, float?>(EEventName.OnLevelEnvChange, ELevelEnvChangeType.DataLayer, null, null);
			goto IL_0045;
			IL_0045:
			string[] array3 = unloadDataLayers;
			if (array3 != null && array3.Length != 0)
			{
				Log.Instance.Info((ELogModule)340, (ELogAuthor)30, "切换DataLayer:卸载DataLayer(开始)", default(ReadOnlySpan<(string, object)>));
				string[] array4 = unloadDataLayers;
				foreach (string dataLayerPath in array4)
				{
					_003C_003E4__this.UnloadDataLayer(dataLayerPath);
				}
				Log.Instance.Info((ELogModule)340, (ELogAuthor)30, "切换DataLayer:卸载DataLayer(完成)", default(ReadOnlySpan<(string, object)>));
			}
			string[] array5 = activateDataLayers;
			if (array5 != null && array5.Length != 0)
			{
				Log.Instance.Info((ELogModule)340, (ELogAuthor)30, "切换DataLayer:加载DataLayer(开始)", default(ReadOnlySpan<(string, object)>));
				string[] array4 = activateDataLayers;
				foreach (string dataLayerPath2 in array4)
				{
					_003C_003E4__this.ActivateDataLayer(dataLayerPath2);
				}
				Log.Instance.Info((ELogModule)340, (ELogAuthor)30, "切换DataLayer:加载DataLayer(完成)", default(ReadOnlySpan<(string, object)>));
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
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			if (bWaitingRenderAssetDone && actorComponent != null)
			{
				EventSystem.Instance.Emit(EEventName.FixBornLocation);
			}
			switchCtx.ClearDataLayerStreamingData();
			Log.Instance.Info((ELogModule)340, (ELogAuthor)30, "切换DataLayer:(完成)", default(ReadOnlySpan<(string, object)>));
			return UniTask.CompletedTask;
		}

		internal void _003CNormalSwitchDataLayerInternal_003Eb__6()
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("卸载的DataLayer", string.Join(",", unloadDataLayers ?? Array.Empty<string>()));
			buffer[1] = ("加载的DataLayer", string.Join(",", activateDataLayers ?? Array.Empty<string>()));
			instance.Info((ELogModule)340, (ELogAuthor)40, "切换DataLayer:被打断，强制收到终态", (ReadOnlySpan<(string, object)>)buffer);
			string[] array = unloadDataLayers;
			if (array != null && array.Length != 0)
			{
				string[] array2 = unloadDataLayers;
				foreach (string dataLayerPath in array2)
				{
					_003C_003E4__this.UnloadDataLayer(dataLayerPath);
				}
			}
			string[] array3 = activateDataLayers;
			if (array3 != null && array3.Length != 0)
			{
				string[] array2 = activateDataLayers;
				foreach (string dataLayerPath2 in array2)
				{
					_003C_003E4__this.ActivateDataLayer(dataLayerPath2);
				}
			}
			switchCtx.ClearDataLayerStreamingData();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAwaitSwitchDataLayer_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string[] unloadDataLayers;

		public string[] activateDataLayers;

		public string sequencePath;

		public IosAuditController _003C_003E4__this;

		public Action<bool> callback;

		public string sequenceMarkBeforeModifyMaterial;

		public string materialDataForLoadedLayers;

		public string materialDataForUnloadLayers;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					TeleportModel instance = TeleportModel.Instance;
					if (instance == null || !instance.IsTeleport)
					{
						GameModeModel instance2 = GameModeModel.Instance;
						if (instance2 == null || !instance2.Loading)
						{
							goto IL_005a;
						}
					}
					Log.Instance.Warn((ELogModule)340, (ELogAuthor)40, "切换DataLayer时正在传送/加载中，会被TaskSystem按序延后处理", default(ReadOnlySpan<(string, object)>));
					goto IL_005a;
				}
				Awaiter<bool> val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_01a5;
				IL_01a5:
				val.GetResult();
				goto end_IL_000e;
				IL_005a:
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("卸载", string.Join(",", unloadDataLayers ?? Array.Empty<string>()));
				buffer[1] = ("加载", string.Join(",", activateDataLayers ?? Array.Empty<string>()));
				buffer[2] = ("sequencePath", sequencePath ?? "");
				instance3.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:请求切换DataLayer", (ReadOnlySpan<(string, object)>)buffer);
				AsyncTask asyncTask = iosAuditController.CreateSwitchDataLayerTask(unloadDataLayers, activateDataLayers, callback, sequencePath, sequenceMarkBeforeModifyMaterial, materialDataForLoadedLayers, materialDataForUnloadLayers);
				TaskSystem.Instance.AddTask(asyncTask);
				TaskSystem.Instance.Run();
				val = asyncTask.Promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAwaitSwitchDataLayer_003Ed__33>(ref val, ref this);
					return;
				}
				goto IL_01a5;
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
	private struct _003CCheckRenderAssetsStreamingCompleted_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string reason;

		public FVectorDouble viewOrigin;

		public IosAuditController _003C_003E4__this;

		public Func<bool> abortCheckCondition;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Expected Obj, but got Unknown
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
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Expected Obj, but got Unknown
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Expected Obj, but got Unknown
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_026a;
				}
				string reason = this.reason;
				FVectorDouble viewOrigin = this.viewOrigin;
				IosAuditController iosAuditController2 = _003C_003E4__this;
				Func<bool> abortCheckCondition = this.abortCheckCondition;
				GameModeModel gameModeModel = GameModeModel.Instance;
				if (UObjectGlobals.GetWorld((UObject)(object)GlobalData.World).K2_GetWorldSettings().bEnableWorldPartition)
				{
					UWorldPartitionSubsystem worldPartitionSubsystem = (UWorldPartitionSubsystem)UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass()));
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
					iosAuditController.ResetRenderAssetsQuery(worldPartitionSubsystem, querySource, true);
					TimerHandle? checkRenderAssetsTimeoutId = gameModeModel.CheckRenderAssetsTimeoutId;
					if (checkRenderAssetsTimeoutId != null && checkRenderAssetsTimeoutId.Valid())
					{
						TimerSystem.Instance.Remove(gameModeModel.CheckRenderAssetsTimeoutId);
						gameModeModel.CheckRenderAssetsTimeoutId = null;
					}
					GameModePromise renderAssetsCompletedInternal = new GameModePromise();
					bool ignoreQuerySource = false;
					if (!GlobalData.IsPlayInEditor)
					{
						gameModeModel.CheckRenderAssetsTimeoutId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
						{
							//IL_005d: Unknown result type (might be due to invalid IL or missing references)
							//IL_0139: Unknown result type (might be due to invalid IL or missing references)
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
							buffer2[0] = ("Reason", reason);
							buffer2[1] = ("是否超时:", true);
							buffer2[2] = ("坐标", viewOrigin);
							buffer2[3] = ("画质", GameSettingsDeviceRender.Instance.GameQualitySettingLevel);
							buffer2[4] = ("相机位置", ((object)CameraController.Instance.MainModel.CameraLocation).ToString());
							buffer2[5] = ("相机旋转", ((object)CameraController.Instance.MainModel.CameraRotator).ToString());
							instance2.Error((ELogModule)83, (ELogAuthor)3, "检查渲染资源(完成)", (ReadOnlySpan<(string, object)>)buffer2);
							iosAuditController2.ResetRenderAssetsQuery(worldPartitionSubsystem, querySource);
							gameModeModel.RenderAssetDone = true;
							renderAssetsCompletedInternal.SetResult(value: true);
							iosAuditController2.AddOrRemoveRenderAssetsQueryViewInfo(viewOrigin, 0f);
						}), 40000f, (Stat)null, "IosAuditController.CheckRenderAssetsStreamingCompleted", false, 1f);
					}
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
						buffer2[1] = ("是否超时:", false);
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
						iosAuditController2.AddOrRemoveRenderAssetsQueryViewInfo(viewOrigin, 0f);
					}), 100f, 1f, (Stat)null, (string)null, true);
					val = renderAssetsCompletedInternal.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckRenderAssetsStreamingCompleted_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_026a;
				}
				gameModeModel.RenderAssetDone = true;
				result = true;
				goto end_IL_000e;
				IL_026a:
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
	private struct _003CCheckStreamingCompleted_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float relativeProgress;

		public int maxProgress;

		public IosAuditController _003C_003E4__this;

		private GameModeModel _003CgameModeModel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Expected Obj, but got Unknown
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02c6;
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
						Log.Instance.Info((ELogModule)83, (ELogAuthor)7, "[SoloGameMode.CheckStreamingCompleted] 玩家出生点。", new ReadOnlySpan<(string, object)>(("Location", (object)bornLocation)));
						UWorldPartitionStreamingSourceComponent val2 = (UWorldPartitionStreamingSourceComponent)GameModeModel.Instance.StreamingSource.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
						val2.EnableStreamingSource();
						TArray<FName> val3 = new TArray<FName>();
						Nullable val4 = WorldController.Instance.EnvironmentInfoUpdate(bornLocation.Value, isRole: true, isTeleport: true);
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
									val4 = FNameUtil.GetDynamicFName(dataLayerRuntimeHLOD[i]);
									if (val4.HasValue)
									{
										val3.Add(val4.Value);
									}
								}
							}
						}
						iosAuditController.AppendAllBaseDatalayers(val3);
						GameModePromise streamingCompleted = _003CgameModeModel_003E5__2.StreamingCompleted;
						_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId = iosAuditController.CheckTargetStreamingCompleted(val2, OneOf<CustomPromise<bool>, GameModePromise>.op_Implicit(streamingCompleted), val3, (float progress) =>
						{
							LoadingController.Instance.AddProgress(Math.Min(progress * relativeProgress, relativeProgress), maxProgress);
						}, checkPhysics: true);
						val = streamingCompleted.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckStreamingCompleted_003Ed__61>(ref val, ref this);
							return;
						}
						goto IL_02c6;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					ref(string, object) reference = ref buffer[0];
					AkiMapSource mapConfig = _003CgameModeModel_003E5__2.MapConfig;
					reference = ("地图Id", mapConfig.MapId);
					ref(string, object) reference2 = ref buffer[1];
					InstanceDungeon value = _003CgameModeModel_003E5__2.InstanceDungeon.Value;
					reference2 = ("副本Id", value.Id);
					instance.Error((ELogModule)340, (ELogAuthor)3, "[SoloGameMode.CheckStreamingCompleted] 无法找到出生点。", (ReadOnlySpan<(string, object)>)buffer);
				}
				goto end_IL_000e;
				IL_02c6:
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
	private struct _003CCheckVoxelStreamingCompleted_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float relativeProgress;

		public int maxProgress;

		public IosAuditController _003C_003E4__this;

		private GameModeModel _003CgameModeModel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Expected Obj, but got Unknown
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0223;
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
						UWorldPartitionStreamingSourceComponent val2 = (UWorldPartitionStreamingSourceComponent)GameModeModel.Instance.VoxelStreamingSource.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
						val2.EnableStreamingSource();
						GameModePromise voxelStreamingCompleted = _003CgameModeModel_003E5__2.VoxelStreamingCompleted;
						_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId = iosAuditController.CheckTargetStreamingCompleted(val2, OneOf<CustomPromise<bool>, GameModePromise>.op_Implicit(voxelStreamingCompleted), null, (float progress) =>
						{
							LoadingController.Instance.AddProgress(Math.Min(progress * relativeProgress, relativeProgress), maxProgress);
						});
						val = voxelStreamingCompleted.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckVoxelStreamingCompleted_003Ed__59>(ref val, ref this);
							return;
						}
						goto IL_0223;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					ref(string, object) reference = ref buffer[0];
					AkiMapSource mapConfig = _003CgameModeModel_003E5__2.MapConfig;
					reference = ("地图Id", mapConfig.MapId);
					ref(string, object) reference2 = ref buffer[1];
					InstanceDungeon value = _003CgameModeModel_003E5__2.InstanceDungeon.Value;
					reference2 = ("副本Id", value.Id);
					instance.Error((ELogModule)340, (ELogAuthor)3, "[SoloGameMode.CheckVoxelStreamingCompleted] 无法找到出生点。", (ReadOnlySpan<(string, object)>)buffer);
				}
				goto end_IL_000e;
				IL_0223:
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
	private struct _003CCheckWorldPartitionStreamingCompleted_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IosAuditController _003C_003E4__this;

		public CustomPromise<bool> voxelPromise;

		public Func<bool> abortCheckCondition;

		public CustomPromise<bool> streamingPromise;

		private GameModeModel _003CgameModeModel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Expected Obj, but got Unknown
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Expected Obj, but got Unknown
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018b;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_024e;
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
					instance.Error((ELogModule)340, (ELogAuthor)30, "[CheckWorldPartitionStreamingCompleted] 重复检查场景流送", (ReadOnlySpan<(string, object)>)buffer);
				}
				else if (_003CgameModeModel_003E5__2.UseWorldPartition)
				{
					streamingSourceComponent = (UWorldPartitionStreamingSourceComponent)GameModeModel.Instance.VoxelStreamingSource.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
					_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId = iosAuditController.CheckTargetStreamingCompleted(streamingSourceComponent, OneOf<CustomPromise<bool>, GameModePromise>.op_Implicit(voxelPromise), null, null, checkPhysics: false, abortCheckCondition);
					val = voxelPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckWorldPartitionStreamingCompleted_003Ed__56>(ref val, ref this);
						return;
					}
					goto IL_018b;
				}
				goto end_IL_000e;
				IL_024e:
				val.GetResult();
				TimerSystem.Instance.Remove(_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId);
				_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId = null;
				goto end_IL_000e;
				IL_018b:
				val.GetResult();
				TimerSystem.Instance.Remove(_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId);
				streamingSourceComponent = (UWorldPartitionStreamingSourceComponent)GameModeModel.Instance.StreamingSource.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
				_003CgameModeModel_003E5__2.CheckStreamingCompletedTimerId = iosAuditController.CheckTargetStreamingCompleted(streamingSourceComponent, OneOf<CustomPromise<bool>, GameModePromise>.op_Implicit(streamingPromise), null, null, checkPhysics: false, abortCheckCondition);
				val = streamingPromise.Promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckWorldPartitionStreamingCompleted_003Ed__56>(ref val, ref this);
					return;
				}
				goto IL_024e;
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
	private struct _003CExecuteWorldDoneBlockers_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IosAuditController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0126;
				}
				iosAuditController.IsWorldDoneBlockersExecuted = true;
				if (iosAuditController.WorldDoneBlockers.Count != 0)
				{
					List<(Func<UniTask>, int)> list = new List<(Func<UniTask>, int)>(iosAuditController.WorldDoneBlockers);
					iosAuditController.WorldDoneBlockers.Clear();
					Log.Instance.Info((ELogModule)340, (ELogAuthor)32, $"开始执行 WorldDone 阻塞器，共 {list.Count} 个", default(ReadOnlySpan<(string, object)>));
					List<UniTask> list2 = new List<UniTask>();
					for (int i = 0; i < list.Count; i++)
					{
						(Func<UniTask>, int) info = list[i];
						int index = i;
						list2.Add(iosAuditController.RunWorldDoneBlockerAsync(info, index));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteWorldDoneBlockers_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0126;
				}
				goto end_IL_000e;
				IL_0126:
				val.GetResult();
				Log.Instance.Info((ELogModule)340, (ELogAuthor)32, "所有 WorldDone 阻塞器执行完毕", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CLoad_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IosAuditController _003C_003E4__this;

		public SceneInformation sceneInformation;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_030c;
				}
				_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals23 = new _003C_003Ec__DisplayClass23_0();
				CS_0024_003C_003E8__locals23._003C_003E4__this = _003C_003E4__this;
				CS_0024_003C_003E8__locals23.sceneInformation = sceneInformation;
				iosAuditController.IsWorldDoneBlockersExecuted = false;
				CS_0024_003C_003E8__locals23.gameModeModel = GameModeModel.Instance;
				Nullable mode = CS_0024_003C_003E8__locals23.gameModeModel.Mode;
				CS_0024_003C_003E8__locals23.instanceDungeonConfig = CS_0024_003C_003E8__locals23.gameModeModel.InstanceDungeon;
				CS_0024_003C_003E8__locals23.mapConfig = CS_0024_003C_003E8__locals23.gameModeModel.MapConfig;
				CS_0024_003C_003E8__locals23.gameModeModel.RenderAssetDone = false;
				InterruptDataLayerSwitch();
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
				instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:开始", (ReadOnlySpan<(string, object)>)buffer);
				if (!CS_0024_003C_003E8__locals23.gameModeModel.BornLocation.HasValue)
				{
					Log.Instance.Error((ELogModule)340, (ELogAuthor)3, "加载场景:出生点坐标无效", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (CS_0024_003C_003E8__locals23.gameModeModel.BornRotator.HasValue)
					{
						value = CS_0024_003C_003E8__locals23.instanceDungeonConfig.Value;
						iosAuditController.ForceLowMemDeviceStreamingLowIfSanWangFengInstance(value.Id == 1550);
						iosAuditController.CreateStat("IosAuditController.Load: Start");
						CS_0024_003C_003E8__locals23.gameModeModel.LoadWorldProfiler.Restart();
						CS_0024_003C_003E8__locals23.gameModeModel.CreatePromise();
						CS_0024_003C_003E8__locals23.gameModeModel.SkipChangeSceneModeWait();
						CS_0024_003C_003E8__locals23.isSeamlessTravel = SeamlessTravelModel.Instance.IsSeamlessTravel;
						AsyncTask task = new AsyncTask("IosAuditController.Load", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass23_0._003C_003CLoad_003Eb__0_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0031: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec__DisplayClass23_0._003C_003CLoad_003Eb__0_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
							obj._003C_003E4__this = CS_0024_003C_003E8__locals23;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass23_0._003C_003CLoad_003Eb__0_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						});
						TaskSystem.Instance.AddTask(task);
						val = TaskSystem.Instance.Run().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoad_003Ed__23>(ref val, ref this);
							return;
						}
						goto IL_030c;
					}
					Log.Instance.Error((ELogModule)340, (ELogAuthor)3, "加载场景:出生点旋转无效", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_030c:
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
	private struct _003CNormalSwitchDataLayerInternal_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool bEnterLoadingMode;

		public string[] unloadDataLayers;

		public string[] activateDataLayers;

		public IosAuditController _003C_003E4__this;

		public bool bWaitingRenderAssetDone;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003Ec__DisplayClass40_0 CS_0024_003C_003E8__locals43 = new _003C_003Ec__DisplayClass40_0();
					CS_0024_003C_003E8__locals43.bEnterLoadingMode = bEnterLoadingMode;
					CS_0024_003C_003E8__locals43.unloadDataLayers = unloadDataLayers;
					CS_0024_003C_003E8__locals43.activateDataLayers = activateDataLayers;
					CS_0024_003C_003E8__locals43._003C_003E4__this = _003C_003E4__this;
					CS_0024_003C_003E8__locals43.bWaitingRenderAssetDone = bWaitingRenderAssetDone;
					CS_0024_003C_003E8__locals43.gameModeModel = GameModeModel.Instance;
					CS_0024_003C_003E8__locals43.switchCtx = CS_0024_003C_003E8__locals43.gameModeModel.SwitchDataLayerContext;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("卸载的DataLayer", string.Join(",", CS_0024_003C_003E8__locals43.unloadDataLayers ?? Array.Empty<string>()));
					buffer[1] = ("加载的DataLayer", string.Join(",", CS_0024_003C_003E8__locals43.activateDataLayers ?? Array.Empty<string>()));
					instance.Info((ELogModule)340, (ELogAuthor)30, "切换DataLayer:(开始)", (ReadOnlySpan<(string, object)>)buffer);
					CS_0024_003C_003E8__locals43.switchCtx.InitDataLayerStreamingData();
					GameModeModel.Instance.AddLoadMapHandle("SwitchDataLayerInternal");
					if (CS_0024_003C_003E8__locals43.bEnterLoadingMode)
					{
						LoadModeManager.Instance.SetLoadModeByReason((ELoadMode)3, (ELoadModeReason)9);
					}
					CS_0024_003C_003E8__locals43.loadScaffoldCleaned = false;
					CS_0024_003C_003E8__locals43.cleanupLoadScaffold = () =>
					{
						if (!CS_0024_003C_003E8__locals43.loadScaffoldCleaned)
						{
							CS_0024_003C_003E8__locals43.loadScaffoldCleaned = true;
							Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:清理切换脚手架(LoadMode/LoadMapHandle)", default(ReadOnlySpan<(string, object)>));
							if (CS_0024_003C_003E8__locals43.bEnterLoadingMode)
							{
								LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)9);
							}
							GameModeModel.Instance.RemoveLoadMapHandle("SwitchDataLayerInternal");
						}
					};
					CS_0024_003C_003E8__locals43.actorComponent = Global.BaseCharacter?.CharacterActorComponent;
					UniTask val = new StepSequence().AddStep((SequenceContext _) =>
					{
						//IL_014f: Unknown result type (might be due to invalid IL or missing references)
						string[] array = CS_0024_003C_003E8__locals43.unloadDataLayers;
						if (array == null || array.Length == 0)
						{
							string[] array2 = CS_0024_003C_003E8__locals43.activateDataLayers;
							if (array2 == null || array2.Length == 0)
							{
								goto IL_0045;
							}
						}
						EventSystem.Instance.Emit<ELevelEnvChangeType, Nullable, float?>(EEventName.OnLevelEnvChange, ELevelEnvChangeType.DataLayer, null, null);
						goto IL_0045;
						IL_0045:
						string[] array3 = CS_0024_003C_003E8__locals43.unloadDataLayers;
						if (array3 != null && array3.Length != 0)
						{
							Log.Instance.Info((ELogModule)340, (ELogAuthor)30, "切换DataLayer:卸载DataLayer(开始)", default(ReadOnlySpan<(string, object)>));
							string[] array4 = CS_0024_003C_003E8__locals43.unloadDataLayers;
							foreach (string dataLayerPath in array4)
							{
								CS_0024_003C_003E8__locals43._003C_003E4__this.UnloadDataLayer(dataLayerPath);
							}
							Log.Instance.Info((ELogModule)340, (ELogAuthor)30, "切换DataLayer:卸载DataLayer(完成)", default(ReadOnlySpan<(string, object)>));
						}
						string[] array5 = CS_0024_003C_003E8__locals43.activateDataLayers;
						if (array5 != null && array5.Length != 0)
						{
							Log.Instance.Info((ELogModule)340, (ELogAuthor)30, "切换DataLayer:加载DataLayer(开始)", default(ReadOnlySpan<(string, object)>));
							string[] array4 = CS_0024_003C_003E8__locals43.activateDataLayers;
							foreach (string dataLayerPath2 in array4)
							{
								CS_0024_003C_003E8__locals43._003C_003E4__this.ActivateDataLayer(dataLayerPath2);
							}
							Log.Instance.Info((ELogModule)340, (ELogAuthor)30, "切换DataLayer:加载DataLayer(完成)", default(ReadOnlySpan<(string, object)>));
						}
						if (CS_0024_003C_003E8__locals43.bWaitingRenderAssetDone)
						{
							CS_0024_003C_003E8__locals43.gameModeModel.RenderAssetDone = false;
						}
						return UniTask.CompletedTask;
					}).AddStep([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass40_0._003C_003CNormalSwitchDataLayerInternal_003Eb__2_003Ed))] (SequenceContext _) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass40_0._003C_003CNormalSwitchDataLayerInternal_003Eb__2_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals43;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass40_0._003C_003CNormalSwitchDataLayerInternal_003Eb__2_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}).AddStep((SequenceContext _) =>
					{
						//IL_002a: Unknown result type (might be due to invalid IL or missing references)
						Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:步骤-创建待生成实体", default(ReadOnlySpan<(string, object)>));
						CreatureController.Instance.CreateEntityFromPending((EAddEntityType)1);
						return UniTask.CompletedTask;
					})
						.AddStep([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass40_0._003C_003CNormalSwitchDataLayerInternal_003Eb__4_003Ed))] (SequenceContext _) =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0031: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec__DisplayClass40_0._003C_003CNormalSwitchDataLayerInternal_003Eb__4_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
							obj._003C_003E4__this = CS_0024_003C_003E8__locals43;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass40_0._003C_003CNormalSwitchDataLayerInternal_003Eb__4_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						})
						.AddStep((SequenceContext _) =>
						{
							//IL_004a: Unknown result type (might be due to invalid IL or missing references)
							if (CS_0024_003C_003E8__locals43.bWaitingRenderAssetDone && CS_0024_003C_003E8__locals43.actorComponent != null)
							{
								EventSystem.Instance.Emit(EEventName.FixBornLocation);
							}
							CS_0024_003C_003E8__locals43.switchCtx.ClearDataLayerStreamingData();
							Log.Instance.Info((ELogModule)340, (ELogAuthor)30, "切换DataLayer:(完成)", default(ReadOnlySpan<(string, object)>));
							return UniTask.CompletedTask;
						})
						.SetOnAbort(() =>
						{
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
							buffer2[0] = ("卸载的DataLayer", string.Join(",", CS_0024_003C_003E8__locals43.unloadDataLayers ?? Array.Empty<string>()));
							buffer2[1] = ("加载的DataLayer", string.Join(",", CS_0024_003C_003E8__locals43.activateDataLayers ?? Array.Empty<string>()));
							instance2.Info((ELogModule)340, (ELogAuthor)40, "切换DataLayer:被打断，强制收到终态", (ReadOnlySpan<(string, object)>)buffer2);
							string[] array = CS_0024_003C_003E8__locals43.unloadDataLayers;
							if (array != null && array.Length != 0)
							{
								string[] array2 = CS_0024_003C_003E8__locals43.unloadDataLayers;
								foreach (string dataLayerPath in array2)
								{
									CS_0024_003C_003E8__locals43._003C_003E4__this.UnloadDataLayer(dataLayerPath);
								}
							}
							string[] array3 = CS_0024_003C_003E8__locals43.activateDataLayers;
							if (array3 != null && array3.Length != 0)
							{
								string[] array2 = CS_0024_003C_003E8__locals43.activateDataLayers;
								foreach (string dataLayerPath2 in array2)
								{
									CS_0024_003C_003E8__locals43._003C_003E4__this.ActivateDataLayer(dataLayerPath2);
								}
							}
							CS_0024_003C_003E8__locals43.switchCtx.ClearDataLayerStreamingData();
						})
						.SetFinally(CS_0024_003C_003E8__locals43.cleanupLoadScaffold)
						.Run(new DataLayerSwitchAbortSignal());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNormalSwitchDataLayerInternal_003Ed__40>(ref val2, ref this);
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
	private struct _003COpenLoading_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private GameModePromise _003Cpromise_003E5__2;

		private GameModeModel _003CgameModel_003E5__3;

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
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0404: Unknown result type (might be due to invalid IL or missing references)
			//IL_040c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_057b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0580: Unknown result type (might be due to invalid IL or missing references)
			//IL_0588: Unknown result type (might be due to invalid IL or missing references)
			//IL_0638: Unknown result type (might be due to invalid IL or missing references)
			//IL_063d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0645: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_06db: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0786: Unknown result type (might be due to invalid IL or missing references)
			//IL_078b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0793: Unknown result type (might be due to invalid IL or missing references)
			//IL_0850: Unknown result type (might be due to invalid IL or missing references)
			//IL_0855: Unknown result type (might be due to invalid IL or missing references)
			//IL_085d: Unknown result type (might be due to invalid IL or missing references)
			//IL_08f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_08fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0902: Unknown result type (might be due to invalid IL or missing references)
			//IL_0982: Unknown result type (might be due to invalid IL or missing references)
			//IL_0987: Unknown result type (might be due to invalid IL or missing references)
			//IL_098f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0488: Unknown result type (might be due to invalid IL or missing references)
			//IL_048d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0491: Unknown result type (might be due to invalid IL or missing references)
			//IL_0496: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0603: Unknown result type (might be due to invalid IL or missing references)
			//IL_0608: Unknown result type (might be due to invalid IL or missing references)
			//IL_0747: Unknown result type (might be due to invalid IL or missing references)
			//IL_074c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0750: Unknown result type (might be due to invalid IL or missing references)
			//IL_0755: Unknown result type (might be due to invalid IL or missing references)
			//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_09e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_09ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_09f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_09f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_061d: Unknown result type (might be due to invalid IL or missing references)
			//IL_061f: Unknown result type (might be due to invalid IL or missing references)
			//IL_076b: Unknown result type (might be due to invalid IL or missing references)
			//IL_076d: Unknown result type (might be due to invalid IL or missing references)
			//IL_08da: Unknown result type (might be due to invalid IL or missing references)
			//IL_08dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a0d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_053d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0542: Unknown result type (might be due to invalid IL or missing references)
			//IL_0546: Unknown result type (might be due to invalid IL or missing references)
			//IL_054b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0698: Unknown result type (might be due to invalid IL or missing references)
			//IL_069d: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0560: Unknown result type (might be due to invalid IL or missing references)
			//IL_0562: Unknown result type (might be due to invalid IL or missing references)
			//IL_0943: Unknown result type (might be due to invalid IL or missing references)
			//IL_0948: Unknown result type (might be due to invalid IL or missing references)
			//IL_094c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0951: Unknown result type (might be due to invalid IL or missing references)
			//IL_0811: Unknown result type (might be due to invalid IL or missing references)
			//IL_0816: Unknown result type (might be due to invalid IL or missing references)
			//IL_081a: Unknown result type (might be due to invalid IL or missing references)
			//IL_081f: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0967: Unknown result type (might be due to invalid IL or missing references)
			//IL_0969: Unknown result type (might be due to invalid IL or missing references)
			//IL_0835: Unknown result type (might be due to invalid IL or missing references)
			//IL_0837: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
				{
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__66>(ref val, ref this);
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__66>(ref val, ref this);
							return;
						}
						goto IL_0173;
					}
					UniTask val3;
					if (GameModeModel.Instance.PlayTravelMp4)
					{
						Log.Instance.Info((ELogModule)340, (ELogAuthor)46, "加载场景:播放CG(开始)", default(ReadOnlySpan<(string, object)>));
						val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.CG, ELoadingPerform.CG, null, GameModeModel.Instance.TravelMp4Path, (Action)(() =>
						{
							TeleportFlowEndRequest val4 = TeleportFlowEndRequest.Create();
							val4.FlowName = GameModeModel.Instance.TravelMp4Path ?? "";
							Net.Instance.Call((ERequestMessageId)25361, (IMessage)(object)val4, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
							{
								//IL_0001: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Expected Obj, but got Unknown
								//IL_002b: Unknown result type (might be due to invalid IL or missing references)
								//IL_000b: Unknown result type (might be due to invalid IL or missing references)
								TeleportFlowEndResponse val5 = (TeleportFlowEndResponse)msg;
								if (val5 == null || (int)val5.Code != 0)
								{
									Log.Instance.Info((ELogModule)203, (ELogAuthor)46, "播放CG完成请求失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val5.Code)));
								}
								GameModeModel.Instance.VideoStartPromise.SetResult(value: true);
							}), 0);
						}), false);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoading_003Ed__66>(ref val2, ref this);
							return;
						}
						goto IL_0250;
					}
					if (GameModeModel.Instance.UseAsBlackScreen)
					{
						Log.Instance.Info((ELogModule)340, (ELogAuthor)46, "加载场景:打开纯黑幕界面(开始)", default(ReadOnlySpan<(string, object)>));
						LoadingModel.Instance.SetIsLoading(isLoading: true);
						bool isBanMapSound = InstanceDungeonEntranceModel.Instance.IsBanMapSound;
						InstanceDungeonEntranceModel.Instance.IsBanMapSound = false;
						val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.LoadingTeleport, ELoadingPerform.CameraFade, "Loading", 1f, GameModeModel.Instance.BlackScreenColor, false, false, null, true, isBanMapSound);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoading_003Ed__66>(ref val2, ref this);
							return;
						}
						goto IL_041b;
					}
					if (GameModeModel.Instance.UseShowCenterText)
					{
						Log.Instance.Info((ELogModule)340, (ELogAuthor)46, "加载场景:打开黑幕白字界面(开始)", default(ReadOnlySpan<(string, object)>));
						LoadingModel.Instance.SetIsLoading(isLoading: true);
						val3 = TeleportTransitionHelper.PlayTransitionCenterText(GameModeModel.Instance.ShowCenterTextFlow);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoading_003Ed__66>(ref val2, ref this);
							return;
						}
						goto IL_0597;
					}
					TransitionWithSpineLoadingPb specialTransitionPb = GameModeModel.Instance.SpecialTransitionPb;
					if (specialTransitionPb != null)
					{
						Log.Instance.Info((ELogModule)340, (ELogAuthor)88, "加载场景:打开特殊过渡界面(开始)", default(ReadOnlySpan<(string, object)>));
						val3 = TeleportTransitionHelper.PlayTransitionSpecial(specialTransitionPb, "IosAuditProcedure");
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 8);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoading_003Ed__66>(ref val2, ref this);
							return;
						}
						goto IL_06f2;
					}
					TransitionPlayFlowPb playFlowPb = GameModeModel.Instance.PlayFlowPb;
					if (playFlowPb != null)
					{
						Log.Instance.Info((ELogModule)340, (ELogAuthor)75, "加载场景:打开剧情过渡界面(开始)", default(ReadOnlySpan<(string, object)>));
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoading_003Ed__66>(ref val2, ref this);
							return;
						}
						goto IL_086c;
					}
					Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:打开Loading界面(开始)", default(ReadOnlySpan<(string, object)>));
					val3 = LoadingController.Instance.GameModeOpenLoading();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 12);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoading_003Ed__66>(ref val2, ref this);
						return;
					}
					goto IL_099e;
				}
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
					goto IL_0250;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_030d;
				case 4:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_041b;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04e2;
				case 6:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0597;
				case 7:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0654;
				case 8:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_06f2;
				case 9:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_07a2;
				case 10:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_086c;
				case 11:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0911;
				case 12:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_099e;
				case 13:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_099e:
					val2.GetResult();
					Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:打开Loading界面(完成)", default(ReadOnlySpan<(string, object)>));
					_003Cpromise_003E5__2.SetResult(value: true);
					_003CgameModel_003E5__3.OpenLoadingEnd.SetResult(value: true);
					val = _003Cpromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 13);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__66>(ref val, ref this);
						return;
					}
					break;
					IL_04e2:
					result = val.GetResult();
					goto end_IL_0007;
					IL_00cf:
					result = val.GetResult();
					goto end_IL_0007;
					IL_030d:
					result = val.GetResult();
					goto end_IL_0007;
					IL_0597:
					val2.GetResult();
					BlackScreenController.Instance.RemoveBlackScreen("None", "LeaveScene");
					Log.Instance.Info((ELogModule)340, (ELogAuthor)46, "加载场景:打开黑幕白字界面(完成)", default(ReadOnlySpan<(string, object)>));
					_003Cpromise_003E5__2.SetResult(value: true);
					_003CgameModel_003E5__3.OpenLoadingEnd.SetResult(value: true);
					val = _003Cpromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__66>(ref val, ref this);
						return;
					}
					goto IL_0654;
					IL_041b:
					val2.GetResult();
					BlackScreenController.Instance.RemoveBlackScreen("None", "LeaveScene");
					LevelLoadingController.Instance.ReleaseMuteForLeaveScene();
					Log.Instance.Info((ELogModule)340, (ELogAuthor)46, "加载场景:打开纯黑幕界面(完成)", default(ReadOnlySpan<(string, object)>));
					_003Cpromise_003E5__2.SetResult(value: true);
					_003CgameModel_003E5__3.OpenLoadingEnd.SetResult(value: true);
					val = _003Cpromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__66>(ref val, ref this);
						return;
					}
					goto IL_04e2;
					IL_0173:
					result = val.GetResult();
					goto end_IL_0007;
					IL_0654:
					result = val.GetResult();
					goto end_IL_0007;
					IL_0911:
					result = val.GetResult();
					goto end_IL_0007;
					IL_06f2:
					val2.GetResult();
					Log.Instance.Info((ELogModule)340, (ELogAuthor)88, "加载场景:打开特殊过渡界面(完成)", default(ReadOnlySpan<(string, object)>));
					LoadingModel.Instance.SetIsLoading(isLoading: true);
					_003Cpromise_003E5__2.SetResult(value: true);
					_003CgameModel_003E5__3.OpenLoadingEnd.SetResult(value: true);
					val = _003Cpromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 9);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__66>(ref val, ref this);
						return;
					}
					goto IL_07a2;
					IL_086c:
					val2.GetResult();
					Log.Instance.Info((ELogModule)340, (ELogAuthor)75, "加载场景:打开剧情过渡界面(完成)", default(ReadOnlySpan<(string, object)>));
					_003Cpromise_003E5__2.SetResult(value: true);
					_003CgameModel_003E5__3.OpenLoadingEnd.SetResult(value: true);
					val = _003Cpromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 11);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__66>(ref val, ref this);
						return;
					}
					goto IL_0911;
					IL_07a2:
					result = val.GetResult();
					goto end_IL_0007;
					IL_0250:
					val2.GetResult();
					_003CgameModel_003E5__3.OpenLoadingEnd.SetResult(value: true);
					BlackScreenController.Instance.RemoveBlackScreen("None", "LeaveScene");
					Log.Instance.Info((ELogModule)340, (ELogAuthor)46, "加载场景:播放CG(完成)", default(ReadOnlySpan<(string, object)>));
					_003Cpromise_003E5__2.SetResult(value: true);
					val = _003Cpromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoading_003Ed__66>(ref val, ref this);
						return;
					}
					goto IL_030d;
				}
				result = val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromise_003E5__2 = null;
				_003CgameModel_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromise_003E5__2 = null;
			_003CgameModel_003E5__3 = null;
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
	private struct _003CPreloadIosAudit_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IosAuditController _003C_003E4__this;

		private IosAuditSetting _003CiosAuditSetting_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					string text = UBlueprintPathsLibrary.ProjectContentDir() + "Aki/Config/Json/IosAudit/IosAuditSetting.json";
					Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "[IosAudit] 加载场景:预加载IosAudit (开始)", new ReadOnlySpan<(string, object)>(("Path", (object)text)));
					string text2 = "";
					UKuroStaticLibrary.LoadFileToString(ref text2, text);
					string text3 = text2;
					_003CiosAuditSetting_003E5__2 = Json.Parse<IosAuditSetting>(text3, (JsonSerializerOptions)null);
					CustomPromise<bool> promise = new CustomPromise<bool>();
					int assetCount = _003CiosAuditSetting_003E5__2.AssetsToInclude.Count;
					int failCount = 0;
					List<string>.Enumerator enumerator = _003CiosAuditSetting_003E5__2.AssetsToInclude.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							iosAuditController.LoadAssetAsyncInternal(current, (EResourceLoadPriority)101, (bool success, string p, UObject? asset) =>
							{
								assetCount--;
								if (!success)
								{
									failCount++;
								}
								if (assetCount == 0)
								{
									promise.SetResult(failCount == 0);
								}
							});
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreloadIosAudit_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("数量", _003CiosAuditSetting_003E5__2.AssetsToInclude.Count);
				buffer[1] = ("Result", result);
				instance.Info((ELogModule)340, (ELogAuthor)3, "[IosAudit] 加载场景:预加载IosAudit (结束)", (ReadOnlySpan<(string, object)>)buffer);
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CiosAuditSetting_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CiosAuditSetting_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CRunAfter_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UniTask<bool> promise;

		public Action<bool> after;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRunAfter_003Ed__12>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				after?.Invoke(result);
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
	private struct _003CRunBlockerWithCatch_003Ed__19 : IAsyncStateMachine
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunBlockerWithCatch_003Ed__19>(ref val2, ref this);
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
				catch (Exception item)
				{
					Log.Instance.Error((ELogModule)340, (ELogAuthor)32, $"WorldDone 阻塞器 [{index}] 执行失败", new ReadOnlySpan<(string, object)>(("error", (object)item)));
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
	private struct _003CRunLevelSeqSwitchTask_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string sequencePath;

		public IosAuditController _003C_003E4__this;

		public string[] unloadDataLayers;

		public string[] activateDataLayers;

		public Action<bool> callback;

		private DataLayerSwitchContext _003Cctx_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Expected Obj, but got Unknown
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_020c;
				}
				Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:执行序列切换Task", new ReadOnlySpan<(string, object)>(("sequencePath", (object)sequencePath)));
				iosAuditController.PrepareSwitchDataLayer();
				if (!iosAuditController.CheckAndTryFakeSwitchDataLayer(unloadDataLayers, activateDataLayers, callback))
				{
					_003Cctx_003E5__2 = GameModeModel.Instance.SwitchDataLayerContext;
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					DataLayersTransitionTask dataLayersTransitionTask = new DataLayersTransitionTask
					{
						ToActivateDataLayerNames = new HashSet<FName>()
					};
					string[] array = activateDataLayers;
					foreach (string text in array)
					{
						dataLayersTransitionTask.ToActivateDataLayerNames.Add(new FName(text));
					}
					dataLayersTransitionTask.ToDeactivateDataLayerNames = new HashSet<FName>();
					array = unloadDataLayers;
					foreach (string text2 in array)
					{
						dataLayersTransitionTask.ToDeactivateDataLayerNames.Add(new FName(text2));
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
					Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:序列切换transitionTask启动", default(ReadOnlySpan<(string, object)>));
					dataLayersTransitionTask.StartTask();
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLevelSeqSwitchTask_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_020c;
				}
				goto end_IL_000e;
				IL_020c:
				val.GetResult();
				iosAuditController.ChangeDataLayerFinishRequest(_003Cctx_003E5__2.CurrentSwitchInstId);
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
	private struct _003CRunLoadGroupAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<(string Name, Func<bool>? Before, Func<UniTask<bool>> Handle, Action<bool>? After)> handles;

		public IosAuditController _003C_003E4__this;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool[]> val;
				if (num != 0)
				{
					List<UniTask<bool>> list = new List<UniTask<bool>>();
					int num2 = 0;
					while (true)
					{
						if (num2 >= handles.Count)
						{
							val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
							if (val.IsCompleted)
							{
								break;
							}
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CRunLoadGroupAsync_003Ed__13>(ref val, ref this);
							return;
						}
						(string Name, Func<bool>? Before, Func<UniTask<bool>> Handle, Action<bool>? After) tuple = handles[num2];
						Func<bool> item = tuple.Before;
						Func<UniTask<bool>> item2 = tuple.Handle;
						Action<bool> item3 = tuple.After;
						if (item == null || item())
						{
							UniTask<bool> val2 = item2();
							UniTaskExtensions.Forget(iosAuditController.RunAfter(val2, item3));
							list.Add(val2);
							num2++;
							continue;
						}
						result = true;
						goto end_IL_000e;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool[] result2 = val.GetResult();
				int num3 = 0;
				while (true)
				{
					if (num3 < result2.Length)
					{
						if (!result2[num3])
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("name", handles[num3].Name);
							buffer[1] = ("index", num3);
							instance.Error((ELogModule)84, (ELogAuthor)3, "执行函数Handle失败", (ReadOnlySpan<(string, object)>)buffer);
							result = false;
							break;
						}
						num3++;
						continue;
					}
					result = true;
					break;
				}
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
	private struct _003CRunMaterialSwitchTask_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string materialDataForLoadedLayers;

		public string materialDataForUnloadLayers;

		public IosAuditController _003C_003E4__this;

		public string[] unloadDataLayers;

		public string[] activateDataLayers;

		public Action<bool> callback;

		public string sequenceMarkBeforeModifyMaterial;

		public string sequencePath;

		private DataLayerSwitchContext _003Cctx_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Expected Obj, but got Unknown
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0233;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("MatPathForActivating", materialDataForLoadedLayers ?? "");
				buffer[1] = ("MatPathForDeactivating", materialDataForUnloadLayers ?? "");
				instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:执行材质过渡切换Task", (ReadOnlySpan<(string, object)>)buffer);
				iosAuditController.PrepareSwitchDataLayer();
				if (!iosAuditController.CheckAndTryFakeSwitchDataLayer(unloadDataLayers, activateDataLayers, callback))
				{
					_003Cctx_003E5__2 = GameModeModel.Instance.SwitchDataLayerContext;
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					DataLayersTransitionTask dataLayersTransitionTask = new DataLayersTransitionTask
					{
						ToActivateDataLayerNames = new HashSet<FName>()
					};
					string[] array = activateDataLayers;
					foreach (string text in array)
					{
						dataLayersTransitionTask.ToActivateDataLayerNames.Add(new FName(text));
					}
					dataLayersTransitionTask.ToDeactivateDataLayerNames = new HashSet<FName>();
					array = unloadDataLayers;
					foreach (string text2 in array)
					{
						dataLayersTransitionTask.ToDeactivateDataLayerNames.Add(new FName(text2));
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
					Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:材质过渡切换transitionTask启动", default(ReadOnlySpan<(string, object)>));
					dataLayersTransitionTask.StartTask();
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunMaterialSwitchTask_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_0233;
				}
				goto end_IL_000e;
				IL_0233:
				val.GetResult();
				iosAuditController.ChangeDataLayerFinishRequest(_003Cctx_003E5__2.CurrentSwitchInstId);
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
	private struct _003CRunNormalSwitchTask_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action<bool> callback;

		public IosAuditController _003C_003E4__this;

		public string[] unloadDataLayers;

		public string[] activateDataLayers;

		private DataLayerSwitchContext _003CswitchCtx_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0111;
				}
				Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:执行普通切换Task", default(ReadOnlySpan<(string, object)>));
				_003CswitchCtx_003E5__2 = GameModeModel.Instance.SwitchDataLayerContext;
				if (_003CswitchCtx_003E5__2.DataLayerStreaming)
				{
					Log.Instance.Error((ELogModule)340, (ELogAuthor)30, "当前正在切换DataLayer", default(ReadOnlySpan<(string, object)>));
					callback?.Invoke(obj: false);
				}
				else
				{
					iosAuditController.PrepareSwitchDataLayer();
					if (!iosAuditController.CheckAndTryFakeSwitchDataLayer(unloadDataLayers, activateDataLayers, callback))
					{
						UniTask val2 = iosAuditController.NormalSwitchDataLayerInternal(unloadDataLayers, activateDataLayers);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunNormalSwitchTask_003Ed__37>(ref val, ref this);
							return;
						}
						goto IL_0111;
					}
				}
				goto end_IL_000e;
				IL_0111:
				val.GetResult();
				iosAuditController.ChangeDataLayerFinishRequest(_003CswitchCtx_003E5__2.CurrentSwitchInstId);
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
	private struct _003CRunWorldDoneBlockerAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int index;

		public (Func<UniTask> Blocker, int Timeout) info;

		public IosAuditController _003C_003E4__this;

		private TimerHandle _003CtimerHandle_003E5__2;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Expected Obj, but got Unknown
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			try
			{
				Awaiter<int> val2;
				if (num != 0)
				{
					int index = this.index;
					Func<UniTask> item = info.Blocker;
					int timeout = info.Timeout;
					_003CtimerHandle_003E5__2 = null;
					UniTaskCompletionSource timeoutTcs = new UniTaskCompletionSource();
					_003CtimerHandle_003E5__2 = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						Log.Instance.Warn((ELogModule)340, (ELogAuthor)32, $"WorldDone 阻塞器 [{index}] 执行超时 ({timeout}ms)，强制继续", default(ReadOnlySpan<(string, object)>));
						timeoutTcs.TrySetResult();
					}), (float)timeout, (Stat)null, (string)null, true, 1f);
					UniTask val = iosAuditController.RunBlockerWithCatch(item, index);
					val2 = UniTask.WhenAny(new UniTask[2] { val, timeoutTcs.Task }).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CRunWorldDoneBlockerAsync_003Ed__18>(ref val2, ref this);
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
				if (_003CtimerHandle_003E5__2 != null)
				{
					TimerSystem.Instance.Remove(_003CtimerHandle_003E5__2);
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
	private struct _003CStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IosAuditController _003C_003E4__this;

		public SceneInformation sceneInformation;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected Obj, but got Unknown
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					iosAuditController.HoldPreloadObject = new UHoldPreloadObject((UnrealUObject)(object)GlobalData.GameInstance, (string)null, (EObjectFlags)0);
					UniTask val = iosAuditController.Load(sceneInformation);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartAsync_003Ed__16>(ref val2, ref this);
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
	private struct _003CSwitchStreamingSource_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AActor actor;

		public bool waitForStreaming;

		public bool bLockMovementDuringStreaming;

		public IosAuditController _003C_003E4__this;

		public EMovementLockMode? movementLockModeAfterStreaming;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IosAuditController iosAuditController = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_009f;
				}
				if (actor == null)
				{
					Log.Instance.Info((ELogModule)340, (ELogAuthor)62, "SwitchStreamingSource：Actor为空", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (GameModeModel.Instance?.AttachStreamingSourcesToActor(actor) == true)
					{
						if (waitForStreaming)
						{
							goto IL_009f;
						}
						goto IL_0175;
					}
					Log.Instance.Info((ELogModule)340, (ELogAuthor)62, "SwitchStreamingSource：AttachStreamingSourcesToActor异常", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_0175:
				if (movementLockModeAfterStreaming.HasValue)
				{
					MovementLockController.Instance.Lock(movementLockModeAfterStreaming.Value);
				}
				goto end_IL_000e;
				IL_009f:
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
						UniTask val = iosAuditController.CheckWorldPartitionStreamingCompleted(voxelPromise, streamingPromise);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchStreamingSource_003Ed__55>(ref val2, ref this);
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
					Log.Instance.ErrorWithStack((ELogModule)340, (ELogAuthor)62, "SwitchStreamingSource：等待流送源流送，发生异常", ex, default(ReadOnlySpan<(string, object)>));
					if (bLockMovementDuringStreaming)
					{
						MovementLockController.Instance.Unlock();
					}
				}
				goto IL_0175;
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
	private struct _003CWatchOneControllerPreload_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CustomPromise<bool> promise;

		public string name;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWatchOneControllerPreload_003Ed__14>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				if (!result)
				{
					Log.Instance.Error((ELogModule)334, (ELogAuthor)3, "加载场景:执行Controller预加载失败", new ReadOnlySpan<(string, object)>(("Name", (object)name)));
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	private const int ONE_SECOND = 1000;

	private const int GAME_MODE_CTRL_THINKING_INDEX = 21;

	private const int SANWANGFENG_INSTANCEID = 1550;

	private const int RENDER_ASSET_ABORT_CHECK_DISTANCE_SQUARE = 10000;

	public const int LOG_STREAMING_STUCK_INTERVAL = 60000;

	private float cellProgress;

	private readonly List<(Func<UniTask> Blocker, int Timeout)> WorldDoneBlockers = new List<(Func<UniTask>, int)>();

	protected bool IsWorldDoneBlockersExecuted;

	private UHoldPreloadObject? HoldPreloadObject;

	private bool HasOverrideQuality;

	private int LastGameQualityLevel = -1;

	private readonly Vector TmpLocation = Vector.Create();

	private static IosAuditController? _Instance;

	public static IosAuditController Instance => _Instance;

	[AsyncStateMachine(typeof(_003CRunAfter_003Ed__12))]
	private UniTask RunAfter(UniTask<bool> promise, Action<bool>? after)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRunAfter_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.promise = promise;
		obj.after = after;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunAfter_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunLoadGroupAsync_003Ed__13))]
	private UniTask<bool> RunLoadGroupAsync(List<(string Name, Func<bool>? Before, Func<UniTask<bool>> Handle, Action<bool>? After)> handles)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRunLoadGroupAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.handles = handles;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunLoadGroupAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWatchOneControllerPreload_003Ed__14))]
	private UniTask<bool> WatchOneControllerPreload(string name, CustomPromise<bool> promise)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWatchOneControllerPreload_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.name = name;
		obj.promise = promise;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWatchOneControllerPreload_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Start(SceneInformation sceneInformation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(StartAsync(sceneInformation));
	}

	[AsyncStateMachine(typeof(_003CStartAsync_003Ed__16))]
	public UniTask StartAsync(SceneInformation sceneInformation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sceneInformation = sceneInformation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteWorldDoneBlockers_003Ed__17))]
	private UniTask ExecuteWorldDoneBlockers()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteWorldDoneBlockers_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteWorldDoneBlockers_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunWorldDoneBlockerAsync_003Ed__18))]
	private UniTask RunWorldDoneBlockerAsync((Func<UniTask> Blocker, int Timeout) info, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRunWorldDoneBlockerAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunWorldDoneBlockerAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunBlockerWithCatch_003Ed__19))]
	private UniTask RunBlockerWithCatch(Func<UniTask> blocker, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRunBlockerWithCatch_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.blocker = blocker;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunBlockerWithCatch_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override bool OnLeaveLevel()
	{
		UHoldPreloadObject? holdPreloadObject = HoldPreloadObject;
		if (holdPreloadObject != null)
		{
			holdPreloadObject.Clear();
		}
		HoldPreloadObject = null;
		return true;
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
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"sg.KuroRenderQuality {LastGameQualityLevel}", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Streaming.RuntimeLODBiasDeviceMappingIndices 274960", (APlayerController)null);
		}
	}

	[AsyncStateMachine(typeof(_003CPreloadIosAudit_003Ed__22))]
	public UniTask<bool> PreloadIosAudit()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadIosAudit_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadIosAudit_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoad_003Ed__23))]
	public UniTask Load(SceneInformation sceneInformation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoad_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sceneInformation = sceneInformation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoad_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateStat(string name)
	{
		Stat.CreateNoFlameGraph(name, "", "");
	}

	public void RegisterDataLayerChange()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		GameModeModel instance = GameModeModel.Instance;
		if (instance == null || !instance.UseWorldPartition)
		{
			return;
		}
		UDataLayerSubsystem val = (UDataLayerSubsystem)UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UDataLayerSubsystem.StaticClass()));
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
			Log.Instance.Info((ELogModule)340, (ELogAuthor)71, "注册DataLayer变化监听", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Log.Instance.Error((ELogModule)340, (ELogAuthor)71, "注册DataLayer变化监听失败", new ReadOnlySpan<(string, object)>(("DatalayerSubSystem", (object)val)));
		}
	}

	private void OnDatalayerChange(FName datalayerLabel, bool bIsActive)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (bIsActive && datalayerLabel != FName.op_Implicit((string)null) && (datalayerLabel == WorldDefine.SpecificVolumeDatalayer1 || datalayerLabel == WorldDefine.SpecificVolumeDatalayer2) && !GameModeModel.Instance.HasDataLayer(((object)datalayerLabel/*cast due to constrained. prefix*/).ToString()))
		{
			Log.Instance.Info((ELogModule)340, (ELogAuthor)71, "DataLayer在业务端未激活", new ReadOnlySpan<(string, object)>(("Datalayer", (object)datalayerLabel)));
			RenderModuleController.Instance.SetWorldPartitionDataLayerState(((object)datalayerLabel/*cast due to constrained. prefix*/).ToString(), isEnable: false);
		}
	}

	public void PreventEntityFalling()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		DeadReviveModel.Instance.SetSkipFallInjure(ESkipFallInjureReason.IosAudit, skip: true);
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return;
		}
		CharacterActorComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		TsBaseCharacter actor = component.Actor;
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			UCharacterMovementComponent characterMovement = ((ACharacter)component.Actor).CharacterMovement;
			if (characterMovement != null && ((UnrealObject)characterMovement).IsValid())
			{
				component.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)0,
					Context = "[IosAuditController.PreventEntityFalling]"
				});
			}
		}
	}

	public void EnableEntityFalling()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		DeadReviveModel.Instance.SetSkipFallInjure(ESkipFallInjureReason.IosAudit, skip: false);
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return;
		}
		CharacterActorComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		TsBaseCharacter actor = component.Actor;
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			UCharacterMovementComponent characterMovement = ((ACharacter)component.Actor).CharacterMovement;
			if (characterMovement != null && ((UnrealObject)characterMovement).IsValid())
			{
				component.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = TEnumAsByte<EMovementMode>.op_Implicit(((ACharacter)component.Actor).CharacterMovement.DefaultLandMovementMode),
					Context = "[IosAuditController.EnableEntityFalling]"
				});
			}
		}
	}

	public void PrintWorldPartitionDebugInfo(UWorldPartitionStreamingSourceComponent streamingSourceComponent, TArray<FName>? inDataLayerLabels, bool bUseGridLoadingRange, float radius, bool bRequirePhysics)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (streamingSourceComponent == null)
		{
			Log.Instance.Error((ELogModule)340, (ELogAuthor)71, "WorldPartitionStreamingSourceComponent不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if ((int)(UWorldPartitionSubsystem)UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass())) == 0)
		{
			Log.Instance.Error((ELogModule)340, (ELogAuthor)71, "WorldPartitionSubsystem不存在", default(ReadOnlySpan<(string, object)>));
		}
		streamingSourceComponent.LogStreamingStuckInfo2(inDataLayerLabels, bUseGridLoadingRange, radius, bRequirePhysics);
	}

	public void SwitchDataLayer(string[] unloadDataLayers, string[] activateDataLayers, Action<bool>? callback = null, string? sequencePath = null, string? sequenceMarkBeforeModifyMaterial = null, string? materialDataForLoadedLayers = null, string? materialDataForUnloadLayers = null)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(AwaitSwitchDataLayer(unloadDataLayers, activateDataLayers, callback, sequencePath, sequenceMarkBeforeModifyMaterial, materialDataForLoadedLayers, materialDataForUnloadLayers));
	}

	private static void OnInterruptDataLayerSwitchTask()
	{
		Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:Task被打断,触发OnInterrupt收尾", default(ReadOnlySpan<(string, object)>));
		InterruptDataLayerSwitch();
	}

	public static void InterruptDataLayerSwitch()
	{
		Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:打断DataLayer切换(InterruptDataLayerSwitch)", default(ReadOnlySpan<(string, object)>));
		GameModeModel.Instance?.SwitchDataLayerContext.AbortDataLayerSwitch();
	}

	[AsyncStateMachine(typeof(_003CAwaitSwitchDataLayer_003Ed__33))]
	public UniTask AwaitSwitchDataLayer(string[] unloadDataLayers, string[] activateDataLayers, Action<bool>? callback = null, string? sequencePath = null, string? sequenceMarkBeforeModifyMaterial = null, string? materialDataForLoadedLayers = null, string? materialDataForUnloadLayers = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		_003CAwaitSwitchDataLayer_003Ed__33 obj = default;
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
		obj._003C_003Et__builder.Start<_003CAwaitSwitchDataLayer_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private AsyncTask CreateSwitchDataLayerTask(string[] unloadDataLayers, string[] activateDataLayers, Action<bool>? callback = null, string? sequencePath = null, string? sequenceMarkBeforeModifyMaterial = null, string? materialDataForLoadedLayers = null, string? materialDataForUnloadLayers = null)
	{
		_003C_003Ec__DisplayClass34_0 CS_0024_003C_003E8__locals32 = new _003C_003Ec__DisplayClass34_0();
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
			Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:选择材质过渡切换模式", default(ReadOnlySpan<(string, object)>));
			CS_0024_003C_003E8__locals32.runner = () =>
			{
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				return CS_0024_003C_003E8__locals32._003C_003E4__this.RunMaterialSwitchTask(CS_0024_003C_003E8__locals32.unloadDataLayers, CS_0024_003C_003E8__locals32.activateDataLayers, CS_0024_003C_003E8__locals32.callback, CS_0024_003C_003E8__locals32.sequencePath, CS_0024_003C_003E8__locals32.sequenceMarkBeforeModifyMaterial, CS_0024_003C_003E8__locals32.materialDataForLoadedLayers, CS_0024_003C_003E8__locals32.materialDataForUnloadLayers);
			};
		}
		else if (!StringUtils.IsBlank(CS_0024_003C_003E8__locals32.sequencePath))
		{
			Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:选择序列切换模式", default(ReadOnlySpan<(string, object)>));
			CS_0024_003C_003E8__locals32.runner = () =>
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				return CS_0024_003C_003E8__locals32._003C_003E4__this.RunLevelSeqSwitchTask(CS_0024_003C_003E8__locals32.unloadDataLayers, CS_0024_003C_003E8__locals32.activateDataLayers, CS_0024_003C_003E8__locals32.sequencePath, CS_0024_003C_003E8__locals32.callback);
			};
		}
		else
		{
			Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:选择普通切换模式", default(ReadOnlySpan<(string, object)>));
			CS_0024_003C_003E8__locals32.runner = () =>
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				return CS_0024_003C_003E8__locals32._003C_003E4__this.RunNormalSwitchTask(CS_0024_003C_003E8__locals32.unloadDataLayers, CS_0024_003C_003E8__locals32.activateDataLayers, CS_0024_003C_003E8__locals32.callback);
			};
		}
		return new AsyncTask("SwitchDataLayer", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass34_0._003C_003CCreateSwitchDataLayerTask_003Eb__3_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass34_0._003C_003CCreateSwitchDataLayerTask_003Eb__3_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals32;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass34_0._003C_003CCreateSwitchDataLayerTask_003Eb__3_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}, null, null, new TaskInterruptOptions(ETaskPriority.Normal, interruptible: true, OnInterruptDataLayerSwitchTask));
	}

	private void PrepareSwitchDataLayer()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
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
		instance.Info((ELogModule)340, (ELogAuthor)40, "IosAudit:准备切换DataLayer", new ReadOnlySpan<(string, object)>(in reference));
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
			instance2.Error((ELogModule)340, (ELogAuthor)40, "切换DataLayer:InstId为0或空", new ReadOnlySpan<(string, object)>(in reference2));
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

	private bool CheckAndTryFakeSwitchDataLayer(string[] unloadDataLayers, string[] activateDataLayers, Action<bool>? callback = null)
	{
		AutoRunModel instance = AutoRunModel.Instance;
		if (instance != null && instance.IsInLogicTreeGmMode())
		{
			FakeSwitchDataLayerInternal(unloadDataLayers, activateDataLayers, GameModeModel.Instance.SwitchDataLayerContext.CurrentSwitchInstId, callback);
			return true;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CRunNormalSwitchTask_003Ed__37))]
	private UniTask RunNormalSwitchTask(string[] unloadDataLayers, string[] activateDataLayers, Action<bool>? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRunNormalSwitchTask_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.unloadDataLayers = unloadDataLayers;
		obj.activateDataLayers = activateDataLayers;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunNormalSwitchTask_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunLevelSeqSwitchTask_003Ed__38))]
	private UniTask RunLevelSeqSwitchTask(string[] unloadDataLayers, string[] activateDataLayers, string sequencePath, Action<bool>? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CRunLevelSeqSwitchTask_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.unloadDataLayers = unloadDataLayers;
		obj.activateDataLayers = activateDataLayers;
		obj.sequencePath = sequencePath;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunLevelSeqSwitchTask_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunMaterialSwitchTask_003Ed__39))]
	private UniTask RunMaterialSwitchTask(string[] unloadDataLayers, string[] activateDataLayers, Action<bool>? callback = null, string? sequencePath = null, string? sequenceMarkBeforeModifyMaterial = null, string? materialDataForLoadedLayers = null, string? materialDataForUnloadLayers = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		_003CRunMaterialSwitchTask_003Ed__39 obj = default;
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
		obj._003C_003Et__builder.Start<_003CRunMaterialSwitchTask_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNormalSwitchDataLayerInternal_003Ed__40))]
	private UniTask NormalSwitchDataLayerInternal(string[] unloadDataLayers, string[] activateDataLayers, bool bEnterLoadingMode = true, bool bWaitingRenderAssetDone = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CNormalSwitchDataLayerInternal_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.unloadDataLayers = unloadDataLayers;
		obj.activateDataLayers = activateDataLayers;
		obj.bEnterLoadingMode = bEnterLoadingMode;
		obj.bWaitingRenderAssetDone = bWaitingRenderAssetDone;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNormalSwitchDataLayerInternal_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FakeSwitchDataLayerInternal(string[] unloadDataLayers, string[] activateDataLayers, int instId, Action<bool>? callback = null)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("卸载的DataLayer", string.Join(",", unloadDataLayers ?? Array.Empty<string>()));
		buffer[1] = ("加载的DataLayer", string.Join(",", activateDataLayers ?? Array.Empty<string>()));
		instance.Info((ELogModule)340, (ELogAuthor)30, "伪切换DataLayer:(开始)", (ReadOnlySpan<(string, object)>)buffer);
		Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "伪切换DataLayer:更新缓存的DataLayer变更信息", default(ReadOnlySpan<(string, object)>));
		AutoRunModel.Instance?.UpdateCachedDataLayerInfo(activateDataLayers, unloadDataLayers);
		Log.Instance.Info((ELogModule)340, (ELogAuthor)40, "伪切换DataLayer:通知服务器切换完成", default(ReadOnlySpan<(string, object)>));
		ChangeDataLayerFinishRequest(instId);
		Log.Instance.Info((ELogModule)340, (ELogAuthor)30, "伪切换DataLayer:(完成)", default(ReadOnlySpan<(string, object)>));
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

	public void InitAllPlayerStarts()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		TArray<AActor> val = new TArray<AActor>();
		UGameplayStatics.GetAllActorsOfClass((UObject)(object)GlobalData.World, TSubclassOf<AActor>.op_Implicit(APlayerStart.StaticClass()), ref val);
		GameModeModel.Instance.ClearPlayerStart();
		if (val.Num() > 0)
		{
			for (int i = 0; i < val.Num(); i++)
			{
				GameModeModel.Instance.AddPlayerStart((APlayerStart)val.Get(i));
			}
		}
	}

	public void PrintLoadDetail(FVectorDouble bornLocation)
	{
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected Obj, but got Unknown
		LogProfiler loadWorldProfiler = GameModeModel.Instance.LoadWorldProfiler;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("MapPath", GameModeModel.Instance.MapPath);
		buffer[1] = ("耗时", ((object)loadWorldProfiler).ToString());
		instance.Info((ELogModule)83, (ELogAuthor)3, "加载详情", (ReadOnlySpan<(string, object)>)buffer);
		List<(string, int)> resourcesLoadTime = PreloadModelNew.Instance.ResourcesLoadTime;
		resourcesLoadTime.Sort(((string, int) a, (string, int) b) => b.Item2 - a.Item2);
		if (UKuroStaticLibrary.IsWithEditor())
		{
			float pIEStartTimeInSeconds = UKuroStaticLibrary.GetPIEStartTimeInSeconds();
			float platformTimeInSeconds = UKuroStaticLibrary.GetPlatformTimeInSeconds();
			string commandLine = UKismetSystemLibrary.GetCommandLine();
			string value = GetCmdValue(commandLine, "-KuroPipelineTag=");
			string value2 = GetCmdValue(commandLine, "-KuroTsSilentLoginTestFile=").Replace("/", "\\").Split("\\")[^1];
			string text = Json.Stringify((object)new Dictionary<string, string>
			{
				["Version"] = BaseConfigController.Instance.GetVersionString(),
				["LoadingTime"] = (platformTimeInSeconds - pIEStartTimeInSeconds).ToString(),
				["MapPath"] = GameModeModel.Instance.MapPath,
				["BornLocation"] = ((object)bornLocation/*cast due to constrained. prefix*/).ToString(),
				["TestName"] = value2,
				["PipelineTag"] = value
			}, (JsonSerializerOptions)null);
			Log.Instance.Info((ELogModule)340, (ELogAuthor)77, "UE_TraceProfile_Event", new ReadOnlySpan<(string, object)>(("value", (object)text)));
			if (FThinkingAnalyticsForCSharp.Track("UE_TraceProfile_Event", text, 21))
			{
				TimerSystemInstance instance2 = TimerSystem.Instance;
				TTimerAction val = _003C_003Ec._003C_003E9__45_2;
				if (val == null)
				{
					TTimerAction val2 = (float _) =>
					{
						FThinkingAnalyticsForCSharp.Flush(21);
					};
					_003C_003Ec._003C_003E9__45_2 = val2;
					val = val2;
				}
				instance2.Next(val, (Stat)null, (string)null);
			}
			else
			{
				Log.Instance.Warn((ELogModule)340, (ELogAuthor)77, "TraceProfile report fail", default(ReadOnlySpan<(string, object)>));
			}
		}
		if (PreloadModelNew.Instance.LoadAssetOneByOneState)
		{
			for (int num = 0; num < 20 && num < resourcesLoadTime.Count; num++)
			{
				(string, int) tuple = resourcesLoadTime[num];
				int item = tuple.Item2;
				string item2 = ((item < 1000) ? $"{item} ms" : $"{(float)item / 1000f} s");
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("耗时", item2);
				buffer2[1] = ("资源路径", tuple.Item1);
				instance3.Info((ELogModule)83, (ELogAuthor)3, "资源耗时Top20", (ReadOnlySpan<(string, object)>)buffer2);
			}
			PreloadModelNew.Instance.ClearResourcesLoadTime();
		}
		static string GetCmdValue(string cmd, string startStr)
		{
			int num2 = cmd.IndexOf(startStr, StringComparison.Ordinal);
			if (num2 != -1)
			{
				int num3 = cmd.IndexOf(' ', num2 + startStr.Length);
				return cmd.Substring(num2 + startStr.Length, (num3 == -1) ? (cmd.Length - (num2 + startStr.Length)) : (num3 - (num2 + startStr.Length)));
			}
			return "";
		}
	}

	public void SetTimeDilation(float timeDilation, ETimeDilationType timeDilationType = ETimeDilationType.Default)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("timeDilation", timeDilation);
		buffer[1] = ("timeDilationType", timeDilationType);
		instance.Info((ELogModule)340, (ELogAuthor)55, "时停:调用假时停", (ReadOnlySpan<(string, object)>)buffer);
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
			instance2.Info((ELogModule)340, (ELogAuthor)46, "时停:由于在传送过程中，不执行假时停，只保存", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		float num = 1f;
		float num2 = 1f;
		foreach (KeyValuePair<ETimeDilationType, float> item in timeDilationMap)
		{
			ETimeDilationType key = item.Key;
			float value = item.Value;
			num *= value;
			if ((key & ETimeDilationType.PhantomBattleArena) == 0)
			{
				num2 *= value;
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
		instance3.Info((ELogModule)340, (ELogAuthor)55, "时停:假时停计算后的值", (ReadOnlySpan<(string, object)>)buffer3);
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
		TimeStopPush val = TimeStopPush.Create();
		val.TimeDilation = finalDilation;
		Net.Instance.Send((EPushMessageId)23501, (IMessage)(object)val);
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

	public void FixBornLocation(Vector? target = null)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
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
		Global.BaseCharacter.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)1,
			Context = "[IosAuditController.FixBornLocation]"
		});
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
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		bool flag = UKuroStaticLibrary.IsLowMemoryDevice();
		if ((int)Info.Instance.PlatformType == 2)
		{
			int physicalGBRam = GameSettingsDeviceRender.Instance.PhysicalGBRam;
			bool flag2 = physicalGBRam <= 6;
			flag |= flag2;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PhysicalMemory", flag2);
			buffer[1] = ("totalMemoryGB", physicalGBRam);
			instance.Info((ELogModule)340, (ELogAuthor)95, "判断Android低内存", (ReadOnlySpan<(string, object)>)buffer);
		}
		RenderModuleController.Instance.SetWorldPartitionDataLayerState("DatalayerRuntime_HideInLowMemDevice", !flag);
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
				Log.Instance.Error((ELogModule)340, (ELogAuthor)3, "加载场景:加载DataLayer失败,不存在的配置Id", new ReadOnlySpan<(string, object)>(("DataLayerId:", (object)dataLayer2)));
				continue;
			}
			DataLayerConfig value = config.Value;
			string dataLayer = value.DataLayer;
			if (GameModeModel.Instance.HasDataLayer(dataLayer))
			{
				int num = list.IndexOf(dataLayer);
				if (num >= 0)
				{
					list.RemoveAt(num);
				}
			}
			else
			{
				Log.Instance.Info((ELogModule)340, (ELogAuthor)3, "加载场景:加载DataLayer", new ReadOnlySpan<(string, object)>(("DataLayer", (object)dataLayer)));
				ActivateDataLayer(dataLayer);
			}
		}
		foreach (string item in list)
		{
			UnloadDataLayer(item);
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
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)29509);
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
			if (StringUtils.IsBlank(mpcData) || mpcData == "None" || mpcData == "Empty")
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("AreaId", key);
				buffer[1] = ("MpcData", mpcData);
				instance.Error((ELogModule)340, (ELogAuthor)30, "加载场景: 未配置对应区域的MPCData", (ReadOnlySpan<(string, object)>)buffer);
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
					Log.Instance.Error((ELogModule)340, (ELogAuthor)30, "加载场景: MPCData无效", default(ReadOnlySpan<(string, object)>));
					GameModeModel.Instance.MaterialParameterCollectionMap[inPath] = true;
					CheckMaterialParameterCollectionLoaded();
				}
				else
				{
					RenderModuleModel.Instance.UpdateItemMaterialParameterCollection(data);
					GameModeModel.Instance.MaterialParameterCollectionMap[inPath] = true;
					CheckMaterialParameterCollectionLoaded();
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

	[AsyncStateMachine(typeof(_003CSwitchStreamingSource_003Ed__55))]
	public UniTask SwitchStreamingSource(AActor actor, bool waitForStreaming, bool bLockMovementDuringStreaming, EMovementLockMode? movementLockModeAfterStreaming)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchStreamingSource_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj.waitForStreaming = waitForStreaming;
		obj.bLockMovementDuringStreaming = bLockMovementDuringStreaming;
		obj.movementLockModeAfterStreaming = movementLockModeAfterStreaming;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchStreamingSource_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckWorldPartitionStreamingCompleted_003Ed__56))]
	private UniTask CheckWorldPartitionStreamingCompleted(CustomPromise<bool> voxelPromise, CustomPromise<bool> streamingPromise, Func<bool>? abortCheckCondition = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckWorldPartitionStreamingCompleted_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.voxelPromise = voxelPromise;
		obj.streamingPromise = streamingPromise;
		obj.abortCheckCondition = abortCheckCondition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckWorldPartitionStreamingCompleted_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TimerHandle CheckTargetStreamingCompleted(UWorldPartitionStreamingSourceComponent streamingSourceComponent, OneOf<CustomPromise<bool>, GameModePromise> completedPromise, TArray<FName>? dataLayerLabels = null, Action<float>? progressUpdated = null, bool checkPhysics = false, Func<bool>? abortCheckCondition = null)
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
					bool flag = streamingSourceComponent.IsStreamingCompletedForLayers2(dataLayerLabels, false, 7000f, true, ref cellProgress, false);
					if (progressUpdated != null)
					{
						progressUpdated(cellProgress);
					}
					if (!flag)
					{
						TimerStreamingStuckLog(isCheckingPhysics);
						return;
					}
					isCheckingPhysics = checkPhysics;
					if (isCheckingPhysics)
					{
						Log.Instance.Info((ELogModule)340, (ELogAuthor)61, "加载场景:检测场景物理体(开始)", default(ReadOnlySpan<(string, object)>));
					}
				}
				if (isCheckingPhysics)
				{
					if (!streamingSourceComponent.IsStreamingCompletedForLayers2(dataLayerLabels, false, 7000f, false, ref cellProgress, true))
					{
						TimerStreamingStuckLog(isCheckingPhysics);
						return;
					}
					Log.Instance.Info((ELogModule)340, (ELogAuthor)61, "加载场景:检测场景物理体(结束)", default(ReadOnlySpan<(string, object)>));
				}
			}
			if (timerId != null)
			{
				TimerSystem.Instance.Remove(timerId);
			}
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
				PrintWorldPartitionDebugInfo(streamingSourceComponent, dataLayerLabels, bUseGridLoadingRange: false, 7000f, bRequirePhysics);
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

	[AsyncStateMachine(typeof(_003CCheckVoxelStreamingCompleted_003Ed__59))]
	public UniTask CheckVoxelStreamingCompleted(float relativeProgress, int maxProgress)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckVoxelStreamingCompleted_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.relativeProgress = relativeProgress;
		obj.maxProgress = maxProgress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckVoxelStreamingCompleted_003Ed__59>(ref obj);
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

	[AsyncStateMachine(typeof(_003CCheckStreamingCompleted_003Ed__61))]
	public UniTask CheckStreamingCompleted(float relativeProgress, int maxProgress)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckStreamingCompleted_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.relativeProgress = relativeProgress;
		obj.maxProgress = maxProgress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckStreamingCompleted_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void AddOrRemoveRenderAssetsQueryViewInfo(FVectorDouble viewOrigin, float duration)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		if (UObjectGlobals.GetWorld((UObject)(object)GlobalData.World).K2_GetWorldSettings().bEnableWorldPartition)
		{
			UWorldPartitionSubsystem val = (UWorldPartitionSubsystem)UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass()));
			if (val != null && ((UnrealObject)val).IsValid())
			{
				val.D_AddOrRemoveRenderAssetsQueryViewInfo(ref viewOrigin, duration, 1.2f);
			}
		}
	}

	private void ResetRenderAssetsQuery(UWorldPartitionSubsystem? worldPartitionSubsystem = null, FWorldPartitionStreamingQuerySource? querySource = null, bool? raiseError = null)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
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
				worldPartitionSubsystem = (UWorldPartitionSubsystem)UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass()));
			}
			if ((UnrealScriptStructProxy)(object)querySource == (UnrealScriptStructProxy)null)
			{
				querySource = new FWorldPartitionStreamingQuerySource();
			}
			worldPartitionSubsystem.IsRenderAssetsStreamingCompleted(ref querySource, false, false, true);
			if (raiseError == true)
			{
				Log.Instance.Error((ELogModule)83, (ELogAuthor)61, "检查渲染资源(异常结束)", new ReadOnlySpan<(string, object)>(("是否超时:", (object)false)));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCheckRenderAssetsStreamingCompleted_003Ed__64))]
	public UniTask<bool> CheckRenderAssetsStreamingCompleted(FVectorDouble viewOrigin, string reason, Func<bool>? abortCheckCondition = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckRenderAssetsStreamingCompleted_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewOrigin = viewOrigin;
		obj.reason = reason;
		obj.abortCheckCondition = abortCheckCondition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckRenderAssetsStreamingCompleted_003Ed__64>(ref obj);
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

	[AsyncStateMachine(typeof(_003COpenLoading_003Ed__66))]
	public UniTask<bool> OpenLoading()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenLoading_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenLoading_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetTravelMp4(bool play, string? path = null)
	{
		if (!play || path != null)
		{
			GameModeModel.Instance.PlayTravelMp4 = play;
			GameModeModel.Instance.TravelMp4Path = path;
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
		string text = $"wp.Runtime.ModifyQualityLevelStreamingValue {((num3 == 0) ? 0.8f : 1f)}";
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

	private void LoadAssetAsyncInternal(string path, EResourceLoadPriority priority, Action<bool, string, UObject?> loadCallback)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(path))
		{
			Log.Instance.Error((ELogModule)25, (ELogAuthor)4, "[预加载] path路径为空", default(ReadOnlySpan<(string, object)>));
			loadCallback?.Invoke(arg1: false, path, null);
			return;
		}
		ResourceSystem.Instance.LoadAsync<UObject>(path, (Action<UObject, string>)((UObject? assetObject, string assetPath) =>
		{
			if (assetObject == null || !((UnrealObject)assetObject).IsValid())
			{
				Log.Instance.Error((ELogModule)25, (ELogAuthor)4, "[IosAudit][预加载] 预加载资源失败", new ReadOnlySpan<(string, object)>(("Path", (object)assetPath)));
				loadCallback?.Invoke(arg1: false, path, null);
			}
			else
			{
				HoldPreloadObject.AddCommonAsset(assetObject);
				loadCallback?.Invoke(arg1: true, path, assetObject);
			}
		}), priority, "js_undefined");
	}

	public static IosAuditController GetOrCreateInstance()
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
		_Instance = new IosAuditController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static IosAuditController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
