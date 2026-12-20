using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.NetworkDetection;
using CSharpScript.Launcher.Notice;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.Server;
using CSharpScript.Launcher.Ui.SdkView;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixManager : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseHotFix_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixManager hotFixManager = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = hotFixManager.HotFixView.Hide();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseHotFix_003Ed__61>(ref val2, ref this);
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
				hotFixManager.HotFixView.Destroy();
				try
				{
					ALGUIManagerActor.ForceClearBatchDestroyUIBaseActors();
				}
				catch (Exception ex)
				{
					LauncherLog.Instance.Error(ex.ToString(), default(ReadOnlySpan<(string, object)>));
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
	private struct _003CGetLoginSubPackageDownLoadHttp_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IHttpPostResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IHttpPostResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0232;
				}
				GetLoginSubPackageDownLoadHttpTimes++;
				LauncherLog.Instance.Info("HotFix阶段GetLoginSubPackageDownLoadHttpData", ("GetLoginSubPackageDownLoadHttpDataTimes", (object)GetLoginSubPackageDownLoadHttpTimes));
				if (GetLoginSubPackageDownLoadHttpTimes > 3)
				{
					LauncherLog.Instance.Info("HotFix阶段GetLoginSubPackageDownLoadHttp，请求Http次数过多,直接全量下载", default(ReadOnlySpan<(string, object)>));
					LaunchSubPackageHttpData = null;
					SdkLoginPromiseResolve();
				}
				else if (SuggestSeverData == null)
				{
					LauncherLog.Instance.Error("HotFix阶段获取推荐服务器数据为空", default(ReadOnlySpan<(string, object)>));
					SdkLoginPromiseResolve();
				}
				else if (SuggestSeverData.LoginUrl == null || LoginUrlPollingIndex >= SuggestSeverData.LoginUrl.Count)
				{
					LauncherLog.Instance.Info("HotFix阶段GetLoginSubPackageDownLoadHttp，备用LoginUrl不足,直接全量下载", default(ReadOnlySpan<(string, object)>));
					SdkLoginPromiseResolve();
				}
				else
				{
					LaunchSdkLoginServerIp = SuggestSeverData.LoginUrl[LoginUrlPollingIndex];
					if (!string.IsNullOrEmpty(LaunchSdkLoginServerIp))
					{
						LauncherServer.Instance.SaveLoginRegion(HandleLoginData.Uid, SuggestSeverData.Region);
						string text = BuildSubPackageHttp(HandleLoginData.Uid, HandleLoginData.UserName, HandleLoginData.Token);
						LauncherLog.Instance.Debug("HotFix阶段获取分包Http", ("http", (object)text));
						HotPatchLogReport.Instance.ReportLoginProcessLink(LauncherSdk.Get().LauncherTraceId, HandleLoginData.Uid, HandleLoginData.UserName, "start_hotfix_login_http", 0);
						val = LauncherHttp.GetAsync(text, null, 3).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IHttpPostResult>, _003CGetLoginSubPackageDownLoadHttp_003Ed__54>(ref val, ref this);
							return;
						}
						goto IL_0232;
					}
					ContinueLauncherSdkLogin(isSuccess: false);
					LauncherLog.Instance.Error("HotFix阶段获取推荐服务器Ip失败", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_0007;
				IL_0232:
				IHttpPostResult result = val.GetResult();
				if (LauncherHttp.IsConnectionInvalid(result))
				{
					ContinueLauncherSdkLogin(isSuccess: false);
					LauncherLog.Instance.Error("HotFix阶段获取分包Http-连接服务器失败", default(ReadOnlySpan<(string, object)>));
					HotPatchLogReport.Instance.ReportLoginProcessLink(LauncherSdk.Get().LauncherTraceId, HandleLoginData.Uid, HandleLoginData.UserName, "serverFail_hotfix_login_http", result.Code);
				}
				else
				{
					HttpSubPackageResult httpSubPackageResult = LauncherJson.Parse<HttpSubPackageResult>(result.Data);
					if (httpSubPackageResult == null)
					{
						ContinueLauncherSdkLogin(isSuccess: false);
						LauncherLog.Instance.Error("HotFix阶段获取分包Http-反序列化失败", default(ReadOnlySpan<(string, object)>));
						HotPatchLogReport.Instance.ReportLoginProcessLink(LauncherSdk.Get().LauncherTraceId, HandleLoginData.Uid, HandleLoginData.UserName, "jsonFail_hotfix_login_http", result.Code);
					}
					else if (httpSubPackageResult.code > 0)
					{
						ContinueLauncherSdkLogin(isSuccess: false);
						LauncherLog.Instance.Error("HotFix阶段获取分包Http-Result异常", default(ReadOnlySpan<(string, object)>));
						HotPatchLogReport.Instance.ReportLoginProcessLink(LauncherSdk.Get().LauncherTraceId, HandleLoginData.Uid, HandleLoginData.UserName, "failCode_hotfix_login_http", result.Code);
					}
					else
					{
						LaunchSubPackageHttpData = new SubPackageHttpData();
						LaunchSubPackageHttpData.UserId = httpSubPackageResult.userId;
						LaunchSubPackageHttpData.Sex = httpSubPackageResult.sex;
						LaunchSubPackageHttpData.NeedConfirmQuestIdSet = httpSubPackageResult.needConfirmQuestIdSet;
						LaunchSubPackageHttpData.FinishQuestIdSet = httpSubPackageResult.finishQuestIdSet;
						LaunchSubPackageHttpData.CurrentBlockIdSet = httpSubPackageResult.currentBlockIdSet;
						LaunchSubPackageHttpData.Positions = httpSubPackageResult.positions;
						LaunchSubPackageHttpData.Mp4FinishQuestFlag = httpSubPackageResult.mp4FinishQuestFlag;
						LaunchSubPackageHttpData.CurRecallId = httpSubPackageResult.curRecallId;
						List<string> list = null;
						if (LaunchSubPackageHttpData.Positions != null)
						{
							list = new List<string>();
							List<ResourcePackagePositionData>.Enumerator enumerator = LaunchSubPackageHttpData.Positions.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									ResourcePackagePositionData current = enumerator.Current;
									list.Add($"(instanceId={current.instanceId},x={current.x},y={current.y},z={current.z})");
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
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray8<(string, object)> buffer = default;
						buffer[0] = ("UserId", LaunchSubPackageHttpData.UserId);
						buffer[1] = ("Sex", LaunchSubPackageHttpData.Sex);
						buffer[2] = ("NeedConfirmQuestIdSet", ResourceUpdateUtils.FormatLogList(LaunchSubPackageHttpData.NeedConfirmQuestIdSet));
						buffer[3] = ("FinishQuestIdSet", ResourceUpdateUtils.FormatLogList(LaunchSubPackageHttpData.FinishQuestIdSet));
						buffer[4] = ("CurrentBlockIdSet", ResourceUpdateUtils.FormatLogList(LaunchSubPackageHttpData.CurrentBlockIdSet));
						buffer[5] = ("Mp4FinishQuestFlag", ResourceUpdateUtils.FormatLogList(LaunchSubPackageHttpData.Mp4FinishQuestFlag));
						buffer[6] = ("Positions", ResourceUpdateUtils.FormatLogList(list));
						buffer[7] = ("CurRecallId", LaunchSubPackageHttpData.CurRecallId);
						instance.Info("HotFix阶段获取分包Http-成功", buffer);
						HotPatchLogReport.Instance.ReportLoginProcessLink(LauncherSdk.Get().LauncherTraceId, HandleLoginData.Uid, HandleLoginData.UserName, "success_hotfix_login_http", result.Code);
						ContinueLauncherSdkLogin(isSuccess: true);
					}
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
	private struct _003CInit_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixManager _003C_003E4__this;

		public UObject worldContextObject;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixManager CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals9.HotFixView = new HotFixUiView();
					UniTask val = CS_0024_003C_003E8__locals9.HotFixView.InitAsync(worldContextObject);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__37>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals9.HotFixView.SetLoginInButtonActive(bEnable: false);
				CS_0024_003C_003E8__locals9.HotFixView.SetMaskButtonCallBack(() =>
				{
					if (CS_0024_003C_003E8__locals9.HasDialogBeenShowed)
					{
						CS_0024_003C_003E8__locals9.HotFixView.SetConfirmationItemActive(value: true);
					}
					else
					{
						HotFixUiView? hotFixView = CS_0024_003C_003E8__locals9.HotFixView;
						if (hotFixView != null && hotFixView.GetLoginButtonActive())
						{
							LauncherLog.Instance.Info("HotFixView-MaskButtonCallBack", default(ReadOnlySpan<(string, object)>));
							CS_0024_003C_003E8__locals9.HotFixView?.OnBtnLoginClick();
						}
					}
				});
				GetLoginSubPackageDownLoadHttpTimes = 0;
				SdkLoginHotFixManagerHandle = CS_0024_003C_003E8__locals9;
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
	private struct _003CInitConfirmItemLeftRight_003Ed__79 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HotFixManager _003C_003E4__this;

		public bool canCloseOff;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixManager hotFixManager = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					HotFixManager hotFixManager2 = _003C_003E4__this;
					hotFixManager.HotFixView.SetConfirmationLeftButtonActive(value: true);
					hotFixManager.HotFixView.SetConfirmationRightButtonActive(value: true);
					hotFixManager.HotFixView.SetConfirmationMiddleButtonActive(value: false);
					hotFixManager.HotFixView.SetConfirmationItemActive(value: true);
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					hotFixManager.HotFixView.SetConfirmationLeftButtonCallBack(() =>
					{
						hotFixManager2.CloseConfirmation();
						tcs.TrySetResult(false);
					});
					hotFixManager.HotFixView.SetConfirmationRightButtonCallBack(() =>
					{
						hotFixManager2.CloseConfirmation();
						tcs.TrySetResult(true);
					});
					if (canCloseOff)
					{
						hotFixManager.HotFixView.SetConfirmationCloseButtonCallBack(() =>
						{
							//IL_001c: Unknown result type (might be due to invalid IL or missing references)
							hotFixManager2.CloseConfirmation();
							hotFixManager2.ShowInfo(false, "DownloadContinue");
						});
					}
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitConfirmItemLeftRight_003Ed__79>(ref val, ref this);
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
	private struct _003CInitConfirmItemMiddle_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HotFixManager _003C_003E4__this;

		public bool canCloseOff;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixManager hotFixManager = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					HotFixManager hotFixManager2 = _003C_003E4__this;
					hotFixManager.HotFixView.SetConfirmationLeftButtonActive(value: false);
					hotFixManager.HotFixView.SetConfirmationRightButtonActive(value: false);
					hotFixManager.HotFixView.SetConfirmationMiddleButtonActive(value: true);
					hotFixManager.HotFixView.SetConfirmationItemActive(value: true);
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					hotFixManager.HotFixView.SetConfirmationMiddleButtonCallBack(() =>
					{
						hotFixManager2.CloseConfirmation();
						tcs.TrySetResult(true);
					});
					if (canCloseOff)
					{
						hotFixManager.HotFixView.SetConfirmationCloseButtonCallBack(() =>
						{
							//IL_001c: Unknown result type (might be due to invalid IL or missing references)
							hotFixManager2.CloseConfirmation();
							hotFixManager2.ShowInfo(false, "DownloadContinue");
						});
					}
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitConfirmItemMiddle_003Ed__80>(ref val, ref this);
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
	private struct _003CSdkLogin_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action callBack;

		public bool isFormView;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0114;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01de;
				}
				if (UKuroVariableFunctionLibrary.HasStringValue("back_to_game"))
				{
					LauncherLog.Instance.Info("HotFixManager-needBackToGame为True，不执行热更登录", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					LauncherLog.Instance.Info("HotFixManager-SdkLogin", default(ReadOnlySpan<(string, object)>));
					if (GetHotFixSdkLoginState())
					{
						LauncherSdk.Get().Logout();
						SaveHotFixSdkLoginState(isLogin: false);
					}
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					UniTask task;
					if (!LauncherSdk.canUseSdk() || CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame())
					{
						LauncherLog.Instance.Info("HotFix阶段-SDK登录-SDK未开启-或者云游戏", default(ReadOnlySpan<(string, object)>));
						tcs.TrySetResult();
						task = tcs.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSdkLogin_003Ed__41>(ref val, ref this);
							return;
						}
						goto IL_0114;
					}
					LauncherLog.Instance.Info("尝试HotFix阶段进行Sdk登录", default(ReadOnlySpan<(string, object)>));
					OnSdkLoginSuccessCallBack = callBack;
					if (!isFormView)
					{
						SdkLoginPromiseResolve = () =>
						{
							tcs.TrySetResult();
						};
						LauncherSdk.Get().Login(RefreshLoginStateOnLogin);
						task = tcs.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSdkLogin_003Ed__41>(ref val, ref this);
							return;
						}
						goto IL_01de;
					}
					LauncherSdk.Get().Login(RefreshLoginStateOnLogin);
				}
				goto end_IL_0007;
				IL_0114:
				val.GetResult();
				goto end_IL_0007;
				IL_01de:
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
	private struct _003CShowDialog_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HotFixManager _003C_003E4__this;

		public string contentId;

		public string[] contentArgs;

		public string titleId;

		public bool bSelect;

		public string leftId;

		public string rightId;

		public string middleId;

		private bool _003CneedShowUploadLogToggle_003E5__2;

		private Awaiter _003C_003Eu__1;

		private bool _003Cresult_003E5__3;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_033c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0422: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_042e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0382: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_039c: Unknown result type (might be due to invalid IL or missing references)
			//IL_039e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_0409: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixManager hotFixManager = _003C_003E4__this;
			bool result;
			try
			{
				UniTask val;
				Awaiter val2;
				if (num != 0)
				{
					if ((uint)(num - 1) <= 3u)
					{
						goto IL_016a;
					}
					val = hotFixManager.WaitForLogUploadProgressClosed(contentId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowDialog_003Ed__70>(ref val2, ref this);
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
				LauncherNoticeUtils.Instance.CloseNotice(contentId);
				if (UKuroVariableFunctionLibrary.HasStringValue("back_to_game"))
				{
					UKuroAudioStatics.SetState("reconnect_auto_login", "not_in_auto_login");
					UKuroVariableFunctionLibrary.RemoveStringValue("back_to_game");
					UObject val3 = null;
					if (UKuroVariableFunctionLibrary.GetObject("loading_widget", ref val3) && val3 != null)
					{
						UUserWidget val4 = (UUserWidget)(object)((val3 is UUserWidget) ? val3 : null);
						if (val4 != null && ((UnrealObject)val4).IsValid())
						{
							UKuroVariableFunctionLibrary.RemoveObject("loading_widget");
							((UWidget)val4).RemoveFromParent();
						}
					}
				}
				if (!CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGameRunningHotPatch())
				{
					if (hotFixManager.HasDialogBeenShowed)
					{
						throw new Exception("已经有对话框，处理打开状态了，不能有新的对话框覆盖之前的。");
					}
					_003CneedShowUploadLogToggle_003E5__2 = IsErrorDialog(contentId);
					if (_003CneedShowUploadLogToggle_003E5__2)
					{
						hotFixManager.HotFixView.SetUploadLogToggleActive(active: true);
					}
					goto IL_016a;
				}
				if (contentId == ERestartTipType.HotFixComplete.ToEnumString())
				{
					AppUtil.QuitGameOnPatchSuccess(contentId);
				}
				else
				{
					AppUtil.QuitGame(contentId);
				}
				result = true;
				goto end_IL_000e;
				IL_016a:
				try
				{
					Awaiter<bool> val5;
					bool result2;
					switch (num)
					{
					default:
					{
						HotPatchLog data = new HotPatchLog
						{
							s_step_id = "start_hotpatch_dialog",
							s_step_result = LauncherJson.Stringify(new Dictionary<string, object>
							{
								{ "content", contentId },
								{ "args", contentArgs }
							})
						};
						HotPatchLogReport.Instance.Report(data);
						hotFixManager.HasDialogBeenShowed = true;
						hotFixManager.HotFixView.SetRepairButtonEnable(bEnable: true);
						_003Cresult_003E5__3 = false;
						hotFixManager.HotFixView.SetConfirmationTitle(titleId);
						hotFixManager.HotFixView.SetConfirmationContent(contentId, contentArgs);
						hotFixManager.HotFixView.SetConfirmationCloseButtonActive(value: true);
						if (bSelect)
						{
							if (CSharpScript.Launcher.Platform.Platform.Instance.IsXboxPlatform() && leftId == "HotFixQuit")
							{
								hotFixManager.HotFixView.SetConfirmationMiddleButtonText(rightId);
								val5 = hotFixManager.InitConfirmItemMiddle(canCloseOff: true).GetAwaiter();
								if (!val5.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val5;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowDialog_003Ed__70>(ref val5, ref this);
									return;
								}
								goto IL_02bf;
							}
							hotFixManager.HotFixView.SetConfirmationLeftButtonText(leftId);
							hotFixManager.HotFixView.SetConfirmationRightButtonText(rightId);
							val5 = hotFixManager.InitConfirmItemLeftRight(canCloseOff: true).GetAwaiter();
							if (!val5.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = val5;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowDialog_003Ed__70>(ref val5, ref this);
								return;
							}
							goto IL_0353;
						}
						hotFixManager.HotFixView.SetConfirmationMiddleButtonText(middleId);
						val5 = hotFixManager.InitConfirmItemMiddle(canCloseOff: true).GetAwaiter();
						if (!val5.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val5;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowDialog_003Ed__70>(ref val5, ref this);
							return;
						}
						goto IL_03d3;
					}
					case 1:
						val5 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02bf;
					case 2:
						val5 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0353;
					case 3:
						val5 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03d3;
					case 4:
						{
							val2 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_02bf:
						result2 = val5.GetResult();
						_003Cresult_003E5__3 = result2;
						goto IL_03e4;
						IL_0353:
						result2 = val5.GetResult();
						_003Cresult_003E5__3 = result2;
						goto IL_03e4;
						IL_03d3:
						result2 = val5.GetResult();
						_003Cresult_003E5__3 = result2;
						goto IL_03e4;
						IL_03e4:
						val = hotFixManager.WaitFrame();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowDialog_003Ed__70>(ref val2, ref this);
							return;
						}
						break;
					}
					val2.GetResult();
					hotFixManager.ResetDialogState();
					HotPatchLog data2 = new HotPatchLog
					{
						s_step_id = "end_hotpatch_dialog",
						s_step_result = LauncherJson.Stringify(new Dictionary<string, object>
						{
							{ "success", true },
							{
								"info",
								new Dictionary<string, object>
								{
									{ "content", contentId },
									{ "args", contentArgs },
									{ "selectRet", _003Cresult_003E5__3 }
								}
							}
						})
					};
					HotPatchLogReport.Instance.Report(data2);
					result = _003Cresult_003E5__3;
				}
				finally
				{
					if (num < 0 && _003CneedShowUploadLogToggle_003E5__2)
					{
						hotFixManager.HotFixView.SetUploadLogToggleActive(active: false);
					}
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
	private struct _003CShowEmptyInfo_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixManager hotFixManager = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					hotFixManager.ShowContainerItemAndCloseConfirmationItem();
					hotFixManager.HotFixView.SetProgressLeftActive(value: true);
					hotFixManager.HotFixView.SetProgressRightActive(value: false);
					hotFixManager.HotFixView.SetProgressLeftTipsEmpty();
					hotFixManager.HotFixView.SetProgressActive(value: false);
					UniTask val = hotFixManager.WaitFrame();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowEmptyInfo_003Ed__64>(ref val2, ref this);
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
	private struct _003CShowInfo_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixManager _003C_003E4__this;

		public string textId;

		public string[] args;

		public bool bWithProgress;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixManager hotFixManager = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					hotFixManager.ShowContainerItemAndCloseConfirmationItem();
					hotFixManager.HotFixView.SetProgressLeftActive(value: true);
					hotFixManager.HotFixView.SetProgressRightActive(value: false);
					if (!string.IsNullOrEmpty(textId))
					{
						hotFixManager.HotFixView.SetProgressLeftTips(textId, args);
					}
					if (bWithProgress)
					{
						hotFixManager.HotFixView.UpdateProgressRate(0f);
					}
					else
					{
						hotFixManager.HotFixView.SetProgressActive(value: false);
					}
					UniTask val = hotFixManager.WaitFrame();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowInfo_003Ed__63>(ref val2, ref this);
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
	private struct _003CShowPrivacyProtocolView_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HotFixManager _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixManager hotFixManager = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0123;
				}
				HotFixManager hotFixManager2 = _003C_003E4__this;
				if (!PlatformSdkManagerNew.Instance.GetPlatformSdk().NeedPrivacyProtocol())
				{
					LauncherLog.Instance.Info("PlatformSdkManagerNew.GetPlatformSdk().NeedPrivacyProtocol() false", default(ReadOnlySpan<(string, object)>));
					result = true;
				}
				else
				{
					if (!PlatformSdkManagerNew.Instance.GetPlatformSdk().GetPrivacyAgreeState())
					{
						UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
						SdkProtocolViewData data = SdkProtocolViewData.CreateViewData(() =>
						{
							LauncherLog.Instance.Info("Sdk同意协议", default(ReadOnlySpan<(string, object)>));
							hotFixManager2.HotFixView?.SetProtocolViewViewState(state: false);
							PlatformSdkManagerNew.Instance.GetPlatformSdk().SavePrivacyAgreeState(state: true);
							tcs.TrySetResult(true);
						}, () =>
						{
							LauncherLog.Instance.Info("Sdk拒绝协议", default(ReadOnlySpan<(string, object)>));
							hotFixManager2.HotFixView?.SetProtocolViewViewState(state: false);
							PlatformSdkManagerNew.Instance.GetPlatformSdk().SavePrivacyAgreeState(state: false);
							tcs.TrySetResult(false);
						});
						hotFixManager.HotFixView?.ShowProtocolView(data);
						val = tcs.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowPrivacyProtocolView_003Ed__82>(ref val, ref this);
							return;
						}
						goto IL_0123;
					}
					LauncherLog.Instance.Info("PlatformSdkManagerNew.GetPlatformSdk().GetPrivacyAgreeState() true", default(ReadOnlySpan<(string, object)>));
					result = true;
				}
				goto end_IL_000e;
				IL_0123:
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
	private struct _003CUpdatePatchDownProgress_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixManager _003C_003E4__this;

		public string sizeCurrent;

		public string sizeTotal;

		public string fileName;

		public string speedText;

		public float rate;

		public bool bNeedWait;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixManager hotFixManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0101;
				}
				hotFixManager.HotFixView.SetProgressText("PatchDownload", sizeCurrent, sizeTotal);
				hotFixManager.HotFixView.SetPatchText("PatchDownID", fileName);
				hotFixManager.HotFixView.SetSpeedText("PatchDownSpeed", speedText);
				hotFixManager.HotFixView.SetProgressActive(value: true);
				hotFixManager.HotFixView.UpdateProgressRate(rate);
				if (bNeedWait || rate >= 1f)
				{
					UniTask val2 = hotFixManager.WaitFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdatePatchDownProgress_003Ed__66>(ref val, ref this);
						return;
					}
					goto IL_0101;
				}
				goto end_IL_000e;
				IL_0101:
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
	private struct _003CUpdateProgress_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixManager _003C_003E4__this;

		public string textId;

		public string[] args;

		public float rate;

		public bool bNeedWait;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixManager hotFixManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b2;
				}
				hotFixManager.HotFixView.SetProgressLeftTips(textId, args);
				hotFixManager.HotFixView.SetProgressActive(value: true);
				hotFixManager.HotFixView.UpdateProgressRate(rate);
				if (bNeedWait || rate >= 1f)
				{
					UniTask val2 = hotFixManager.WaitFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateProgress_003Ed__65>(ref val, ref this);
						return;
					}
					goto IL_00b2;
				}
				goto end_IL_000e;
				IL_00b2:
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
	private struct _003CWaitForLogUploadProgressClosed_003Ed__71 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixManager _003C_003E4__this;

		public string pendingDialogContentId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixManager hotFixManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ce;
				}
				UUIItem val2 = (hotFixManager.HotFixView?.GetLogUploadProgressView())?.GetRootItem();
				if (val2 != null && ((UnrealObject)val2).IsValid() && val2.IsUIActiveInHierarchy())
				{
					LauncherLog.Instance.Info("[HotFixDialog] Defer dialog while log upload view is active", ("ContentId", (object)pendingDialogContentId));
					goto IL_0072;
				}
				goto end_IL_000e;
				IL_0072:
				UniTask val3 = hotFixManager.WaitFrame();
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForLogUploadProgressClosed_003Ed__71>(ref val, ref this);
					return;
				}
				goto IL_00ce;
				IL_00ce:
				val.GetResult();
				val2 = (hotFixManager.HotFixView?.GetLogUploadProgressView())?.GetRootItem();
				if (val2 != null && ((UnrealObject)val2).IsValid() && val2.IsUIActiveInHierarchy())
				{
					goto IL_0072;
				}
				LauncherLog.Instance.Info("[HotFixDialog] Resume deferred dialog after log upload view closed", ("ContentId", (object)pendingDialogContentId));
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
	private struct _003CWaitFrame_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int num;

		private int _003Cindex_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0074;
				}
				if (this.num > 0)
				{
					_003Cindex_003E5__2 = 0;
					goto IL_008b;
				}
				goto end_IL_0007;
				IL_008b:
				if (_003Cindex_003E5__2 < this.num)
				{
					UniTask val2 = UniTaskEx.NextFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitFrame_003Ed__77>(ref val, ref this);
						return;
					}
					goto IL_0074;
				}
				goto end_IL_0007;
				IL_0074:
				val.GetResult();
				_003Cindex_003E5__2++;
				goto IL_008b;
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

	private static readonly HashSet<string> ErrorDialogIds;

	private const long GB_BYTES = 1073741824L;

	private const long MB_BYTES = 1048576L;

	private const int LOGINURL_TIMEOUT = 3;

	private const int LOGIN_BUTTON_SHOW_TIME = 30;

	private const int LOGIN_SUCCESS = 1;

	private const string HOTFIX_LOGIN = "hot_fix_login";

	private HotFixUiView? HotFixView;

	private ENetworkType? NetworkType;

	private bool HasDialogBeenShowed;

	private bool HasUploadErrorLogOnClose;

	public static bool HandleAutoClear;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyList<ETier> mobileResourceQualityTiers;

	public static ETier SelectResourceQualityTier;

	public static Action<ETier, ETier>? ApplyTierChangeHandler;

	public static Action<ETier, ETier>? MobilePreDownloadApplyTierChangeHandler;

	private static HotFixManager? SdkLoginHotFixManagerHandle;

	private static Action? SdkLoginPromiseResolve;

	private static Action? OnSdkLoginSuccessCallBack;

	public static string LaunchSdkLoginServerIp;

	public static SubPackageHttpData? LaunchSubPackageHttpData;

	private static FLoginStruct? HandleLoginData;

	private static int GetLoginSubPackageDownLoadHttpTimes;

	private static ILoginServersData? SuggestSeverData;

	private static int LoginUrlPollingIndex;

	private bool SdkLoginFinish;

	public static UniTaskCompletionSource? DownLoadViewChosePromise;

	public static Action? DownLoadViewChoseDoneCallBack;

	public static UniTaskCompletionSource? FreeSpaceCheckPromise;

	public static Action? FreeSpaceCheckDoneCallBack;

	public static EVideoResSizeType DownLoadType;

	public static EResUpdateType ResDownLoadType;

	public static long NeedDownLoadByte;

	public static ETier LocalResourceQualityTier => RemoteInfo.Instance.ActiveTier;

	public static FLoginStruct? LoginData => HandleLoginData;

	static HotFixManager()
	{
		HandleAutoClear = false;
		mobileResourceQualityTiers = new ETier[2]
		{
			ETier.SD,
			ETier.HD
		};
		ApplyTierChangeHandler = null;
		MobilePreDownloadApplyTierChangeHandler = null;
		SdkLoginHotFixManagerHandle = null;
		SdkLoginPromiseResolve = null;
		OnSdkLoginSuccessCallBack = null;
		LaunchSdkLoginServerIp = "";
		LaunchSubPackageHttpData = null;
		HandleLoginData = null;
		GetLoginSubPackageDownLoadHttpTimes = 0;
		SuggestSeverData = null;
		LoginUrlPollingIndex = 0;
		DownLoadViewChosePromise = null;
		DownLoadViewChoseDoneCallBack = null;
		FreeSpaceCheckPromise = null;
		FreeSpaceCheckDoneCallBack = null;
		NeedDownLoadByte = 0L;
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
		ErrorDialogIds = new HashSet<string>
		{
			"DownloadIndexFileFailed", "BinPatchFailed", "DownloadResourcePatchFailed", "MoveFilesFailed", "EvaluateDownloadResourcePatchFailed", "NetworkDetection_Http_Wrong", "NetworkDetection_Udp_Wrong", "GetResourceInfoFailed", "ValidateResourceFailed", "ResolveIndexFileFailed",
			"NetworkDetection_Domain_Wrong", "GetRemoteConfigFailed", "GetRemoteVersionFailed"
		};
	}

	public static void CreateStaticDefaultValue()
	{
		DownLoadType = EVideoResSizeType.StartMaxNeed;
		ResDownLoadType = EResUpdateType.Max;
		SelectResourceQualityTier = ETier.None;
		ApplyTierChangeHandler = null;
	}

	public static void ResetStaticDefaultValue()
	{
		DownLoadViewChosePromise = null;
		DownLoadViewChoseDoneCallBack = null;
		FreeSpaceCheckPromise = null;
		FreeSpaceCheckDoneCallBack = null;
		DownLoadType = EVideoResSizeType.StartMaxNeed;
		NeedDownLoadByte = 0L;
		SdkLoginHotFixManagerHandle = null;
		SdkLoginPromiseResolve = null;
		OnSdkLoginSuccessCallBack = null;
		LaunchSdkLoginServerIp = "";
		LaunchSubPackageHttpData = null;
		HandleLoginData = null;
		GetLoginSubPackageDownLoadHttpTimes = 0;
		SuggestSeverData = null;
		LoginUrlPollingIndex = 0;
		ResDownLoadType = EResUpdateType.Max;
		HandleAutoClear = false;
		SelectResourceQualityTier = ETier.None;
		ApplyTierChangeHandler = null;
		MobilePreDownloadApplyTierChangeHandler = null;
	}

	public void SetNetworkType(ENetworkType networkType)
	{
		NetworkType = networkType;
	}

	public ENetworkType? GetNetworkType()
	{
		return NetworkType;
	}

	public static IReadOnlyList<ETier> GetSupportedResourceQualityTiers()
	{
		return LauncherDeviceTierLib.GetDeviceSupportTiers();
	}

	public static bool IsResourceQualityTierSupported(ETier tier)
	{
		foreach (ETier supportedResourceQualityTier in GetSupportedResourceQualityTiers())
		{
			if (supportedResourceQualityTier == tier)
			{
				return true;
			}
		}
		return false;
	}

	public static ETier GetRecommendTier()
	{
		return LauncherDeviceTierLib.GetRecommendedTier();
	}

	public static bool IsMobileHighEndDevice()
	{
		return LauncherDeviceTierLib.GetDeviceSupportTiers().Count > 1;
	}

	public static bool IsTierEnabled()
	{
		return RemoteInfo.Instance.IsResourceQualityTierEnabled();
	}

	public static ETier GetLocalResourceQualityTier()
	{
		return LauncherDeviceTierLib.GetActiveTier();
	}

	public static ETier? GetTargetResourceQualityTier()
	{
		int? deviceSaved = LauncherStorageLib.Instance.GetDeviceSaved<int?>(ELauncherStorageDeviceKey.TargetResourceQualityTier);
		if (deviceSaved.HasValue)
		{
			return (ETier)deviceSaved.Value;
		}
		return null;
	}

	public static void SetTargetResourceQualityTier(ETier tier)
	{
		LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.TargetResourceQualityTier, (int)tier);
	}

	public static string? GetResourceQualityTierLabelOf(ETier? tier)
	{
		return tier switch
		{
			ETier.UHD => EResourceQualityTierLabel.Ultimate.ToEnumString(), 
			ETier.HD => EResourceQualityTierLabel.HD.ToEnumString(), 
			ETier.SD => EResourceQualityTierLabel.Smooth.ToEnumString(), 
			_ => null, 
		};
	}

	public static string? GetLocalResourceQualityTierLabel()
	{
		return GetResourceQualityTierLabelOf(LocalResourceQualityTier);
	}

	public static EResourceQualityTierTextId GetResourceQualityTierTextId(ETier tier)
	{
		return tier switch
		{
			ETier.UHD => EResourceQualityTierTextId.Ultimate, 
			ETier.HD => EResourceQualityTierTextId.HD, 
			_ => EResourceQualityTierTextId.Smooth, 
		};
	}

	public static string GetResourceQualityTierName(ETier tier)
	{
		return LauncherConfigLib.Instance.GetHotPatchText(GetResourceQualityTierTextId(tier).ToEnumString()) ?? "";
	}

	public static long GetResourceQualityTierInstalledSize(ETier tier)
	{
		return ResourceDiffUpdaterManager.Instance.GetTierPacksSavedSize(tier);
	}

	public static string ByteToGbNumber(long byteValue)
	{
		double num = byteValue;
		if (num <= 0.0)
		{
			return "0";
		}
		return (num / 1073741824.0).ToString("0.##");
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__37))]
	public UniTask Init(UObject worldContextObject)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.worldContextObject = worldContextObject;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSdkLogin_003Ed__41))]
	public static UniTask SdkLogin(Action callBack, bool isFormView = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSdkLogin_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.callBack = callBack;
		obj.isFormView = isFormView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSdkLogin_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void RefreshLoginStateOnLogin(FLoginStruct data)
	{
		if (SdkLoginPromiseResolve == null)
		{
			LauncherLog.Instance.Error("触发HotFix阶段Sdk登录回调时，SdkLoginPromiseResolve为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (data.LoginCode < 1)
		{
			LauncherLog.Instance.Warn("HotFix阶段进行Sdk登录失败 - 直接全量下载资源", default(ReadOnlySpan<(string, object)>));
			LaunchSubPackageHttpData = null;
			SdkLoginPromiseResolve?.Invoke();
			return;
		}
		LauncherLog.Instance.Info("HotFix阶段进行Sdk登录成功", default(ReadOnlySpan<(string, object)>));
		SaveHotFixSdkLoginState(isLogin: true);
		OnSdkLoginSuccessCallBack?.Invoke();
		OnSdkLoginSuccessCallBack = null;
		HandleLoginData = data;
		if (!ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			LauncherLog.Instance.Info("HotFix阶段进行Sdk登录成功后 - 分包灰度未命中", default(ReadOnlySpan<(string, object)>));
			SdkLoginPromiseResolve?.Invoke();
		}
		else
		{
			RequestSuggestServerData();
		}
	}

	public static void SaveHotFixSdkLoginState(bool isLogin)
	{
		if (UKuroVariableFunctionLibrary.HasBoolValue("hot_fix_login"))
		{
			UKuroVariableFunctionLibrary.RemoveBoolValue("hot_fix_login");
		}
		UKuroVariableFunctionLibrary.SetBoolValue("hot_fix_login", isLogin);
	}

	public static bool GetHotFixSdkLoginState()
	{
		if (!UKuroVariableFunctionLibrary.HasBoolValue("hot_fix_login"))
		{
			return false;
		}
		bool result = false;
		if (!UKuroVariableFunctionLibrary.GetBoolValue("hot_fix_login", ref result))
		{
			return false;
		}
		return result;
	}

	private static void RequestSuggestServerData()
	{
		if ((UnrealScriptStructProxy)(object)HandleLoginData == (UnrealScriptStructProxy)null)
		{
			LauncherLog.Instance.Error("HotFix阶段RequestSuggestServerData失败，没有登录数据", default(ReadOnlySpan<(string, object)>));
			LaunchSubPackageHttpData = null;
			SdkLoginPromiseResolve();
			return;
		}
		LauncherServer.Instance.RequestSuggestServerData(HandleLoginData.Uid, HandleLoginData.UserName, HandleLoginData.Token, (ILoginServersData result) =>
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			LauncherLog.Instance.Info("HotFix阶段获取推荐服务器", ("result", (object)result.name));
			SuggestSeverData = result;
			LoginUrlPollingIndex = 0;
			GetLoginSubPackageDownLoadHttp();
		});
	}

	[AsyncStateMachine(typeof(_003CGetLoginSubPackageDownLoadHttp_003Ed__54))]
	private static UniTask GetLoginSubPackageDownLoadHttp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetLoginSubPackageDownLoadHttp_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetLoginSubPackageDownLoadHttp_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void ContinueLauncherSdkLogin(bool isSuccess)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (!isSuccess)
		{
			HotFixManager? sdkLoginHotFixManagerHandle = SdkLoginHotFixManagerHandle;
			if (sdkLoginHotFixManagerHandle == null)
			{
				return;
			}
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(sdkLoginHotFixManagerHandle.ShowDialog(true, "HotFixTipsTitle", "SubPackageHttp_Fail_Content", "SubPackageHttp_Fail_ButtonText_0", "SubPackageHttp_Fail_ButtonText_1", null), (Action<bool>)((bool result) =>
			{
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				if (!result)
				{
					LauncherLog.Instance.Info("HotFix阶段获取分包资源Http失败，直接全量下载", default(ReadOnlySpan<(string, object)>));
					LaunchSubPackageHttpData = null;
					SdkLoginPromiseResolve();
				}
				else
				{
					LauncherLog.Instance.Info("HotFix阶段获取分包资源Http失败，尝试重新获取HTTP", default(ReadOnlySpan<(string, object)>));
					LoginUrlPollingIndex++;
					GetLoginSubPackageDownLoadHttp();
				}
			})));
		}
		else
		{
			LauncherLog.Instance.Info("HotFix阶段登录-等待Promise结束", ("Resolve", (object)SdkLoginPromiseResolve));
			SdkLoginPromiseResolve();
		}
	}

	public void RefreshViewLoginStateBeforeLogin()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		SdkLoginFinish = false;
		UniTaskExtensions.ContinueWith(WaitFrame(30), (Action)(() =>
		{
			if (!SdkLoginFinish)
			{
				HotFixView.SetProgressActive(value: false);
				HotFixView.RefreshLoginStateBeforeLogin();
			}
		}));
	}

	public void RefreshViewLoginStateOnLoginSuccess()
	{
		SdkLoginFinish = true;
		HotFixView.RefreshLoginStateOnLoginSuccess();
	}

	public static string BuildSubPackageHttp(string uId, string userName, string token)
	{
		string serverPort = GetServerPort();
		string launchSdkLoginServerIp = LaunchSdkLoginServerIp;
		string value = Uri.EscapeDataString(userName);
		string item = UKuroStaticLibrary.HashStringWithSHA1(token);
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("uId", uId);
		buffer[1] = ("userName", userName);
		buffer[2] = ("token", item);
		instance.Info("BuildSubPackageHttp", buffer);
		FBasicInfo basicInfo = UKuroSDKManager.GetBasicInfo();
		string value2 = ((basicInfo != null) ? basicInfo.DeviceId : null);
		string value3 = (launchSdkLoginServerIp.StartsWith("http") ? launchSdkLoginServerIp : ("http://" + launchSdkLoginServerIp + ":" + serverPort));
		return $"{value3}/api/getResourcePackageInfo?loginType=1&userId={uId}&userName={value}&token={token}&deviceId={value2}&loginTraceId={LauncherSdk.Get().LauncherTraceId}";
	}

	public static string GetServerPort()
	{
		string result = "5500";
		string[] array = UKismetSystemLibrary.GetCommandLine().Split(' ');
		int num = -1;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == "-LocalGameServerStartPort")
			{
				num = i;
				break;
			}
		}
		if (num == -1 || num + 1 >= array.Length || !int.TryParse(array[num + 1], out var result2))
		{
			return result;
		}
		return (result2 + 1).ToString();
	}

	[AsyncStateMachine(typeof(_003CCloseHotFix_003Ed__61))]
	public UniTask CloseHotFix()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseHotFix_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseHotFix_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Destroy()
	{
		HotFixView.Destroy();
		HotFixView = null;
	}

	[AsyncStateMachine(typeof(_003CShowInfo_003Ed__63))]
	public UniTask ShowInfo(bool bWithProgress, string? textId, params string[] args)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CShowInfo_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bWithProgress = bWithProgress;
		obj.textId = textId;
		obj.args = args;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowInfo_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowEmptyInfo_003Ed__64))]
	public UniTask ShowEmptyInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowEmptyInfo_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowEmptyInfo_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateProgress_003Ed__65))]
	public UniTask UpdateProgress(bool bNeedWait, float rate, string textId, params string[] args)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateProgress_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bNeedWait = bNeedWait;
		obj.rate = rate;
		obj.textId = textId;
		obj.args = args;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateProgress_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdatePatchDownProgress_003Ed__66))]
	public UniTask UpdatePatchDownProgress(bool bNeedWait, float rate, string fileName, string speedText, string sizeCurrent, string sizeTotal)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdatePatchDownProgress_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bNeedWait = bNeedWait;
		obj.rate = rate;
		obj.fileName = fileName;
		obj.speedText = speedText;
		obj.sizeCurrent = sizeCurrent;
		obj.sizeTotal = sizeTotal;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdatePatchDownProgress_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShowToolView()
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("value", true);
		buffer[1] = ("this.HotFixView", HotFixView);
		instance.Info("SetToolWindowActive", buffer);
		HotFixView.SetToolWindowActive(value: true);
	}

	public void SetDownLoadActive(bool value)
	{
		HotFixView.SetDownLoadActive(value);
	}

	public void SetFreeSpaceTipsPopActive(bool value)
	{
		HotFixView.SetFreeSpaceTipsPopActive(value);
	}

	[AsyncStateMachine(typeof(_003CShowDialog_003Ed__70))]
	public UniTask<bool> ShowDialog(bool bSelect, string titleId, string contentId, string? leftId, string? rightId, string? middleId, params string[] contentArgs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		_003CShowDialog_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.bSelect = bSelect;
		obj.titleId = titleId;
		obj.contentId = contentId;
		obj.leftId = leftId;
		obj.rightId = rightId;
		obj.middleId = middleId;
		obj.contentArgs = contentArgs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowDialog_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForLogUploadProgressClosed_003Ed__71))]
	private UniTask WaitForLogUploadProgressClosed(string pendingDialogContentId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForLogUploadProgressClosed_003Ed__71 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pendingDialogContentId = pendingDialogContentId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForLogUploadProgressClosed_003Ed__71>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static bool IsErrorDialog(string contentId)
	{
		return ErrorDialogIds.Contains(contentId);
	}

	private void ResetDialogState()
	{
		HasDialogBeenShowed = false;
		HasUploadErrorLogOnClose = false;
		HotFixView.SetConfirmationItemActive(value: false);
		HotFixView.SetRepairButtonEnable(bEnable: false);
	}

	private void UploadErrorLog()
	{
		LauncherLogUploadView logUploadProgressView = HotFixView.GetLogUploadProgressView();
		if (logUploadProgressView != null)
		{
			logUploadProgressView.AutoStartUpload = true;
			HotFixView.SetLogUploadProgressActive(value: true);
		}
	}

	public void ShowNoticeWindow(string? logMsg = null)
	{
		LauncherNoticeUtils.Instance.OpenNotice(logMsg);
	}

	public static void ShowNoticeWindowByUser()
	{
		LauncherNoticeUtils.Instance.OpenNoticeByUser();
	}

	[AsyncStateMachine(typeof(_003CWaitFrame_003Ed__77))]
	public UniTask WaitFrame(int num = 1)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitFrame_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.num = num;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitFrame_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowContainerItemAndCloseConfirmationItem()
	{
		HotFixView.SetContainerItemActive(value: true);
		HotFixView.SetConfirmationItemActive(value: false);
	}

	[AsyncStateMachine(typeof(_003CInitConfirmItemLeftRight_003Ed__79))]
	private UniTask<bool> InitConfirmItemLeftRight(bool canCloseOff)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitConfirmItemLeftRight_003Ed__79 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.canCloseOff = canCloseOff;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitConfirmItemLeftRight_003Ed__79>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitConfirmItemMiddle_003Ed__80))]
	private UniTask<bool> InitConfirmItemMiddle(bool canCloseOff)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitConfirmItemMiddle_003Ed__80 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.canCloseOff = canCloseOff;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitConfirmItemMiddle_003Ed__80>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CloseConfirmation()
	{
		if (HotFixView.GetUploadLogToggleOn() && !HasUploadErrorLogOnClose)
		{
			HasUploadErrorLogOnClose = true;
			UploadErrorLog();
		}
		HotFixView.SetConfirmationItemActive(value: false);
	}

	[AsyncStateMachine(typeof(_003CShowPrivacyProtocolView_003Ed__82))]
	public UniTask<bool> ShowPrivacyProtocolView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowPrivacyProtocolView_003Ed__82 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowPrivacyProtocolView_003Ed__82>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void SetLocalText(UUIText uiText, string? textTableId, params string[] args)
	{
		string hotPatchText = LauncherConfigLib.Instance.GetHotPatchText(textTableId);
		if (hotPatchText == null)
		{
			uiText.SetText("", true);
			return;
		}
		string text = hotPatchText;
		if (args != null)
		{
			for (int i = 0; i < args.Length; i++)
			{
				string separator = args[i];
				string separator2 = $"{{{i}}}";
				text = string.Join(separator, text.Split(separator2));
			}
		}
		uiText.SetText(text, true);
	}

	public void TryShowNoticeBtn()
	{
		bool noticeBtnActive = LauncherNoticeUtils.Instance.CheckGrayBoxHit();
		HotFixView?.SetNoticeBtnActive(noticeBtnActive);
	}

	public static string ByteConverter(long byte_)
	{
		if (byte_ < 0)
		{
			return "<0.01MB";
		}
		double num = byte_;
		double num2 = 1073741824.0;
		double num3 = ((num >= num2) ? (num / 1073741824.0) : (num / 1048576.0));
		string text = ((num >= num2) ? "GB" : "MB");
		return num3.ToString("0.##") + " " + text;
	}

	public static List<int> GetCanCleanSceneIdList()
	{
		List<int> list = new List<int>();
		if (!ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			return list;
		}
		HashSet<int> coreBlockIds = ResourceDiffUpdaterManager.Instance.BlockModule.GetCoreBlockIds(ResourceDiffUpdaterManager.Instance.Context);
		foreach (DownLoadSubPackageRow item in PackSelectionTables.DownLoadSubPackageTableInstance.GetAll())
		{
			if (item.Type != 2)
			{
				continue;
			}
			bool flag = false;
			foreach (int item2 in item.Area)
			{
				if (coreBlockIds.Contains(item2))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(item.Id);
			}
		}
		return list;
	}

	public static long GetCanCleanVideoSpace()
	{
		HashSet<int> unusedVideos = ResourceDiffUpdaterManager.Instance.VideoModule.GetUnusedVideos(ResourceDiffUpdaterManager.Instance.Context.FinishedQuests);
		return ResourceDiffUpdaterManager.Instance.VideoModule.GetLocalSizeByVideoIds(unusedVideos);
	}

	public static long GetSubPackageSpace(int packId)
	{
		List<int> obj = PackSelectionTables.DownLoadSubPackageTableInstance.GetById(packId)?.Area ?? new List<int>();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (int item in obj)
		{
			string blockPackName = ResourceDiffUpdaterManager.Instance.BlockModule.GetBlockPackName(item);
			if (blockPackName != null)
			{
				hashSet.Add(blockPackName);
			}
		}
		return ResourceDiffUpdaterManager.Instance.BlockModule.GetLocalSize(new List<string>(hashSet));
	}

	public static long GetAllCanClearSpace()
	{
		List<int> canCleanSceneIdList = GetCanCleanSceneIdList();
		long num = 0L;
		foreach (int item in canCleanSceneIdList)
		{
			num += GetSubPackageSpace(item);
		}
		long canCleanVideoSpace = GetCanCleanVideoSpace();
		num += canCleanVideoSpace;
		return num + GetAllCanClearVoiceSpace();
	}

	public static long GetAllCanClearVoiceSpace()
	{
		if (!ResourceDiffUpdaterManager.Instance.VoiceModule.IsVoiceClearEnable())
		{
			return 0L;
		}
		long num = 0L;
		string packageAudioLanguage = LauncherLanguageLib.Instance.GetPackageAudioLanguage();
		IReadOnlyList<LaunchLangDefine> allLanguageDefines = LauncherLanguageLib.Instance.GetAllLanguageDefines();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (LaunchLangDefine item in allLanguageDefines)
		{
			string audioCode = item.AudioCode;
			if (hashSet.Contains(audioCode))
			{
				continue;
			}
			hashSet.Add(audioCode);
			if (!(audioCode == packageAudioLanguage))
			{
				LanguageUpdater updater = LanguageUpdateManager.Instance.GetUpdater(audioCode);
				if (updater != null && updater.Status == ELanguageDownloadStatus.Done && ResourceDiffUpdaterManager.Instance.VoiceModule.GetLocalSizeByAudioCode(audioCode) > 0)
				{
					num += updater.TotalDiskSize;
				}
			}
		}
		return num;
	}

	public static void ClearSubPackage(List<int> sceneIdList, bool clearVideo)
	{
		long num = (clearVideo ? GetCanCleanVideoSpace() : 0);
		foreach (int sceneId in sceneIdList)
		{
			num += GetSubPackageSpace(sceneId);
		}
		List<MobileResCleanUpStateLogContentData> list = new List<MobileResCleanUpStateLogContentData>();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (int sceneId2 in sceneIdList)
		{
			foreach (int item in PackSelectionTables.DownLoadSubPackageTableInstance.GetById(sceneId2).Area)
			{
				string blockPackName = ResourceDiffUpdaterManager.Instance.BlockModule.GetBlockPackName(item);
				if (blockPackName != null)
				{
					hashSet.Add(blockPackName);
					MobileResCleanUpStateLogContentData mobileResCleanUpStateLogContentData = new MobileResCleanUpStateLogContentData();
					mobileResCleanUpStateLogContentData.Type = 1;
					mobileResCleanUpStateLogContentData.Id = item;
					list.Add(mobileResCleanUpStateLogContentData);
				}
			}
		}
		ResourceDiffUpdaterManager.Instance.BlockModule.Delete(new List<string>(hashSet));
		if (clearVideo)
		{
			HashSet<int> unusedVideos = ResourceDiffUpdaterManager.Instance.VideoModule.GetUnusedVideos(ResourceDiffUpdaterManager.Instance.Context.FinishedQuests);
			foreach (int item2 in unusedVideos)
			{
				MobileResCleanUpStateLogContentData mobileResCleanUpStateLogContentData2 = new MobileResCleanUpStateLogContentData();
				mobileResCleanUpStateLogContentData2.Type = 2;
				mobileResCleanUpStateLogContentData2.Id = item2;
				list.Add(mobileResCleanUpStateLogContentData2);
			}
			ResourceDiffUpdaterManager.Instance.VideoModule.DeleteByVideoIds(unusedVideos);
		}
		int cleanUpSpace = (int)(num / 1048576);
		FLoginStruct? loginData = LoginData;
		new MobileResCleanUpStateLog(cleanUpSpace, ((loginData != null) ? loginData.Uid : null) ?? "", ResourceDiffUpdaterManager.Instance.TraceId.ToString(), list, 1).Report();
		FLoginStruct? loginData2 = LoginData;
		new MobileResCleanUpFinishStateLog(((loginData2 != null) ? loginData2.Uid : null) ?? "", ResourceDiffUpdaterManager.Instance.TraceId.ToString()).Report();
	}
}
