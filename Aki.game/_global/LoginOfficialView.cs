using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LoginOfficialView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum ELoginOfficialChildCom
	{
		FullLoginBtn,
		LogoutBtn,
		RepairBtn,
		LoginBtn,
		AgeTipButton,
		LockExtendToggle,
		UserButton,
		SecretButton,
		ChildPrivacyButton,
		VersionText,
		LoginText,
		NoticeBtn,
		ExitGameButton,
		NoticeRedPoint,
		ServerBtn,
		ServerName,
		CopyRightItem,
		LoginLogo,
		EnterGameItem,
		MobilePreDownloadBtn,
		QRCodeLoginBtn,
		DownLoadBtn,
		DownLoadItem,
		DownLoadBarSprite,
		DownLoadProgressText,
		DownLoadSpeedText,
		PatchText,
		MenuBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBindAccountWithRegion_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ee;
				}
				if (KuroSdkController.Instance.CheckIfSingleServerAfterSelect())
				{
					if (!(LoginServerModel.Instance.OnlyRegion != ""))
					{
						UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
						ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.XboxBindAccountWithRegionConfirm)
						{
							FunctionMap = 
							{
								[2] = () =>
								{
									//IL_002e: Unknown result type (might be due to invalid IL or missing references)
									//IL_0052: Unknown result type (might be due to invalid IL or missing references)
									UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(KuroSdkController.Instance.SaveSingleServerRegion(1, LoginServerModel.Instance.GetCurrentSelectServerRegion(), LoginModel.Instance.GetLoginUid(), LoginModel.Instance.GetLoginUserName(), LoginModel.Instance.GetLoginToken()), (Action<bool>)((bool success) =>
									{
										tcs.TrySetResult(success);
									})));
								},
								[1] = () =>
								{
									tcs.TrySetResult(false);
								}
							}
						};
						ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
						val = tcs.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CBindAccountWithRegion_003Ed__30>(ref val, ref this);
							return;
						}
						goto IL_00ee;
					}
					result = true;
				}
				else
				{
					result = true;
				}
				goto end_IL_0007;
				IL_00ee:
				result = val.GetResult();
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
	[CompilerGenerated]
	private struct _003COnAfterShowStartSdkLogin_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoginOfficialView _003C_003E4__this;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginOfficialView loginOfficialView = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_003e;
				}
				if (PlatformSdkManagerNew.Instance.IsSdkOn)
				{
					Log.Instance.Info((ELogModule)57, (ELogAuthor)16, "LoginProcedure-SdkLoginNew-SDK登录", default(ReadOnlySpan<(string, object)>));
					goto IL_003e;
				}
				goto end_IL_000e;
				IL_003e:
				try
				{
					Awaiter<int> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ba;
					}
					if (num != 1)
					{
						if (LoginModel.Instance.ThirdGameAutoLoginId == "-1")
						{
							val = LoginController.Instance.SdkLoginNew().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003COnAfterShowStartSdkLogin_003Ed__29>(ref val, ref this);
								return;
							}
							goto IL_00ba;
						}
						Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "PS5 PlaySession 直接启动 - 模拟点击登录按钮1", default(ReadOnlySpan<(string, object)>));
						val = LoginController.Instance.SdkLoginNew().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003COnAfterShowStartSdkLogin_003Ed__29>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					if (val.GetResult() == 0)
					{
						UniTaskExtensions.Forget(loginOfficialView.TryLogin(isFromClick: false));
					}
					goto end_IL_003e;
					IL_00ba:
					val.GetResult();
					end_IL_003e:;
				}
				finally
				{
					if (num < 0 && loginOfficialView.IsSdkLoginInFlight)
					{
						loginOfficialView.IsSdkLoginInFlight = false;
						loginOfficialView.RefreshMenuBtnState();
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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoginOfficialView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginOfficialView loginOfficialView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					loginOfficialView.PreDownloadItem = new PreDownloadButtonItemA();
					UniTask val = loginOfficialView.PreDownloadItem.CreateThenShowByActorAsync(((UActorComponent)loginOfficialView.GetItem(19)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
	private struct _003COnSdkLoginSuccess_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoginOfficialView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginOfficialView loginOfficialView = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0078;
				}
				if (BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip())
				{
					Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "SdkLogin登录成功-iOS审核跳过核心包下载", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
					{
						loginOfficialView.IsPostSdkLoginPending = true;
						loginOfficialView.RefreshMenuBtnState();
						goto IL_0078;
					}
					Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "SdkLogin登录成功-分包灰度未命中", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_0078:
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
							goto IL_01b2;
						}
						Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "SdkLogin登录成功-获取HTTP", default(ReadOnlySpan<(string, object)>));
						val2 = LoginController.Instance.GetSubPackageHttp();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnSdkLoginSuccess_003Ed__44>(ref val, ref this);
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
					HotFixManager.LaunchSubPackageHttpData = LoginController.Instance.GameSubPackageHttpData;
					ResourceDiffUpdaterManager.Instance.UpdatePlayerInfoFromHttpData(LoginController.Instance.GameSubPackageHttpData, LoginController.Instance.GameSubPackageHttpData?.UserId.ToString());
					Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "SdkLogin登录成功-创建下载器", default(ReadOnlySpan<(string, object)>));
					val2 = SubPackageDownLoadModel.Instance.InitGameCoreUpdater();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnSdkLoginSuccess_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_01b2;
					IL_01b2:
					val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						loginOfficialView.IsPostSdkLoginPending = false;
						loginOfficialView.RefreshMenuBtnState();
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
	private struct _003CTryLogin_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoginOfficialView _003C_003E4__this;

		public bool isFromClick;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginOfficialView CS_0024_003C_003E8__locals24 = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0130;
				}
				if (!CS_0024_003C_003E8__locals24.IsAgree)
				{
					GenericPromptController.Instance.ShowPromptByCode("AgreementTips");
				}
				else if (LoginModel.Instance.IsSdkLoggingIn())
				{
					Log.Instance.Info((ELogModule)57, (ELogAuthor)16, "LoginProcedure-点击登录按钮-重复点击SDK登录", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (!LoginModel.Instance.IsSdkLogout())
					{
						goto IL_00dd;
					}
					if (KuroSdkController.Instance.CanUseSdk())
					{
						LoginController.Instance.LogLoginProcessLink(LoginDefine.ELoginStatus.SDKLoginBefore, (ErrorCode)0);
						CS_0024_003C_003E8__locals24.IsSdkLoginInFlight = true;
						CS_0024_003C_003E8__locals24.RefreshMenuBtnState();
						LoginController.Instance.OpenSdkLoginView();
					}
					else
					{
						if (!PlatformSdkManagerNew.Instance.IsSdkOn)
						{
							goto IL_00dd;
						}
						LoginController.Instance.LogLoginProcessLink(LoginDefine.ELoginStatus.SDKLoginBefore, (ErrorCode)0);
						CS_0024_003C_003E8__locals24.IsSdkLoginInFlight = true;
						CS_0024_003C_003E8__locals24.RefreshMenuBtnState();
						UniTaskExtensions.Forget<int>(LoginController.Instance.SdkLoginNew());
					}
				}
				goto end_IL_000e;
				IL_00dd:
				bool flag;
				if (LoginModel.Instance.IsLoginStatus(LoginDefine.ELoginStatus.Init))
				{
					if (isFromClick)
					{
						HotPatchLogReport.Instance.ReportStartupTiming((EStartupTimingStep)10, (string)null);
					}
					CS_0024_003C_003E8__locals24.IsBindRegionPending = true;
					CS_0024_003C_003E8__locals24.RefreshMenuBtnState();
					flag = false;
					goto IL_0130;
				}
				Log.Instance.Info((ELogModule)57, (ELogAuthor)16, "LoginProcedure-点击登录按钮-重复点击", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0130:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = CS_0024_003C_003E8__locals24.BindAccountWithRegion().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryLogin_003Ed__32>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					flag = val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						CS_0024_003C_003E8__locals24.IsBindRegionPending = false;
						CS_0024_003C_003E8__locals24.RefreshMenuBtnState();
					}
				}
				if (!flag)
				{
					GenericPromptController.Instance.ShowPromptByCode("BindAccountWithRegionFailed");
				}
				else
				{
					Log.Instance.Info((ELogModule)57, (ELogAuthor)16, "LoginProcedure-点击登录按钮", default(ReadOnlySpan<(string, object)>));
					if (isFromClick)
					{
						UiInteractLogReport.ReportSpaceKeyInteract(EUiInteractSpaceKeyType.Login);
					}
					CS_0024_003C_003E8__locals24.IsCharacterLoginInFlight = true;
					CS_0024_003C_003E8__locals24.RefreshMenuBtnState();
					UniTaskExtensions.Forget<bool>(PakKeyUpdate.Instance.CheckPakKey((Action)(() =>
					{
						//IL_0029: Unknown result type (might be due to invalid IL or missing references)
						if (VideoResUpdate.Instance.GetIsSeparateVideo())
						{
							UniTaskExtensions.Forget<bool>(PakKeyUpdate.Instance.CheckVideoPakKey((Action)(() =>
							{
								KuroSdkReport.Instance.Report((SdkReportData)(object)new SdkReportClickEnterGame(null));
								HotPatchLogReport.Instance.ReportLogin(7, "enter_game_start");
								LoginController.Instance.GetHttp(isSmokeTest: false, genLoginTraceId: false);
								CS_0024_003C_003E8__locals24.IsCharacterLoginInFlight = false;
								CS_0024_003C_003E8__locals24.RefreshMenuBtnState();
								HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("character_login", "success", "character_login", LoginModel.Instance.GetSdkLoginConfig()?.Uid, PlayerInfoModel.Instance.GetId()?.ToString(), (string)null));
							}), (Action)(() =>
							{
								CS_0024_003C_003E8__locals24.IsCharacterLoginInFlight = false;
								CS_0024_003C_003E8__locals24.RefreshMenuBtnState();
								ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ErrorCodeTips);
								string textById = TextConfig.Instance.GetTextById("NoNetwork");
								confirmBoxDataNew.SetTextArgs(textById);
								ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
							})), (Action<Exception>)((Exception ex) =>
							{
								CS_0024_003C_003E8__locals24.IsCharacterLoginInFlight = false;
								CS_0024_003C_003E8__locals24.RefreshMenuBtnState();
							}), true);
						}
						else
						{
							KuroSdkReport.Instance.Report((SdkReportData)(object)new SdkReportClickEnterGame(null));
							HotPatchLogReport.Instance.ReportLogin(7, "enter_game_start");
							LoginController.Instance.GetHttp(isSmokeTest: false, genLoginTraceId: false);
							CS_0024_003C_003E8__locals24.IsCharacterLoginInFlight = false;
							CS_0024_003C_003E8__locals24.RefreshMenuBtnState();
							HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("character_login", "success", "character_login", LoginModel.Instance.GetSdkLoginConfig()?.Uid, PlayerInfoModel.Instance.GetId()?.ToString(), (string)null));
						}
					}), (Action)(() =>
					{
						CS_0024_003C_003E8__locals24.IsCharacterLoginInFlight = false;
						CS_0024_003C_003E8__locals24.RefreshMenuBtnState();
						ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ErrorCodeTips);
						string textById = TextConfig.Instance.GetTextById("NoNetwork");
						confirmBoxDataNew.SetTextArgs(textById);
						ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
					})), (Action<Exception>)((Exception ex) =>
					{
						CS_0024_003C_003E8__locals24.IsCharacterLoginInFlight = false;
						CS_0024_003C_003E8__locals24.RefreshMenuBtnState();
					}), true);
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

	private bool IsAgree;

	private PreDownloadButtonItemA PreDownloadItem;

	private bool CurLoginState;

	private bool NeedTickDownLoad;

	private bool IsSdkLoginInFlight;

	private bool IsBindRegionPending;

	private bool IsPostSdkLoginPending;

	private bool IsCharacterLoginInFlight;

	private bool IsMenuViewOpenRequested;

	private bool MenuBtnEnableApplied;

	private readonly Action RepairBtnClick = () =>
	{
		UiManager.Instance.OpenView(EUiViewName.ToolWindowView);
	};

	private readonly Action UserButtonClick = () =>
	{
		bool flag = false;
		if (KuroSdkController.Instance.CanUseSdk())
		{
			SdkAgreementLinkData[] agreement = KuroSdkController.Instance.GetAgreement();
			for (int i = 0; i < agreement.Length; i++)
			{
				if (agreement[i].link.Contains("agreement_public"))
				{
					string localTextNew = ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("UserTitle"), (string)null);
					KuroSdkController.Instance.SdkOpenUrlWnd(localTextNew, agreement[i].link, isLandscape: true, transparent: false);
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)10, "打开用户协议", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.OpenView(EUiViewName.LoginAgeTipView, LoginAgeTipView.ELoginShowType.UserAgreement);
			UiLayer.Instance.SetShowNormalMaskLayer(show: true);
		}
	};

	private readonly Action SecretButtonClick = () =>
	{
		bool flag = false;
		if (KuroSdkController.Instance.CanUseSdk())
		{
			SdkAgreementLinkData[] agreement = KuroSdkController.Instance.GetAgreement();
			for (int i = 0; i < agreement.Length; i++)
			{
				if (agreement[i].link.Contains("personal_privacy"))
				{
					string localTextNew = ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("PrivacyTitle"), (string)null);
					KuroSdkController.Instance.SdkOpenUrlWnd(localTextNew, agreement[i].link, isLandscape: true, transparent: false);
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)10, "打开隐私政策", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.OpenView(EUiViewName.LoginAgeTipView, LoginAgeTipView.ELoginShowType.PrivacyAgreement);
			UiLayer.Instance.SetShowNormalMaskLayer(show: true);
		}
	};

	private readonly Action ChildPrivacyButtonClick = () =>
	{
		bool flag = false;
		if (KuroSdkController.Instance.CanUseSdk())
		{
			SdkAgreementLinkData[] agreement = KuroSdkController.Instance.GetAgreement();
			for (int i = 0; i < agreement.Length; i++)
			{
				if (agreement[i].link.Contains("child_privacy"))
				{
					string localTextNew = ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("ChildPrivacyTitle"), (string)null);
					KuroSdkController.Instance.SdkOpenUrlWnd(localTextNew, agreement[i].link, isLandscape: true, transparent: false);
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)10, "打开儿童隐私政策", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.OpenView(EUiViewName.LoginAgeTipView, LoginAgeTipView.ELoginShowType.ChildPrivacyAgreement);
			UiLayer.Instance.SetShowNormalMaskLayer(show: true);
		}
	};

	private readonly Action OnClickNoticeBtn = () =>
	{
		KuroSdkController.Instance.OpenNotice(EOpenNoticeStage.BeforeLogin);
	};

	private readonly Action OnExitGameClick = () =>
	{
		ConfirmBoxController.Instance.ShowExitGameConfirmBox();
	};

	private readonly Action OnGetLoginPlayerInfo = () =>
	{
	};

	protected override void OnRegisterComponent()
	{
		int num = 27;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUISprite));
		num2++;
		span[num2] = (24, typeof(UUIText));
		num2++;
		span[num2] = (25, typeof(UUIText));
		num2++;
		span[num2] = (26, typeof(UUIText));
		num2++;
		span[num2] = (27, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 14;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(LoginBtnClick));
		num++;
		span2[num] = (1, new Action(LogoutBtnClick));
		num++;
		span2[num] = (2, RepairBtnClick);
		num++;
		span2[num] = (3, new Action(LoginBtnClick));
		num++;
		span2[num] = (4, new Action(ShowAgeTipBtnClickCallBack));
		num++;
		span2[num] = (5, new Action<EToggleState>(AgreeAgreement));
		num++;
		span2[num] = (6, UserButtonClick);
		num++;
		span2[num] = (7, SecretButtonClick);
		num++;
		span2[num] = (8, ChildPrivacyButtonClick);
		num++;
		span2[num] = (11, OnClickNoticeBtn);
		num++;
		span2[num] = (12, OnExitGameClick);
		num++;
		span2[num] = (14, new Action(OnClickServerBtn));
		num++;
		span2[num] = (20, new Action(OnClickQRCodeLoginBtn));
		num++;
		span2[num] = (27, new Action(OnClickMenuBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		ResourceManagerController.Instance.ChangeHttpTickFrequency();
		LoginController.Instance.LogLoginProcessLink(LoginDefine.ELoginStatus.LoginViewOpen, (ErrorCode)0);
		LoginModel.Instance.FixLoginFailInfo();
		((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(false);
		RefreshLoginState(value: false);
		InitAgreement();
		InitLoginText();
		bool uIActive = Info.Instance.IsPcOrGamepadPlatform();
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(uIActive);
		GetItem(13).SetUIActive(false);
		RefreshPostViewRedPoint();
		RefreshAgeBtn();
		RefreshChildBtn();
		RefreshCopyRightItem();
		RefreshVersionText();
		RefreshLogo();
		RefreshExitButton();
		RefreshAccountButton();
		RefreshQRCodeLoginBtn();
		RefreshDownLoadState();
		PreDownloadItem?.Refresh();
		if (!UiManager.Instance.IsViewShow(EUiViewName.LoginOfficialStatusView))
		{
			UiManager.Instance.OpenView(EUiViewName.LoginOfficialStatusView);
		}
		RefreshMenuBtnState();
	}

	protected override void OnBeforeDestroy()
	{
		ResourceManagerController.Instance.RestoreHttpTickFrequency();
	}

	private void RefreshExitButton()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (CloudGameManager.Instance.IsCloudGame)
		{
			((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		if (!LoginController.Instance.IsSdkLoginMode())
		{
			((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(true);
			return;
		}
		string value = (PlatformSdkManagerNew.Instance.IsSdkOn ? PlatformSdkManagerNew.Instance.GetPlatformSdk().GetProductId() : UKuroSDKManager.GetPackageId());
		bool uIActive = Array.IndexOf(LoginConfig.Instance.GetLoginViewNoExitButtonPackageIdList(), value) < 0;
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private void RefreshAccountButton(bool sdkLoginState = false)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (CloudGameManager.Instance.IsCloudGame)
		{
			((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		if (!LoginController.Instance.IsSdkLoginMode())
		{
			((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(true);
			return;
		}
		string value = (PlatformSdkManagerNew.Instance.IsSdkOn ? PlatformSdkManagerNew.Instance.GetPlatformSdk().GetProductId() : UKuroSDKManager.GetPackageId());
		string[] loginViewNoAccountButtonPackageIdList = LoginConfig.Instance.GetLoginViewNoAccountButtonPackageIdList();
		bool uIActive = sdkLoginState && Array.IndexOf(loginViewNoAccountButtonPackageIdList, value) < 0;
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(uIActive);
	}

	protected void RefreshQRCodeLoginBtn(bool sdkLoginState = false)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (CloudGameManager.Instance.IsCloudGame)
		{
			((ULGUIBehaviour)GetButton(20)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		if (!LoginController.Instance.IsSdkLoginMode())
		{
			((ULGUIBehaviour)GetButton(20)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		bool flag = Info.Instance.IsMobilePlatform();
		bool ifGlobalSdk = KuroSdkController.Instance.GetIfGlobalSdk();
		bool ifCanQRCodeLogin = KuroSdkController.Instance.GetIfCanQRCodeLogin();
		bool uIActive = ((sdkLoginState & flag) && !ifGlobalSdk) & ifCanQRCodeLogin;
		((ULGUIBehaviour)GetButton(20)).RootUIComp.Get().SetUIActive(uIActive);
	}

	protected void OnClickQRCodeLoginBtn()
	{
		if (!KuroSdkController.Instance.GetIfCanQRCodeLogin())
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)16, "扫码登录未开启", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			KuroSdkController.Instance.DoQRCodeLogin();
		}
	}

	private void OnClickMenuBtn()
	{
		if (IsLoginStableState() && !IsMenuViewOpenRequested && !UiManager.Instance.IsViewShow(EUiViewName.MenuViewPopView))
		{
			IsMenuViewOpenRequested = true;
			MenuViewOpenParam param = new MenuViewOpenParam
			{
				OpenScene = EMenuViewOpenScene.Login
			};
			UiManager.Instance.OpenView(EUiViewName.MenuViewPopView, param, (bool _, int __) =>
			{
				IsMenuViewOpenRequested = false;
			});
		}
	}

	private bool IsLoginStableState()
	{
		LoginModel instance = LoginModel.Instance;
		bool num = IsSdkLoginInFlight || IsBindRegionPending || IsPostSdkLoginPending || IsCharacterLoginInFlight || NeedTickDownLoad;
		bool flag = instance == null || !instance.IsLoginStatus(LoginDefine.ELoginStatus.Init) || instance.IsSdkLoggingIn();
		if (!num)
		{
			return !flag;
		}
		return false;
	}

	private void RefreshMenuBtnState()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent button = GetButton(27);
		if (button != null)
		{
			bool flag = (MenuBtnEnableApplied = IsLoginStableState());
			((UUISelectableComponent)button).SetSelfInteractive(flag);
			((ULGUIBehaviour)button).RootUIComp.Get().SetAlpha(flag ? 1f : 0.5f);
		}
	}

	private void InitAgreement()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IsAgree = true;
		GetExtendToggle(5).SetToggleState((EToggleState)(IsAgree ? 1 : 0), false, false, false);
	}

	private void InitLoginText()
	{
		LguiUtil.Instance.SetLocalText(GetText(10), "ClickEnterGame");
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<bool>(EEventName.LoginRequestResult, CreateCharacterResult);
		EventSystem.Instance.Add(EEventName.SdkPostWebViewRedPointRefresh, (Action)OnSdkPostWebViewRedPointRefresh);
		EventSystem.Instance.Add(EEventName.SdkLoginResult, (Action)OnSdkLoginResult);
		EventSystem.Instance.Add(EEventName.OnGetLoginPlayerInfo, OnGetLoginPlayerInfo);
		EventSystem.Instance.Add(EEventName.OnConfirmServerItem, (Action)OnConfirmServerItem);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add(EEventName.PlayStationJoinSessionEvent, (Action)PlayStationJoinSessionEvent);
		EventSystem.Instance.Add(EEventName.OnPreDownloadAvailableUpdate, (Action)OnPreDownloadUpdate);
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackageDownLoadByPriority, (Action)OnRefreshSubPackageDownLoadByPriority);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.LoginRequestResult, (Delegate)new Action<bool>(CreateCharacterResult));
		EventSystem.Instance.Remove(EEventName.SdkPostWebViewRedPointRefresh, (Action)OnSdkPostWebViewRedPointRefresh);
		EventSystem.Instance.Remove(EEventName.SdkLoginResult, (Action)OnSdkLoginResult);
		EventSystem.Instance.Remove(EEventName.OnGetLoginPlayerInfo, OnGetLoginPlayerInfo);
		EventSystem.Instance.Remove(EEventName.OnConfirmServerItem, (Action)OnConfirmServerItem);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Remove(EEventName.PlayStationJoinSessionEvent, (Action)PlayStationJoinSessionEvent);
		EventSystem.Instance.Remove(EEventName.OnPreDownloadAvailableUpdate, (Action)OnPreDownloadUpdate);
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackageDownLoadByPriority, (Action)OnRefreshSubPackageDownLoadByPriority);
	}

	protected override void OnBeforeShow()
	{
		if (KuroSdkController.Instance.CanUseSdk())
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)16, "LoginProcedure-SdkLogin-界面打开检测sdk状态设置表现", default(ReadOnlySpan<(string, object)>));
			OnSdkLoginResult();
		}
	}

	protected override void OnAfterShow()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			IsSdkLoginInFlight = true;
		}
		UniTaskExtensions.Forget(OnAfterShowStartSdkLogin());
		if (CloudGameManager.Instance.IsCloudGame)
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)16, "LoginProcedure-SdkLoginNew-云游戏登录", default(ReadOnlySpan<(string, object)>));
			if (CloudGameManagerLauncher.Instance.IsPreLaunch)
			{
				IsSdkLoginInFlight = true;
				LoginController.Instance.OnSdkLogin(CloudGameManager.Instance.GetCloudGameLoginInfo());
				UniTaskExtensions.Forget(TryLogin(isFromClick: false));
			}
		}
		PreDownloadItem?.RefreshDot();
		RefreshMenuBtnState();
	}

	[AsyncStateMachine(typeof(_003COnAfterShowStartSdkLogin_003Ed__29))]
	private UniTask OnAfterShowStartSdkLogin()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnAfterShowStartSdkLogin_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnAfterShowStartSdkLogin_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CBindAccountWithRegion_003Ed__30))]
	private UniTask<bool> BindAccountWithRegion()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CBindAccountWithRegion_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBindAccountWithRegion_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void LoginBtnClick()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMenuViewOpenRequested && !UiManager.Instance.IsViewShow(EUiViewName.MenuViewPopView))
		{
			UniTaskExtensions.Forget(TryLogin(isFromClick: true));
		}
	}

	[AsyncStateMachine(typeof(_003CTryLogin_003Ed__32))]
	private UniTask TryLogin(bool isFromClick)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryLogin_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isFromClick = isFromClick;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryLogin_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void LogoutBtnClick()
	{
		if (!LoginModel.Instance.IsLoginStatus(LoginDefine.ELoginStatus.Init))
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)8, "正在登录中, 无法退出！", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.LogoutAccount);
		confirmBoxDataNew.FunctionMap[2] = LogoutAccount;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		KuroSdkReport.Instance.Report((SdkReportData)(object)new SdkReportChangeAccount(null));
	}

	private void OnClickServerBtn()
	{
		if (IsLoginStableState())
		{
			UiManager.Instance.OpenView(EUiViewName.LoginServerView);
		}
	}

	private void OnSdkPostWebViewRedPointRefresh()
	{
		RefreshPostViewRedPoint();
	}

	private void CreateCharacterResult(bool result)
	{
		IsCharacterLoginInFlight = false;
		if (!result)
		{
			RefreshMenuBtnState();
			return;
		}
		CloseMe();
		int? playerSex = LoginModel.Instance.GetPlayerSex();
		if (!playerSex.HasValue)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)10, "性别获取为空,账号走的直接登录,性别设置异常", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LoginModel.Instance.CreateLoginPromise();
		IReadOnlyList<int> initialRoles = CreateCharacterConfig.Instance.GetInitialRoles();
		UiLoginSceneManager.Instance.PlayRoleMontage(initialRoles[playerSex.Value], EPerformanceRoleState.CreateRole_Login);
		Log.Instance.Info((ELogModule)57, (ELogAuthor)10, "登录请求成功", default(ReadOnlySpan<(string, object)>));
		UiLoginSceneManager.Instance.LoadSequenceAsync(GetLoginSequenceName((LoginDefine.ELoginSex)playerSex.Value), () =>
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)10, "登录请求成功,进入游戏", default(ReadOnlySpan<(string, object)>));
			LoginModel.Instance.FinishLoginPromise();
			BlackScreenController.Instance.AddBlackScreen("None", "LoginFinish");
		});
	}

	private void OnSdkLoginResult()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.CheckIfSingleServerAfterSelect() && !LoginServerModel.Instance.GetIfSetOnlyRegion())
		{
			return;
		}
		IsSdkLoginInFlight = false;
		if (LoginModel.Instance.IsSdkLoggedIn())
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)16, "LoginProcedure-SdkLogin-登录成功", default(ReadOnlySpan<(string, object)>));
			RefreshLoginState(value: true);
			if (!Platform.Instance.IsWindowsPlatform())
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.DepthOfFieldQuality 1", (APlayerController)null);
			}
			OnSdkLoginFinish();
			if (KuroSdkController.Instance.CanUseSdk() && !IfAutoShowLoginServerView())
			{
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(OnSdkLoginSuccess(), (Action)(() =>
				{
					if (!BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip() && ResourceDiffUpdaterManager.Instance.IsGrayBoxHit() && !SubPackageDownLoadModel.Instance.IsKeyPackageDownLoadingFinish())
					{
						Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "SdkLogin登录成功-需要下载核心包，自动开始下载", default(ReadOnlySpan<(string, object)>));
						SubPackageController.Instance.AutoDownLoadKeySubPackage();
						RefreshDownLoadState();
					}
					else
					{
						AfterDownLoad();
					}
				})));
			}
			else
			{
				AfterDownLoad();
			}
		}
		else
		{
			RefreshLoginState(value: false);
			if (Info.Instance.IsPs5Platform())
			{
				LoginModel.Instance.ThirdGameAutoLoginId = "-1";
			}
			Log.Instance.Info((ELogModule)57, (ELogAuthor)16, "LoginProcedure-SdkLogin-登录失败, 重新打开SDK登录界面", default(ReadOnlySpan<(string, object)>));
		}
		RefreshMenuBtnState();
	}

	[AsyncStateMachine(typeof(_003COnSdkLoginSuccess_003Ed__44))]
	private UniTask OnSdkLoginSuccess()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnSdkLoginSuccess_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnSdkLoginSuccess_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSdkLoginFinish()
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (IsShow)
		{
			UiViewSequence.PlaySequence("Show");
		}
		KuroSdkController.Instance.ShowExternalLogin();
		if (LoginController.Instance.IsGlobalSdkLoginMode())
		{
			LoginServerModel.Instance.InitSuggestData(LoginModel.Instance.GetSdkLoginConfig()?.Uid ?? "", (ILoginServersData? data) =>
			{
				LoginModel.Instance.SetServerName(data.name);
				LoginModel.Instance.SetServerId(data.id);
			});
			if (IfAutoShowLoginServerView())
			{
				UiManager.Instance.OpenView(EUiViewName.LoginServerView, null, (bool isSuccess, int _) =>
				{
					if (isSuccess)
					{
						HotPatchLogReport.Instance.ReportStartupTiming((EStartupTimingStep)9, (string)null);
					}
				});
				LoginModel.Instance.ThirdGameAutoLoginId = "-1";
			}
			((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(true);
			RefreshServerName();
		}
		else
		{
			((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(false);
		}
		if (LoginModel.Instance.ThirdGameAutoLoginId != "-1")
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "PS5 PlaySession 直接启动 - 模拟点击登录按钮2", default(ReadOnlySpan<(string, object)>));
			UniTaskExtensions.Forget(TryLogin(isFromClick: false));
		}
	}

	private void AfterDownLoad()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "SdkLogin登录成功-最后刷新登录成功表现", default(ReadOnlySpan<(string, object)>));
		GetItem(22).SetUIActive(false);
		GetItem(18).SetUIActive(true);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(!LoginController.Instance.IsGlobalSdkLoginMode());
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(true);
		((UUISelectableComponent)GetButton(2)).SetSelfInteractive(true);
		((UUISelectableComponent)GetButton(1)).SetSelfInteractive(true);
		((UUISelectableComponent)GetButton(27)).SetSelfInteractive(true);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetAlpha(1f);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetAlpha(1f);
		((ULGUIBehaviour)GetButton(27)).RootUIComp.Get().SetAlpha(1f);
		((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(LoginController.Instance.IsGlobalSdkLoginMode());
		RefreshMenuBtnState();
	}

	private void DisableDownLoadAbout()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "LoginOfficialView-DisableDownLoadAbout", default(ReadOnlySpan<(string, object)>));
		GetItem(18).SetUIActive(false);
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(false);
		((UUISelectableComponent)GetButton(2)).SetSelfInteractive(false);
		((UUISelectableComponent)GetButton(1)).SetSelfInteractive(false);
		((UUISelectableComponent)GetButton(27)).SetSelfInteractive(false);
		((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(false);
		RefreshMenuBtnState();
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (viewName == EUiViewName.MenuViewPopView)
		{
			IsMenuViewOpenRequested = false;
		}
		else
		{
			if (viewName != EUiViewName.LoginServerView)
			{
				return;
			}
			if (KuroSdkController.Instance.CanUseSdk())
			{
				DisableDownLoadAbout();
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(OnSdkLoginSuccess(), (Action)(() =>
				{
					if (!BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip() && ResourceDiffUpdaterManager.Instance.IsGrayBoxHit() && !SubPackageDownLoadModel.Instance.IsKeyPackageDownLoadingFinish())
					{
						Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "SdkLogin-选服后 -需要下载核心包，自动开始下载", default(ReadOnlySpan<(string, object)>));
						SubPackageController.Instance.AutoDownLoadKeySubPackage();
						RefreshDownLoadState();
					}
					else
					{
						AfterDownLoad();
					}
				})));
			}
			else
			{
				AfterDownLoad();
			}
		}
	}

	private void OnRefreshSubPackageDownLoadByPriority()
	{
		RefreshDownLoadState();
	}

	protected virtual void RefreshDownLoadState()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		if (ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			bool flag = !BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip() && !SubPackageDownLoadModel.Instance.IsKeyPackageDownLoadingFinish();
			NeedTickDownLoad = flag && CurLoginState;
			GetItem(22).SetUIActive(NeedTickDownLoad);
			GetItem(18).SetUIActive(!NeedTickDownLoad);
			((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(!NeedTickDownLoad);
			((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(!LoginController.Instance.IsGlobalSdkLoginMode() && !NeedTickDownLoad);
			((UUISelectableComponent)GetButton(2)).SetSelfInteractive(!NeedTickDownLoad);
			((UUISelectableComponent)GetButton(1)).SetSelfInteractive(!NeedTickDownLoad);
			((UUISelectableComponent)GetButton(27)).SetSelfInteractive(!NeedTickDownLoad);
			if (NeedTickDownLoad)
			{
				((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetAlpha(0.5f);
				((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetAlpha(0.5f);
				((ULGUIBehaviour)GetButton(27)).RootUIComp.Get().SetAlpha(0.5f);
			}
			((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(LoginController.Instance.IsGlobalSdkLoginMode() && !NeedTickDownLoad);
			Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "SdkLogin-刷新下载状态", new ReadOnlySpan<(string, object)>(("NeedTickDownLoad", (object)NeedTickDownLoad)));
			if (!NeedTickDownLoad)
			{
				AfterDownLoad();
			}
			RefreshMenuBtnState();
		}
	}

	protected override void OnTick(float delta)
	{
		if (CurLoginState && PreDownloadItem != null && !PreDownloadItem.GetActive() && PreDownloadItem.CanShow(CurLoginState))
		{
			PreDownloadItem.Refresh(CurLoginState);
			PreDownloadItem.RefreshDot();
		}
		if (IsLoginStableState() != MenuBtnEnableApplied)
		{
			RefreshMenuBtnState();
		}
		if (NeedTickDownLoad)
		{
			float num = SubPackageDownLoadModel.Instance.GetSubPackageCurrentHaveDownLoadSpace(1);
			float num2 = SubPackageDownLoadModel.Instance.GetSubPackageCurrentTotalSpace(1);
			float num3 = ((num2 > 0f) ? (num / num2) : 0f);
			GetSprite(23).SetFillAmount(num3);
			GetText(25).SetText(SubPackageDownLoadModel.Instance.ByteConverter(SubPackageDownLoadModel.Instance.GetSubPackageDownLoadSpeed()) + "/s", true);
			GetText(26).SetText(SubPackageDownLoadModel.Instance.GetKeyPackageDownLoadingFileName(), true);
			GetText(24).SetText((int)(num3 * 100f) + "%", true);
		}
	}

	private void OnConfirmServerItem()
	{
		RefreshServerName();
	}

	private void PlayStationJoinSessionEvent()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)57, (ELogAuthor)5, "PS5 PlaySession 直接启动 - 模拟点击登录按钮 事件触发", default(ReadOnlySpan<(string, object)>));
		UniTaskExtensions.Forget(TryLogin(isFromClick: false));
	}

	private bool IfAutoShowLoginServerView()
	{
		LoginServerModel instance = LoginServerModel.Instance;
		LoginModel instance2 = LoginModel.Instance;
		if (LoginController.Instance.IsGlobalSdkLoginMode() && instance.IsFirstLogin(instance2.GetSdkLoginConfig()?.Uid ?? ""))
		{
			return true;
		}
		return false;
	}

	protected string GetLoginSequenceName(LoginDefine.ELoginSex sex)
	{
		if (sex != LoginDefine.ELoginSex.Boy)
		{
			return "LevelSequence_LoginFemale";
		}
		return "LevelSequence_LoginMale";
	}

	private void LogoutAccount()
	{
		ThirdPartySdkManager.Instance.Logout();
		if (KuroSdkController.Instance.CanUseSdk())
		{
			RefreshLoginState(value: false);
			UiViewSequence.PlaySequence("Show");
			UiLayer.Instance.SetShowNormalMaskLayer(show: false);
			KuroSdkController.Instance.PostKuroSdkEvent(EKuroSdkEventKey.KUROSDKLOGOUT);
			return;
		}
		UiManager.Instance.CloseView(EUiViewName.LoginView, (bool success) =>
		{
			if (success)
			{
				UiManager.Instance.OpenView(EUiViewName.LoginDebugView);
			}
		});
	}

	private void AgreeAgreement(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		IsAgree = (int)state == 1;
	}

	private void RefreshChildBtn()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(!LoginController.Instance.IsGlobalSdkLoginMode());
	}

	private void RefreshAgeBtn()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(!LoginController.Instance.IsGlobalSdkLoginMode());
	}

	private void RefreshCopyRightItem()
	{
		GetItem(16).SetUIActive(!LoginController.Instance.IsGlobalSdkLoginMode());
	}

	private void RefreshVersionText()
	{
		string text = BaseConfigController.Instance.GetVersionString();
		if (HotFixManager.IsTierEnabled())
		{
			string localResourceQualityTierLabel = HotFixManager.GetLocalResourceQualityTierLabel();
			if (!string.IsNullOrEmpty(localResourceQualityTierLabel))
			{
				text = text + " " + localResourceQualityTierLabel;
			}
		}
		GetText(9).SetText(text, true);
	}

	private void RefreshLogo()
	{
		string logoPathByLanguage = UiResourceConfig.Instance.GetLogoPathByLanguage("LoginLogo");
		SetTextureByPath(logoPathByLanguage, GetTexture(17));
	}

	private void RefreshServerName()
	{
		string currentSelectServerName = LoginServerModel.Instance.GetCurrentSelectServerName();
		GetText(15).SetText(currentSelectServerName, true);
	}

	private void RefreshPostViewRedPoint()
	{
	}

	private void RefreshNoticeItemState()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(LoginController.Instance.IsSdkLoginMode() && LoginModel.Instance.IsSdkLoggedIn());
	}

	private void RefreshLoginState(bool value)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent button = GetButton(2);
		UUIButtonComponent button2 = GetButton(3);
		bool flag = BaseConfigController.Instance.GetIosAuditFirstDownloadTip() || BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip();
		if (LoginController.Instance.IsSdkLoginMode())
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(value && !CloudGameManager.Instance.IsCloudGame && !flag);
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(!value);
			if (!value)
			{
				GetItem(18).SetUIActive(value);
			}
		}
		else
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!CloudGameManager.Instance.IsCloudGame && !flag);
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
		}
		if (!value && LoginController.Instance.IsGlobalSdkLoginMode())
		{
			((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(false);
		}
		RefreshAccountButton(value);
		RefreshQRCodeLoginBtn(value);
		RefreshNoticeItemState();
		PreDownloadItem?.Refresh(value);
		CurLoginState = value;
		RefreshMenuBtnState();
	}

	private void ShowAgeTipBtnClickCallBack()
	{
		UiManager.Instance.OpenView(EUiViewName.LoginAgeTipView, LoginAgeTipView.ELoginShowType.AgeTip);
		UiLayer.Instance.SetShowNormalMaskLayer(show: true);
	}

	private void OnPreDownloadUpdate()
	{
		PreDownloadItem?.Refresh(CurLoginState);
	}
}
