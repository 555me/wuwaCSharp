using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Teleport;

public class TeleportTransitionHelper : TeleportContextHolder
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CPlayTransitionCenterText_003Eg__PlayTransitionCenterTextWithoutLog_007C17_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool? needGuarantee;

		public TransitionFlowPb transitionFlow;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "TransitionType.CenterText开始", default(ReadOnlySpan<(string, object)>));
					if (needGuarantee.HasValue)
					{
						BlackScreenFadeController.Instance.NeedGuarantee = needGuarantee.Value;
					}
					GameModeModel.Instance.UseShowCenterText = true;
					if (transitionFlow == null)
					{
						Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "TransitionFlow为空", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						PlotModel.Instance.PlayFlow = new PlotFlow(transitionFlow.FlowListName, transitionFlow.FlowId, transitionFlow.StateId);
					}
					UniTask val = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.LoadingTeleport, ELoadingPerform.VideoCenter, null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayTransitionCenterText_003Eg__PlayTransitionCenterTextWithoutLog_007C17_0_003Ed>(ref val2, ref this);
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
				PlotModel.Instance.ShowCenterTextForTeleport();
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
	private struct _003C_003CPlayTransitionCharacterDisplay_003Eg__PlayTransitionCharacterDisplayWithoutLog_007C20_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int? styleId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					LoadingModel.Instance?.SetRoleLoadingConfig(styleId);
					UniTask val = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Teleport, ELoadingPerform.Loading, null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayTransitionCharacterDisplay_003Eg__PlayTransitionCharacterDisplayWithoutLog_007C20_0_003Ed>(ref val2, ref this);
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
	private struct _003C_003CPlayTransitionCustomLoading_003Eg__PlayTransitionCustomLoadingWithoutLog_007C21_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int? configId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					LoadingModel.Instance?.SetSpecifiedLoadingConfigId(configId);
					UniTask val = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Teleport, ELoadingPerform.Loading, null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayTransitionCustomLoading_003Eg__PlayTransitionCustomLoadingWithoutLog_007C21_0_003Ed>(ref val2, ref this);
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
	private struct _003C_003CPlayTransitionFadeInScreen_003Eg__PlayTransitionFadeInScreenWithoutLog_007C19_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int? fadeInScreenShowType;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					GameModeModel.Instance.UseAsBlackScreen = true;
					BlackScreenFadeController.Instance.NeedGuarantee = false;
					if (fadeInScreenShowType == 0)
					{
						GameModeModel.Instance.BlackScreenColor = (EFadeInScreenShowType)0;
					}
					else
					{
						GameModeModel.Instance.BlackScreenColor = (EFadeInScreenShowType)1;
					}
					UniTask val = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.LoadingTeleport, ELoadingPerform.CameraFade, "Teleport_FadeInScreen", 1f, GameModeModel.Instance.BlackScreenColor, false, false, null, true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayTransitionFadeInScreen_003Eg__PlayTransitionFadeInScreenWithoutLog_007C19_0_003Ed>(ref val2, ref this);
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
	private struct _003C_003CPlayTransitionFallback_003Eg__PlayTransitionFallbackWithoutLog_007C15_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportTransitionHelper _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportTransitionHelper teleportTransitionHelper = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				ELoadingPerform eLoadingPerform = teleportTransitionHelper.QueryDefaultTeleportMode();
				if (teleportTransitionHelper.TeleportContext.DisableAutoFade != true || eLoadingPerform != ELoadingPerform.CameraFade)
				{
					UniTask val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Teleport, eLoadingPerform, null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayTransitionFallback_003Eg__PlayTransitionFallbackWithoutLog_007C15_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_009a;
				}
				goto end_IL_000e;
				IL_009a:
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
	private struct _003C_003CPlayTransitionMp4_003Eg__PlayTransitionMp4WithoutLog_007C16_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportTransitionHelper _003C_003E4__this;

		public TransitionMp4Pb protoTransitionMp4;

		private _003C_003Ec__DisplayClass16_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Invalid comparison between Unknown and I4
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Invalid comparison between Unknown and I4
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Invalid comparison between Unknown and I4
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportTransitionHelper teleportTransitionHelper = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_023c;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass16_0();
					_003C_003E8__1._003C_003E4__this = teleportTransitionHelper;
					_003C_003E8__1.protoTransitionMp4 = protoTransitionMp4;
					BlackScreenFadeController.Instance.NeedGuarantee = false;
					if (!_003C_003E8__1.protoTransitionMp4.IsFadeInScreenAfterTeleport)
					{
						GameModeModel.Instance.NeedOpenBlackScreenWhenTeleportDungeon = false;
						goto IL_0188;
					}
					GameModeModel instance = GameModeModel.Instance;
					Mp4BackgroundColorPb mp4BackgroundColor = _003C_003E8__1.protoTransitionMp4.Mp4BackgroundColor;
					instance.Mp4FadeOutScreenColor = (EMovieBackgroundType)((mp4BackgroundColor == null || (int)mp4BackgroundColor.FadeOut != 1) ? 1 : 0);
					LevelLoadingController instance2 = LevelLoadingController.Instance;
					string context = "Teleport_PlayMp4_" + _003C_003E8__1.protoTransitionMp4.ResourePath;
					object[] array = new object[6] { 1f, null, null, null, null, null };
					Mp4BackgroundColorPb mp4BackgroundColor2 = _003C_003E8__1.protoTransitionMp4.Mp4BackgroundColor;
					array[1] = (object)(EFadeInScreenShowType)((mp4BackgroundColor2 == null || (int)mp4BackgroundColor2.FadeIn != 1) ? 1 : 0);
					array[2] = false;
					array[3] = false;
					array[5] = true;
					val2 = instance2.WaitOpenLoading(ELoadingReason.Teleport, ELoadingPerform.CameraFade, context, array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayTransitionMp4_003Eg__PlayTransitionMp4WithoutLog_007C16_0_003Ed>(ref val, ref this);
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
				GameModeModel.Instance.NeedOpenBlackScreenWhenTeleportDungeon = true;
				goto IL_0188;
				IL_0188:
				GameModeModel.Instance.PlayTravelMp4 = true;
				val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.CG, ELoadingPerform.CG, null, _003C_003E8__1.protoTransitionMp4.ResourePath, (Action)(() =>
				{
					TeleportFlowEndRequest val3 = TeleportFlowEndRequest.Create();
					val3.FlowName = _003C_003E8__1.protoTransitionMp4.ResourePath;
					Net.Instance.Call((ERequestMessageId)16124, (IMessage)(object)val3, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Expected Obj, but got Unknown
						//IL_002b: Unknown result type (might be due to invalid IL or missing references)
						//IL_000b: Unknown result type (might be due to invalid IL or missing references)
						TeleportFlowEndResponse val4 = (TeleportFlowEndResponse)msg;
						if (val4 == null || (int)val4.Code != 0)
						{
							Log.Instance.Info((ELogModule)200, (ELogAuthor)46, "播放CG完成请求失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val4.Code)));
						}
						_003C_003E8__1._003C_003E4__this.TeleportContext.CgTeleportCompleted?.SetResult(value: true);
					}), 0);
				}), (int)teleportTransitionHelper.TeleportContext.ServerReason.GetValueOrDefault() == 10);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayTransitionMp4_003Eg__PlayTransitionMp4WithoutLog_007C16_0_003Ed>(ref val, ref this);
					return;
				}
				goto IL_023c;
				IL_023c:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003C_003CPlayTransitionSpecial_003Eg__PlayTransitionSpecialWithoutLog_007C23_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TransitionWithSpineLoadingPb pb;

		public string tag;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num == 0)
				{
					goto IL_0051;
				}
				if (pb != null)
				{
					BlackScreenFadeController.Instance.NeedGuarantee = false;
					goto IL_0051;
				}
				Log.Instance.Error((ELogModule)201, (ELogAuthor)88, "TransitionWithSpineLoadingPb为空", new ReadOnlySpan<(string, object)>(("tag", (object)tag)));
				goto end_IL_0007;
				IL_0051:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = SpecialTransitionController.Instance.OpenSpecialTransitionLoadingByTeleportPb(pb);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayTransitionSpecial_003Eg__PlayTransitionSpecialWithoutLog_007C23_0_003Ed>(ref val2, ref this);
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
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("exception", ex.Message);
					buffer[1] = ("tag", tag);
					instance.Error((ELogModule)201, (ELogAuthor)88, "TeleportWithSpecialTransition执行异常", (ReadOnlySpan<(string, object)>)buffer);
				}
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
	private struct _003C_003CPlayTransitionSpecialCustomLoading_003Eg__PlayTransitionSpecialCustomLoadingWithoutLog_007C22_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TransitionWithSpecialCustomLoadingPb protoTransition;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					LoadingModel.Instance?.SetSpecialCustomLoadingInfo(protoTransition);
					UniTask val = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Teleport, ELoadingPerform.Loading, null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayTransitionSpecialCustomLoading_003Eg__PlayTransitionSpecialCustomLoadingWithoutLog_007C22_0_003Ed>(ref val2, ref this);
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
	private struct _003C_003CPlayTransitionWithPlayFlow_003Eg__PlayTransitionWithPlayFlowWithoutLog_007C27_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TransitionPlayFlowPb playFlowPb;

		public Action onFlowEnd;

		private FadeBackgroundFadeInEffectBlackPb _003CfadeInBlackPb_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0120;
				}
				if (playFlowPb != null && playFlowPb.ActionParamPb != null)
				{
					FadeBackgroundFadeInEffectPb fadeBackgroundFadeInEffectPb = playFlowPb.FadeBackgroundFadeInEffectPb;
					_003CfadeInBlackPb_003E5__2 = ((fadeBackgroundFadeInEffectPb != null) ? fadeBackgroundFadeInEffectPb.FadeBackgroundFadeInEffectBlackPb : null);
					if (_003CfadeInBlackPb_003E5__2 != null && _003CfadeInBlackPb_003E5__2.HasFadeInTime)
					{
						EFadeInScreenShowType val2 = (EFadeInScreenShowType)(_003CfadeInBlackPb_003E5__2.FadeColor != 0);
						UniTask val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.LoadingTeleport, ELoadingPerform.CameraFade, "Teleport_PlayFlow_FadeIn", _003CfadeInBlackPb_003E5__2.FadeInTime, val2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayTransitionWithPlayFlow_003Eg__PlayTransitionWithPlayFlowWithoutLog_007C27_0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0120;
					}
					goto IL_0127;
				}
				Log.Instance.Error((ELogModule)201, (ELogAuthor)75, "传送过渡播放剧情: Proto_PlayFlowPb不合法", default(ReadOnlySpan<(string, object)>));
				onFlowEnd();
				goto end_IL_0007;
				IL_0127:
				FlowController.Instance.StartFlowForTeleportTransition(playFlowPb.ActionParamPb.FlowListName, playFlowPb.ActionParamPb.FlowId, playFlowPb.ActionParamPb.StateId, onFlowEnd);
				if (_003CfadeInBlackPb_003E5__2 != null && _003CfadeInBlackPb_003E5__2.HasFadeOutTime)
				{
					LevelLoadingController.Instance.CloseLoading(ELoadingReason.LoadingTeleport, "Teleport_PlayFlow_FadeIn", null, _003CfadeInBlackPb_003E5__2.FadeOutTime);
				}
				goto end_IL_0007;
				IL_0120:
				val.GetResult();
				goto IL_0127;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfadeInBlackPb_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfadeInBlackPb_003E5__2 = null;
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public TransitionMp4Pb protoTransitionMp4;

		public TeleportTransitionHelper _003C_003E4__this;

		internal void _003CPlayTransitionMp4_003Eb__1()
		{
			TeleportFlowEndRequest val = TeleportFlowEndRequest.Create();
			val.FlowName = protoTransitionMp4.ResourePath;
			Net.Instance.Call((ERequestMessageId)16124, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				TeleportFlowEndResponse val2 = (TeleportFlowEndResponse)msg;
				if (val2 == null || (int)val2.Code != 0)
				{
					Log.Instance.Info((ELogModule)200, (ELogAuthor)46, "播放CG完成请求失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val2.Code)));
				}
				_003C_003E4__this.TeleportContext.CgTeleportCompleted?.SetResult(value: true);
			}), 0);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public ITeleportTransitionWithMp4 mp4Option;

		public TeleportTransitionHelper _003C_003E4__this;

		public Action<IMessage?, CallbackStatus?> _003C_003E9__1;

		internal void _003CPlayTransitionMp4ByConfig_003Eb__0()
		{
			TeleportFlowEndRequest val = TeleportFlowEndRequest.Create();
			val.FlowName = mp4Option.Mp4Path;
			Net.Instance.Call((ERequestMessageId)16124, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				TeleportFlowEndResponse val2 = (TeleportFlowEndResponse)msg;
				if (val2 == null || (int)val2.Code != 0)
				{
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "传送过渡: 播放CG完成请求失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val2.Code)));
				}
				_003C_003E4__this.TeleportContext.CgTeleportCompleted?.SetResult(value: true);
			}), 0);
		}

		internal void _003CPlayTransitionMp4ByConfig_003Eb__1(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			TeleportFlowEndResponse val = (TeleportFlowEndResponse)msg;
			if (val == null || (int)val.Code != 0)
			{
				Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "传送过渡: 播放CG完成请求失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val.Code)));
			}
			_003C_003E4__this.TeleportContext.CgTeleportCompleted?.SetResult(value: true);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTeleportTransition_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TeleportTransitionHelper _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Unknown result type (might be due to invalid IL or missing references)
			//IL_041d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0498: Unknown result type (might be due to invalid IL or missing references)
			//IL_049d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0510: Unknown result type (might be due to invalid IL or missing references)
			//IL_0515: Unknown result type (might be due to invalid IL or missing references)
			//IL_051d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0585: Unknown result type (might be due to invalid IL or missing references)
			//IL_058a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0592: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0600: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Expected I4, but got Unknown
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_053e: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_036d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05db: Unknown result type (might be due to invalid IL or missing references)
			//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0546: Unknown result type (might be due to invalid IL or missing references)
			//IL_054b: Unknown result type (might be due to invalid IL or missing references)
			//IL_054f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0554: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04db: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0441: Unknown result type (might be due to invalid IL or missing references)
			//IL_0447: Invalid comparison between Unknown and I4
			//IL_0382: Unknown result type (might be due to invalid IL or missing references)
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_056a: Unknown result type (might be due to invalid IL or missing references)
			//IL_056c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_045a: Unknown result type (might be due to invalid IL or missing references)
			//IL_045f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0463: Unknown result type (might be due to invalid IL or missing references)
			//IL_0468: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_047d: Unknown result type (might be due to invalid IL or missing references)
			//IL_047f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportTransitionHelper teleportTransitionHelper = _003C_003E4__this;
			bool result;
			try
			{
				UniTask val2;
				Awaiter val;
				TransitionOptionPb option;
				switch (num)
				{
				default:
				{
					ITeleportTransitionType transitionConfig = teleportTransitionHelper.TeleportContext.TransitionConfig;
					if (transitionConfig != null)
					{
						val2 = teleportTransitionHelper.PlayTransitionByConfig(transitionConfig);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTeleportTransition_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_00ab;
					}
					Log.Instance.Info((ELogModule)200, (ELogAuthor)80, "传送: 播放过渡效果(协议) 开始执行", default(ReadOnlySpan<(string, object)>));
					option = teleportTransitionHelper.TeleportContext.Option;
					switch (teleportTransitionHelper.TeleportContext.ServerReason)
					{
					case (TeleportReason)7L:
					case (TeleportReason)10L:
					case (TeleportReason)14L:
						break;
					case (TeleportReason)0L:
						goto IL_01cf;
					case (TeleportReason)18L:
						Log.Instance.Info((ELogModule)201, (ELogAuthor)32, "传送:重力翻转传送开始", default(ReadOnlySpan<(string, object)>));
						goto end_IL_000f;
					case (TeleportReason)11L:
						goto IL_02db;
					case (TeleportReason)6L:
						goto IL_034e;
					case (TeleportReason)12L:
						goto IL_03c5;
					case (TeleportReason)2L:
						goto IL_0438;
					default:
						goto IL_0538;
					case (TeleportReason)5L:
					case (TeleportReason)20L:
						goto end_IL_000f;
					}
					val2 = teleportTransitionHelper.PlayTransition();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTeleportTransition_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_01c3;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ab;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c3;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0237;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02aa;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0342;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03b9;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_042c;
				case 7:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04b4;
				case 8:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_052c;
				case 9:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05a1;
				case 10:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_060f;
					}
					IL_01c3:
					val.GetResult();
					break;
					IL_052c:
					val.GetResult();
					break;
					IL_00ab:
					val.GetResult();
					result = true;
					goto end_IL_000e;
					IL_03c5:
					val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Teleport, ELoadingPerform.FadeLoading, null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTeleportTransition_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_042c;
					IL_0538:
					if (option != null && (int)option.TransitionType != 0)
					{
						val2 = teleportTransitionHelper.PlayTransition();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 9);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTeleportTransition_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_05a1;
					}
					val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Teleport, ELoadingPerform.Loading, null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 10);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTeleportTransition_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_060f;
					IL_034e:
					val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Teleport, ELoadingPerform.CameraFade, "Proto_Fall");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTeleportTransition_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_03b9;
					IL_0237:
					val.GetResult();
					break;
					IL_03b9:
					val.GetResult();
					break;
					IL_05a1:
					val.GetResult();
					break;
					IL_042c:
					val.GetResult();
					break;
					IL_02db:
					val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Teleport, ELoadingPerform.FadeLoading, null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTeleportTransition_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_0342;
					IL_060f:
					val.GetResult();
					break;
					IL_0438:
					if (option != null && (int)option.TransitionType == 4)
					{
						val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Teleport, ELoadingPerform.CameraFade, "Proto_BtRollbackFailed");
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 7);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTeleportTransition_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_04b4;
					}
					val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Teleport, teleportTransitionHelper.QueryDefaultTeleportMode(), null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 8);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTeleportTransition_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_052c;
					IL_0342:
					val.GetResult();
					break;
					IL_01cf:
					if (option != null && (int)option.TransitionType != 0)
					{
						val2 = teleportTransitionHelper.PlayTransition();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTeleportTransition_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_0237;
					}
					val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Teleport, ELoadingPerform.Loading, null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTeleportTransition_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_02aa;
					IL_02aa:
					val.GetResult();
					break;
					IL_04b4:
					val.GetResult();
					break;
					end_IL_000f:
					break;
				}
				Log.Instance.Info((ELogModule)200, (ELogAuthor)80, "传送: 播放过渡效果(协议) 执行完成", default(ReadOnlySpan<(string, object)>));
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
	[CompilerGenerated]
	private struct _003CPlayTransition_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportTransitionHelper _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_042f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0434: Unknown result type (might be due to invalid IL or missing references)
			//IL_043b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0498: Unknown result type (might be due to invalid IL or missing references)
			//IL_049d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0528: Unknown result type (might be due to invalid IL or missing references)
			//IL_052d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0534: Unknown result type (might be due to invalid IL or missing references)
			//IL_0587: Unknown result type (might be due to invalid IL or missing references)
			//IL_058c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0593: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Expected I4, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0401: Unknown result type (might be due to invalid IL or missing references)
			//IL_045c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0461: Unknown result type (might be due to invalid IL or missing references)
			//IL_0465: Unknown result type (might be due to invalid IL or missing references)
			//IL_046a: Unknown result type (might be due to invalid IL or missing references)
			//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Unknown result type (might be due to invalid IL or missing references)
			//IL_0416: Unknown result type (might be due to invalid IL or missing references)
			//IL_047e: Unknown result type (might be due to invalid IL or missing references)
			//IL_047f: Unknown result type (might be due to invalid IL or missing references)
			//IL_050e: Unknown result type (might be due to invalid IL or missing references)
			//IL_050f: Unknown result type (might be due to invalid IL or missing references)
			//IL_054d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0552: Unknown result type (might be due to invalid IL or missing references)
			//IL_0556: Unknown result type (might be due to invalid IL or missing references)
			//IL_055b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_0570: Unknown result type (might be due to invalid IL or missing references)
			//IL_0571: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportTransitionHelper teleportTransitionHelper = _003C_003E4__this;
			try
			{
				TransitionOptionPb option;
				UniTask val2;
				Awaiter val;
				TransitionWithCharacterDisplayPb transitionWithCharacterDisplay;
				GameModePromise cgCompleted;
				TransitionWithCustomLoadingPb transitionWithCustomLoading;
				switch (num)
				{
				default:
				{
					option = teleportTransitionHelper.TeleportContext.Option;
					if (option == null)
					{
						val2 = teleportTransitionHelper.PlayTransitionFallback();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransition_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_00a7;
					}
					TransitionType transitionType = option.TransitionType;
					switch (transitionType - 1)
					{
					case 1:
						break;
					case 2:
						goto IL_015b;
					case 0:
						PlayTransitionEffect(option.TransitionMp4);
						goto end_IL_000e;
					case 4:
						goto IL_01da;
					case 3:
						goto IL_0278;
					case 5:
						goto IL_02e6;
					case 6:
						goto IL_0369;
					case 7:
						goto IL_03ec;
					case 8:
						goto IL_0456;
					case 9:
						goto IL_04bf;
					default:
						goto IL_054c;
					}
					val2 = teleportTransitionHelper.PlayTransitionMp4(option.TransitionMp4);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransition_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_014f;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a7;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014f;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01be;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_026c;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02da;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_035d;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03e0;
				case 7:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_044a;
				case 8:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04b3;
				case 9:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0543;
				case 10:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_026c:
					val.GetResult();
					goto end_IL_000e;
					IL_02e6:
					transitionWithCharacterDisplay = option.TransitionWithCharacterDisplay;
					val2 = PlayTransitionCharacterDisplay((transitionWithCharacterDisplay != null) ? new int?(transitionWithCharacterDisplay.StyleId) : ((int?)null));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransition_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_035d;
					IL_00a7:
					val.GetResult();
					goto end_IL_000e;
					IL_03e0:
					val.GetResult();
					goto end_IL_000e;
					IL_054c:
					val2 = teleportTransitionHelper.PlayTransitionFallback();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 10);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransition_003Ed__3>(ref val, ref this);
						return;
					}
					break;
					IL_015b:
					val2 = PlayTransitionCenterText(option.TransitionFlow, false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransition_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_01be;
					IL_04bf:
					cgCompleted = teleportTransitionHelper.TeleportContext.CgTeleportCompleted;
					val2 = PlayTransitionWithPlayFlow(option.PlayFlowPb, () =>
					{
						cgCompleted?.SetResult(value: true);
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 9);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransition_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_0543;
					IL_014f:
					val.GetResult();
					goto end_IL_000e;
					IL_0543:
					val.GetResult();
					goto end_IL_000e;
					IL_0456:
					val2 = PlayTransitionSpecialCustomLoading(option.TransitionWithSpecialCustomLoadingPb);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 8);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransition_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_04b3;
					IL_035d:
					val.GetResult();
					goto end_IL_000e;
					IL_04b3:
					val.GetResult();
					goto end_IL_000e;
					IL_03ec:
					val2 = PlayTransitionSpecial(option.TransitionWithSpineLoadingPb);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransition_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_044a;
					IL_0278:
					val2 = PlayTransitionFadeInScreen(option.FadeInScreenShowType);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransition_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_02da;
					IL_044a:
					val.GetResult();
					goto end_IL_000e;
					IL_0369:
					transitionWithCustomLoading = option.TransitionWithCustomLoading;
					val2 = PlayTransitionCustomLoading((transitionWithCustomLoading != null) ? new int?(transitionWithCustomLoading.ConfigId) : ((int?)null));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransition_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_03e0;
					IL_02da:
					val.GetResult();
					goto end_IL_000e;
					IL_01da:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)51, "TransitionType.Seamless开始", default(ReadOnlySpan<(string, object)>));
					if (teleportTransitionHelper.TeleportContext.TeleportSeamlessHelper != null)
					{
						val2 = teleportTransitionHelper.TeleportContext.TeleportSeamlessHelper.SeamlessTeleportPreStart();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransition_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_026c;
					}
					goto end_IL_000e;
					IL_01be:
					val.GetResult();
					goto end_IL_000e;
				}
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
	private struct _003CPlayTransitionByConfig_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportTransitionHelper _003C_003E4__this;

		public ITeleportTransitionType option;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0465: Unknown result type (might be due to invalid IL or missing references)
			//IL_046a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0472: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04db: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0547: Unknown result type (might be due to invalid IL or missing references)
			//IL_054c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0554: Unknown result type (might be due to invalid IL or missing references)
			//IL_05de: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_067f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0684: Unknown result type (might be due to invalid IL or missing references)
			//IL_068c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Expected I4, but got Unknown
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0622: Unknown result type (might be due to invalid IL or missing references)
			//IL_0640: Unknown result type (might be due to invalid IL or missing references)
			//IL_0645: Unknown result type (might be due to invalid IL or missing references)
			//IL_0649: Unknown result type (might be due to invalid IL or missing references)
			//IL_064e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0373: Unknown result type (might be due to invalid IL or missing references)
			//IL_0378: Unknown result type (might be due to invalid IL or missing references)
			//IL_037c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0381: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_042c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0430: Unknown result type (might be due to invalid IL or missing references)
			//IL_0435: Unknown result type (might be due to invalid IL or missing references)
			//IL_0498: Unknown result type (might be due to invalid IL or missing references)
			//IL_049d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0509: Unknown result type (might be due to invalid IL or missing references)
			//IL_050e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0512: Unknown result type (might be due to invalid IL or missing references)
			//IL_0517: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0664: Unknown result type (might be due to invalid IL or missing references)
			//IL_0666: Unknown result type (might be due to invalid IL or missing references)
			//IL_0396: Unknown result type (might be due to invalid IL or missing references)
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_052c: Unknown result type (might be due to invalid IL or missing references)
			//IL_052e: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportTransitionHelper teleportTransitionHelper = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				ITeleportTransitionType val4;
				ITeleportTransitionType obj;
				GameModePromise cgCompleted;
				ITeleportTransitionType val5;
				ITeleportTransitionType val6;
				ITeleportTransitionType val7;
				ITeleportTransitionType val8;
				ITeleportTransitionWithCustomLoading val9;
				ITeleportTransitionType val10;
				ITeleportTransitionType val11;
				ITeleportTransitionWithCharacterDisplay val12;
				ITeleportTransitionType val13;
				switch (num)
				{
				default:
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("ConfigId", teleportTransitionHelper.TeleportContext.TransitionConfigId);
					buffer[1] = ("Type", option.Type);
					instance.Info((ELogModule)200, (ELogAuthor)80, "传送: 播放过渡效果(配置) 开始执行", (ReadOnlySpan<(string, object)>)buffer);
					ETeleportTransitionType type = option.Type;
					switch ((int)type)
					{
					case 0:
						break;
					case 2:
						goto IL_016b;
					case 1:
						goto IL_01e2;
					case 3:
						goto IL_01f7;
					case 4:
						goto IL_02b5;
					case 6:
						goto IL_0326;
					case 7:
						goto IL_03d9;
					case 8:
						goto IL_048d;
					case 9:
						goto IL_04fe;
					case 10:
						goto IL_056f;
					default:
						goto IL_0606;
					}
					ITeleportTransitionType val2 = option;
					ITeleportTransitionWithMp4 mp4Option = (ITeleportTransitionWithMp4)(object)((val2 is ITeleportTransitionWithMp4) ? val2 : null);
					val3 = teleportTransitionHelper.PlayTransitionMp4ByConfig(mp4Option);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionByConfig_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_015f;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d6;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0289;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_031a;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03cd;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0481;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04f2;
				case 7:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0563;
				case 8:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05fa;
				case 9:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_069b;
					}
					IL_0606:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送过渡: 未知类型, 走默认路径", new ReadOnlySpan<(string, object)>(("Type", (object)option.Type)));
					val3 = teleportTransitionHelper.PlayTransitionFallback();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 9);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionByConfig_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_069b;
					IL_01f7:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)51, "TransitionType.Seamless开始", default(ReadOnlySpan<(string, object)>));
					if (teleportTransitionHelper.TeleportContext.TeleportSeamlessHelper != null)
					{
						val3 = teleportTransitionHelper.TeleportContext.TeleportSeamlessHelper.SeamlessTeleportPreStart();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionByConfig_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_0289;
					}
					goto IL_0290;
					IL_069b:
					val.GetResult();
					break;
					IL_056f:
					val4 = option;
					obj = ((val4 is ITeleportTransitionWithPlayFlow) ? val4 : null);
					cgCompleted = teleportTransitionHelper.TeleportContext.CgTeleportCompleted;
					val3 = PlayTransitionWithPlayFlowByConfig((ITeleportTransitionWithPlayFlow)(object)obj, () =>
					{
						cgCompleted?.SetResult(value: true);
					});
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 8);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionByConfig_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_05fa;
					IL_0289:
					val.GetResult();
					goto IL_0290;
					IL_05fa:
					val.GetResult();
					break;
					IL_04fe:
					val5 = option;
					val3 = PlayTransitionSpecialCustomLoadingByConfig((ITeleportTransitionWithSpecialCustomLoading)(object)((val5 is ITeleportTransitionWithSpecialCustomLoading) ? val5 : null));
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionByConfig_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0563;
					IL_0290:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)51, "TransitionType.Seamless完成", default(ReadOnlySpan<(string, object)>));
					break;
					IL_0563:
					val.GetResult();
					break;
					IL_048d:
					val6 = option;
					val3 = PlayTransitionSpecialByConfig((ITeleportTransitionWithCustomScreen)(object)((val6 is ITeleportTransitionWithCustomScreen) ? val6 : null));
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionByConfig_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_04f2;
					IL_01e2:
					val7 = option;
					PlayTransitionEffectByConfig((ITeleportTransitionWithEffect)(object)((val7 is ITeleportTransitionWithEffect) ? val7 : null));
					break;
					IL_04f2:
					val.GetResult();
					break;
					IL_03d9:
					val8 = option;
					val9 = (ITeleportTransitionWithCustomLoading)(object)((val8 is ITeleportTransitionWithCustomLoading) ? val8 : null);
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送过渡: CustomLoading", new ReadOnlySpan<(string, object)>(("ConfigId", (object)val9.ConfigId)));
					val3 = PlayTransitionCustomLoading(val9.ConfigId);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionByConfig_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0481;
					IL_016b:
					val10 = option;
					val3 = PlayTransitionCenterTextByConfig((ITeleportTransitionWithCenterText)(object)((val10 is ITeleportTransitionWithCenterText) ? val10 : null), false);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionByConfig_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_01d6;
					IL_0481:
					val.GetResult();
					break;
					IL_0326:
					val11 = option;
					val12 = (ITeleportTransitionWithCharacterDisplay)(object)((val11 is ITeleportTransitionWithCharacterDisplay) ? val11 : null);
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送过渡: CharacterDisplay", new ReadOnlySpan<(string, object)>(("StyleId", (object)val12.StyleId)));
					val3 = PlayTransitionCharacterDisplay(val12.StyleId);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionByConfig_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_03cd;
					IL_015f:
					val.GetResult();
					break;
					IL_03cd:
					val.GetResult();
					break;
					IL_02b5:
					val13 = option;
					val3 = PlayTransitionFadeInScreenByConfig((ITeleportTransitionWithFadeInScreen)(object)((val13 is ITeleportTransitionWithFadeInScreen) ? val13 : null));
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionByConfig_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_031a;
					IL_01d6:
					val.GetResult();
					break;
					IL_031a:
					val.GetResult();
					break;
				}
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("ConfigId", teleportTransitionHelper.TeleportContext.TransitionConfigId);
				buffer2[1] = ("Type", option.Type);
				instance2.Info((ELogModule)200, (ELogAuthor)80, "传送: 播放过渡效果(配置) 执行完成", (ReadOnlySpan<(string, object)>)buffer2);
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
	private struct _003CPlayTransitionCenterText_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TransitionFlowPb transitionFlow;

		public bool? needGuarantee;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "传送过渡: 黑幕白字 开始执行 PlayTransitionCenterText", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003CPlayTransitionCenterText_003Eg__PlayTransitionCenterTextWithoutLog_007C17_0(transitionFlow, needGuarantee);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionCenterText_003Ed__17>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "传送过渡: 黑幕白字 执行完成 PlayTransitionCenterText", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)201, (ELogAuthor)46, "传送过渡: 黑幕白字 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CPlayTransitionCenterTextByConfig_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool? needGuarantee;

		public ITeleportTransitionWithCenterText option;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "传送过渡: 黑幕白字开始", default(ReadOnlySpan<(string, object)>));
					if (needGuarantee.HasValue)
					{
						BlackScreenFadeController.Instance.NeedGuarantee = needGuarantee.Value;
					}
					GameModeModel.Instance.UseShowCenterText = true;
					PlayFlow centerTextFlow = option.CenterTextFlow;
					PlotModel.Instance.PlayFlow = new PlotFlow(centerTextFlow.FlowListName, centerTextFlow.FlowId, centerTextFlow.StateId);
					UniTask val = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.LoadingTeleport, ELoadingPerform.VideoCenter, null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionCenterTextByConfig_003Ed__8>(ref val2, ref this);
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
				PlotModel.Instance.ShowCenterTextForTeleport();
				Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "传送过渡: 黑幕白字完成", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CPlayTransitionCharacterDisplay_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int? styleId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送过渡: 角色展示 开始执行 PlayTransitionCharacterDisplay", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003CPlayTransitionCharacterDisplay_003Eg__PlayTransitionCharacterDisplayWithoutLog_007C20_0(styleId);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionCharacterDisplay_003Ed__20>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送过渡: 角色展示 执行完成 PlayTransitionCharacterDisplay", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)201, (ELogAuthor)80, "传送过渡: 角色展示 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CPlayTransitionCustomLoading_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int? configId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)201, (ELogAuthor)72, "传送过渡: 自定义 开始执行 PlayTransitionCustomLoading", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003CPlayTransitionCustomLoading_003Eg__PlayTransitionCustomLoadingWithoutLog_007C21_0(configId);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionCustomLoading_003Ed__21>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)201, (ELogAuthor)72, "传送过渡: 自定义 执行完成 PlayTransitionCustomLoading", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)201, (ELogAuthor)72, "传送过渡: 自定义 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CPlayTransitionFadeInScreen_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int? fadeInScreenShowType;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送过渡: FadeInScreen 开始执行 PlayTransitionFadeInScreen", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003CPlayTransitionFadeInScreen_003Eg__PlayTransitionFadeInScreenWithoutLog_007C19_0(fadeInScreenShowType);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionFadeInScreen_003Ed__19>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送过渡: FadeInScreen 执行完成 PlayTransitionFadeInScreen", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)201, (ELogAuthor)80, "传送过渡: FadeInScreen 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CPlayTransitionFadeInScreenByConfig_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ITeleportTransitionWithFadeInScreen option;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送过渡: FadeInScreen开始", new ReadOnlySpan<(string, object)>(("ScreenType", (object)option.ScreenType)));
					GameModeModel.Instance.UseAsBlackScreen = true;
					BlackScreenFadeController.Instance.NeedGuarantee = false;
					if (option.ScreenType == (Nullable)0)
					{
						GameModeModel.Instance.BlackScreenColor = (EFadeInScreenShowType)0;
					}
					else
					{
						GameModeModel.Instance.BlackScreenColor = (EFadeInScreenShowType)1;
					}
					UniTask val = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.LoadingTeleport, ELoadingPerform.CameraFade, "Teleport_FadeInScreen", 1f, GameModeModel.Instance.BlackScreenColor, false, false, null, true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionFadeInScreenByConfig_003Ed__10>(ref val2, ref this);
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
				Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送过渡: FadeInScreen完成", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CPlayTransitionFallback_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportTransitionHelper _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportTransitionHelper teleportTransitionHelper = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)200, (ELogAuthor)80, "传送过渡: 默认 开始执行 PlayTransitionFallback", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = teleportTransitionHelper._003CPlayTransitionFallback_003Eg__PlayTransitionFallbackWithoutLog_007C15_0();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionFallback_003Ed__15>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)200, (ELogAuthor)80, "传送过渡: 默认 执行完成 PlayTransitionFallback", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)200, (ELogAuthor)80, "传送过渡: 默认 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CPlayTransitionMp4_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportTransitionHelper _003C_003E4__this;

		public TransitionMp4Pb protoTransitionMp4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportTransitionHelper teleportTransitionHelper = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)200, (ELogAuthor)80, "传送过渡: 播放MP4 开始执行 PlayTransitionMp4", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = teleportTransitionHelper._003CPlayTransitionMp4_003Eg__PlayTransitionMp4WithoutLog_007C16_0(protoTransitionMp4);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionMp4_003Ed__16>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)200, (ELogAuthor)80, "传送过渡: 播放MP4 执行完成 PlayTransitionMp4", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)200, (ELogAuthor)80, "传送过渡: 播放MP4 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CPlayTransitionMp4ByConfig_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ITeleportTransitionWithMp4 mp4Option;

		public TeleportTransitionHelper _003C_003E4__this;

		private _003C_003Ec__DisplayClass7_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Invalid comparison between Unknown and I4
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Invalid comparison between Unknown and I4
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Invalid comparison between Unknown and I4
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportTransitionHelper teleportTransitionHelper = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_028d;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass7_0();
					_003C_003E8__1.mp4Option = mp4Option;
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送过渡: 播放MP4开始", new ReadOnlySpan<(string, object)>(("Mp4Path", (object)_003C_003E8__1.mp4Option.Mp4Path)));
					BlackScreenFadeController.Instance.NeedGuarantee = false;
					if (_003C_003E8__1.mp4Option.IsFadeInScreenAfterTeleport != true)
					{
						GameModeModel.Instance.NeedOpenBlackScreenWhenTeleportDungeon = false;
						goto IL_01d2;
					}
					GameModeModel instance = GameModeModel.Instance;
					IMp4BackgroundColor backgroundColor = _003C_003E8__1.mp4Option.BackgroundColor;
					instance.Mp4FadeOutScreenColor = (EMovieBackgroundType)((backgroundColor == null || (int)backgroundColor.FadeOut != 1) ? 1 : 0);
					LevelLoadingController instance2 = LevelLoadingController.Instance;
					string context = "Teleport_PlayMp4_" + _003C_003E8__1.mp4Option.Mp4Path;
					object[] array = new object[6] { 1f, null, null, null, null, null };
					IMp4BackgroundColor backgroundColor2 = _003C_003E8__1.mp4Option.BackgroundColor;
					array[1] = (object)(EFadeInScreenShowType)((backgroundColor2 == null || (int)backgroundColor2.FadeIn != 1) ? 1 : 0);
					array[2] = false;
					array[3] = false;
					array[5] = true;
					val2 = instance2.WaitOpenLoading(ELoadingReason.Teleport, ELoadingPerform.CameraFade, context, array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionMp4ByConfig_003Ed__7>(ref val, ref this);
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
				GameModeModel.Instance.NeedOpenBlackScreenWhenTeleportDungeon = true;
				goto IL_01d2;
				IL_01d2:
				GameModeModel.Instance.PlayTravelMp4 = true;
				val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.CG, ELoadingPerform.CG, null, _003C_003E8__1.mp4Option.Mp4Path, (Action)(() =>
				{
					TeleportFlowEndRequest val3 = TeleportFlowEndRequest.Create();
					val3.FlowName = _003C_003E8__1.mp4Option.Mp4Path;
					Net.Instance.Call((ERequestMessageId)16124, (IMessage)(object)val3, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Expected Obj, but got Unknown
						//IL_002b: Unknown result type (might be due to invalid IL or missing references)
						//IL_000b: Unknown result type (might be due to invalid IL or missing references)
						TeleportFlowEndResponse val4 = (TeleportFlowEndResponse)msg;
						if (val4 == null || (int)val4.Code != 0)
						{
							Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "传送过渡: 播放CG完成请求失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val4.Code)));
						}
						_003C_003E8__1._003C_003E4__this.TeleportContext.CgTeleportCompleted?.SetResult(value: true);
					}), 0);
				}), (int)teleportTransitionHelper.TeleportContext.ServerReason.GetValueOrDefault() == 10);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionMp4ByConfig_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_028d;
				IL_028d:
				val.GetResult();
				Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送过渡: 播放MP4完成", new ReadOnlySpan<(string, object)>(("Mp4Path", (object)_003C_003E8__1.mp4Option.Mp4Path)));
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPlayTransitionSpecial_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TransitionWithSpineLoadingPb pb;

		public string tag;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)201, (ELogAuthor)88, "传送过渡: Spine 开始执行 PlayTransitionSpecial", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003CPlayTransitionSpecial_003Eg__PlayTransitionSpecialWithoutLog_007C23_0(pb, tag);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionSpecial_003Ed__23>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)201, (ELogAuthor)88, "传送过渡: Spine 执行完成 PlayTransitionSpecial", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)201, (ELogAuthor)88, "传送过渡: Spine 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CPlayTransitionSpecialByConfig_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ITeleportTransitionWithCustomScreen option;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)201, (ELogAuthor)88, "传送过渡: CustomScreen开始", default(ReadOnlySpan<(string, object)>));
					BlackScreenFadeController.Instance.NeedGuarantee = false;
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = SpecialTransitionController.Instance.OpenSpecialTransitionLoadingByConfig(option);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionSpecialByConfig_003Ed__11>(ref val2, ref this);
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
					Log.Instance.ErrorWithStack((ELogModule)201, (ELogAuthor)88, "传送过渡: CustomScreen执行异常", ex, new ReadOnlySpan<(string, object)>(("Error", (object)ex.Message)));
				}
				Log.Instance.Info((ELogModule)201, (ELogAuthor)88, "传送过渡: CustomScreen完成", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CPlayTransitionSpecialCustomLoading_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TransitionWithSpecialCustomLoadingPb protoTransition;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)201, (ELogAuthor)44, "传送过渡: 特殊自定义 开始执行 PlayTransitionSpecialCustomLoading", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003CPlayTransitionSpecialCustomLoading_003Eg__PlayTransitionSpecialCustomLoadingWithoutLog_007C22_0(protoTransition);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionSpecialCustomLoading_003Ed__22>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)201, (ELogAuthor)44, "传送过渡: 特殊自定义 执行完成 PlayTransitionSpecialCustomLoading", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)201, (ELogAuthor)44, "传送过渡: 特殊自定义 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CPlayTransitionSpecialCustomLoadingByConfig_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ITeleportTransitionWithSpecialCustomLoading option;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)200, (ELogAuthor)44, "传送过渡: SpecialCustomLoading开始", default(ReadOnlySpan<(string, object)>));
					LoadingModel.Instance?.SetSpecialCustomLoadingInfoByConfig(option);
					UniTask val = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Teleport, ELoadingPerform.Loading, null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionSpecialCustomLoadingByConfig_003Ed__12>(ref val2, ref this);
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
				Log.Instance.Info((ELogModule)200, (ELogAuthor)44, "传送过渡: SpecialCustomLoading完成", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CPlayTransitionWithPlayFlow_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TransitionPlayFlowPb playFlowPb;

		public Action onFlowEnd;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)201, (ELogAuthor)75, "传送过渡: 播放剧情 开始执行 PlayTransitionWithPlayFlow", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003CPlayTransitionWithPlayFlow_003Eg__PlayTransitionWithPlayFlowWithoutLog_007C27_0(playFlowPb, onFlowEnd);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionWithPlayFlow_003Ed__27>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)201, (ELogAuthor)75, "传送过渡: 播放剧情 执行完成 PlayTransitionWithPlayFlow", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)201, (ELogAuthor)75, "传送过渡: 播放剧情 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CPlayTransitionWithPlayFlowByConfig_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ITeleportTransitionWithPlayFlow option;

		public Action onFlowEnd;

		private IFadeBackgroundFadeInEffectTypeBase _003CfadeInEffect_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0172;
				}
				Log.Instance.Info((ELogModule)200, (ELogAuthor)75, "传送过渡: 播放剧情开始", default(ReadOnlySpan<(string, object)>));
				if (option.Flow != null)
				{
					IFadeBackgroundFadeInEffect fadeInEffect = option.FadeInEffect;
					_003CfadeInEffect_003E5__2 = ((fadeInEffect != null) ? fadeInEffect.FadeInEffect : null);
					IFadeBackgroundFadeInEffectTypeBase val2 = _003CfadeInEffect_003E5__2;
					IFadeBackgroundFadeInEffectBlack val3 = (IFadeBackgroundFadeInEffectBlack)(object)((val2 is IFadeBackgroundFadeInEffectBlack) ? val2 : null);
					if (val3 != null && val3.FadeInTime.HasValue)
					{
						Log.Instance.Info((ELogModule)200, (ELogAuthor)75, "传送过渡: 播放剧情淡入黑幕", new ReadOnlySpan<(string, object)>(("FadeInTime", (object)val3.FadeInTime)));
						EFadeInScreenShowType val4 = (EFadeInScreenShowType)((int)val3.FadeColor != 0);
						UniTask val5 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.LoadingTeleport, ELoadingPerform.CameraFade, "Teleport_PlayFlow_FadeIn", val3.FadeInTime, val4);
						val = val5.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTransitionWithPlayFlowByConfig_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_0172;
					}
					goto IL_0179;
				}
				Log.Instance.Error((ELogModule)200, (ELogAuthor)75, "传送过渡: 播放剧情Flow不合法", default(ReadOnlySpan<(string, object)>));
				onFlowEnd();
				goto end_IL_0007;
				IL_0172:
				val.GetResult();
				goto IL_0179;
				IL_0179:
				Log.Instance.Info((ELogModule)200, (ELogAuthor)75, "传送过渡: 启动剧情Flow", new ReadOnlySpan<(string, object)>(("FlowListName", (object)option.Flow.FlowListName)));
				FlowController.Instance.StartFlowForTeleportTransition(option.Flow.FlowListName, option.Flow.FlowId, option.Flow.StateId, onFlowEnd);
				IFadeBackgroundFadeInEffectTypeBase val6 = _003CfadeInEffect_003E5__2;
				IFadeBackgroundFadeInEffectBlack val7 = (IFadeBackgroundFadeInEffectBlack)(object)((val6 is IFadeBackgroundFadeInEffectBlack) ? val6 : null);
				if (val7 != null && val7.FadeOutTime.HasValue)
				{
					Log.Instance.Info((ELogModule)200, (ELogAuthor)75, "传送过渡: 播放剧情淡出黑幕", new ReadOnlySpan<(string, object)>(("FadeOutTime", (object)val7.FadeOutTime)));
					LevelLoadingController.Instance.CloseLoading(ELoadingReason.LoadingTeleport, "Teleport_PlayFlow_FadeIn", null, val7.FadeOutTime);
				}
				Log.Instance.Info((ELogModule)200, (ELogAuthor)75, "传送过渡: 播放剧情完成", default(ReadOnlySpan<(string, object)>));
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfadeInEffect_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfadeInEffect_003E5__2 = null;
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
	private struct _003CWaitPlayFlowFadeOut_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TransitionPlayFlowPb playFlowPb;

		private FadeBackgroundFadeOutEffectBlackPb _003CfadeOutBlackPb_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				TransitionPlayFlowPb val2 = playFlowPb;
				object obj;
				if (val2 == null)
				{
					obj = null;
				}
				else
				{
					FadeBackgroundFadeOutEffectPb fadeBackgroundFadeOutEffectPb = val2.FadeBackgroundFadeOutEffectPb;
					obj = ((fadeBackgroundFadeOutEffectPb != null) ? fadeBackgroundFadeOutEffectPb.FadeBackgroundFadeOutEffectBlackPb : null);
				}
				_003CfadeOutBlackPb_003E5__2 = (FadeBackgroundFadeOutEffectBlackPb)obj;
				if (_003CfadeOutBlackPb_003E5__2 != null && _003CfadeOutBlackPb_003E5__2.HasFadeInTime)
				{
					EFadeInScreenShowType val3 = (EFadeInScreenShowType)(_003CfadeOutBlackPb_003E5__2.FadeColor != 0);
					UniTask val4 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.LoadingTeleport, ELoadingPerform.CameraFade, "Teleport_PlayFlow_FadeOut", _003CfadeOutBlackPb_003E5__2.FadeInTime, val3);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitPlayFlowFadeOut_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00e1;
				}
				goto end_IL_0007;
				IL_00e1:
				val.GetResult();
				if (_003CfadeOutBlackPb_003E5__2.HasFadeOutTime)
				{
					LevelLoadingController.Instance.CloseLoading(ELoadingReason.LoadingTeleport, "Teleport_PlayFlow_FadeOut", null, _003CfadeOutBlackPb_003E5__2.FadeOutTime);
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfadeOutBlackPb_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfadeOutBlackPb_003E5__2 = null;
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
	private struct _003CWaitPlayFlowFadeOutByConfig_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ITeleportTransitionWithPlayFlow option;

		private IFadeBackgroundFadeOutEffectBlack _003CfadeOutBlack_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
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
				IFadeBackgroundFadeOutEffect fadeOutEffect = option.FadeOutEffect;
				IFadeBackgroundFadeOutEffectTypeBase val2 = ((fadeOutEffect != null) ? fadeOutEffect.FadeOutEffect : null);
				_003CfadeOutBlack_003E5__2 = (IFadeBackgroundFadeOutEffectBlack)(object)((val2 is IFadeBackgroundFadeOutEffectBlack) ? val2 : null);
				if (_003CfadeOutBlack_003E5__2 != null && _003CfadeOutBlack_003E5__2.FadeInTime.HasValue)
				{
					Log.Instance.Info((ELogModule)200, (ELogAuthor)75, "传送过渡: 剧情结束淡出开始", new ReadOnlySpan<(string, object)>(("FadeInTime", (object)_003CfadeOutBlack_003E5__2.FadeInTime)));
					EFadeInScreenShowType val3 = (EFadeInScreenShowType)((int)_003CfadeOutBlack_003E5__2.FadeColor != 0);
					UniTask val4 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.LoadingTeleport, ELoadingPerform.CameraFade, "Teleport_PlayFlow_FadeOut", _003CfadeOutBlack_003E5__2.FadeInTime, val3);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitPlayFlowFadeOutByConfig_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0126;
				}
				goto end_IL_0007;
				IL_0126:
				val.GetResult();
				if (_003CfadeOutBlack_003E5__2.FadeOutTime.HasValue)
				{
					LevelLoadingController.Instance.CloseLoading(ELoadingReason.LoadingTeleport, "Teleport_PlayFlow_FadeOut", null, _003CfadeOutBlack_003E5__2.FadeOutTime);
				}
				Log.Instance.Info((ELogModule)200, (ELogAuthor)75, "传送过渡: 剧情结束淡出完成", default(ReadOnlySpan<(string, object)>));
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfadeOutBlack_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfadeOutBlack_003E5__2 = null;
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
	private struct _003CWaitTeleportTransition_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TeleportTransitionHelper _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Invalid comparison between Unknown and I4
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Invalid comparison between Unknown and I4
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Invalid comparison between Unknown and I4
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Expected I4, but got Unknown
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportTransitionHelper teleportTransitionHelper = _003C_003E4__this;
			bool result;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					ITeleportTransitionType transitionConfig = teleportTransitionHelper.TeleportContext.TransitionConfig;
					if (transitionConfig != null)
					{
						val2 = teleportTransitionHelper.WaitTransitionByConfig(transitionConfig);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTeleportTransition_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_008f;
					}
					Log.Instance.Info((ELogModule)200, (ELogAuthor)80, "传送: 等待过渡效果(协议) 开始执行", default(ReadOnlySpan<(string, object)>));
					Nullable serverReason = teleportTransitionHelper.TeleportContext.ServerReason;
					if (serverReason.HasValue)
					{
						TeleportReason valueOrDefault = serverReason.GetValueOrDefault();
						if ((int)valueOrDefault <= 10)
						{
							if ((int)valueOrDefault != 0)
							{
								switch (valueOrDefault - 6)
								{
								case 0:
									break;
								case 1:
								case 4:
									goto IL_01a0;
								default:
									goto IL_0245;
								}
								val2 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.Teleport, "Proto_Fall");
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTeleportTransition_003Ed__2>(ref val, ref this);
									return;
								}
								goto IL_0194;
							}
						}
						else if ((int)valueOrDefault != 14)
						{
							if ((int)valueOrDefault != 18)
							{
								goto IL_0245;
							}
							CameraUtility.ResetFocus();
							Log.Instance.Info((ELogModule)201, (ELogAuthor)32, "传送:重力翻转传送完成", default(ReadOnlySpan<(string, object)>));
							break;
						}
						goto IL_01a0;
					}
					goto IL_0245;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0194;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0206;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02ad;
					}
					IL_0245:
					val2 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.Teleport);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTeleportTransition_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_02ad;
					IL_02ad:
					val.GetResult();
					break;
					IL_008f:
					val.GetResult();
					result = true;
					goto end_IL_000e;
					IL_01a0:
					val2 = teleportTransitionHelper.WaitTransition(teleportTransitionHelper.TeleportContext.Option);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTeleportTransition_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_0206;
					IL_0194:
					val.GetResult();
					break;
					IL_0206:
					val.GetResult();
					break;
				}
				Log.Instance.Info((ELogModule)200, (ELogAuthor)80, "传送: 等待过渡效果(协议) 执行完成", default(ReadOnlySpan<(string, object)>));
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
	[CompilerGenerated]
	private struct _003CWaitTransition_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TransitionOptionPb option;

		public TeleportTransitionHelper _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_047d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0482: Unknown result type (might be due to invalid IL or missing references)
			//IL_0489: Unknown result type (might be due to invalid IL or missing references)
			//IL_053b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0540: Unknown result type (might be due to invalid IL or missing references)
			//IL_0547: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0605: Unknown result type (might be due to invalid IL or missing references)
			//IL_0670: Unknown result type (might be due to invalid IL or missing references)
			//IL_0675: Unknown result type (might be due to invalid IL or missing references)
			//IL_067c: Unknown result type (might be due to invalid IL or missing references)
			//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0703: Unknown result type (might be due to invalid IL or missing references)
			//IL_070a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Expected I4, but got Unknown
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0441: Unknown result type (might be due to invalid IL or missing references)
			//IL_0446: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_044f: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0504: Unknown result type (might be due to invalid IL or missing references)
			//IL_0508: Unknown result type (might be due to invalid IL or missing references)
			//IL_050d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0463: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0521: Unknown result type (might be due to invalid IL or missing references)
			//IL_0522: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0633: Unknown result type (might be due to invalid IL or missing references)
			//IL_0638: Unknown result type (might be due to invalid IL or missing references)
			//IL_063c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0641: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_05df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0656: Unknown result type (might be due to invalid IL or missing references)
			//IL_0657: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportTransitionHelper teleportTransitionHelper = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				TransitionOptionPb? val4;
				switch (num)
				{
				default:
				{
					if (option == null)
					{
						val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.Teleport);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransition_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_00af;
					}
					TransitionType transitionType = option.TransitionType;
					switch (transitionType - 1)
					{
					case 1:
						break;
					case 2:
						goto IL_0236;
					case 0:
						Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡完成: PlayEffect", default(ReadOnlySpan<(string, object)>));
						goto end_IL_000e;
					case 4:
						goto IL_0393;
					case 3:
						goto IL_0411;
					case 7:
						goto IL_04da;
					case 9:
						goto IL_0582;
					default:
						goto IL_06b4;
					}
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡: 播放MP4", default(ReadOnlySpan<(string, object)>));
					if (teleportTransitionHelper.TeleportContext.CgTeleportCompleted != null)
					{
						val2 = teleportTransitionHelper.TeleportContext.CgTeleportCompleted.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitTransition_003Ed__4>(ref val2, ref this);
							return;
						}
						goto IL_0190;
					}
					goto IL_0198;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00af;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0190;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ff;
				case 3:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02c8;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0337;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0405;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0498;
				case 7:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0556;
				case 8:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0614;
				case 9:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_068b;
				case 10:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0411:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡: 纯黑幕", default(ReadOnlySpan<(string, object)>));
					val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.LoadingTeleport);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransition_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0498;
					IL_0498:
					val.GetResult();
					GameModeModel.Instance.UseAsBlackScreen = false;
					GameModeModel.Instance.BlackScreenColor = (EFadeInScreenShowType)1;
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡完成: 纯黑幕", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
					IL_00af:
					val.GetResult();
					goto end_IL_000e;
					IL_02c8:
					val2.GetResult();
					goto IL_02d0;
					IL_06b4:
					val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.Teleport);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 10);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransition_003Ed__4>(ref val, ref this);
						return;
					}
					break;
					IL_0405:
					val.GetResult();
					goto end_IL_000e;
					IL_0582:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)75, "等待传送过渡: 播放剧情", default(ReadOnlySpan<(string, object)>));
					if (teleportTransitionHelper.TeleportContext.CgTeleportCompleted != null)
					{
						val2 = teleportTransitionHelper.TeleportContext.CgTeleportCompleted.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 8);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitTransition_003Ed__4>(ref val2, ref this);
							return;
						}
						goto IL_0614;
					}
					goto IL_061c;
					IL_0236:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡: 黑幕白字", default(ReadOnlySpan<(string, object)>));
					if (teleportTransitionHelper.TeleportContext.CgTeleportCompleted != null)
					{
						val2 = teleportTransitionHelper.TeleportContext.CgTeleportCompleted.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitTransition_003Ed__4>(ref val2, ref this);
							return;
						}
						goto IL_02c8;
					}
					goto IL_02d0;
					IL_0337:
					val.GetResult();
					GameModeModel.Instance.UseShowCenterText = false;
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡完成: 黑幕白字", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
					IL_0614:
					val2.GetResult();
					goto IL_061c;
					IL_061c:
					val4 = teleportTransitionHelper.TeleportContext.Option;
					val3 = WaitPlayFlowFadeOut((val4 != null) ? val4.PlayFlowPb : null);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 9);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransition_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_068b;
					IL_0190:
					val2.GetResult();
					goto IL_0198;
					IL_0198:
					val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.LoadingTeleport);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransition_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_01ff;
					IL_01ff:
					val.GetResult();
					GameModeModel.Instance.PlayTravelMp4 = false;
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡完成: 播放MP4", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
					IL_02d0:
					val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.LoadingTeleport);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransition_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0337;
					IL_068b:
					val.GetResult();
					Log.Instance.Info((ELogModule)201, (ELogAuthor)75, "等待传送过渡完成: 播放剧情", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
					IL_04da:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)88, "等待传送过渡: 特殊过度效果", default(ReadOnlySpan<(string, object)>));
					val3 = SpecialTransitionController.Instance.CloseSpecialTransitionLoading();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransition_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0556;
					IL_0393:
					if (teleportTransitionHelper.TeleportContext.TeleportSeamlessHelper != null)
					{
						val3 = teleportTransitionHelper.TeleportContext.TeleportSeamlessHelper.SeamlessTeleportEnd();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransition_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_0405;
					}
					goto end_IL_000e;
					IL_0556:
					val.GetResult();
					Log.Instance.Info((ELogModule)201, (ELogAuthor)88, "等待传送过渡完成: 特殊过度效果", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				}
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
	private struct _003CWaitTransitionByConfig_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportTransitionHelper _003C_003E4__this;

		public ITeleportTransitionType option;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_0414: Unknown result type (might be due to invalid IL or missing references)
			//IL_0419: Unknown result type (might be due to invalid IL or missing references)
			//IL_0421: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_058c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0591: Unknown result type (might be due to invalid IL or missing references)
			//IL_0599: Unknown result type (might be due to invalid IL or missing references)
			//IL_0643: Unknown result type (might be due to invalid IL or missing references)
			//IL_0648: Unknown result type (might be due to invalid IL or missing references)
			//IL_0650: Unknown result type (might be due to invalid IL or missing references)
			//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0707: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_07bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0871: Unknown result type (might be due to invalid IL or missing references)
			//IL_0876: Unknown result type (might be due to invalid IL or missing references)
			//IL_087e: Unknown result type (might be due to invalid IL or missing references)
			//IL_08df: Unknown result type (might be due to invalid IL or missing references)
			//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_09af: Unknown result type (might be due to invalid IL or missing references)
			//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected I4, but got Unknown
			//IL_048d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0492: Unknown result type (might be due to invalid IL or missing references)
			//IL_0496: Unknown result type (might be due to invalid IL or missing references)
			//IL_049b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0943: Unknown result type (might be due to invalid IL or missing references)
			//IL_0970: Unknown result type (might be due to invalid IL or missing references)
			//IL_0975: Unknown result type (might be due to invalid IL or missing references)
			//IL_0979: Unknown result type (might be due to invalid IL or missing references)
			//IL_097e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0605: Unknown result type (might be due to invalid IL or missing references)
			//IL_060a: Unknown result type (might be due to invalid IL or missing references)
			//IL_060e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0613: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_054e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0553: Unknown result type (might be due to invalid IL or missing references)
			//IL_0557: Unknown result type (might be due to invalid IL or missing references)
			//IL_055c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0773: Unknown result type (might be due to invalid IL or missing references)
			//IL_0778: Unknown result type (might be due to invalid IL or missing references)
			//IL_077c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0781: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a25: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			//IL_03df: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0994: Unknown result type (might be due to invalid IL or missing references)
			//IL_0996: Unknown result type (might be due to invalid IL or missing references)
			//IL_0628: Unknown result type (might be due to invalid IL or missing references)
			//IL_062a: Unknown result type (might be due to invalid IL or missing references)
			//IL_06df: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0571: Unknown result type (might be due to invalid IL or missing references)
			//IL_0573: Unknown result type (might be due to invalid IL or missing references)
			//IL_0797: Unknown result type (might be due to invalid IL or missing references)
			//IL_0799: Unknown result type (might be due to invalid IL or missing references)
			//IL_0832: Unknown result type (might be due to invalid IL or missing references)
			//IL_0837: Unknown result type (might be due to invalid IL or missing references)
			//IL_083b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0840: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0856: Unknown result type (might be due to invalid IL or missing references)
			//IL_0858: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportTransitionHelper teleportTransitionHelper = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				UniTask val3;
				ITeleportTransitionType val4;
				switch (num)
				{
				default:
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("ConfigId", teleportTransitionHelper.TeleportContext.TransitionConfigId);
					buffer[1] = ("Type", option.Type);
					instance.Info((ELogModule)200, (ELogAuthor)80, "传送: 等待过渡效果(配置) 开始执行", (ReadOnlySpan<(string, object)>)buffer);
					ETeleportTransitionType type = option.Type;
					switch ((int)type)
					{
					case 0:
						break;
					case 2:
						goto IL_023d;
					case 1:
						goto IL_0379;
					case 3:
						goto IL_039e;
					case 4:
						goto IL_045c;
					case 8:
						goto IL_0529;
					case 6:
						goto IL_05d4;
					case 7:
						goto IL_068b;
					case 9:
						goto IL_0742;
					case 10:
						goto IL_07fa;
					default:
						goto IL_0927;
					}
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡: 播放MP4", default(ReadOnlySpan<(string, object)>));
					if (teleportTransitionHelper.TeleportContext.CgTeleportCompleted != null)
					{
						val2 = teleportTransitionHelper.TeleportContext.CgTeleportCompleted.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitTransitionByConfig_003Ed__6>(ref val2, ref this);
							return;
						}
						goto IL_0193;
					}
					goto IL_019b;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0193;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0206;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02cf;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0342;
				case 4:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0430;
				case 5:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04e7;
				case 6:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05a8;
				case 7:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_065f;
				case 8:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0716;
				case 9:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_07ce;
				case 10:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_088d;
				case 11:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_08fb;
				case 12:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_09cb;
					}
					IL_0927:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "等待传送过渡: 未知类型, 走默认路径", new ReadOnlySpan<(string, object)>(("Type", (object)option.Type)));
					val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.Teleport);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 12);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransitionByConfig_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_09cb;
					IL_0379:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡完成: PlayEffect", default(ReadOnlySpan<(string, object)>));
					break;
					IL_09cb:
					val.GetResult();
					break;
					IL_07fa:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)75, "等待传送过渡: 播放剧情", default(ReadOnlySpan<(string, object)>));
					if (teleportTransitionHelper.TeleportContext.CgTeleportCompleted != null)
					{
						val2 = teleportTransitionHelper.TeleportContext.CgTeleportCompleted.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 10);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitTransitionByConfig_003Ed__6>(ref val2, ref this);
							return;
						}
						goto IL_088d;
					}
					goto IL_0895;
					IL_023d:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡: 黑幕白字", default(ReadOnlySpan<(string, object)>));
					if (teleportTransitionHelper.TeleportContext.CgTeleportCompleted != null)
					{
						val2 = teleportTransitionHelper.TeleportContext.CgTeleportCompleted.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitTransitionByConfig_003Ed__6>(ref val2, ref this);
							return;
						}
						goto IL_02cf;
					}
					goto IL_02d7;
					IL_0437:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)51, "等待传送过渡完成: Seamless", default(ReadOnlySpan<(string, object)>));
					break;
					IL_088d:
					val2.GetResult();
					goto IL_0895;
					IL_0895:
					val4 = option;
					val3 = WaitPlayFlowFadeOutByConfig((ITeleportTransitionWithPlayFlow)(object)((val4 is ITeleportTransitionWithPlayFlow) ? val4 : null));
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 11);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransitionByConfig_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_08fb;
					IL_019b:
					val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.LoadingTeleport);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransitionByConfig_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0206;
					IL_08fb:
					val.GetResult();
					Log.Instance.Info((ELogModule)201, (ELogAuthor)75, "等待传送过渡完成: 播放剧情", default(ReadOnlySpan<(string, object)>));
					break;
					IL_0742:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)44, "等待传送过渡: SpecialCustomLoading", default(ReadOnlySpan<(string, object)>));
					val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.Teleport);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 9);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransitionByConfig_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_07ce;
					IL_0193:
					val2.GetResult();
					goto IL_019b;
					IL_07ce:
					val.GetResult();
					Log.Instance.Info((ELogModule)201, (ELogAuthor)44, "等待传送过渡完成: SpecialCustomLoading", default(ReadOnlySpan<(string, object)>));
					break;
					IL_068b:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "等待传送过渡: CustomLoading", default(ReadOnlySpan<(string, object)>));
					val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.Teleport);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 8);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransitionByConfig_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0716;
					IL_02cf:
					val2.GetResult();
					goto IL_02d7;
					IL_0716:
					val.GetResult();
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "等待传送过渡完成: CustomLoading", default(ReadOnlySpan<(string, object)>));
					break;
					IL_05d4:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "等待传送过渡: CharacterDisplay", default(ReadOnlySpan<(string, object)>));
					val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.Teleport);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransitionByConfig_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_065f;
					IL_02d7:
					val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.LoadingTeleport);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransitionByConfig_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0342;
					IL_065f:
					val.GetResult();
					Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "等待传送过渡完成: CharacterDisplay", default(ReadOnlySpan<(string, object)>));
					break;
					IL_0529:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)88, "等待传送过渡: 特殊过渡效果", default(ReadOnlySpan<(string, object)>));
					val3 = SpecialTransitionController.Instance.CloseSpecialTransitionLoading();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransitionByConfig_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_05a8;
					IL_0206:
					val.GetResult();
					GameModeModel.Instance.PlayTravelMp4 = false;
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡完成: 播放MP4", default(ReadOnlySpan<(string, object)>));
					break;
					IL_05a8:
					val.GetResult();
					Log.Instance.Info((ELogModule)201, (ELogAuthor)88, "等待传送过渡完成: 特殊过渡效果", default(ReadOnlySpan<(string, object)>));
					break;
					IL_045c:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡: 纯黑幕", default(ReadOnlySpan<(string, object)>));
					val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.LoadingTeleport);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransitionByConfig_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_04e7;
					IL_0342:
					val.GetResult();
					GameModeModel.Instance.UseShowCenterText = false;
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡完成: 黑幕白字", default(ReadOnlySpan<(string, object)>));
					break;
					IL_04e7:
					val.GetResult();
					GameModeModel.Instance.UseAsBlackScreen = false;
					GameModeModel.Instance.BlackScreenColor = (EFadeInScreenShowType)1;
					Log.Instance.Info((ELogModule)201, (ELogAuthor)46, "等待传送过渡完成: 纯黑幕", default(ReadOnlySpan<(string, object)>));
					break;
					IL_039e:
					Log.Instance.Info((ELogModule)201, (ELogAuthor)51, "等待传送过渡: Seamless", default(ReadOnlySpan<(string, object)>));
					if (teleportTransitionHelper.TeleportContext.TeleportSeamlessHelper != null)
					{
						val3 = teleportTransitionHelper.TeleportContext.TeleportSeamlessHelper.SeamlessTeleportEnd();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTransitionByConfig_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_0430;
					}
					goto IL_0437;
					IL_0430:
					val.GetResult();
					goto IL_0437;
				}
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("ConfigId", teleportTransitionHelper.TeleportContext.TransitionConfigId);
				buffer2[1] = ("Type", option.Type);
				instance2.Info((ELogModule)200, (ELogAuthor)80, "传送: 等待过渡效果(配置) 执行完成", (ReadOnlySpan<(string, object)>)buffer2);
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

	public TeleportTransitionHelper(TeleportContext context)
		: base(context)
	{
	}

	[AsyncStateMachine(typeof(_003CPlayTeleportTransition_003Ed__1))]
	public UniTask<bool> PlayTeleportTransition()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTeleportTransition_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTeleportTransition_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitTeleportTransition_003Ed__2))]
	public UniTask<bool> WaitTeleportTransition()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitTeleportTransition_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitTeleportTransition_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransition_003Ed__3))]
	private UniTask PlayTransition()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransition_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransition_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitTransition_003Ed__4))]
	private UniTask WaitTransition(TransitionOptionPb? option)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitTransition_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.option = option;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitTransition_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionByConfig_003Ed__5))]
	private UniTask PlayTransitionByConfig(ITeleportTransitionType option)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionByConfig_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.option = option;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionByConfig_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitTransitionByConfig_003Ed__6))]
	private UniTask WaitTransitionByConfig(ITeleportTransitionType option)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitTransitionByConfig_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.option = option;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitTransitionByConfig_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionMp4ByConfig_003Ed__7))]
	private UniTask PlayTransitionMp4ByConfig(ITeleportTransitionWithMp4 mp4Option)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionMp4ByConfig_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mp4Option = mp4Option;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionMp4ByConfig_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionCenterTextByConfig_003Ed__8))]
	private static UniTask PlayTransitionCenterTextByConfig(ITeleportTransitionWithCenterText option, bool? needGuarantee = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionCenterTextByConfig_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.option = option;
		obj.needGuarantee = needGuarantee;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionCenterTextByConfig_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void PlayTransitionEffectByConfig(ITeleportTransitionWithEffect option)
	{
		Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送过渡: PlayEffect开始", new ReadOnlySpan<(string, object)>(("EffectDaPath", (object)option.EffectDaPath)));
		if (option.EffectDaPath != "")
		{
			ScreenEffectModel.Instance?.PlayScreenEffect(option.EffectDaPath, "Teleport");
		}
		Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送过渡: PlayEffect完成", default(ReadOnlySpan<(string, object)>));
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionFadeInScreenByConfig_003Ed__10))]
	private static UniTask PlayTransitionFadeInScreenByConfig(ITeleportTransitionWithFadeInScreen option)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionFadeInScreenByConfig_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.option = option;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionFadeInScreenByConfig_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionSpecialByConfig_003Ed__11))]
	private static UniTask PlayTransitionSpecialByConfig(ITeleportTransitionWithCustomScreen option)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionSpecialByConfig_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.option = option;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionSpecialByConfig_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionSpecialCustomLoadingByConfig_003Ed__12))]
	private static UniTask PlayTransitionSpecialCustomLoadingByConfig(ITeleportTransitionWithSpecialCustomLoading option)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionSpecialCustomLoadingByConfig_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.option = option;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionSpecialCustomLoadingByConfig_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionWithPlayFlowByConfig_003Ed__13))]
	private static UniTask PlayTransitionWithPlayFlowByConfig(ITeleportTransitionWithPlayFlow option, Action onFlowEnd)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionWithPlayFlowByConfig_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.option = option;
		obj.onFlowEnd = onFlowEnd;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionWithPlayFlowByConfig_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitPlayFlowFadeOutByConfig_003Ed__14))]
	private static UniTask WaitPlayFlowFadeOutByConfig(ITeleportTransitionWithPlayFlow option)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitPlayFlowFadeOutByConfig_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.option = option;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitPlayFlowFadeOutByConfig_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionFallback_003Ed__15))]
	private UniTask PlayTransitionFallback()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionFallback_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionFallback_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionMp4_003Ed__16))]
	private UniTask PlayTransitionMp4(TransitionMp4Pb protoTransitionMp4)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionMp4_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.protoTransitionMp4 = protoTransitionMp4;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionMp4_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionCenterText_003Ed__17))]
	public static UniTask PlayTransitionCenterText(TransitionFlowPb? transitionFlow, bool? needGuarantee = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionCenterText_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.transitionFlow = transitionFlow;
		obj.needGuarantee = needGuarantee;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionCenterText_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void PlayTransitionEffect(TransitionMp4Pb protoTransitionMp4)
	{
		Log.Instance.Info((ELogModule)201, (ELogAuthor)101, "传送过渡: PlayEffect 开始执行 PlayTransitionEffect", default(ReadOnlySpan<(string, object)>));
		try
		{
			PlayTransitionEffectWithoutLog(protoTransitionMp4);
			Log.Instance.Info((ELogModule)201, (ELogAuthor)101, "传送过渡: PlayEffect 执行完成 PlayTransitionEffect", default(ReadOnlySpan<(string, object)>));
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)201, (ELogAuthor)101, "传送过渡: PlayEffect 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
			throw;
		}
		static void PlayTransitionEffectWithoutLog(TransitionMp4Pb val)
		{
			if (val.ResourePath != "")
			{
				ScreenEffectModel.Instance?.PlayScreenEffectForce(val.ResourePath, "Teleport");
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionFadeInScreen_003Ed__19))]
	private static UniTask PlayTransitionFadeInScreen(int? fadeInScreenShowType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionFadeInScreen_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.fadeInScreenShowType = fadeInScreenShowType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionFadeInScreen_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionCharacterDisplay_003Ed__20))]
	private static UniTask PlayTransitionCharacterDisplay(int? styleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionCharacterDisplay_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.styleId = styleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionCharacterDisplay_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionCustomLoading_003Ed__21))]
	private static UniTask PlayTransitionCustomLoading(int? configId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionCustomLoading_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.configId = configId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionCustomLoading_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionSpecialCustomLoading_003Ed__22))]
	private static UniTask PlayTransitionSpecialCustomLoading(TransitionWithSpecialCustomLoadingPb protoTransition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionSpecialCustomLoading_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.protoTransition = protoTransition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionSpecialCustomLoading_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionSpecial_003Ed__23))]
	public static UniTask PlayTransitionSpecial(TransitionWithSpineLoadingPb? pb, string? tag = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionSpecial_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.pb = pb;
		obj.tag = tag;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionSpecial_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static TransitionOptionPb ParseTeleportTransitionOptionToPb(ITeleportTransitionType? optionCfg)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected I4, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected Obj, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected Obj, but got Unknown
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Expected Obj, but got Unknown
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Expected Obj, but got Unknown
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Invalid comparison between Unknown and I4
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Expected Obj, but got Unknown
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Invalid comparison between Unknown and I4
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Invalid comparison between Unknown and I4
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Invalid comparison between Unknown and I4
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		TransitionOptionPb val = TransitionOptionPb.Create();
		switch ((optionCfg != null) ? new Nullable(optionCfg.Type) : ((Nullable)null))
		{
		case (ETeleportTransitionType)0L:
		{
			ITeleportTransitionWithMp4 val7 = (ITeleportTransitionWithMp4)optionCfg;
			val.TransitionType = (TransitionType)2;
			val.TransitionMp4.ResourePath = val7.Mp4Path;
			val.TransitionMp4.ReplayWhenReLogin = val7.ReplayWhenReLogin == true;
			val.TransitionMp4.IsFadeInScreenAfterTeleport = val7.IsFadeInScreenAfterTeleport == true;
			if (val7.BackgroundColor != null)
			{
				val.TransitionMp4.Mp4BackgroundColor = Mp4BackgroundColorPb.Create();
				EMp4BackgroundColor fadeIn = val7.BackgroundColor.FadeIn;
				if ((int)fadeIn != 0)
				{
					if ((int)fadeIn == 1)
					{
						val.TransitionMp4.Mp4BackgroundColor.FadeIn = (Mp4BackgroundColor)1;
					}
					else
					{
						Log.Instance.Error((ELogModule)201, (ELogAuthor)88, "传送过渡: 未处理的Mp4背景色枚举值", new ReadOnlySpan<(string, object)>(("color", (object)EMp4BackgroundColorExtensions.ToEnumString(val7.BackgroundColor.FadeIn))));
						val.TransitionMp4.Mp4BackgroundColor.FadeIn = (Mp4BackgroundColor)0;
					}
				}
				else
				{
					val.TransitionMp4.Mp4BackgroundColor.FadeIn = (Mp4BackgroundColor)0;
				}
				fadeIn = val7.BackgroundColor.FadeOut;
				if ((int)fadeIn != 0)
				{
					if ((int)fadeIn == 1)
					{
						val.TransitionMp4.Mp4BackgroundColor.FadeOut = (Mp4BackgroundColor)1;
					}
					else
					{
						Log.Instance.Error((ELogModule)201, (ELogAuthor)88, "传送过渡: 未处理的Mp4背景色枚举值", new ReadOnlySpan<(string, object)>(("color", (object)EMp4BackgroundColorExtensions.ToEnumString(val7.BackgroundColor.FadeOut))));
						val.TransitionMp4.Mp4BackgroundColor.FadeOut = (Mp4BackgroundColor)0;
					}
				}
				else
				{
					val.TransitionMp4.Mp4BackgroundColor.FadeOut = (Mp4BackgroundColor)0;
				}
			}
			if (!val7.AfterTeleportScreenColor.HasValue)
			{
				break;
			}
			EAfterTeleportScreenColor value = val7.AfterTeleportScreenColor.Value;
			if ((int)value != 0)
			{
				if ((int)value == 1)
				{
					val.TransitionMp4.AfterTeleportScreenColor = (AfterTeleportScreenColor)1;
					break;
				}
				Log.Instance.Error((ELogModule)201, (ELogAuthor)88, "传送过渡: 未处理的传送后屏幕色枚举值", new ReadOnlySpan<(string, object)>(("color", (object)EAfterTeleportScreenColorExtensions.ToEnumString(value))));
				val.TransitionMp4.AfterTeleportScreenColor = (AfterTeleportScreenColor)0;
			}
			else
			{
				val.TransitionMp4.AfterTeleportScreenColor = (AfterTeleportScreenColor)0;
			}
			break;
		}
		case (ETeleportTransitionType)1L:
		{
			ITeleportTransitionWithEffect val8 = (ITeleportTransitionWithEffect)optionCfg;
			val.TransitionType = (TransitionType)1;
			val.TransitionMp4.ResourePath = val8.EffectDaPath;
			break;
		}
		case (ETeleportTransitionType)2L:
		{
			ITeleportTransitionWithCenterText val6 = (ITeleportTransitionWithCenterText)optionCfg;
			val.TransitionType = (TransitionType)3;
			val.TransitionFlow = TransitionFlowPb.Create();
			val.TransitionFlow.FlowId = val6.CenterTextFlow.FlowId;
			val.TransitionFlow.FlowListName = val6.CenterTextFlow.FlowListName;
			val.TransitionFlow.StateId = val6.CenterTextFlow.StateId;
			break;
		}
		case (ETeleportTransitionType)3L:
		{
			ITeleportTransitionInSeamlessType val3 = (ITeleportTransitionInSeamlessType)optionCfg;
			val.TransitionType = (TransitionType)5;
			val.TransitionInSeamless = TransitionInSeamlessPb.Create();
			val.TransitionInSeamless.IsTeleportInPlace = val3.IsTeleportInPlace == true;
			if (val3.TransitionWeatherDaPath != null)
			{
				val.TransitionInSeamless.TransitionWeatherDaPath = val3.TransitionWeatherDaPath;
			}
			val.TransitionInSeamless.EffectDaPath = val3.EffectDaPath;
			val.TransitionInSeamless.LeastTime = val3.LeastTime;
			val.TransitionInSeamless.EffectExpandTime = val3.EffectExpandTime;
			val.TransitionInSeamless.EffectCollapseTime = val3.EffectCollapseTime;
			if (val3.SceneEffectDaPath != null)
			{
				val.TransitionInSeamless.SceneEffectDaPath = val3.SceneEffectDaPath;
			}
			val.TransitionInSeamless.IsTeleportInPlace = val3.IsTeleportInPlace == true;
			if (val3.IsNormalStreamingLoad.HasValue)
			{
				val.TransitionInSeamless.NormalStreamingLoad = val3.IsNormalStreamingLoad == true;
			}
			if (val3.SeamlessTeleportFinishConfig != null)
			{
				SeamlessTeleportFinishConfigPb val4 = SeamlessTeleportFinishConfigPb.Create();
				val4.IsNotStopScreenEffect = val3.SeamlessTeleportFinishConfig.IsNotStopScreenEffect == true;
				val4.EffectExtraState = val3.SeamlessTeleportFinishConfig.EffectExtraState.GetValueOrDefault();
				val.TransitionInSeamless.SeamlessTeleportFinishConfig = val4;
			}
			val.TransitionInSeamless.HasFloorSettings = val3.FloorSettings != null;
			if (val3.FloorSettings != null)
			{
				FloorSettingsPb val5 = FloorSettingsPb.Create();
				val5.MaterialPath = val3.FloorSettings.MaterialPath;
				val5.MeshPath = val3.FloorSettings.MeshPath;
				val5.ScaleX = val3.FloorSettings.Scale.X ?? 1f;
				val5.ScaleY = val3.FloorSettings.Scale.Y ?? 1f;
				val5.ShowTime = val3.FloorSettings.ShowTime;
				val5.DisappearTime = val3.FloorSettings.DisappearTime;
				val.TransitionInSeamless.FloorSettings = val5;
			}
			if (val3.KeepMovementStates == null || val3.KeepMovementStates.Count <= 0)
			{
				break;
			}
			foreach (EKeepMovementState keepMovementState in val3.KeepMovementStates)
			{
				if ((int)keepMovementState == 0)
				{
					val.TransitionInSeamless.KeepStates.Add((KeepMovementState)1);
				}
			}
			break;
		}
		case (ETeleportTransitionType)4L:
		{
			ITeleportTransitionWithFadeInScreen val2 = (ITeleportTransitionWithFadeInScreen)optionCfg;
			val.TransitionType = (TransitionType)4;
			val.FadeInScreenShowType = (((int)val2.ScreenType.GetValueOrDefault() == 1) ? 1 : 0);
			break;
		}
		case (ETeleportTransitionType)8L:
			CreateSpecialTransitionPb(val, (ITeleportTransitionWithCustomScreen)optionCfg);
			break;
		case (ETeleportTransitionType)9L:
			CreateSpecialCustomLoadingTransitionPb(val, (ITeleportTransitionWithSpecialCustomLoading)optionCfg);
			break;
		default:
			val.TransitionType = (TransitionType)0;
			break;
		}
		return val;
	}

	private static void CreateSpecialTransitionPb(TransitionOptionPb transitionOption, ITeleportTransitionWithCustomScreen optionCfg)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		transitionOption.TransitionType = (TransitionType)8;
		transitionOption.TransitionWithSpineLoadingPb = TransitionWithSpineLoadingPb.Create();
		transitionOption.TransitionWithSpineLoadingPb.ICustomScreenTypeBasePb = ICustomScreenTypeBasePb.Create();
		if ((int)optionCfg.ScreenType.Type == 0)
		{
			ICustomScreenSpinePb val = (transitionOption.TransitionWithSpineLoadingPb.ICustomScreenTypeBasePb.ICustomScreenSpinePb = ICustomScreenSpinePb.Create());
			val.SpineId = ((ICustomScreenSpine)optionCfg.ScreenType).SpineId;
		}
		else if ((int)optionCfg.ScreenType.Type == 1)
		{
			ICustomScreenBackgroundImagePb val3 = (transitionOption.TransitionWithSpineLoadingPb.ICustomScreenTypeBasePb.ICustomScreenBackgroundImagePb = ICustomScreenBackgroundImagePb.Create());
			val3.BackgroundImagePath = ((ICustomScreenBackgroundImage)optionCfg.ScreenType).BackgroundImagePath;
		}
		if (optionCfg.FadeInEffect != null)
		{
			transitionOption.TransitionWithSpineLoadingPb.FadeBackgroundFadeInEffectPb = FadeBackgroundFadeInEffectPb.Create();
		}
		if (optionCfg.FadeOutEffect != null)
		{
			transitionOption.TransitionWithSpineLoadingPb.FadeBackgroundFadeOutEffectPb = FadeBackgroundFadeOutEffectPb.Create();
		}
		if (optionCfg.KeepTime.HasValue)
		{
			transitionOption.TransitionWithSpineLoadingPb.KeepTime = optionCfg.KeepTime.Value;
		}
		if (optionCfg.CustomShowUi != null)
		{
			transitionOption.TransitionWithSpineLoadingPb.ICustomShowUiPb = ICustomShowUiPb.Create();
		}
		if (optionCfg.StartAkEvent != null)
		{
			transitionOption.TransitionWithSpineLoadingPb.StartAkEvent = optionCfg.StartAkEvent;
		}
	}

	private static void CreateSpecialCustomLoadingTransitionPb(TransitionOptionPb transitionOption, ITeleportTransitionWithSpecialCustomLoading optionCfg)
	{
		transitionOption.TransitionType = (TransitionType)9;
		transitionOption.TransitionWithSpecialCustomLoadingPb = TransitionWithSpecialCustomLoadingPb.Create();
		IHonamiStoryCustomLoading loadingType = optionCfg.LoadingType;
		if (loadingType != null)
		{
			transitionOption.TransitionWithSpecialCustomLoadingPb.HonamiStoryCustomLoadingPb = HonamiStoryCustomLoadingPb.Create();
			transitionOption.TransitionWithSpecialCustomLoadingPb.HonamiStoryCustomLoadingPb.LoadingId = loadingType.LoadingId;
		}
	}

	[AsyncStateMachine(typeof(_003CPlayTransitionWithPlayFlow_003Ed__27))]
	public static UniTask PlayTransitionWithPlayFlow(TransitionPlayFlowPb? playFlowPb, Action onFlowEnd)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTransitionWithPlayFlow_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.playFlowPb = playFlowPb;
		obj.onFlowEnd = onFlowEnd;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTransitionWithPlayFlow_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitPlayFlowFadeOut_003Ed__28))]
	public static UniTask WaitPlayFlowFadeOut(TransitionPlayFlowPb? playFlowPb)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitPlayFlowFadeOut_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.playFlowPb = playFlowPb;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitPlayFlowFadeOut_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ELoadingPerform QueryDefaultTeleportMode()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			return ELoadingPerform.CameraFade;
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
		{
			return ELoadingPerform.FadeLoading;
		}
		FVectorDouble actorLocation = Global.BaseCharacter.CharacterActorComponent.ActorLocation;
		FVectorDouble targetPosition = TeleportContext.TargetPosition;
		double num = FVectorDouble.Dist(ref actorLocation, ref targetPosition);
		int? intConfig = ConfigCommonParamById.GetIntConfig("TeleportRatingRange");
		Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "QueryDefaultTeleportMode", new ReadOnlySpan<(string, object)>(("threshold", (object)intConfig)));
		if (num < (double)intConfig.Value)
		{
			return ELoadingPerform.CameraFade;
		}
		return ELoadingPerform.FadeLoading;
	}

	[AsyncStateMachine(typeof(_003C_003CPlayTransitionFallback_003Eg__PlayTransitionFallbackWithoutLog_007C15_0_003Ed))]
	[CompilerGenerated]
	private UniTask _003CPlayTransitionFallback_003Eg__PlayTransitionFallbackWithoutLog_007C15_0()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CPlayTransitionFallback_003Eg__PlayTransitionFallbackWithoutLog_007C15_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CPlayTransitionFallback_003Eg__PlayTransitionFallbackWithoutLog_007C15_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CPlayTransitionMp4_003Eg__PlayTransitionMp4WithoutLog_007C16_0_003Ed))]
	[CompilerGenerated]
	private UniTask _003CPlayTransitionMp4_003Eg__PlayTransitionMp4WithoutLog_007C16_0(TransitionMp4Pb protoTransitionMp4)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CPlayTransitionMp4_003Eg__PlayTransitionMp4WithoutLog_007C16_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.protoTransitionMp4 = protoTransitionMp4;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CPlayTransitionMp4_003Eg__PlayTransitionMp4WithoutLog_007C16_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CPlayTransitionCenterText_003Eg__PlayTransitionCenterTextWithoutLog_007C17_0_003Ed))]
	[CompilerGenerated]
	internal static UniTask _003CPlayTransitionCenterText_003Eg__PlayTransitionCenterTextWithoutLog_007C17_0(TransitionFlowPb? transitionFlow, bool? needGuarantee = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CPlayTransitionCenterText_003Eg__PlayTransitionCenterTextWithoutLog_007C17_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.transitionFlow = transitionFlow;
		obj.needGuarantee = needGuarantee;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CPlayTransitionCenterText_003Eg__PlayTransitionCenterTextWithoutLog_007C17_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CPlayTransitionFadeInScreen_003Eg__PlayTransitionFadeInScreenWithoutLog_007C19_0_003Ed))]
	[CompilerGenerated]
	internal static UniTask _003CPlayTransitionFadeInScreen_003Eg__PlayTransitionFadeInScreenWithoutLog_007C19_0(int? fadeInScreenShowType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CPlayTransitionFadeInScreen_003Eg__PlayTransitionFadeInScreenWithoutLog_007C19_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.fadeInScreenShowType = fadeInScreenShowType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CPlayTransitionFadeInScreen_003Eg__PlayTransitionFadeInScreenWithoutLog_007C19_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CPlayTransitionCharacterDisplay_003Eg__PlayTransitionCharacterDisplayWithoutLog_007C20_0_003Ed))]
	[CompilerGenerated]
	internal static UniTask _003CPlayTransitionCharacterDisplay_003Eg__PlayTransitionCharacterDisplayWithoutLog_007C20_0(int? styleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CPlayTransitionCharacterDisplay_003Eg__PlayTransitionCharacterDisplayWithoutLog_007C20_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.styleId = styleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CPlayTransitionCharacterDisplay_003Eg__PlayTransitionCharacterDisplayWithoutLog_007C20_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CPlayTransitionCustomLoading_003Eg__PlayTransitionCustomLoadingWithoutLog_007C21_0_003Ed))]
	[CompilerGenerated]
	internal static UniTask _003CPlayTransitionCustomLoading_003Eg__PlayTransitionCustomLoadingWithoutLog_007C21_0(int? configId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CPlayTransitionCustomLoading_003Eg__PlayTransitionCustomLoadingWithoutLog_007C21_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.configId = configId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CPlayTransitionCustomLoading_003Eg__PlayTransitionCustomLoadingWithoutLog_007C21_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CPlayTransitionSpecialCustomLoading_003Eg__PlayTransitionSpecialCustomLoadingWithoutLog_007C22_0_003Ed))]
	[CompilerGenerated]
	internal static UniTask _003CPlayTransitionSpecialCustomLoading_003Eg__PlayTransitionSpecialCustomLoadingWithoutLog_007C22_0(TransitionWithSpecialCustomLoadingPb protoTransition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CPlayTransitionSpecialCustomLoading_003Eg__PlayTransitionSpecialCustomLoadingWithoutLog_007C22_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.protoTransition = protoTransition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CPlayTransitionSpecialCustomLoading_003Eg__PlayTransitionSpecialCustomLoadingWithoutLog_007C22_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CPlayTransitionSpecial_003Eg__PlayTransitionSpecialWithoutLog_007C23_0_003Ed))]
	[CompilerGenerated]
	internal static UniTask _003CPlayTransitionSpecial_003Eg__PlayTransitionSpecialWithoutLog_007C23_0(TransitionWithSpineLoadingPb? pb, string? tag = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CPlayTransitionSpecial_003Eg__PlayTransitionSpecialWithoutLog_007C23_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.pb = pb;
		obj.tag = tag;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CPlayTransitionSpecial_003Eg__PlayTransitionSpecialWithoutLog_007C23_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CPlayTransitionWithPlayFlow_003Eg__PlayTransitionWithPlayFlowWithoutLog_007C27_0_003Ed))]
	[CompilerGenerated]
	internal static UniTask _003CPlayTransitionWithPlayFlow_003Eg__PlayTransitionWithPlayFlowWithoutLog_007C27_0(TransitionPlayFlowPb? playFlowPb, Action onFlowEnd)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CPlayTransitionWithPlayFlow_003Eg__PlayTransitionWithPlayFlowWithoutLog_007C27_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.playFlowPb = playFlowPb;
		obj.onFlowEnd = onFlowEnd;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CPlayTransitionWithPlayFlow_003Eg__PlayTransitionWithPlayFlowWithoutLog_007C27_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
