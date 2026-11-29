using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Character.Role.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Teleport;

public class TeleportSeamlessHelper : TeleportContextHolder
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public TeleportSeamlessHelper _003C_003E4__this;

		public TeleportModel teleportModel;

		public Action<bool> _003C_003E9__7;

		public Action<bool> _003C_003E9__8;

		public Action<bool> _003C_003E9__9;

		internal void _003CSeamlessTeleportPreStart_003Eb__0(bool res)
		{
			Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:地板资产加载(完成)", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.TeleportContext.TreadmillLoaded?.SetResult(res);
			Vector val = Vector.Create();
			SeamlessTravelContext? seamlessConfig = _003C_003E4__this.TeleportContext.SeamlessConfig;
			if (seamlessConfig != null && seamlessConfig.IsTeleportInPlace)
			{
				val.DeepCopy(teleportModel.StartPosition);
			}
			else
			{
				val.DeepCopy(teleportModel.TargetPosition);
				val.Z += 2000000.0;
			}
			_003C_003E4__this.TeleportContext.Treadmill.ResetLockOnLocation(val, teleportModel.StartGravityDirect);
		}

		internal void _003CSeamlessTeleportPreStart_003Eb__1(bool _)
		{
			Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:保持运动模式开始", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.TeleportContext.KeepMovementMode?.AppearEffect();
		}

		internal void _003CSeamlessTeleportPreStart_003Eb__5(bool res)
		{
			Log.Instance.Info((ELogModule)212, (ELogAuthor)40, "传送:风筝资产加载(完成)", default(ReadOnlySpan<(string, object)>));
			Log.Instance.Info((ELogModule)212, (ELogAuthor)51, "传送:伪风筝显形(开始)", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.TeleportContext.KeepKite?.AppearEffect((bool result) =>
			{
				Log.Instance.Info((ELogModule)212, (ELogAuthor)51, "传送:伪风筝显形(完成)", default(ReadOnlySpan<(string, object)>));
				_003C_003E4__this.TeleportContext.KeepMovementMode?.CheckAndKeepMoveState();
				_003C_003E4__this.TeleportContext.KiteAppeared?.SetResult(res);
			});
		}

		internal void _003CSeamlessTeleportPreStart_003Eb__2(bool result)
		{
			Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:后处理资产加载(完成)", default(ReadOnlySpan<(string, object)>));
			if (!result)
			{
				Log.Instance.Warn((ELogModule)203, (ELogAuthor)40, "传送:后处理资产加载(失败)", default(ReadOnlySpan<(string, object)>));
				_003C_003E4__this.TeleportContext.PostProcessBlendedIn?.SetResult(value: false);
				return;
			}
			Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:后处理混入(开始)", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.TeleportContext.PostProcess?.AppearEffect((bool result2) =>
			{
				Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:后处理混入(完成)", default(ReadOnlySpan<(string, object)>));
				_003C_003E4__this.TeleportContext.PostProcessBlendedIn?.SetResult(result2);
			});
		}

		internal void _003CSeamlessTeleportPreStart_003Eb__7(bool result2)
		{
			Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:后处理混入(完成)", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.TeleportContext.PostProcessBlendedIn?.SetResult(result2);
		}

		internal void _003CSeamlessTeleportPreStart_003Eb__3(bool result)
		{
			Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:屏幕特效资产加载(完成)", default(ReadOnlySpan<(string, object)>));
			if (!result)
			{
				Log.Instance.Warn((ELogModule)203, (ELogAuthor)40, "传送:屏幕特效资产加载(失败)", default(ReadOnlySpan<(string, object)>));
				_003C_003E4__this.TeleportContext.ScreenEffectStarted.SetResult(value: false);
				return;
			}
			Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:屏幕特效Start(开始)", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.TeleportContext.ScreenEffect?.AppearEffect((bool result2) =>
			{
				Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:屏幕特效Start(完成)", default(ReadOnlySpan<(string, object)>));
				_003C_003E4__this.TeleportContext.ScreenEffectStarted.SetResult(result2);
			});
		}

		internal void _003CSeamlessTeleportPreStart_003Eb__8(bool result2)
		{
			Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:屏幕特效Start(完成)", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.TeleportContext.ScreenEffectStarted.SetResult(result2);
		}

		internal void _003CSeamlessTeleportPreStart_003Eb__4(bool result)
		{
			Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:场景特效资产加载(完成)", default(ReadOnlySpan<(string, object)>));
			if (!result)
			{
				Log.Instance.Warn((ELogModule)203, (ELogAuthor)40, "传送:场景特效资产加载(失败)", default(ReadOnlySpan<(string, object)>));
				_003C_003E4__this.TeleportContext.SceneEffectStarted.SetResult(value: false);
				return;
			}
			Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:场景特效Start(开始)", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.TeleportContext.SceneEffect?.AppearEffect((bool result2) =>
			{
				Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:场景特效Start(完成)", default(ReadOnlySpan<(string, object)>));
				_003C_003E4__this.TeleportContext.SceneEffectStarted.SetResult(result2);
			});
		}

		internal void _003CSeamlessTeleportPreStart_003Eb__9(bool result2)
		{
			Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:场景特效Start(完成)", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.TeleportContext.SceneEffectStarted.SetResult(result2);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSeamlessTeleportEnd_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportSeamlessHelper _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_031f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportSeamlessHelper CS_0024_003C_003E8__locals23 = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				switch (num)
				{
				default:
					if (CS_0024_003C_003E8__locals23.TeleportContext.IsInSeamlessTeleport)
					{
						if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals23.TeleportContext.SeamlessConfig?.EffectPath))
						{
							Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:屏幕特效结束(开始)", default(ReadOnlySpan<(string, object)>));
							CS_0024_003C_003E8__locals23.TeleportContext.ScreenEffect?.DisappearEffect((bool result) =>
							{
								Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:屏幕特效结束(完成)", default(ReadOnlySpan<(string, object)>));
								CS_0024_003C_003E8__locals23.TeleportContext.ScreenEffectEnded?.SetResult(result);
							});
						}
						if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals23.TeleportContext.SeamlessConfig?.SceneEffectDaPath))
						{
							Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:场景特效结束(开始)", default(ReadOnlySpan<(string, object)>));
							CS_0024_003C_003E8__locals23.TeleportContext.SceneEffect?.DisappearEffect((bool result) =>
							{
								Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:场景特效结束(完成)", default(ReadOnlySpan<(string, object)>));
								CS_0024_003C_003E8__locals23.TeleportContext.SceneEffectEnded?.SetResult(result);
							});
						}
						if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals23.TeleportContext.SeamlessConfig?.TransitionWeatherDaPath))
						{
							Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:后处理混出(开始)", default(ReadOnlySpan<(string, object)>));
							CS_0024_003C_003E8__locals23.TeleportContext.PostProcess?.DisappearEffect((bool result) =>
							{
								Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:后处理混出(完成)", default(ReadOnlySpan<(string, object)>));
								CS_0024_003C_003E8__locals23.TeleportContext.PostProcessBlendedOut?.SetResult(result);
							});
						}
						if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals23.TeleportContext.SeamlessConfig?.TransitionWeatherDaPath))
						{
							Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:等待后处理混出(开始)", default(ReadOnlySpan<(string, object)>));
							val = CS_0024_003C_003E8__locals23.TeleportContext.PostProcessBlendedOut.Promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSeamlessTeleportEnd_003Ed__4>(ref val, ref this);
								return;
							}
							goto IL_01f1;
						}
						goto IL_0218;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02a5;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_033a;
					}
					IL_02a5:
					val.GetResult();
					goto IL_02ad;
					IL_0218:
					if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals23.TeleportContext.SeamlessConfig?.EffectPath) && CS_0024_003C_003E8__locals23.TeleportContext.ScreenEffectEnded != null)
					{
						val = CS_0024_003C_003E8__locals23.TeleportContext.ScreenEffectEnded.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSeamlessTeleportEnd_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_02a5;
					}
					goto IL_02ad;
					IL_02ad:
					if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals23.TeleportContext.SeamlessConfig?.SceneEffectDaPath) || CS_0024_003C_003E8__locals23.TeleportContext.SceneEffectEnded == null)
					{
						break;
					}
					val = CS_0024_003C_003E8__locals23.TeleportContext.SceneEffectEnded.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSeamlessTeleportEnd_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_033a;
					IL_01f1:
					val.GetResult();
					Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:等待后处理混出(完成)", default(ReadOnlySpan<(string, object)>));
					goto IL_0218;
					IL_033a:
					val.GetResult();
					break;
				}
				if (CS_0024_003C_003E8__locals23.TeleportContext.UseKeepKite)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:保持风筝关闭", default(ReadOnlySpan<(string, object)>));
					CS_0024_003C_003E8__locals23.TeleportContext.KeepKite?.DisappearEffect();
				}
				if (CS_0024_003C_003E8__locals23.TeleportContext.UseKeepMovementMode)
				{
					CS_0024_003C_003E8__locals23.TeleportContext.KeepMovementMode?.DisappearEffect();
				}
				CS_0024_003C_003E8__locals23.FinishSeamlessTeleport();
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
	private struct _003CSeamlessTeleportPreEnd_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportSeamlessHelper _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportSeamlessHelper CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0189;
					}
					Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:等待过渡最小停留时长(开始)", default(ReadOnlySpan<(string, object)>));
					val = CS_0024_003C_003E8__locals5.TeleportContext.LeastTimeFinished.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSeamlessTeleportPreEnd_003Ed__3>(ref val, ref this);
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
				Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:等待过渡最小停留时长(完成)", default(ReadOnlySpan<(string, object)>));
				if (CS_0024_003C_003E8__locals5.TeleportContext.UseTreadmill)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:地板隐形(开始)", default(ReadOnlySpan<(string, object)>));
					CS_0024_003C_003E8__locals5.TeleportContext.Treadmill.DisappearEffect(() =>
					{
						Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:地板隐形(完成)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals5.TeleportContext.TreadmillDisappeared.SetResult(value: true);
					});
					Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:等待地板隐形(开始)", default(ReadOnlySpan<(string, object)>));
					val = CS_0024_003C_003E8__locals5.TeleportContext.TreadmillDisappeared.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSeamlessTeleportPreEnd_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_0189;
				}
				goto end_IL_000e;
				IL_0189:
				val.GetResult();
				Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:等待地板隐形(完成)", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CSeamlessTeleportPreStart_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportSeamlessHelper _003C_003E4__this;

		private _003C_003Ec__DisplayClass1_0 _003C_003E8__1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Invalid comparison between Unknown and I4
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportSeamlessHelper teleportSeamlessHelper = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass1_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.teleportModel = TeleportModel.Instance;
					if (teleportSeamlessHelper.TeleportContext.SeamlessEndHandle != null)
					{
						TimerSystem.GameplayTimeInstance.Remove(teleportSeamlessHelper.TeleportContext.SeamlessEndHandle);
						teleportSeamlessHelper.TeleportContext.SeamlessEndHandle = null;
					}
					teleportSeamlessHelper.TeleportContext.InitSeamlessContext();
					teleportSeamlessHelper.TeleportContext.IsInSeamlessTeleport = true;
					if (SceneTeamModel.Instance.LoadTeamPromise == null)
					{
						goto IL_0141;
					}
					Log.Instance.Info((ELogModule)212, (ELogAuthor)40, "[传送:等待当前正在加载的编队(开始)]", default(ReadOnlySpan<(string, object)>));
					val = SceneTeamModel.Instance.LoadTeamPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSeamlessTeleportPreStart_003Ed__1>(ref val, ref this);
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
				Log.Instance.Info((ELogModule)212, (ELogAuthor)40, "[传送:等待当前正在加载的编队(完成)]", default(ReadOnlySpan<(string, object)>));
				goto IL_0141;
				IL_0141:
				WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
				teleportSeamlessHelper.TeleportContext.UseTreadmill = false;
				teleportSeamlessHelper.TeleportContext.UseKeepKite = false;
				teleportSeamlessHelper.TeleportContext.UseKeepMovementMode = false;
				Nullable val2 = null;
				byte? targetCustomMode = null;
				if (worldEntity != null && ((ObjectBase)worldEntity).Valid)
				{
					SeamlessTravelContext? seamlessConfig = teleportSeamlessHelper.TeleportContext.SeamlessConfig;
					if (seamlessConfig != null && seamlessConfig.KeepMovementStateFeatures?.KeepKite == true)
					{
						RoleSceneInteractComponent component = ((Entity)worldEntity).GetComponent<RoleSceneInteractComponent>();
						if (component != null && component.GetIsHooking())
						{
							GrapplingHookPointComponent? currentTarget = component.GetCurrentTarget();
							if (currentTarget != null && (int)currentTarget.GetHookInteractType().GetValueOrDefault() == 3)
							{
								teleportSeamlessHelper.TeleportContext.UseKeepKite = true;
							}
						}
					}
					if (teleportSeamlessHelper.TeleportContext.UseKeepKite)
					{
						teleportSeamlessHelper.TeleportContext.UseKeepMovementMode = true;
						val2 = (EMovementMode)6;
						targetCustomMode = (byte)10;
					}
					else if (teleportSeamlessHelper.TeleportContext.SeamlessConfig?.KeepMovementStateFeatures != null)
					{
						(EMovementMode, byte)? currentKeepableMovementMode = SeamlessTravelKeepMovementMode.GetCurrentKeepableMovementMode(teleportSeamlessHelper.TeleportContext.SeamlessConfig);
						if (currentKeepableMovementMode.HasValue)
						{
							teleportSeamlessHelper.TeleportContext.UseKeepMovementMode = true;
							val2 = currentKeepableMovementMode.Value.Item1;
							targetCustomMode = currentKeepableMovementMode.Value.Item2;
						}
					}
					SeamlessTravelContext? seamlessConfig2 = teleportSeamlessHelper.TeleportContext.SeamlessConfig;
					if (seamlessConfig2 != null && seamlessConfig2.LeastTime > 0f)
					{
						if (teleportSeamlessHelper.TeleportContext.UseKeepMovementMode)
						{
							teleportSeamlessHelper.TeleportContext.UseTreadmill = false;
						}
						else
						{
							teleportSeamlessHelper.TeleportContext.UseTreadmill = true;
						}
					}
				}
				if (teleportSeamlessHelper.TeleportContext.UseTreadmill)
				{
					teleportSeamlessHelper.TeleportContext.Treadmill = new SeamlessTravelTreadmill();
					Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:地板资产加载(开始)", default(ReadOnlySpan<(string, object)>));
					teleportSeamlessHelper.TeleportContext.Treadmill.Init(teleportSeamlessHelper.TeleportContext.SeamlessConfig, (bool res) =>
					{
						Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:地板资产加载(完成)", default(ReadOnlySpan<(string, object)>));
						_003C_003E8__1._003C_003E4__this.TeleportContext.TreadmillLoaded?.SetResult(res);
						Vector val3 = Vector.Create();
						SeamlessTravelContext? seamlessConfig3 = _003C_003E8__1._003C_003E4__this.TeleportContext.SeamlessConfig;
						if (seamlessConfig3 != null && seamlessConfig3.IsTeleportInPlace)
						{
							val3.DeepCopy(_003C_003E8__1.teleportModel.StartPosition);
						}
						else
						{
							val3.DeepCopy(_003C_003E8__1.teleportModel.TargetPosition);
							val3.Z += 2000000.0;
						}
						_003C_003E8__1._003C_003E4__this.TeleportContext.Treadmill.ResetLockOnLocation(val3, _003C_003E8__1.teleportModel.StartGravityDirect);
					});
				}
				if (teleportSeamlessHelper.TeleportContext.UseKeepMovementMode)
				{
					teleportSeamlessHelper.TeleportContext.KeepMovementMode = new SeamlessTravelKeepMovementMode();
					teleportSeamlessHelper.TeleportContext.KeepMovementMode.SetInitDataWithTargetMode(val2.Value, targetCustomMode);
					teleportSeamlessHelper.TeleportContext.KeepMovementMode.Init(teleportSeamlessHelper.TeleportContext.SeamlessConfig, (bool _) =>
					{
						Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:保持运动模式开始", default(ReadOnlySpan<(string, object)>));
						_003C_003E8__1._003C_003E4__this.TeleportContext.KeepMovementMode?.AppearEffect();
					});
				}
				if (teleportSeamlessHelper.TeleportContext.UseKeepKite)
				{
					WorldEntity worldEntity2 = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<RoleSceneInteractComponent>() : null)?.GetCurrentTargetEntity()?.Entity;
					teleportSeamlessHelper.TeleportContext.KeepKite = new SeamlessTravelKeepKite();
					if (worldEntity2 != null && worldEntity != null)
					{
						teleportSeamlessHelper.TeleportContext.KeepKite.SetInitData((Entity)(object)worldEntity2, (Entity)(object)worldEntity);
						Log.Instance.Info((ELogModule)212, (ELogAuthor)40, "传送:风筝资产加载(开始)", default(ReadOnlySpan<(string, object)>));
						teleportSeamlessHelper.TeleportContext.KeepKite.Init(teleportSeamlessHelper.TeleportContext.SeamlessConfig, (bool res) =>
						{
							_003C_003Ec__DisplayClass1_0 obj = _003C_003E8__1;
							Log.Instance.Info((ELogModule)212, (ELogAuthor)40, "传送:风筝资产加载(完成)", default(ReadOnlySpan<(string, object)>));
							Log.Instance.Info((ELogModule)212, (ELogAuthor)51, "传送:伪风筝显形(开始)", default(ReadOnlySpan<(string, object)>));
							_003C_003E8__1._003C_003E4__this.TeleportContext.KeepKite?.AppearEffect((bool result) =>
							{
								Log.Instance.Info((ELogModule)212, (ELogAuthor)51, "传送:伪风筝显形(完成)", default(ReadOnlySpan<(string, object)>));
								obj._003C_003E4__this.TeleportContext.KeepMovementMode?.CheckAndKeepMoveState();
								obj._003C_003E4__this.TeleportContext.KiteAppeared?.SetResult(res);
							});
						});
					}
					else
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						ref(string, object) reference = ref buffer[0];
						int num2;
						if (worldEntity2 == null)
						{
							num2 = 0;
						}
						else
						{
							_ = ((ObjectBase)worldEntity2).Valid;
							num2 = 1;
						}
						reference = ("HookTargetEntityValid", (byte)num2 != 0);
						ref(string, object) reference2 = ref buffer[1];
						int num3;
						if (worldEntity == null)
						{
							num3 = 0;
						}
						else
						{
							_ = ((ObjectBase)worldEntity).Valid;
							num3 = 1;
						}
						reference2 = ("TargetEntityValid", (byte)num3 != 0);
						instance.Info((ELogModule)212, (ELogAuthor)40, "传送:风筝表现失败，关联实体出错", (ReadOnlySpan<(string, object)>)buffer);
						teleportSeamlessHelper.TeleportContext.UseKeepKite = false;
					}
				}
				if (!string.IsNullOrEmpty(teleportSeamlessHelper.TeleportContext.SeamlessConfig?.TransitionWeatherDaPath))
				{
					teleportSeamlessHelper.TeleportContext.PostProcess = new SeamlessTravelPostProcess();
					Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:后处理资产加载(开始)", default(ReadOnlySpan<(string, object)>));
					teleportSeamlessHelper.TeleportContext.PostProcess.Init(teleportSeamlessHelper.TeleportContext.SeamlessConfig, (bool result) =>
					{
						Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:后处理资产加载(完成)", default(ReadOnlySpan<(string, object)>));
						if (!result)
						{
							Log.Instance.Warn((ELogModule)203, (ELogAuthor)40, "传送:后处理资产加载(失败)", default(ReadOnlySpan<(string, object)>));
							_003C_003E8__1._003C_003E4__this.TeleportContext.PostProcessBlendedIn?.SetResult(value: false);
						}
						else
						{
							Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:后处理混入(开始)", default(ReadOnlySpan<(string, object)>));
							_003C_003E8__1._003C_003E4__this.TeleportContext.PostProcess?.AppearEffect((bool result2) =>
							{
								Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:后处理混入(完成)", default(ReadOnlySpan<(string, object)>));
								_003C_003E8__1._003C_003E4__this.TeleportContext.PostProcessBlendedIn?.SetResult(result2);
							});
						}
					});
				}
				if (!string.IsNullOrEmpty(teleportSeamlessHelper.TeleportContext.SeamlessConfig?.EffectPath))
				{
					teleportSeamlessHelper.TeleportContext.ScreenEffect = new SeamlessTravelScreenEffect();
					Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:屏幕特效资产加载(开始)", default(ReadOnlySpan<(string, object)>));
					teleportSeamlessHelper.TeleportContext.ScreenEffect.Init(teleportSeamlessHelper.TeleportContext.SeamlessConfig, (bool result) =>
					{
						Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:屏幕特效资产加载(完成)", default(ReadOnlySpan<(string, object)>));
						if (!result)
						{
							Log.Instance.Warn((ELogModule)203, (ELogAuthor)40, "传送:屏幕特效资产加载(失败)", default(ReadOnlySpan<(string, object)>));
							_003C_003E8__1._003C_003E4__this.TeleportContext.ScreenEffectStarted.SetResult(value: false);
						}
						else
						{
							Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:屏幕特效Start(开始)", default(ReadOnlySpan<(string, object)>));
							_003C_003E8__1._003C_003E4__this.TeleportContext.ScreenEffect?.AppearEffect((bool result2) =>
							{
								Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:屏幕特效Start(完成)", default(ReadOnlySpan<(string, object)>));
								_003C_003E8__1._003C_003E4__this.TeleportContext.ScreenEffectStarted.SetResult(result2);
							});
						}
					});
				}
				if (!string.IsNullOrEmpty(teleportSeamlessHelper.TeleportContext.SeamlessConfig?.SceneEffectDaPath))
				{
					teleportSeamlessHelper.TeleportContext.SceneEffect = new SeamlessTravelSceneEffect();
					Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:场景特效资产加载(开始)", default(ReadOnlySpan<(string, object)>));
					teleportSeamlessHelper.TeleportContext.SceneEffect.Init(teleportSeamlessHelper.TeleportContext.SeamlessConfig, (bool result) =>
					{
						Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:场景特效资产加载(完成)", default(ReadOnlySpan<(string, object)>));
						if (!result)
						{
							Log.Instance.Warn((ELogModule)203, (ELogAuthor)40, "传送:场景特效资产加载(失败)", default(ReadOnlySpan<(string, object)>));
							_003C_003E8__1._003C_003E4__this.TeleportContext.SceneEffectStarted.SetResult(value: false);
						}
						else
						{
							Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:场景特效Start(开始)", default(ReadOnlySpan<(string, object)>));
							_003C_003E8__1._003C_003E4__this.TeleportContext.SceneEffect?.AppearEffect((bool result2) =>
							{
								Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:场景特效Start(完成)", default(ReadOnlySpan<(string, object)>));
								_003C_003E8__1._003C_003E4__this.TeleportContext.SceneEffectStarted.SetResult(result2);
							});
						}
					});
				}
				BattleUiModel.Instance.ChildViewData.HideBattleView(EBattleUiVisibleReason.Seamless, new List<EBattleUiChild>
				{
					EBattleUiChild.Joystick,
					EBattleUiChild.ScreenEffect
				});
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
	private struct _003CSeamlessTeleportStart_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportSeamlessHelper _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0409: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Expected Obj, but got Unknown
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_037f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_038d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportSeamlessHelper CS_0024_003C_003E8__locals16 = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				switch (num)
				{
				default:
					InputDistributeController.Instance.RefreshInputTag();
					if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals16.TeleportContext.SeamlessConfig?.EffectPath))
					{
						Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:等待屏幕特效Start(开始)", default(ReadOnlySpan<(string, object)>));
						val = CS_0024_003C_003E8__locals16.TeleportContext.ScreenEffectStarted.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSeamlessTeleportStart_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_00d4;
					}
					goto IL_00fb;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d4;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019d;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0266;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_031e;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03d6;
					}
					IL_03d6:
					val.GetResult();
					Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:等待地板资产加载完成(完成)", default(ReadOnlySpan<(string, object)>));
					TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
					{
						Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:地板显形(开始)", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals16.TeleportContext.Treadmill.AppearEffect(() =>
						{
							Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:地板显形(完成)", default(ReadOnlySpan<(string, object)>));
							CS_0024_003C_003E8__locals16.TeleportContext.TreadmillAppeared?.SetResult(value: true);
							delayLeastTime();
						});
						CharacterActorComponent component = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<CharacterActorComponent>();
						((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<CharacterAnimationComponent>()?.StopModelBuffer();
						Vector val2 = Vector.Create();
						CS_0024_003C_003E8__locals16.TeleportContext.Treadmill.GetLockOnLocation(val2);
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("角色中间位置", val2);
						buffer[1] = ("角色当前旋转", component.ActorRotationProxy);
						buffer[2] = ("相机当前旋转", CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraRotation);
						instance.Info((ELogModule)203, (ELogAuthor)40, "无缝传送:计算中间场景信息", (ReadOnlySpan<(string, object)>)buffer);
						component.TeleportAndFindStandLocation(val2);
						CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetFightCameraLogic(bRestoreAdjust: false, bTeleport: true);
					}), (Stat)null, (string)null);
					break;
					IL_031e:
					val.GetResult();
					Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:等待风筝出现(完成)", default(ReadOnlySpan<(string, object)>));
					goto IL_0345;
					IL_028d:
					if (CS_0024_003C_003E8__locals16.TeleportContext.UseKeepKite)
					{
						Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:等待风筝出现(开始)", default(ReadOnlySpan<(string, object)>));
						val = CS_0024_003C_003E8__locals16.TeleportContext.KiteAppeared.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSeamlessTeleportStart_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_031e;
					}
					goto IL_0345;
					IL_019d:
					val.GetResult();
					Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:等待场景特效Start(完成)", default(ReadOnlySpan<(string, object)>));
					goto IL_01c4;
					IL_01c4:
					if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals16.TeleportContext.SeamlessConfig?.TransitionWeatherDaPath))
					{
						Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:等待后处理混入(开始)", default(ReadOnlySpan<(string, object)>));
						val = CS_0024_003C_003E8__locals16.TeleportContext.PostProcessBlendedIn.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSeamlessTeleportStart_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_0266;
					}
					goto IL_028d;
					IL_00d4:
					val.GetResult();
					Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:等待屏幕特效Start(完成)", default(ReadOnlySpan<(string, object)>));
					goto IL_00fb;
					IL_00fb:
					if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals16.TeleportContext.SeamlessConfig?.SceneEffectDaPath))
					{
						Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:等待场景特效Start(开始)", default(ReadOnlySpan<(string, object)>));
						val = CS_0024_003C_003E8__locals16.TeleportContext.SceneEffectStarted.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSeamlessTeleportStart_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_019d;
					}
					goto IL_01c4;
					IL_0345:
					if (CS_0024_003C_003E8__locals16.TeleportContext.UseTreadmill)
					{
						Log.Instance.Info((ELogModule)203, (ELogAuthor)51, "传送:等待地板资产加载完成(开始)", default(ReadOnlySpan<(string, object)>));
						val = CS_0024_003C_003E8__locals16.TeleportContext.TreadmillLoaded.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSeamlessTeleportStart_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_03d6;
					}
					delayLeastTime();
					break;
					IL_0266:
					val.GetResult();
					Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "传送:等待后处理混入(完成)", default(ReadOnlySpan<(string, object)>));
					goto IL_028d;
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
			void delayLeastTime()
			{
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_0055: Expected Obj, but got Unknown
				float num2 = CS_0024_003C_003E8__locals16.TeleportContext.SeamlessConfig.LeastTime * 1000f;
				if (num2 < 20f)
				{
					CS_0024_003C_003E8__locals16.TeleportContext.LeastTimeFinished?.SetResult(value: true);
				}
				else
				{
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						CS_0024_003C_003E8__locals16.TeleportContext.LeastTimeFinished?.SetResult(value: true);
					}), num2, (Stat)null, (string)null, true, 1f);
				}
			}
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

	public TeleportSeamlessHelper(TeleportContext context)
		: base(context)
	{
	}

	[AsyncStateMachine(typeof(_003CSeamlessTeleportPreStart_003Ed__1))]
	public UniTask SeamlessTeleportPreStart()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSeamlessTeleportPreStart_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSeamlessTeleportPreStart_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSeamlessTeleportStart_003Ed__2))]
	public UniTask SeamlessTeleportStart()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSeamlessTeleportStart_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSeamlessTeleportStart_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSeamlessTeleportPreEnd_003Ed__3))]
	public UniTask SeamlessTeleportPreEnd()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSeamlessTeleportPreEnd_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSeamlessTeleportPreEnd_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSeamlessTeleportEnd_003Ed__4))]
	public UniTask SeamlessTeleportEnd()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSeamlessTeleportEnd_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSeamlessTeleportEnd_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void FinishSeamlessTeleport()
	{
		EventSystem.Instance.Emit(EEventName.SeamlessTravelFinishBeforeShowUI);
		BattleUiModel.Instance.ChildViewData.ShowBattleView(EBattleUiVisibleReason.Seamless);
		InputDistributeController.Instance.RefreshInputTag();
		if (TeleportContext.IsInSeamlessTeleport)
		{
			TeleportContext.Treadmill?.Destroy();
			TeleportContext.Treadmill = null;
			TeleportContext.PostProcess?.Destroy();
			TeleportContext.PostProcess = null;
			TeleportContext.ScreenEffect?.Destroy();
			TeleportContext.ScreenEffect = null;
			TeleportContext.SceneEffect?.Destroy();
			TeleportContext.SceneEffect = null;
			TeleportContext.KeepKite?.Destroy();
			TeleportContext.KeepKite = null;
			TeleportContext.KeepMovementMode?.Destroy();
			TeleportContext.KeepMovementMode = null;
			TeleportContext.UseTreadmill = false;
			TeleportContext.UseKeepKite = false;
			TeleportContext.UseKeepMovementMode = false;
			TeleportContext.SeamlessEndHandle = null;
			TeleportContext.IsInSeamlessTeleport = false;
			TeleportContext.SeamlessConfig = null;
			InputDistributeController.Instance.RefreshInputTag();
		}
	}
}
