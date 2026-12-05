using System;
using System.Collections.Frozen;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.UI.Module.Loading.View;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;
using UnrealEngine.Extension;

[Controller(0)]
public class ReConnectController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CBackToLoginScene_003Eg__Callback_007C21_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UFuncOpenBlueprintFunctionLibrary.SetFirstTimestamp(0L);
					EventSystem.Instance.Emit(EEventName.DoLeaveLevel);
					EventSystem.Instance.Emit(EEventName.ClearSceneBegin);
					if (GlobalData.ClearSceneDone == null)
					{
						goto IL_009a;
					}
					UniTask promise = GlobalData.ClearSceneDone.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CBackToLoginScene_003Eg__Callback_007C21_0_003Ed>(ref val, ref this);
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
				goto IL_009a;
				IL_009a:
				EventSystem.Instance.Emit(EEventName.LogOut);
				EventSystem.Instance.Emit(EEventName.ExitGamePush);
				ThirdPartySdkManager.Instance.Logout();
				EventSystem.Instance.Emit(EEventName.ReconnectClearData);
				UKuroLauncherLibrary.LogoutToLauncher();
				UKuroPrepareStatementLib.CloseAllConnection();
				HotFixSceneManager.StopHotPatchBgm();
				LauncherProcedure.Destroy();
				Log.Instance.Info((ELogModule)60, (ELogAuthor)71, "返回开始的场景前, 重置下载速度", default(ReadOnlySpan<(string, object)>));
				ResourceManagerController.Instance.ChangeHttpTickFrequency();
				UGameplayStatics.OpenLevel((UObject)(object)GlobalData.World, ReconnectDefine.ReconnectMapName, true, "");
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
	private struct _003CAskProtoKey_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ReconnectResult> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Expected Obj, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ReconnectResult result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ReconnectProcessReporter.ReportReconnectProcess(EReconnectProcessStep.ProtoKeyReq, (ErrorCode)0);
					ProtoKeyRequest val = new ProtoKeyRequest();
					val.IsLogin = false;
					val.TraceId = ReConnectModel.Instance.ReconvTraceId;
					Net.Instance.ChangeState1();
					val2 = Net.Instance.CallAsync((ERequestMessageId)111, (IMessage)(object)val, 3000).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CAskProtoKey_003Ed__29>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ProtoKeyResponse val3 = (ProtoKeyResponse)val2.GetResult();
				EReconnectProcessStep eReconnectProcessStep = EReconnectProcessStep.ProtoKeyRet;
				if (!ReConnectModel.Instance.IsReConnectIdSame())
				{
					result = new ReconnectResult(EReconnectResult.Cancel, eReconnectProcessStep);
				}
				else if (val3 == null)
				{
					ReconnectProcessReporter.ReportReconnectProcess(eReconnectProcessStep, (ErrorCode)1100064);
					Log.Instance.Info((ELogModule)60, (ELogAuthor)22, "重连流程, 获取ProtoKey失败!", default(ReadOnlySpan<(string, object)>));
					result = new ReconnectResult(EReconnectResult.Fail, eReconnectProcessStep);
				}
				else
				{
					ReconnectProcessReporter.ReportReconnectProcess(eReconnectProcessStep, (ErrorCode)0);
					Net.Instance.SetDynamicProtoKey((EServerEncryptType)val3.Type, val3.Key.ToByteArray());
					result = new ReconnectResult(EReconnectResult.Success, eReconnectProcessStep);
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
	private struct _003CBackToLoginScene_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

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
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0069;
				}
				if (LoginModel.Instance.HasBackToGameData())
				{
					UniTask val2 = _003CBackToLoginScene_003Eg__Callback_007C21_0();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBackToLoginScene_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_0069;
				}
				LoadingController.Instance.OpenLoadingView(null, (bool _) =>
				{
					//IL_0005: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.ContinueWith(LoadingController.Instance.CloseLoadingView(), (Func<UniTask>)_003CBackToLoginScene_003Eg__Callback_007C21_0);
				});
				goto end_IL_0007;
				IL_0069:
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
	private struct _003CConnectGateway_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ReconnectResult> _003C_003Et__builder;

		private Awaiter<EConnectResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ReconnectResult result2;
			try
			{
				Awaiter<EConnectResult> val;
				if (num != 0)
				{
					string reconnectHost = LoginModel.Instance.GetReconnectHost();
					int? reconnectPort = LoginModel.Instance.GetReconnectPort();
					Log.Instance.Info((ELogModule)60, (ELogAuthor)8, "重连流程, 尝试连接网关", default(ReadOnlySpan<(string, object)>));
					ReconnectProcessReporter.ReportReconnectProcess(EReconnectProcessStep.ConvGate, (ErrorCode)0);
					val = Net.Instance.ConnectAsync(reconnectHost, reconnectPort.Value, 3000, 1).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EConnectResult>, _003CConnectGateway_003Ed__28>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				EConnectResult result = val.GetResult();
				EReconnectProcessStep eReconnectProcessStep = EReconnectProcessStep.ConvRet;
				if (!ReConnectModel.Instance.IsReConnectIdSame())
				{
					result2 = new ReconnectResult(EReconnectResult.Cancel, eReconnectProcessStep);
				}
				else if ((int)result != 0)
				{
					ReconnectProcessReporter.ReportReconnectProcess(eReconnectProcessStep, (ErrorCode)1100063);
					Log.Instance.Info((ELogModule)60, (ELogAuthor)8, "重连流程, 连接网关失败", default(ReadOnlySpan<(string, object)>));
					result2 = new ReconnectResult(EReconnectResult.Fail, eReconnectProcessStep);
				}
				else
				{
					ReconnectProcessReporter.ReportReconnectProcess(eReconnectProcessStep, (ErrorCode)0);
					Log.Instance.Info((ELogModule)60, (ELogAuthor)8, "重连流程, 连接网关成功", default(ReadOnlySpan<(string, object)>));
					result2 = new ReconnectResult(EReconnectResult.Success, eReconnectProcessStep);
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CReConnectServer_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ReconnectResult> _003C_003Et__builder;

		public ReConnectController _003C_003E4__this;

		private Awaiter<ReconnectResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ReConnectController reConnectController = _003C_003E4__this;
			ReconnectResult result2;
			try
			{
				Awaiter<ReconnectResult> val;
				ReconnectResult result;
				ReconnectResult result3;
				switch (num)
				{
				default:
					Net.Instance.StartReconnecting();
					ReConnectModel.Instance.SetCurIncId();
					val = reConnectController.ConnectGateway().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ReconnectResult>, _003CReConnectServer_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_008f;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0101;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0101:
					result = val.GetResult();
					if (result.Result == EReconnectResult.Success)
					{
						val = reConnectController.ReconnectRequest().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ReconnectResult>, _003CReConnectServer_003Ed__27>(ref val, ref this);
							return;
						}
						break;
					}
					result2 = result;
					goto end_IL_000e;
					IL_008f:
					result3 = val.GetResult();
					if (result3.Result == EReconnectResult.Success)
					{
						val = reConnectController.AskProtoKey().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ReconnectResult>, _003CReConnectServer_003Ed__27>(ref val, ref this);
							return;
						}
						goto IL_0101;
					}
					result2 = result3;
					goto end_IL_000e;
				}
				result2 = val.GetResult();
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CReconnectRequest_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ReconnectResult> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected Obj, but got Unknown
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Expected Obj, but got Unknown
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Expected I4, but got Unknown
			int num = _003C_003E1__state;
			ReconnectResult result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					int downStreamSeqNo = Net.Instance.GetDownStreamSeqNo();
					string reconnectToken = LoginModel.Instance.GetReconnectToken();
					ReconnectRequest val = new ReconnectRequest();
					val.PlayerId = PlayerInfoModel.Instance.GetId().Value;
					val.LastSvrSeqNo = downStreamSeqNo;
					val.ReconnectToken = reconnectToken;
					val.ReconnectTraceId = ReConnectModel.Instance.ReconvTraceId;
					UFuncOpenBlueprintFunctionLibrary.SetFirstTimestamp(0L);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("下行包", downStreamSeqNo);
					buffer[1] = ("token", reconnectToken);
					instance.Info((ELogModule)60, (ELogAuthor)8, "重连流程, 发起登录", (ReadOnlySpan<(string, object)>)buffer);
					Net.Instance.ChangeStateEnterGame();
					ReconnectProcessReporter.ReportReconnectProcess(EReconnectProcessStep.ReconvReq, (ErrorCode)0);
					val2 = Net.Instance.CallAsync((ERequestMessageId)107, (IMessage)(object)val, 20000).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CReconnectRequest_003Ed__30>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ReconnectResponse val3 = (ReconnectResponse)val2.GetResult();
				EReconnectProcessStep eReconnectProcessStep = EReconnectProcessStep.ReconvRet;
				if (!ReConnectModel.Instance.IsReConnectIdSame())
				{
					result = new ReconnectResult(EReconnectResult.Cancel, eReconnectProcessStep);
				}
				else if (val3 == null)
				{
					Log.Instance.Info((ELogModule)60, (ELogAuthor)8, "重连流程, Reconnect超时!", default(ReadOnlySpan<(string, object)>));
					ReconnectProcessReporter.ReportReconnectProcess(eReconnectProcessStep, (ErrorCode)1100067);
					result = new ReconnectResult(EReconnectResult.Fail, eReconnectProcessStep);
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 108, null, showToScreen: false);
					ReconnectProcessReporter.ReportReconnectProcess(eReconnectProcessStep, val3.ErrorCode);
					result = new ReconnectResult(EReconnectResult.Fail, eReconnectProcessStep, (int)val3.ErrorCode, val3.IsPermittedSilentLogin);
				}
				else
				{
					ReconnectProcessReporter.ReportReconnectProcess(EReconnectProcessStep.ReconvRet, (ErrorCode)0);
					Net.Instance.ReconnectSuccessAndReSend(val3.LastRecvSeqNo);
					TimeUtil.Instance.SetServerTimeStamp(val3.Timestamp);
					UFuncOpenBlueprintFunctionLibrary.SetFirstTimestamp(val3.Timestamp / 1000);
					result = new ReconnectResult(EReconnectResult.Success, eReconnectProcessStep);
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

	private const int ONE_THOUSAND = 1000;

	private const int TWO_THOUSAND = 2000;

	private const int RECONNECT_TIME_OUT = 20000;

	private readonly FrozenSet<EUiViewName> NetworkReconnectViewNames;

	private static ReConnectController? _Instance;

	public bool IsAnyNetworkReconnectViewOpen
	{
		get
		{
			foreach (EUiViewName networkReconnectViewName in NetworkReconnectViewNames)
			{
				if (UiManager.Instance.IsViewOpen(networkReconnectViewName))
				{
					return true;
				}
			}
			return false;
		}
	}

	public static ReConnectController Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		Heartbeat.Instance.SetMaxTimeOutHandler(OnHeartbeatTimeout);
		Net.Instance.SetAddRequestMaskHandle((Action<int>)OnRequestMaskAdd);
		Net.Instance.SetRemoveRequestMaskHandle((Action<int>)OnRequestMaskRemove);
		Net.Instance.SetNetworkErrorHandle((TNetworkErrorHandle)OnNetWorkError);
		if (Info.Instance.IsMobilePlatform())
		{
			Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)1, (Action)ApplicationHasReactivated);
		}
		return true;
	}

	protected override bool OnClear()
	{
		if (Info.Instance.IsMobilePlatform())
		{
			Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)1, (Action)ApplicationHasReactivated);
		}
		return true;
	}

	private void OnRequestMaskAdd(int rpcId)
	{
		ReConnectModel.Instance.AddRpc(rpcId);
		OpenNetworkMaskView();
		EventSystem.Instance.Emit(EEventName.NetWorkMaskRpcAdd, rpcId);
	}

	private void OnRequestMaskRemove(int rpcId)
	{
		ReConnectModel.Instance.DelRpc(rpcId);
		if (ReConnectModel.Instance.IsRpcEmpty())
		{
			UiManager.Instance.CloseView(EUiViewName.NetWorkMaskView);
		}
		EventSystem.Instance.Emit(EEventName.NetWorkMaskRpcRemove, rpcId);
	}

	protected override void OnAddEvents()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ReConnectModel instance = ReConnectModel.Instance;
		instance.LastNetworkType = AppUtil.GetNetworkConnectionType();
		instance.NetworkListener.NetworkChangeDelegate.Add((Action<byte>)OnNetworkTypeChange);
	}

	protected override void OnRemoveEvents()
	{
		ReConnectModel.Instance.NetworkListener.NetworkChangeDelegate.Remove((Action<byte>)OnNetworkTypeChange);
	}

	public void Logout(ELogoutReason reason)
	{
		bool flag = ReConnectModel.Instance.GetReConnectStatus() != EReConnectStatus.NoReConnect;
		if (flag)
		{
			ReconnectProcessReporter.ReportReconnectProcess(EReconnectProcessStep.ReconvCancel, (ErrorCode)0);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("原因", reason.ToString());
		buffer[1] = ("是否正在重连", flag);
		instance.Info((ELogModule)60, (ELogAuthor)8, "调用登出", (ReadOnlySpan<(string, object)>)buffer);
		ReConnectModel.Instance.AddReConnectIncId();
		BackLoginView(EBackLoginViewReason.Logout);
	}

	public void GmBackToLoginView(EBackLoginViewReason reason, bool reconnectFail)
	{
		BackLoginView(reason, reconnectFail);
	}

	private void OnHeartbeatTimeout()
	{
		if (Net.Instance.IsServerConnected())
		{
			TryReConnect(isSilent: false, "Heartbeat max time out");
		}
		else
		{
			Log.Instance.Info((ELogModule)60, (ELogAuthor)31, "未完成连接，但是触发心跳超时最大次数", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void TryReConnect(bool isSilent, string reason)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (CanReconnect(reason))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("调用函数", reason);
			buffer[1] = ("是否静默重连", isSilent);
			instance.Info((ELogModule)60, (ELogAuthor)8, "尝试重连", (ReadOnlySpan<(string, object)>)buffer);
			ReConnectModel instance2 = ReConnectModel.Instance;
			instance2.SetReconnectDoing();
			Heartbeat.Instance.StopHeartBeat(HeartbeatDefine.EStopHeartbeat.ReconnectStart);
			if (isSilent)
			{
				instance2.StartShowMaskTimer(OpenNetworkMaskView);
			}
			else
			{
				OpenNetworkMaskView();
			}
			Net.Instance.Disconnect((EDisconnectReason)1);
			instance2.ReconvTraceId = ((object)UKismetGuidLibrary.NewGuid()/*cast due to constrained. prefix*/).ToString();
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<ReconnectResult>(ReConnectServer(0), (Action<ReconnectResult>)OnReconnectResult), (Action<Exception>)OnReconnectReject, true);
		}
	}

	private void OnNetWorkError(int errorCode)
	{
		TryReConnect(isSilent: false, "Net.OnNetworkError");
	}

	private void OnNetworkTypeChange(byte newType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		ReConnectModel instance = ReConnectModel.Instance;
		ENetworkType val = (ENetworkType)newType;
		if (val != instance.LastNetworkType)
		{
			instance.LastNetworkType = val;
			if ((int)val == 4 || (int)val == 3)
			{
				TryReConnect(isSilent: true, "OnNetworkTypeChange");
			}
		}
	}

	private void ApplicationHasReactivated()
	{
		long num = DateTimeOffset.Now.ToUnixTimeMilliseconds();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("nowMs", num);
		buffer[1] = ("lastMs", Net.Instance.LastReceiveTimeMs);
		instance.Info((ELogModule)60, (ELogAuthor)31, "Application Reactivated", (ReadOnlySpan<(string, object)>)buffer);
		if ((float)num - Net.Instance.LastReceiveTimeMs > (float)ReConnectModel.Instance.ServerChannelCloseTimeMs)
		{
			TryReConnect(isSilent: true, "Application Reactivated and channel closed");
		}
		else
		{
			Heartbeat.Instance.SendHeartbeatImmediately();
		}
	}

	private bool CanReconnect(string reason)
	{
		if (ReConnectModel.Instance.GetReConnectStatus() != EReConnectStatus.NoReConnect)
		{
			Log.Instance.Warn((ELogModule)60, (ELogAuthor)8, "正在尝试重连中, 请勿重复!", new ReadOnlySpan<(string, object)>(("调用函数", (object)reason)));
			return false;
		}
		if (!Net.Instance.IsServerConnected())
		{
			return false;
		}
		if (!LoginModel.Instance.HasReconnectInfo())
		{
			Log.Instance.Error((ELogModule)60, (ELogAuthor)8, "没有重连信息！", new ReadOnlySpan<(string, object)>(("调用函数", (object)reason)));
			return false;
		}
		if (!LoginController.Instance.CheckCanReConnect())
		{
			Log.Instance.Warn((ELogModule)60, (ELogAuthor)31, "当前还在登录界面, 不触发重连", new ReadOnlySpan<(string, object)>(("调用函数", (object)reason)));
			return false;
		}
		return true;
	}

	private void BackLoginView(EBackLoginViewReason reason, bool reconnectFail = false)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("原因", reason);
		buffer[1] = ("是否重连失败触发", reconnectFail);
		instance.Info((ELogModule)60, (ELogAuthor)8, "返回登录界面", (ReadOnlySpan<(string, object)>)buffer);
		ReConnectModel.Instance.CancelShowMaskTimer();
		EventSystem.Instance.Emit(EEventName.BackLoginView);
		Net.Instance.Disconnect((EDisconnectReason)0);
		Heartbeat.Instance.StopHeartBeat(HeartbeatDefine.EStopHeartbeat.BackLoginView);
		Action<bool> action = (reconnectFail ? new Action<bool>(PromptBackToLoginView) : ((Action<bool>)((bool b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			BackToLoginScene();
		})));
		if (UiManager.Instance.IsViewShow(EUiViewName.NetWorkMaskView))
		{
			UiManager.Instance.CloseView(EUiViewName.NetWorkMaskView, action);
		}
		else
		{
			action(obj: true);
		}
	}

	[AsyncStateMachine(typeof(_003CBackToLoginScene_003Ed__21))]
	private UniTask BackToLoginScene()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CBackToLoginScene_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBackToLoginScene_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public BackToGameData? CreateBackToGameData(EBackToGameType backToGameType)
	{
		Log.Instance.Info((ELogModule)60, (ELogAuthor)3, "[BackToGame] 创建BackToGameData数据(开始)", new ReadOnlySpan<(string, object)>(("EBackToGameType", (object)backToGameType)));
		if (LoginModel.Instance.GetBackToGameData() != null)
		{
			Log.Instance.Error((ELogModule)60, (ELogAuthor)3, "[BackToGame] 重复创建BackToGameData", new ReadOnlySpan<(string, object)>(("BackToGameType", (object)backToGameType)));
			return null;
		}
		BackToGameData backToGameData = new BackToGameData();
		backToGameData.BackToGameType = backToGameType;
		backToGameData.LoadingTexturePath = LoadingModel.Instance.GetLoadingTexturePath();
		backToGameData.Progress = 0.01f;
		backToGameData.LoadingTitle = ConfigMultiTextLang.GetLocalTextNew(LoadingModel.Instance.GetLoadingTitle(), (string)null);
		backToGameData.LoadingTips = ConfigMultiTextLang.GetLocalTextNew(LoadingModel.Instance.GetLoadingTips(), (string)null);
		BackToGameLoginData backToGameLoginData = new BackToGameLoginData();
		backToGameLoginData.Uid = LoginModel.Instance.GetLoginUid();
		backToGameLoginData.UserName = LoginModel.Instance.GetLoginUserName();
		backToGameLoginData.Token = LoginModel.Instance.GetLoginToken();
		backToGameLoginData.SelectServerId = LoginServerModel.Instance.GetCurrentLoginServerId();
		backToGameLoginData.SelectServerIp = LoginServerModel.Instance.GetCurrentSelectServerIp();
		backToGameData.BackToGameLoginData = backToGameLoginData;
		if (!LoginModel.Instance.SaveBackToGameData(backToGameData))
		{
			Log.Instance.Error((ELogModule)60, (ELogAuthor)3, "[BackToGame] 保存BackToGameData到C++失败", new ReadOnlySpan<(string, object)>(("Reason", (object)"CreateBackToGameData")));
			return null;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("Uid", backToGameLoginData.Uid);
		buffer[1] = ("UserName", backToGameLoginData.UserName);
		buffer[2] = ("SelectServerId", backToGameLoginData.Token);
		buffer[3] = ("SelectServerId", backToGameLoginData.SelectServerId);
		buffer[4] = ("SelectServerIp", backToGameLoginData.SelectServerIp);
		instance.Info((ELogModule)60, (ELogAuthor)3, "[BackToGame] 创建BackToGameData数据(结束)", (ReadOnlySpan<(string, object)>)buffer);
		return backToGameData;
	}

	public bool TryBackToGame()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		BackToGameData backToGameData = LoginModel.Instance.GetBackToGameData();
		if (backToGameData == null)
		{
			Log.Instance.Error((ELogModule)60, (ELogAuthor)8, "[BackToGame] backToGameData无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Log.Instance.Info((ELogModule)60, (ELogAuthor)8, "[BackToGame] 返回登录界面并重新进游戏", new ReadOnlySpan<(string, object)>(("BackToGameType", (object)backToGameData.BackToGameType)));
		if (!((UnrealObject)GlobalData.GameInstance).IsValid() || !((UnrealObject)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance)).IsValid())
		{
			Log.Instance.Error((ELogModule)60, (ELogAuthor)8, "[BackToGame] 返回登录界面并重新进游戏失败，因为world无效", new ReadOnlySpan<(string, object)>(("BackToGameType", (object)backToGameData.BackToGameType)));
			LoginModel.Instance.RemoveBackToGameData();
			return false;
		}
		if (!(UUMGManager.CreateWidget(UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), WBP_UILoading_C.StaticClass()) is WBP_UILoading_C wBP_UILoading_C) || !((UnrealObject)wBP_UILoading_C).IsValid())
		{
			Log.Instance.Error((ELogModule)60, (ELogAuthor)3, "[BackToGame] 创建WBP_UILoading失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		((UUserWidget)wBP_UILoading_C).AddToViewport(0);
		if (!((UUserWidget)wBP_UILoading_C).IsInViewport())
		{
			Log.Instance.Error((ELogModule)60, (ELogAuthor)3, "[BackToGame] WBP_UILoading的IsInViewport为false", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		backToGameData.LoadingWidget = wBP_UILoading_C;
		FSlateFontInfo font = wBP_UILoading_C.Title.Font;
		Nullable dynamicFName = FNameUtil.GetDynamicFName(LanguageSystem.Instance.GetLanguageDefineByCode(LanguageSystem.Instance.PackageLanguage).LanguageCode);
		font.TypefaceFontName = dynamicFName.Value;
		wBP_UILoading_C.Tips.Font.TypefaceFontName = dynamicFName.Value;
		wBP_UILoading_C.ProgressText.Font.TypefaceFontName = dynamicFName.Value;
		wBP_UILoading_C.Title.SetText(new FText(backToGameData.LoadingTitle));
		wBP_UILoading_C.Tips.SetText(new FText(backToGameData.LoadingTips));
		wBP_UILoading_C.SetProgress(backToGameData.Progress, wBP_UILoading_C.FirstProgressRatio, Forece: true);
		UTexture2D val = ResourceSystem.Instance.Load<UTexture2D>(backToGameData.LoadingTexturePath, "js_undefined");
		UImage? image_Background = wBP_UILoading_C.Image_Background;
		if (image_Background != null)
		{
			image_Background.SetBrushFromTexture(val, false);
		}
		UKuroStaticLibrary.SynchronizeProperties((UWidget)(object)wBP_UILoading_C.Title);
		UKuroStaticLibrary.SynchronizeProperties((UWidget)(object)wBP_UILoading_C.Tips);
		UKuroStaticLibrary.SynchronizeProperties((UWidget)(object)wBP_UILoading_C.ProgressText);
		if (!LoginModel.Instance.SaveBackToGameData(backToGameData, reset: true))
		{
			UKuroStaticLibrary.DestroyObject((UObject)(object)wBP_UILoading_C);
			Log.Instance.Error((ELogModule)60, (ELogAuthor)3, "[BackToGame] 保存BackToGameData到C++失败", new ReadOnlySpan<(string, object)>(("Reason", (object)"TryBackToGame")));
			return false;
		}
		AudioSystem.Instance.SetState("reconnect_auto_login", "in_auto_login", true);
		ReConnectModel.Instance.CancelShowMaskTimer();
		EventSystem.Instance.Emit(EEventName.BackLoginView);
		Net.Instance.Disconnect((EDisconnectReason)0);
		Heartbeat.Instance.StopHeartBeat(HeartbeatDefine.EStopHeartbeat.BackLoginAndEnterGame);
		if (UiManager.Instance.IsViewShow(EUiViewName.NetWorkMaskView))
		{
			UiManager.Instance.CloseView(EUiViewName.NetWorkMaskView, CallFunction);
		}
		else
		{
			CallFunction(b: true);
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.FEstimation.Enable 0", (APlayerController)null);
		return true;
		void CallFunction(bool b)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			BackToLoginScene();
		}
	}

	private void PromptBackToLoginView(bool isOpenSuccess)
	{
		if (UiManager.Instance.IsInited)
		{
			ShowBackLoginConfirmBox();
		}
		else
		{
			ReConnectModel.Instance.DisconnectedFunction = ShowBackLoginConfirmBox;
		}
	}

	private void ShowBackLoginConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(LoginModel.Instance.HasBackToGameData() ? EConfirmBoxConfigId.BackToLoginAndEnterGame : EConfirmBoxConfigId.BackLoginView);
		confirmBoxDataNew.SetCloseFunction(() =>
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (LoginModel.Instance.HasBackToGameData())
			{
				TryBackToGame();
			}
			else
			{
				BackToLoginScene();
			}
		});
		ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
	}

	private void OpenNetworkMaskView()
	{
		if (UiManager.Instance.IsInited && !UiManager.Instance.IsViewOpen(EUiViewName.NetWorkMaskView))
		{
			UiManager.Instance.OpenView(EUiViewName.NetWorkMaskView);
		}
	}

	[AsyncStateMachine(typeof(_003CReConnectServer_003Ed__27))]
	private UniTask<ReconnectResult> ReConnectServer(int lastReconnectIntervalMs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CReConnectServer_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ReconnectResult>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReConnectServer_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CConnectGateway_003Ed__28))]
	private UniTask<ReconnectResult> ConnectGateway()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CConnectGateway_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ReconnectResult>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConnectGateway_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAskProtoKey_003Ed__29))]
	private UniTask<ReconnectResult> AskProtoKey()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CAskProtoKey_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ReconnectResult>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAskProtoKey_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CReconnectRequest_003Ed__30))]
	private UniTask<ReconnectResult> ReconnectRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CReconnectRequest_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ReconnectResult>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReconnectRequest_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnReconnectReject(Exception error)
	{
		if (ReConnectModel.Instance != null)
		{
			ReConnectModel.Instance.ClearReconnectData();
		}
		Log.Instance.Info((ELogModule)60, (ELogAuthor)8, "由于其他原因, 重连流程中断", default(ReadOnlySpan<(string, object)>));
		TryReConnect(isSilent: false, "ReconnectController.ForceBreakReconnectHandle");
	}

	private void OnReconnectResult(ReconnectResult result)
	{
		switch (result.Result)
		{
		case EReconnectResult.Success:
			ReconnectSuccess();
			break;
		case EReconnectResult.Fail:
			ReconnectFail(result.Step, result.ErrorCode, result.IsPermittedSilentLogin);
			break;
		case EReconnectResult.Cancel:
			Log.Instance.Info((ELogModule)60, (ELogAuthor)8, "由于用户登出, 重连流程不再执行", default(ReadOnlySpan<(string, object)>));
			break;
		}
	}

	private void ReconnectSuccess()
	{
		ReConnectModel.Instance.CancelShowMaskTimer();
		if (ReConnectModel.Instance.IsRpcEmpty() && UiManager.Instance.IsViewOpen(EUiViewName.NetWorkMaskView))
		{
			UiManager.Instance.CloseView(EUiViewName.NetWorkMaskView);
		}
		ReconnectProcessReporter.ReportReconnectProcess(EReconnectProcessStep.ReconvSuccess, (ErrorCode)0);
		string reconnectToken = LoginModel.Instance.GetReconnectToken();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("重连后下行包:", Net.Instance.GetDownStreamSeqNo());
		buffer[1] = ("重连后token", reconnectToken);
		instance.Info((ELogModule)60, (ELogAuthor)8, "重连流程, 重登成功!", (ReadOnlySpan<(string, object)>)buffer);
		ReConnectModel.Instance.ClearReconnectData();
		ThirdPartySdkManager.Instance.Logout();
		int value = PlayerInfoModel.Instance.GetId().Value;
		ThirdPartySdkManager.Instance.SetUserInfoForTpSafe(value.ToString(), value);
		EventSystem.Instance.Emit(EEventName.ReConnectSuccess);
		Heartbeat.Instance.BeginHeartBeat(HeartbeatDefine.EBeginHeartbeat.ReConnectSuccess);
	}

	private void ReconnectFail(EReconnectProcessStep step, int? errorCode = null, bool isPermittedSilentLogin = false)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		Net.Instance.Disconnect((EDisconnectReason)1);
		ReConnectModel.Instance.ResetReconnectStatus();
		if (step == EReconnectProcessStep.ReconvRet && errorCode.HasValue)
		{
			Log.Instance.Info((ELogModule)60, (ELogAuthor)8, "重连流程, 服务器拒绝，尝试重新进游戏", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)errorCode)));
			ReconnectProcessReporter.ReportReconnectProcess(EReconnectProcessStep.ReconvFail, (ErrorCode)0);
			if (isPermittedSilentLogin)
			{
				CreateBackToGameData(EBackToGameType.Normal);
			}
			BackLoginView(EBackLoginViewReason.ReconnectError, reconnectFail: true);
			return;
		}
		if (!ReConnectModel.Instance.IsReConnectMaxCount())
		{
			int num = ReConnectModel.Instance.AddReConnectCount();
			double delayTimeMs = Math.Pow(2.0, num) * 1000.0 + (new Random().NextDouble() * 2000.0 - 1000.0);
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				if (ReConnectModel.Instance.IsReConnectIdSame())
				{
					UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<ReconnectResult>(ReConnectServer((int)delayTimeMs), (Action<ReconnectResult>)OnReconnectResult), (Action<Exception>)OnReconnectReject, true);
				}
			}), (float)(int)delayTimeMs, (Stat)null, (string)null, true, 1f);
			Net.Instance.StartReconnecting();
			return;
		}
		ReConnectModel.Instance.AddTryCount();
		ReConnectModel.Instance.ReSetReConnectCount();
		if (ReConnectModel.Instance.IsTryMaxCount())
		{
			Log.Instance.Info((ELogModule)60, (ELogAuthor)8, "已达最大重连流程次数,不再尝试重连!", default(ReadOnlySpan<(string, object)>));
			BackLoginView(EBackLoginViewReason.ReconnectMax, reconnectFail: true);
			ReconnectProcessReporter.ReportReconnectProcess(EReconnectProcessStep.ReconvFail, (ErrorCode)0);
		}
		else
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<ReconnectResult>(ReConnectServer(0), (Action<ReconnectResult>)OnReconnectResult), (Action<Exception>)OnReconnectReject, true);
			EventSystem.Instance.Emit(EEventName.ReConnectFail);
		}
	}

	public static ReConnectController GetOrCreateInstance()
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
		_Instance = new ReConnectController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ReConnectController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public ReConnectController()
	{
		_003C_003Ey__InlineArray3<EUiViewName> buffer = default;
		buffer[0] = EUiViewName.NetWorkMaskView;
		buffer[1] = EUiViewName.PlayStationNetWorkMaskView;
		buffer[2] = EUiViewName.NetWorkConfirmBoxView;
		NetworkReconnectViewNames = FrozenSet.Create<EUiViewName>(buffer);
		base._002Ector();
	}

	[AsyncStateMachine(typeof(_003C_003CBackToLoginScene_003Eg__Callback_007C21_0_003Ed))]
	[CompilerGenerated]
	internal static UniTask _003CBackToLoginScene_003Eg__Callback_007C21_0()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CBackToLoginScene_003Eg__Callback_007C21_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CBackToLoginScene_003Eg__Callback_007C21_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
