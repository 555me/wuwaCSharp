using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.LevelLoading;

[Controller(0)]
[TickController(0)]
public class LevelLoadingController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseLoadingImp_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ELoadingReason reason;

		public LevelLoadingController _003C_003E4__this;

		public float duration;

		public string context;

		private LevelLoadingModel _003ClevelLoadingModel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelLoadingController levelLoadingController = _003C_003E4__this;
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
				_003ClevelLoadingModel_003E5__2 = LevelLoadingModel.Instance;
				ELoadingPerform? performByReason = _003ClevelLoadingModel_003E5__2.GetPerformByReason(reason);
				_003ClevelLoadingModel_003E5__2.RemoveLoadingReason(reason);
				if (performByReason == ELoadingPerform.CameraFade && !levelLoadingController.MuteRequests.Remove(reason))
				{
					Log.Instance.Warn((ELogModule)127, (ELogAuthor)7, "LevelLoading:关闭CameraFade时缺少静音请求记录", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
				}
				if (!_003ClevelLoadingModel_003E5__2.CheckLoadingPerformExist(performByReason))
				{
					Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:关闭流程开始", default(ReadOnlySpan<(string, object)>));
					UniTask val2 = levelLoadingController.CloseViewInternal(performByReason, duration, context);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseLoadingImp_003Ed__43>(ref val, ref this);
						return;
					}
					goto IL_0126;
				}
				goto end_IL_000e;
				IL_0126:
				val.GetResult();
				if (_003ClevelLoadingModel_003E5__2.CheckLoadingPerformsEmpty())
				{
					_003ClevelLoadingModel_003E5__2.SetLoadingState(value: false);
					if (levelLoadingController.IsLockUiTimeDilation)
					{
						levelLoadingController.IsLockUiTimeDilation = false;
						EventSystem.Instance.Emit(EEventName.RogueLevelLoadingUnlockTimeDilation);
					}
					GameAudioController.Instance.UpdateLoadingType(null);
				}
				Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:关闭流程结束", default(ReadOnlySpan<(string, object)>));
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClevelLoadingModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClevelLoadingModel_003E5__2 = null;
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
	private struct _003CCloseViewInternal_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelLoadingController _003C_003E4__this;

		public ELoadingPerform? perform;

		public float duration;

		public string context;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelLoadingController levelLoadingController = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (levelLoadingController.CheckIsOpen(perform))
					{
						if (!perform.HasValue)
						{
							break;
						}
						switch (perform.GetValueOrDefault())
						{
						case ELoadingPerform.Loading:
							break;
						case ELoadingPerform.FadeLoading:
							goto IL_011d;
						case ELoadingPerform.CameraFade:
							goto IL_01bc;
						case ELoadingPerform.VideoCenter:
							goto IL_0272;
						case ELoadingPerform.CG:
							Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:关闭CG(开始)", default(ReadOnlySpan<(string, object)>));
							Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:关闭CG(完成)", default(ReadOnlySpan<(string, object)>));
							goto end_IL_000f;
						case ELoadingPerform.SpecialTransition:
							goto IL_034e;
						default:
							goto end_IL_000f;
						}
						Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:关闭Loading界面(开始)", default(ReadOnlySpan<(string, object)>));
						val2 = levelLoadingController.PostPerformLoadingMode();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewInternal_003Ed__44>(ref val, ref this);
							return;
						}
						goto IL_00f5;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f5;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0194;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0239;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02e9;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03c2;
					}
					IL_00f5:
					val.GetResult();
					Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:关闭Loading界面(完成)", default(ReadOnlySpan<(string, object)>));
					break;
					IL_0239:
					val.GetResult();
					levelLoadingController.FinishFadeMute();
					QuestNewController.Instance.RequestSetFocusModeDeterCondition(deterCond: true);
					Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:相机淡出(完成)", default(ReadOnlySpan<(string, object)>));
					break;
					IL_034e:
					Log.Instance.Info((ELogModule)127, (ELogAuthor)88, "LevelLoading:关闭SpecialTransition(开始)", default(ReadOnlySpan<(string, object)>));
					val2 = levelLoadingController.PostPerformSpecialTransitionMode();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewInternal_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_03c2;
					IL_0194:
					val.GetResult();
					Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:关闭黑幕Loading(完成)", default(ReadOnlySpan<(string, object)>));
					break;
					IL_03c2:
					val.GetResult();
					Log.Instance.Info((ELogModule)127, (ELogAuthor)88, "LevelLoading:关闭SpecialTransition(完成)", default(ReadOnlySpan<(string, object)>));
					break;
					IL_0272:
					Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:关闭黑底白字Loading(开始)", default(ReadOnlySpan<(string, object)>));
					val2 = levelLoadingController.PostPerformVideoCenterLoadingMode();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewInternal_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_02e9;
					IL_011d:
					Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:关闭黑幕Loading(开始)", default(ReadOnlySpan<(string, object)>));
					val2 = levelLoadingController.PostPerformFadeLoadingMode();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewInternal_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_0194;
					IL_02e9:
					val.GetResult();
					Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:关闭黑底白字Loading(完成)", default(ReadOnlySpan<(string, object)>));
					break;
					IL_01bc:
					Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:相机淡出(开始)", default(ReadOnlySpan<(string, object)>));
					val2 = levelLoadingController.PostPerformCameraFadeMode(duration);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewInternal_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_0239;
					end_IL_000f:
					break;
				}
				levelLoadingController.PushBlackScreenStateAndReasonToServer(isOpen: false, context);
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
	private struct _003COpenLoadingImp_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ELoadingReason reason;

		public ELoadingPerform perform;

		public LevelLoadingController _003C_003E4__this;

		public object[] parameters;

		public string context;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_045a: Unknown result type (might be due to invalid IL or missing references)
			//IL_045f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0467: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0577: Unknown result type (might be due to invalid IL or missing references)
			//IL_057c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0584: Unknown result type (might be due to invalid IL or missing references)
			//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_071a: Unknown result type (might be due to invalid IL or missing references)
			//IL_071f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0727: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0539: Unknown result type (might be due to invalid IL or missing references)
			//IL_053e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0542: Unknown result type (might be due to invalid IL or missing references)
			//IL_0547: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_055c: Unknown result type (might be due to invalid IL or missing references)
			//IL_055e: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0643: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0701: Unknown result type (might be due to invalid IL or missing references)
			//IL_041c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0421: Unknown result type (might be due to invalid IL or missing references)
			//IL_0425: Unknown result type (might be due to invalid IL or missing references)
			//IL_042a: Unknown result type (might be due to invalid IL or missing references)
			//IL_043f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0441: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelLoadingController levelLoadingController = _003C_003E4__this;
			bool result;
			try
			{
				UniTask val2;
				Awaiter val;
				float? duration;
				string textKey;
				switch (num)
				{
				default:
				{
					LevelLoadingModel instance = LevelLoadingModel.Instance;
					ELoadingPerform? performByReason = instance.GetPerformByReason(reason);
					bool requestMute = perform == ELoadingPerform.CameraFade && levelLoadingController.GetMuteRequest(reason, parameters);
					if (!performByReason.HasValue)
					{
						instance.SetLoadingState(value: true);
						instance.AddLoadingReason(reason, perform);
						if (reason == ELoadingReason.RogueSubLevelLoading)
						{
							levelLoadingController.IsLockUiTimeDilation = true;
							EventSystem.Instance.Emit(EEventName.RogueLevelLoadingLockTimeDilation);
						}
						Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:打开流程开始", new ReadOnlySpan<(string, object)>(("perfrom", (object)perform)));
						GameAudioController.Instance.UpdateLoadingType(perform);
						bool flag = levelLoadingController.CheckIsOpen(perform);
						if (perform == ELoadingPerform.CameraFade)
						{
							levelLoadingController.AddMuteRequest(reason, requestMute, !flag);
						}
						if (!flag)
						{
							Log.Instance.Info((ELogModule)127, (ELogAuthor)46, "LevelLoading:打开流程准备开启黑幕", new ReadOnlySpan<(string, object)>(("perfrom", (object)perform)));
							switch (perform)
							{
							case ELoadingPerform.Loading:
								break;
							case ELoadingPerform.FadeLoading:
								goto IL_0261;
							case ELoadingPerform.CameraFade:
								goto IL_02c8;
							case ELoadingPerform.VideoCenter:
								goto IL_048d;
							case ELoadingPerform.CG:
								goto IL_0511;
							case ELoadingPerform.SpecialTransition:
								goto IL_059f;
							default:
								goto end_IL_000f;
							}
							val2 = levelLoadingController.PrePerformLoadingMode();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoadingImp_003Ed__35>(ref val, ref this);
								return;
							}
							goto IL_0255;
						}
						if (perform == ELoadingPerform.CameraFade && parameters.Length > 5 && (bool)parameters[5])
						{
							BlackScreenFadeController.Instance.ChangeColorByForce((EFadeInScreenShowType)parameters[1]);
							break;
						}
						if (perform != ELoadingPerform.SpecialTransition)
						{
							break;
						}
						float? num2 = ((ISpecialTransitionParams)parameters[0])?.FlowParams?.KeepTime;
						if (!num2.HasValue || !(num2 > 0f))
						{
							break;
						}
						val2 = TimerSystem.GameplayTimeInstance.Wait(num2.Value * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoadingImp_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_0736;
					}
					if (performByReason == ELoadingPerform.CameraFade && parameters.Length > 6 && parameters[6] != null)
					{
						levelLoadingController.CheckRepeatedMuteRequest(reason, requestMute);
					}
					if (perform == ELoadingPerform.CameraFade && UKuroStaticLibrary.IsLowMemoryDevice())
					{
						WorldController.Instance.ManuallyGarbageCollection(EGarbageCollectionReason.InPlotTransition);
						Log.Instance.Info((ELogModule)127, (ELogAuthor)7, "LevelLoading:ForceGarbageCollection in LowMemoryDevice", default(ReadOnlySpan<(string, object)>));
						WorldController.Instance.ForceGarbageCollection(bFullPurge: true);
					}
					result = true;
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0255;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02bc;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0476;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0505;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0593;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0607;
				case 6:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0736;
					}
					IL_0261:
					val2 = levelLoadingController.PrePerformFadeLoadingMode();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoadingImp_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_02bc;
					IL_0255:
					val.GetResult();
					break;
					IL_0476:
					val.GetResult();
					QuestNewController.Instance.RequestSetFocusModeDeterCondition(deterCond: false);
					break;
					IL_02c8:
					duration = null;
					if (parameters.Length != 0)
					{
						if (parameters[0] is int num3)
						{
							duration = num3;
						}
						else if (parameters[0] is float value)
						{
							duration = value;
						}
						else if (parameters[0] is double num4)
						{
							duration = (float)num4;
						}
					}
					val2 = levelLoadingController.PrePerformCameraFadeMode(duration, (EFadeInScreenShowType)((parameters.Length <= 1 || parameters[1] == null) ? 1 : ((int)parameters[1])), parameters.Length > 2 && parameters[2] != null && (bool)parameters[2], (parameters.Length > 3 && parameters[3] != null) ? ((bool?)parameters[3]) : ((bool?)null), (parameters.Length > 4 && parameters[4] != null) ? ((int?)parameters[4]) : ((int?)null), parameters.Length > 5 && parameters[5] != null && (bool)parameters[5]);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoadingImp_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_0476;
					IL_02bc:
					val.GetResult();
					break;
					IL_0607:
					val.GetResult();
					break;
					IL_0511:
					val2 = levelLoadingController.PrePerformCgMode((string)parameters[0], (Action)parameters[1], (bool)parameters[2]);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoadingImp_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_0593;
					IL_059f:
					val2 = levelLoadingController.PrePerformSpecialTransitionMode((ISpecialTransitionParams)parameters[0]);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoadingImp_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_0607;
					IL_0593:
					val.GetResult();
					break;
					IL_048d:
					textKey = ((parameters.Length != 0) ? ((string)parameters[0]) : null);
					val2 = levelLoadingController.PrePerformVideoCenterLoadingMode(textKey);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLoadingImp_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_0505;
					IL_0736:
					val.GetResult();
					break;
					IL_0505:
					val.GetResult();
					break;
					end_IL_000f:
					break;
				}
				levelLoadingController.PushBlackScreenStateAndReasonToServer(isOpen: true, context);
				WorldController.Instance.ManuallyGarbageCollection(EGarbageCollectionReason.InPlotTransition);
				if (UKuroStaticLibrary.IsLowMemoryDevice())
				{
					WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
				}
				Log.Instance.Info((ELogModule)127, (ELogAuthor)19, "LevelLoading:打开流程结束", new ReadOnlySpan<(string, object)>(("perfrom", (object)perform)));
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
	private struct _003CPostPerformCameraFadeMode_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelLoadingController _003C_003E4__this;

		public float duration;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelLoadingController levelLoadingController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					levelLoadingController.CameraFade.ExitInterlude(duration, () =>
					{
						tcs.TrySetResult(true);
					});
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPostPerformCameraFadeMode_003Ed__47>(ref val, ref this);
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
	private struct _003CPostPerformFadeLoadingMode_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					LoadingController.Instance.CloseFadeLoadingView((bool _) =>
					{
						tcs.TrySetResult(true);
					});
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPostPerformFadeLoadingMode_003Ed__46>(ref val, ref this);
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
	private struct _003CPostPerformLoadingMode_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = LoadingController.Instance.CloseLoadingView();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPostPerformLoadingMode_003Ed__45>(ref val2, ref this);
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
	private struct _003CPostPerformSpecialTransitionMode_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					LoadingController.Instance.CloseSpecialTransitionView((bool _) =>
					{
						tcs.TrySetResult(true);
					});
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPostPerformSpecialTransitionMode_003Ed__49>(ref val, ref this);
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
	private struct _003CPostPerformVideoCenterLoadingMode_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					LoadingController.Instance.CloseVideoCenterView((bool _) =>
					{
						tcs.TrySetResult(true);
					});
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPostPerformVideoCenterLoadingMode_003Ed__48>(ref val, ref this);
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
	private struct _003CPrePerformCameraFadeMode_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelLoadingController _003C_003E4__this;

		public float? duration;

		public bool needBackToFight;

		public bool? needCheckOpenView;

		public int? treeId;

		public EFadeInScreenShowType screenType;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelLoadingController levelLoadingController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					levelLoadingController.CameraFade.EnterInterlude(duration, needBackToFight, needCheckOpenView, treeId, screenType, () =>
					{
						tcs.TrySetResult(true);
					});
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrePerformCameraFadeMode_003Ed__38>(ref val, ref this);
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
	private struct _003CPrePerformCgMode_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string movieName;

		public Action callback;

		public bool inPlot;

		private UniTaskCompletionSource<bool> _003Ctcs_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0102;
					}
					_003Ctcs_003E5__2 = new UniTaskCompletionSource<bool>();
					UniTask val2 = VideoLauncher.ShowVideoCgAsync(movieName, callback, new ShowVideoCgConfig
					{
						InPlot = inPlot
					});
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrePerformCgMode_003Ed__40>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				_003Ctcs_003E5__2.TrySetResult(true);
				val = _003Ctcs_003E5__2.Task.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrePerformCgMode_003Ed__40>(ref val, ref this);
					return;
				}
				goto IL_0102;
				IL_0102:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctcs_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctcs_003E5__2 = null;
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
	private struct _003CPrePerformFadeLoadingMode_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					LoadingController.Instance.OpenFadeLoadingView((bool _, int _) =>
					{
						tcs.TrySetResult(true);
						WorldMapController.Instance.CloseWorldMap();
					});
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrePerformFadeLoadingMode_003Ed__37>(ref val, ref this);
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
	private struct _003CPrePerformLoadingMode_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					LoadingController.Instance.OpenLoadingView(null, (bool _) =>
					{
						tcs.TrySetResult(true);
						WorldMapController.Instance.CloseWorldMap();
					});
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrePerformLoadingMode_003Ed__36>(ref val, ref this);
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
	private struct _003CPrePerformSpecialTransitionMode_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ISpecialTransitionParams parameters;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					LoadingController.Instance.OpenSpecialTransitionView(parameters?.ViewParams, (bool _, int _) =>
					{
						tcs.TrySetResult(true);
						WorldMapController.Instance.CloseWorldMap();
					});
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrePerformSpecialTransitionMode_003Ed__41>(ref val, ref this);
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
	private struct _003CPrePerformVideoCenterLoadingMode_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string textKey;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					LoadingController.Instance.OpenVideoCenterView((bool _, int _) =>
					{
						tcs.TrySetResult(true);
						WorldMapController.Instance.CloseWorldMap();
					}, textKey);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrePerformVideoCenterLoadingMode_003Ed__39>(ref val, ref this);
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
	private struct _003CWaitCloseLoading_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelLoadingController _003C_003E4__this;

		public ELoadingReason reason;

		public float? duration;

		public string context;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelLoadingController levelLoadingController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					LevelLoadingController levelLoadingController2 = _003C_003E4__this;
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					Action callback = () =>
					{
						levelLoadingController2.FinishCallback();
						tcs.TrySetResult(true);
					};
					levelLoadingController.ProcessList.Add(new CloseLoadingProcess(reason, callback, duration, context));
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitCloseLoading_003Ed__34>(ref val, ref this);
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
	private struct _003CWaitOpenLoading_003Ed__33<T> : IAsyncStateMachine where T : notnull
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelLoadingController _003C_003E4__this;

		public ELoadingReason reason;

		public T perform;

		public string context;

		public object[] parameters;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelLoadingController levelLoadingController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					LevelLoadingController levelLoadingController2 = _003C_003E4__this;
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					Action callback = () =>
					{
						levelLoadingController2.FinishCallback();
						tcs.TrySetResult(true);
					};
					levelLoadingController.ProcessList.Add(new OpenLoadingProcess<T>(reason, perform, callback, context, parameters));
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitOpenLoading_003Ed__33<T>>(ref val, ref this);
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

	private const float UI_TRANSITION_BLACK_SCREEN_KEEP_TIME = 1500f;

	private const float UI_TRANSITION_BLACK_SCREEN_FADE_IN_TIME = 0.5f;

	private const int MUTE_PARAM_INDEX = 6;

	private const string SCENE_MUSIC_MUTE_REASON = "LevelLoading";

	public CameraFadeLoading? CameraFade;

	private List<object>? ProcessList;

	private object? CurProcess;

	private bool IsLockUiTimeDilation;

	private readonly Dictionary<ELoadingReason, bool> MuteRequests = new Dictionary<ELoadingReason, bool>();

	private bool IsFadeActive;

	private bool HasHandoff;

	private bool MuteLatched;

	private bool MusicMuted;

	private static LevelLoadingController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public static LevelLoadingController Instance => _Instance;

	internal bool HasLoadingOrPendingTransition(ELoadingReason reason)
	{
		LevelLoadingModel instance = LevelLoadingModel.Instance;
		if (instance == null || !instance.GetPerformByReason(reason).HasValue)
		{
			return ProcessList?.Exists((object process) =>
			{
				if (process is OpenLoadingProcess<ELoadingPerform> openLoadingProcess)
				{
					return openLoadingProcess.Reason == reason;
				}
				return process is CloseLoadingProcess closeLoadingProcess && closeLoadingProcess.Reason == reason;
			}) ?? false;
		}
		return true;
	}

	protected override bool OnInit()
	{
		CameraFade = new CameraFadeLoading();
		ProcessList = new List<object>();
		Net.Instance.Register((ENotifyMessageId)16182, (Action<IMessage, CallbackStatus>)OnOperationScreenNotify);
		return true;
	}

	protected override bool OnClear()
	{
		ResetMute("ControllerClear");
		CameraFade = null;
		ProcessList = null;
		Net.Instance.UnRegister((ENotifyMessageId)16182);
		return true;
	}

	private bool GetMuteRequest(ELoadingReason reason, object[] parameters)
	{
		if (parameters.Length <= 6 || parameters[6] == null)
		{
			return false;
		}
		object obj = parameters[6];
		if (obj is bool)
		{
			return (bool)obj;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("reason", reason);
		buffer[1] = ("parameter", parameters[6]);
		instance.Warn((ELogModule)127, (ELogAuthor)7, "LevelLoading:CameraFade静音参数类型错误", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	private void AddMuteRequest(ELoadingReason reason, bool requestMute, bool startNewCycle)
	{
		MuteRequests[reason] = requestMute;
		if (startNewCycle)
		{
			IsFadeActive = true;
		}
		if (requestMute)
		{
			MuteLatched = true;
			SetMusicMute(muted: true);
		}
	}

	private void CheckRepeatedMuteRequest(ELoadingReason reason, bool requestMute)
	{
		if (!MuteRequests.TryGetValue(reason, out var value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("reason", reason);
			buffer[1] = ("requestMute", requestMute);
			instance.Warn((ELogModule)127, (ELogAuthor)7, "LevelLoading:重复CameraFade缺少静音请求记录", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (value != requestMute)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("reason", reason);
			buffer2[1] = ("originalRequest", value);
			buffer2[2] = ("requestMute", requestMute);
			instance2.Warn((ELogModule)127, (ELogAuthor)7, "LevelLoading:重复CameraFade静音参数不一致，保持首次配置", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	private void FinishFadeMute()
	{
		IsFadeActive = false;
		TryUnmute();
	}

	private void TryUnmute()
	{
		if (!IsFadeActive && !HasHandoff && MuteLatched)
		{
			MuteLatched = false;
			SetMusicMute(muted: false);
		}
	}

	private void SetMusicMute(bool muted)
	{
		if (MusicMuted != muted)
		{
			MusicMuted = muted;
			if (muted)
			{
				GameAudioController.Instance.AddSceneMusicMuteReason("LevelLoading");
			}
			else
			{
				GameAudioController.Instance.RemoveSceneMusicMuteReason("LevelLoading");
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("muted", muted);
			buffer[1] = ("cameraFadeActive", IsFadeActive);
			buffer[2] = ("leaveSceneHandoff", HasHandoff);
			instance.Info((ELogModule)127, (ELogAuthor)7, "LevelLoading:更新场景音乐屏蔽来源", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void ResetMute(string reason)
	{
		if (IsFadeActive || HasHandoff || MuteLatched)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("reason", reason);
			buffer[1] = ("requestCount", MuteRequests.Count);
			buffer[2] = ("cameraFadeActive", IsFadeActive);
			buffer[3] = ("leaveSceneHandoff", HasHandoff);
			buffer[4] = ("muteLatched", MuteLatched);
			instance.Warn((ELogModule)127, (ELogAuthor)7, "LevelLoading:清理时存在CameraFade场景音乐静音状态", (ReadOnlySpan<(string, object)>)buffer);
		}
		MuteRequests.Clear();
		IsFadeActive = false;
		HasHandoff = false;
		MuteLatched = false;
		SetMusicMute(muted: false);
	}

	public void HoldMuteForLeaveScene()
	{
		if (MuteLatched)
		{
			if (HasHandoff)
			{
				Log.Instance.Warn((ELogModule)127, (ELogAuthor)7, "LevelLoading:重复登记LeaveScene静音接管", default(ReadOnlySpan<(string, object)>));
				return;
			}
			HasHandoff = true;
			Log.Instance.Info((ELogModule)127, (ELogAuthor)7, "LevelLoading:登记LeaveScene静音接管", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void ReleaseMuteForLeaveScene()
	{
		if (HasHandoff)
		{
			HasHandoff = false;
			Log.Instance.Info((ELogModule)127, (ELogAuthor)7, "LevelLoading:释放LeaveScene静音接管", default(ReadOnlySpan<(string, object)>));
			TryUnmute();
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (ProcessList == null || ProcessList.Count == 0 || CurProcess != null)
		{
			return;
		}
		CurProcess = ProcessList[0];
		object curProcess = CurProcess;
		OpenLoadingProcess<ELoadingPerform> openProcess = curProcess as OpenLoadingProcess<ELoadingPerform>;
		if (openProcess != null)
		{
			UniTaskExtensions.ContinueWith<bool>(OpenLoadingImp(openProcess.Reason, openProcess.Perform, openProcess.Context, openProcess.Params), (Action<bool>)((bool _) =>
			{
				openProcess.Callback?.Invoke();
			}));
			return;
		}
		curProcess = CurProcess;
		CloseLoadingProcess closeProcess = curProcess as CloseLoadingProcess;
		if (closeProcess != null)
		{
			UniTaskExtensions.ContinueWith(CloseLoadingImp(closeProcess.Reason, closeProcess.Duration, closeProcess.Context), (Action)(() =>
			{
				closeProcess.Callback?.Invoke();
			}));
		}
	}

	private void FinishCallback()
	{
		ProcessList.RemoveAt(0);
		CurProcess = null;
	}

	private void OnOperationScreenNotify(IMessage? __msg, CallbackStatus? _)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Invalid comparison between Unknown and I4
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Invalid comparison between Unknown and I4
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Invalid comparison between Unknown and I4
		ActionOperationScreenNotify val = (ActionOperationScreenNotify)__msg;
		int playerId = val.PlayerId;
		int incId = val.IncId;
		ActionScreenOperationType type = val.Type;
		string text = val.Params;
		GeneralContext generalContext = LevelGeneralContextUtil.CreateByServerContext(val.GameCtx);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("playerId:", playerId);
		buffer[1] = ("incId:", incId);
		buffer[2] = ("type:", type);
		buffer[3] = ("inParam:", text);
		instance.Info((ELogModule)218, (ELogAuthor)46, "[黑幕]ActionOperationScreenNotify 服务端下发黑幕操作", (ReadOnlySpan<(string, object)>)buffer);
		if (AutoRunModel.Instance.IsInLogicTreeGmMode())
		{
			RequestFunc();
			return;
		}
		ActionScreenOperationType val2 = type;
		FadeInScreen val3;
		int? num;
		bool flag;
		if ((int)val2 != 0)
		{
			if ((int)val2 != 1)
			{
				return;
			}
			val3 = Json.Parse<FadeInScreen>(text, (JsonSerializerOptions)null);
			LoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectBlack;
			PlotModel.Instance.IsFadeIn = true;
			if (val3 == null)
			{
				Log.Instance.Error((ELogModule)218, (ELogAuthor)46, "[黑幕]Params 为空", default(ReadOnlySpan<(string, object)>));
				OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, null, RequestFunc, 1f, (object)(EFadeInScreenShowType)1, true, true);
				return;
			}
			num = null;
			flag = (((!val3.KeepFadeAfterTreeEnd) ?? true) ? true : false);
			if (flag && generalContext is GeneralLogicTreeContext generalLogicTreeContext && (int)generalLogicTreeContext.BtType == 2)
			{
				num = generalLogicTreeContext.TreeConfigId;
				Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "玩法内开启黑幕：", new ReadOnlySpan<(string, object)>(("treeId", (object)generalLogicTreeContext.TreeConfigId)));
			}
			CameraModel.Instance?.MainModel.FightCamera?.LogicComponent?.ExitCameraHook(fadeOut: false);
			if (val3.FadeBackground != null)
			{
				PlotModel.Instance.BlackScreenType = EBlackScreenType.Ui;
				FadeBackgroundController.Instance.OpenFadeBackground(val3.FadeBackground);
				RequestFunc();
			}
			else
			{
				if (!val3.TypeOverride.HasValue || val3.TypeOverride == (Nullable)0)
				{
					PlotModel.Instance.BlackScreenType = EBlackScreenType.Ui;
					Nullable screenType = val3.ScreenType;
					if (screenType.HasValue)
					{
						EFadeInScreenShowType valueOrDefault = screenType.GetValueOrDefault();
						if ((int)valueOrDefault == 0)
						{
							LoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectWhite;
							goto IL_0428;
						}
						if ((int)valueOrDefault == 1)
						{
						}
					}
					LoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectBlack;
					goto IL_0428;
				}
				PlotModel.Instance.BlackScreenType = EBlackScreenType.Plot;
				EventSystem.Instance.Emit<bool, Action>(EEventName.PlotViewBgFadeBlackScreen, p1: true, RequestFunc);
			}
			goto IL_04c6;
		}
		FadeBackgroundController.Instance.CloseFadeBackground();
		FadeOutScreen val4 = Json.Parse<FadeOutScreen>(text, (JsonSerializerOptions)null);
		PlotModel.Instance.IsFadeIn = false;
		if (val4 == null)
		{
			Log.Instance.Error((ELogModule)218, (ELogAuthor)46, "[黑幕]Params 为空", default(ReadOnlySpan<(string, object)>));
			Global.CharacterCameraManager.FadeAmount = 0f;
			CloseLoading(ELoadingReason.Common, null, () =>
			{
				RequestFunc();
				LoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectNone;
				PlotModel.Instance.LastPlotAspect = -1f;
				PlotModel.Instance.LastPlotColor = -1;
			}, 1f);
			return;
		}
		if (PlotModel.Instance.BlackScreenType == EBlackScreenType.Plot)
		{
			EventSystem.Instance.Emit<bool, Action>(EEventName.PlotViewBgFadeBlackScreen, p1: false, RequestFunc);
			return;
		}
		Global.CharacterCameraManager.FadeAmount = 0f;
		Action callback = () =>
		{
			RequestFunc();
			LoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectNone;
			PlotModel.Instance.LastPlotAspect = -1f;
			PlotModel.Instance.LastPlotColor = -1;
		};
		IEaseData ease = val4.Ease;
		CloseLoading(ELoadingReason.Common, null, callback, (ease != null) ? new float?(ease.Duration) : ((float?)null));
		GuaranteeActionInfo p = new GuaranteeActionInfo
		{
			Name = EGuaranteeAction.ActionBlackScreenFadeOut
		};
		EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.RemGuaranteeAction, "LevelEventFadeInScreen", generalContext, p, null);
		return;
		IL_0428:
		Action callback2 = RequestFunc;
		object[] array = new object[5];
		IEaseData ease2 = val3.Ease;
		array[0] = ((ease2 != null) ? new float?(ease2.Duration) : ((float?)null));
		array[1] = val3.ScreenType;
		array[2] = true;
		array[3] = true;
		array[4] = num;
		OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, null, callback2, array);
		goto IL_04c6;
		IL_04c6:
		GuaranteeActionInfo p2 = new GuaranteeActionInfo
		{
			Name = EGuaranteeAction.ActionBlackScreenFadeOut,
			Params = (ActionParams?)(object)new GuaranteeFadeInParams
			{
				KeepFadeAfterTreeRollBack = val3.KeepFadeAfterTreeRollBack
			}
		};
		flag = (((!val3.KeepFadeAfterTreeEnd) ?? true) ? true : false);
		if (flag || (generalContext != null && generalContext.Type == EGeneralContextType.DynamicInteract))
		{
			EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.AddGuaranteeAction, "LevelEventFadeInScreen", generalContext, p2, null);
		}
		else
		{
			EventSystem.Instance.Emit<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.RemGuaranteeAction, "LevelEventFadeInScreen", generalContext, p2, null);
		}
		void RequestFunc()
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			ActionOperationScreenSuccessRequest val5 = ActionOperationScreenSuccessRequest.Create();
			val5.PlayerId = playerId;
			val5.IncId = incId;
			val5.Type = type;
			Net.Instance.Call((ERequestMessageId)24962, (IMessage)(object)val5, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? val7) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_0080: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
				ActionOperationScreenSuccessResponse val6 = (ActionOperationScreenSuccessResponse)msg;
				if (val6 == null || (int)val6.Code != 0)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
					buffer2[0] = ("playerId:", playerId);
					buffer2[1] = ("incId:", incId);
					buffer2[2] = ("type:", ((int)type == 0) ? "关闭" : "开启");
					buffer2[3] = ("response.Code:", (val6 != null) ? new Nullable(val6.Code) : ((Nullable)null));
					instance2.Info((ELogModule)218, (ELogAuthor)46, "[黑幕]ActionOperationScreenSuccessRequest 超时", (ReadOnlySpan<(string, object)>)buffer2);
				}
			}), 0);
		}
	}

	public void OpenLoading<T>(ELoadingReason reason, T perform, string? context = null, Action? callback = null, params object[] parameters)
	{
		ProcessList.Add(new OpenLoadingProcess<T>(reason, perform, TempCallback, context, parameters));
		void TempCallback()
		{
			FinishCallback();
			callback?.Invoke();
		}
	}

	public void CloseLoading(ELoadingReason reason, string? context = null, Action? callback = null, float? duration = null)
	{
		ProcessList.Add(new CloseLoadingProcess(reason, TempCallback, duration, context));
		void TempCallback()
		{
			FinishCallback();
			callback?.Invoke();
		}
	}

	public void OpenUiTransitionBlackScreen(string context, float keepTime = 1500f, float fadeInTime = 0.5f)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		OpenLoading(ELoadingReason.UiTransition, ELoadingPerform.CameraFade, context, null, fadeInTime);
		TimerSystem.RealTimeInstance.Delay((TTimerAction)((float delta) =>
		{
			CloseLoading(ELoadingReason.UiTransition, context, null, 0f);
		}), keepTime, (Stat)null, context, true, 1f);
	}

	[AsyncStateMachine(typeof(_003CWaitOpenLoading_003Ed__33<>))]
	public UniTask WaitOpenLoading<T>(ELoadingReason reason, T perform, string? context = null, params object[] parameters)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitOpenLoading_003Ed__33<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.reason = reason;
		obj.perform = perform;
		obj.context = context;
		obj.parameters = parameters;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitOpenLoading_003Ed__33<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitCloseLoading_003Ed__34))]
	public UniTask WaitCloseLoading(ELoadingReason reason, string? context = null, float? duration = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitCloseLoading_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.reason = reason;
		obj.context = context;
		obj.duration = duration;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitCloseLoading_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenLoadingImp_003Ed__35))]
	private UniTask<bool> OpenLoadingImp(ELoadingReason reason, ELoadingPerform perform, string? context, params object[] parameters)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003COpenLoadingImp_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.reason = reason;
		obj.perform = perform;
		obj.context = context;
		obj.parameters = parameters;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenLoadingImp_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrePerformLoadingMode_003Ed__36))]
	private UniTask PrePerformLoadingMode()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CPrePerformLoadingMode_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrePerformLoadingMode_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrePerformFadeLoadingMode_003Ed__37))]
	private UniTask PrePerformFadeLoadingMode()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CPrePerformFadeLoadingMode_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrePerformFadeLoadingMode_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrePerformCameraFadeMode_003Ed__38))]
	private UniTask PrePerformCameraFadeMode(float? duration, EFadeInScreenShowType screenType, bool needBackToFight, bool? needCheckOpenView, int? treeId, bool stillNeedChangeColor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CPrePerformCameraFadeMode_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.duration = duration;
		obj.screenType = screenType;
		obj.needBackToFight = needBackToFight;
		obj.needCheckOpenView = needCheckOpenView;
		obj.treeId = treeId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrePerformCameraFadeMode_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrePerformVideoCenterLoadingMode_003Ed__39))]
	private UniTask PrePerformVideoCenterLoadingMode(string? textKey)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPrePerformVideoCenterLoadingMode_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.textKey = textKey;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrePerformVideoCenterLoadingMode_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrePerformCgMode_003Ed__40))]
	private UniTask PrePerformCgMode(string movieName, Action callback, bool inPlot = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPrePerformCgMode_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.movieName = movieName;
		obj.callback = callback;
		obj.inPlot = inPlot;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrePerformCgMode_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrePerformSpecialTransitionMode_003Ed__41))]
	private UniTask PrePerformSpecialTransitionMode(ISpecialTransitionParams parameters)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPrePerformSpecialTransitionMode_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.parameters = parameters;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrePerformSpecialTransitionMode_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckIsOpen(ELoadingPerform? perform)
	{
		bool result = false;
		switch (perform)
		{
		case ELoadingPerform.Loading:
			result = LoadingModel.Instance.IsLoadingView;
			break;
		case ELoadingPerform.FadeLoading:
			result = UiManager.Instance.IsViewOpen(EUiViewName.FadeLoadingView);
			break;
		case ELoadingPerform.CameraFade:
			result = CameraFade.IsInFade();
			break;
		case ELoadingPerform.VideoCenter:
			result = UiManager.Instance.IsViewOpen(EUiViewName.PlotTransitionView);
			break;
		case ELoadingPerform.CG:
			result = UiManager.Instance.IsViewOpen(EUiViewName.VideoView);
			break;
		case ELoadingPerform.SpecialTransition:
			result = UiManager.Instance.IsViewOpen(EUiViewName.SpecialTransitionView);
			break;
		}
		return result;
	}

	[AsyncStateMachine(typeof(_003CCloseLoadingImp_003Ed__43))]
	private UniTask CloseLoadingImp(ELoadingReason reason, float duration, string? context = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseLoadingImp_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.reason = reason;
		obj.duration = duration;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseLoadingImp_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseViewInternal_003Ed__44))]
	private UniTask CloseViewInternal(ELoadingPerform? perform, float duration, string? context = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseViewInternal_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.perform = perform;
		obj.duration = duration;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseViewInternal_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPostPerformLoadingMode_003Ed__45))]
	private UniTask PostPerformLoadingMode()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CPostPerformLoadingMode_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPostPerformLoadingMode_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPostPerformFadeLoadingMode_003Ed__46))]
	private UniTask PostPerformFadeLoadingMode()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CPostPerformFadeLoadingMode_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPostPerformFadeLoadingMode_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPostPerformCameraFadeMode_003Ed__47))]
	private UniTask PostPerformCameraFadeMode(float duration)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPostPerformCameraFadeMode_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.duration = duration;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPostPerformCameraFadeMode_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPostPerformVideoCenterLoadingMode_003Ed__48))]
	private UniTask PostPerformVideoCenterLoadingMode()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CPostPerformVideoCenterLoadingMode_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPostPerformVideoCenterLoadingMode_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPostPerformSpecialTransitionMode_003Ed__49))]
	private UniTask PostPerformSpecialTransitionMode()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CPostPerformSpecialTransitionMode_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPostPerformSpecialTransitionMode_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseAllBlackScreenLoading()
	{
		FadeBackgroundController.Instance.CloseFadeBackground();
		CloseLoading(ELoadingReason.Common);
		CloseLoading(ELoadingReason.BehaviorTreeRollback);
		CloseLoading(ELoadingReason.SimpleLevelSequence);
		LevelLoadingModel.Instance.FinishCameraShowPromise();
	}

	private void PushBlackScreenStateAndReasonToServer(bool isOpen, string? reason)
	{
		if (!string.IsNullOrEmpty(reason))
		{
			BlackScreenStatePush val = BlackScreenStatePush.Create();
			val.IsOpen = isOpen;
			val.Source = (BlackScreenSourceType)1;
			val.BlackScreenReason = reason;
			Net.Instance.Send((EPushMessageId)17020, (IMessage)(object)val);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("isOpen", isOpen);
			buffer[1] = ("reason", reason);
			instance.Info((ELogModule)218, (ELogAuthor)75, "推送客户端黑幕状态", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public static LevelLoadingController GetOrCreateInstance()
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
		_Instance = new LevelLoadingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelLoadingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
