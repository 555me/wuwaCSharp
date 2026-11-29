using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class KuroSdkController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetCommunicationRestrictedAsync_003Ed__128 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ESdkCommunicationRestricted> _003C_003Et__builder;

		public string accountId;

		public KuroSdkController _003C_003E4__this;

		private Awaiter<ESdkCommunicationRestricted> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroSdkController kuroSdkController = _003C_003E4__this;
			ESdkCommunicationRestricted result;
			try
			{
				Awaiter<ESdkCommunicationRestricted> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0081;
				}
				if (PlatformSdkManagerNew.Instance.IsSdkOn)
				{
					val = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetCommunicationRestrictedAsync(accountId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESdkCommunicationRestricted>, _003CGetCommunicationRestrictedAsync_003Ed__128>(ref val, ref this);
						return;
					}
					goto IL_0081;
				}
				if (kuroSdkController.PlatformSdkBase == null)
				{
					result = (ESdkCommunicationRestricted)0;
				}
				else
				{
					PlatformSdkBase? platformSdkBase = kuroSdkController.PlatformSdkBase;
					result = (ESdkCommunicationRestricted)((platformSdkBase != null && !platformSdkBase.CheckPrivilege(ESdkPrivilege.Communications)) ? 1 : 0);
				}
				goto end_IL_000e;
				IL_0081:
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
	private struct _003CGetExternalCollectionId_003Ed__157 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public KuroSdkController _003C_003E4__this;

		private Awaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroSdkController kuroSdkController = _003C_003E4__this;
			string result;
			try
			{
				Awaiter<string> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				}
				if (!PlatformSdkManagerNew.Instance.IsSdkOn)
				{
					val = (kuroSdkController.PlatformSdkBase?.GetExternalCollectionId() ?? UniTask.FromResult<string>("")).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CGetExternalCollectionId_003Ed__157>(ref val, ref this);
						return;
					}
					goto IL_0092;
				}
				result = "";
				goto end_IL_000e;
				IL_0092:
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
	private struct _003CGetSdkBlockingUser_003Ed__131 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, bool>> _003C_003Et__builder;

		public KuroSdkController _003C_003E4__this;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroSdkController kuroSdkController = _003C_003E4__this;
			Dictionary<string, bool> result;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f4;
				}
				if (PlatformSdkManagerNew.Instance.IsSdkOn)
				{
					val = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetSdkBlockingUser().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003CGetSdkBlockingUser_003Ed__131>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				if (kuroSdkController.PlatformSdkBase != null)
				{
					val = kuroSdkController.PlatformSdkBase.GetSdkBlockingUser().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003CGetSdkBlockingUser_003Ed__131>(ref val, ref this);
						return;
					}
					goto IL_00f4;
				}
				result = new Dictionary<string, bool>();
				goto end_IL_000e;
				IL_00f4:
				result = val.GetResult();
				goto end_IL_000e;
				IL_0085:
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
	private struct _003CGetThirdPartyLoginInfoAsync_003Ed__130 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(string, string, string)> _003C_003Et__builder;

		public KuroSdkController _003C_003E4__this;

		private string _003CpsnUserId_003E5__2;

		private string _003CpsnOnlineId_003E5__3;

		private string _003CpsnAccountId_003E5__4;

		private Awaiter<Dictionary<string, string>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroSdkController kuroSdkController = _003C_003E4__this;
			(string, string, string) result;
			try
			{
				Awaiter<Dictionary<string, string>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0173;
				}
				if (PlatformSdkManagerNew.Instance.IsSdkOn)
				{
					_003CpsnUserId_003E5__2 = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetUserId();
					val = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetSdkOnlineId(new List<string> { _003CpsnUserId_003E5__2 }).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, string>>, _003CGetThirdPartyLoginInfoAsync_003Ed__130>(ref val, ref this);
						return;
					}
					goto IL_00b4;
				}
				string item = kuroSdkController.PlatformSdkBase?.GetThirdUserId() ?? "";
				string item2 = kuroSdkController.PlatformSdkBase?.GetOnlineId() ?? "";
				string item3 = kuroSdkController.PlatformSdkBase?.GetThirdUserId() ?? "";
				result = (item, item2, item3);
				goto end_IL_000e;
				IL_0173:
				Dictionary<string, string> result2 = val.GetResult();
				if (result2 != null)
				{
					result2.TryGetValue(_003CpsnUserId_003E5__2, out _003CpsnAccountId_003E5__4);
					if (_003CpsnAccountId_003E5__4 == null)
					{
						_003CpsnAccountId_003E5__4 = "";
					}
				}
				result = (_003CpsnUserId_003E5__2, _003CpsnOnlineId_003E5__3, _003CpsnAccountId_003E5__4);
				goto end_IL_000e;
				IL_00b4:
				Dictionary<string, string> result3 = val.GetResult();
				_003CpsnOnlineId_003E5__3 = "";
				if (result3 != null)
				{
					result3.TryGetValue(_003CpsnUserId_003E5__2, out _003CpsnOnlineId_003E5__3);
					if (_003CpsnOnlineId_003E5__3 == null)
					{
						_003CpsnOnlineId_003E5__3 = "";
					}
				}
				_003CpsnAccountId_003E5__4 = "";
				val = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetSdkAccountId(new List<string> { _003CpsnUserId_003E5__2 }).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, string>>, _003CGetThirdPartyLoginInfoAsync_003Ed__130>(ref val, ref this);
					return;
				}
				goto IL_0173;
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
	private struct _003CGetUserGeneratedContentRestricted_003Ed__154 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ESdkCommunicationRestricted> _003C_003Et__builder;

		public string accountId;

		public KuroSdkController _003C_003E4__this;

		private Awaiter<ESdkCommunicationRestricted> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroSdkController kuroSdkController = _003C_003E4__this;
			ESdkCommunicationRestricted result;
			try
			{
				Awaiter<ESdkCommunicationRestricted> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0081;
				}
				if (PlatformSdkManagerNew.Instance.IsSdkOn)
				{
					val = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetCommunicationRestrictedAsync(accountId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESdkCommunicationRestricted>, _003CGetUserGeneratedContentRestricted_003Ed__154>(ref val, ref this);
						return;
					}
					goto IL_0081;
				}
				if (kuroSdkController.PlatformSdkBase == null)
				{
					result = (ESdkCommunicationRestricted)0;
				}
				else
				{
					PlatformSdkBase? platformSdkBase = kuroSdkController.PlatformSdkBase;
					result = (ESdkCommunicationRestricted)((platformSdkBase != null && !platformSdkBase.CheckPrivilege(ESdkPrivilege.UserGeneratedContent)) ? 1 : 0);
				}
				goto end_IL_000e;
				IL_0081:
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
	private struct _003COnLogin_003Ed__152 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FLoginStruct result;

		public KuroSdkController _003C_003E4__this;

		private Awaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroSdkController kuroSdkController = _003C_003E4__this;
			try
			{
				Awaiter<string> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e7;
				}
				string text;
				if (result.LoginCode >= 1)
				{
					if (kuroSdkController.CheckIfSingleServerAfterSelect())
					{
						text = "";
						if (kuroSdkController.PlatformSdkBase != null)
						{
							val = kuroSdkController.PlatformSdkBase.GetOnlyRegionInfo(new LoginInfo
							{
								LoginCode = result.LoginCode,
								Uid = result.Uid,
								UserName = result.UserName,
								Token = result.Token
							}).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003COnLogin_003Ed__152>(ref val, ref this);
								return;
							}
							goto IL_00e7;
						}
						goto IL_00ef;
					}
					LoginController.Instance.OnSdkLogin(result);
				}
				else
				{
					LoginController.Instance.OnSdkLogin(result);
				}
				goto end_IL_000e;
				IL_00e7:
				text = val.GetResult();
				goto IL_00ef;
				IL_00ef:
				if (text == "-1")
				{
					result.LoginCode = 0;
					LoginController.Instance.OnSdkLogin(result);
				}
				else
				{
					LoginController.Instance.OnSdkLogin(result);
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
	private struct _003COpenMessageBox_003Ed__129 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string accountId;

		public ESdkMessageBoxMode dialogMode;

		public ESdkMessageBoxType msgType;

		public KuroSdkController _003C_003E4__this;

		public ESdkPrivilege sdkPrivilege;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroSdkController kuroSdkController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				}
				if (PlatformSdkManagerNew.Instance.IsSdkOn)
				{
					val = PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenMessageBox(accountId, dialogMode, msgType).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenMessageBox_003Ed__129>(ref val, ref this);
						return;
					}
					goto IL_0096;
				}
				result = kuroSdkController.PlatformSdkBase?.ResolvePrivilege(sdkPrivilege) ?? true;
				goto end_IL_000e;
				IL_0096:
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
	private struct _003CQueryProductByProductId_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public KuroSdkController _003C_003E4__this;

		public string[] productList;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroSdkController kuroSdkController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0094;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0126;
				}
				if (kuroSdkController.PlatformSdkBase != null)
				{
					if (KuroSdkModel.Instance.QueryPromise != null)
					{
						val = KuroSdkModel.Instance.QueryPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CQueryProductByProductId_003Ed__69>(ref val, ref this);
							return;
						}
						goto IL_0094;
					}
					goto IL_009c;
				}
				result = false;
				goto end_IL_000e;
				IL_0126:
				result = val.GetResult();
				goto end_IL_000e;
				IL_009c:
				kuroSdkController.StartQueryProductTimer();
				KuroSdkModel.Instance.QueryPromise = new CustomPromise<bool>();
				kuroSdkController.PlatformSdkBase.QueryProduct(productList, kuroSdkController.GetCurrentQueryChannel());
				val = KuroSdkModel.Instance.QueryPromise.Promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CQueryProductByProductId_003Ed__69>(ref val, ref this);
					return;
				}
				goto IL_0126;
				IL_0094:
				val.GetResult();
				goto IL_009c;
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
	private struct _003CQuerySingleServerRegion_003Ed__153 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public KuroSdkController _003C_003E4__this;

		public ILoginInfo result;

		private Awaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroSdkController kuroSdkController = _003C_003E4__this;
			string text2;
			try
			{
				string text;
				Awaiter<string> val;
				if (num != 0)
				{
					if (kuroSdkController.PlatformSdkBase == null)
					{
						text = null;
						goto IL_0088;
					}
					val = kuroSdkController.PlatformSdkBase.GetOnlyRegionInfo(result).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CQuerySingleServerRegion_003Ed__153>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				text = val.GetResult();
				goto IL_0088;
				IL_0088:
				text2 = text ?? "-1";
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(text2);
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
	private struct _003CRequestUpdatePlatformBlockAccount_003Ed__98 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KuroSdkController _003C_003E4__this;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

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
			KuroSdkController kuroSdkController = _003C_003E4__this;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num != 0)
				{
					val = kuroSdkController.GetSdkBlockingUser().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003CRequestUpdatePlatformBlockAccount_003Ed__98>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				Dictionary<string, bool> result = val.GetResult();
				List<string> list = new List<string>();
				if (result != null)
				{
					Dictionary<string, bool>.Enumerator enumerator = result.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							list.Add(enumerator.Current.Key);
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
				PlayerPsnBlockListRequest val2 = PlayerPsnBlockListRequest.Create();
				if (Info.Instance.IsPs5Platform())
				{
					List<string>.Enumerator enumerator2 = list.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							string current = enumerator2.Current;
							val2.PsnAccountIds.Add(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				Net.Instance.Call((ERequestMessageId)26334, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
				{
				}), 0);
				PlayerXboxBlockListRequest val3 = PlayerXboxBlockListRequest.Create();
				if (Info.Instance.IsXboxPlatform())
				{
					List<string>.Enumerator enumerator2 = list.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							string current2 = enumerator2.Current;
							val3.XboxAccountIds.Add(current2);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				Net.Instance.Call((ERequestMessageId)19942, (IMessage)(object)val3, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
				{
				}), 0);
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
	private struct _003CSaveSingleServerRegion_003Ed__151 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public KuroSdkController _003C_003E4__this;

		public int loginType;

		public string region;

		public string userId;

		public string userName;

		public string token;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroSdkController kuroSdkController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0094;
				}
				if (kuroSdkController.PlatformSdkBase != null)
				{
					val = kuroSdkController.PlatformSdkBase.SaveSingleServerRegion(loginType, region, userId, userName, token).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSaveSingleServerRegion_003Ed__151>(ref val, ref this);
						return;
					}
					goto IL_0094;
				}
				result = false;
				goto end_IL_000e;
				IL_0094:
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

	private const int GACHATYPE = 1;

	private const int PAYDELAY = 10000;

	private const int TIMERDELAY = 1000;

	private const int CHECKNOTCEREDDOTGAP = 600000;

	private PlatformSdkBase? PlatformSdkBase;

	private bool IfGlobalSdk;

	private bool CurrentPostViewRedPointState;

	public bool IsKick;

	private FAndroidScreenChangeHandler? AndroidScreenChangeDelegate;

	private FLGUIShowVirtualKeyboard? ShowKeyboardDelegate;

	private TimerHandle? WaitPayResponseTimerId;

	private TimerHandle? CheckQueryProductTimerId;

	private bool ListenerState;

	private TimerHandle? TickId;

	private TimerHandle? CheckNoticeRedDotTimerId;

	private bool TryInitPostWebViewState;

	private bool TryInitIntroductionParamState;

	private static KuroSdkController? _Instance;

	public static KuroSdkController Instance => _Instance;

	protected override bool OnInit()
	{
		if (CanUseSdk())
		{
			ReadIfGlobalSdk();
			InitPlatformSdkInstance();
			PlatformSdkBase?.Init();
			KuroSdkKickBindFunction();
			KuroSdkLogoutBindFunction(LoginController.Instance.OnLogoutAccount);
			KuroSdkLoginBindFunction((FLoginStruct result) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				OnLogin(result);
			});
			JoinSessionBindFunction(OnlineController.OnThirdPartyJoinSessionEvent);
		}
		AddEvent();
		InitListener();
		OnRegisterNetEvent();
		InitTick();
		BindWebViewCloseDelegate();
		AndroidScreenChangeDelegate = DelegateUtils.ToManualReleaseDelegate<FAndroidScreenChangeHandler>((Delegate)new Action(AndroidScreenChangeCallBack));
		UKuroStaticAndroidLibrary.AddAndroidScreenChangeDelegate(ref AndroidScreenChangeDelegate);
		ShowKeyboardDelegate = DelegateUtils.ToManualReleaseDelegate<FLGUIShowVirtualKeyboard>((Delegate)new Action<bool>(ShowKeyboardCallBack));
		UUITextInputComponent.SetShowKeyboardDelegate(ref ShowKeyboardDelegate);
		TryInitPostWebView();
		return true;
	}

	public void CloseWebView(string identifier = "Default")
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().CloseWebView();
		}
		if (CanUseSdk() && PlatformSdkBase != null)
		{
			PlatformSdkBase.CloseWebView(identifier);
		}
	}

	private void InitTick()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			TickId = TimerSystem.Instance.Forever((TTimerAction)SdkCheckTimer, 1000f, 1f, (Stat)null, (string)null, true);
			PlatformSdkManagerNew.Instance.GetPlatformSdk().SetTickInnerState(false);
		}
	}

	private void SdkCheckTimer(float delta)
	{
		OnTimer(delta * (float)TimeUtil.Instance.Millisecond);
	}

	private void EndTick()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().SetTickInnerState(true);
		}
		if (TickId != null)
		{
			TimerSystem.Instance.Remove(TickId);
		}
	}

	private void OnTimer(float delta)
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().Tick((double)delta);
		}
	}

	private void InitListener()
	{
		if (!ListenerState)
		{
			Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)1, (Action)ApplicationHasReactivatedDelegate);
		}
		ListenerState = true;
	}

	private void ApplicationHasReactivatedDelegate()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "ApplicationHasReactivatedDelegate", default(ReadOnlySpan<(string, object)>));
		PayItemController.Instance.RequestSdkCheckout((ECheckoutReason)2);
		PlatformReportTerminateGame val = new PlatformReportTerminateGame();
		PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty((PlatformSdkReportBaseData)(object)val);
	}

	protected override bool OnClear()
	{
		PlatformSdkBase?.OnClear();
		RemoveEvent();
		RemoveListener();
		OnUnRegisterNetEvent();
		CancelCurrentWaitPayItemTimer();
		if (AndroidScreenChangeDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(AndroidScreenChangeCallBack));
			AndroidScreenChangeDelegate = null;
		}
		if (ShowKeyboardDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool>(ShowKeyboardCallBack));
			ShowKeyboardDelegate = null;
		}
		EndTick();
		RemoveNoticeCheckTimer();
		UKuroStaticAndroidLibrary.ClearAndroidScreenChangeDelegate();
		return true;
	}

	private void RemoveListener()
	{
		if (ListenerState)
		{
			Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)1, (Action)ApplicationHasReactivatedDelegate);
		}
		ListenerState = false;
	}

	private void AndroidScreenChangeCallBack()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "AndroidScreenChangeCallBack", default(ReadOnlySpan<(string, object)>));
		EventSystem.Instance.Emit(EEventName.OnAndroidConfigurationChange);
		UUIItem? uiRootItem = UiLayer.Instance.UiRootItem;
		ULGUICanvas val = ((uiRootItem != null) ? uiRootItem.GetRenderCanvas() : null);
		if (val != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("viewPortX", val.GetViewportSize().X);
			buffer[1] = ("viewPortY", val.GetViewportSize().Y);
			instance.Info((ELogModule)116, (ELogAuthor)28, "旋转后LguiCanvasViewPort", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void ShowKeyboardCallBack(bool state)
	{
		if (!CanUseSdk())
		{
			return;
		}
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "ShowVirtualKeyboard", new ReadOnlySpan<(string, object)>(("state", (object)state)));
		if (Info.Instance.IsWinGDKPlatform())
		{
			if (state)
			{
				UKuroStaticXSXLibrary.ShowKeyBoard(state);
			}
		}
		else
		{
			UKuroSDKStaticLibrary.ShowVirtualKeyboard(state);
		}
	}

	private void AddEvent()
	{
		EventSystem.Instance.Add(EEventName.OnSetLoginServerId, (Action)OnSetLoginServerId);
		EventSystem.Instance.Add<string>(EEventName.LoginSuccess, OnLoginSuccess);
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Add(EEventName.SdkRefreshNoticeRedDot, (Action)OnSdkRefreshNoticeRedDot);
		if (Platform.Instance.IsPs5Platform())
		{
			EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
			EventSystem.Instance.Add(EEventName.OnQuestFinishListNotify, (Action)OnQuestFinishListNotify);
		}
		EventSystem.Instance.Add(EEventName.OnRefreshOnlineTeamList, (Action)RefreshMultiPlayerActivity);
		EventSystem.Instance.Add(EEventName.ChangeModeFinish, (Action)RefreshMultiPlayerActivity);
	}

	private void RemoveEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnSetLoginServerId, (Action)OnSetLoginServerId);
		EventSystem.Instance.Remove(EEventName.LoginSuccess, (Delegate)new Action<string>(OnLoginSuccess));
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Remove(EEventName.SdkRefreshNoticeRedDot, (Action)OnSdkRefreshNoticeRedDot);
		if (Platform.Instance.IsPs5Platform())
		{
			EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
			EventSystem.Instance.Remove(EEventName.OnQuestFinishListNotify, (Action)OnQuestFinishListNotify);
		}
		EventSystem.Instance.Remove(EEventName.OnRefreshOnlineTeamList, (Action)RefreshMultiPlayerActivity);
		EventSystem.Instance.Remove(EEventName.ChangeModeFinish, (Action)RefreshMultiPlayerActivity);
	}

	private void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23968, (Action<IMessage, CallbackStatus>)OnAppGradeNotify);
	}

	private void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23968);
	}

	private void OnQuestFinishListNotify()
	{
		KuroSdkModel.Instance?.UpdateActivityProgress();
	}

	public void RefreshMultiPlayerActivity()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsXboxPlatform())
		{
			int? id = PlayerInfoModel.Instance.GetId();
			string playerIdByPlayerSessionId = OnlineController.Instance.GetPlayerIdByPlayerSessionId(id.ToString());
			EXboxMultiplayerActivityJoinRestriction roomRestriction = KuroSdkModel.Instance.GetRoomRestriction();
			if (OnlineModel.Instance.GetIsMyTeam() && GameModeModel.Instance.IsMulti)
			{
				SetMultiPlayerActivity(OnlineModel.Instance.GetCurrentTeamSize(), OnlineModel.Instance.TeamMaxSize, playerIdByPlayerSessionId, roomRestriction);
			}
		}
	}

	public void RefreshOnlineHallActivity()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsXboxPlatform())
		{
			int? id = PlayerInfoModel.Instance.GetId();
			string playerIdByPlayerSessionId = OnlineController.Instance.GetPlayerIdByPlayerSessionId(id.ToString());
			EXboxMultiplayerActivityJoinRestriction roomRestriction = KuroSdkModel.Instance.GetRoomRestriction();
			SetMultiPlayerActivity(1, OnlineModel.Instance.TeamMaxSize, playerIdByPlayerSessionId, roomRestriction);
		}
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		if (Platform.Instance.IsPs5Platform())
		{
			KuroSdkModel.Instance?.UpdateActivityProgress(questId);
		}
	}

	private void OnWorldDoneAndCloseLoading()
	{
		CheckNoticeRedDot(0f);
	}

	private void OnLoadingNetDataDone()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RequestServerPlayOnlyState();
		RequestUpdatePlatformBlockAccount();
		RequestWebSign();
		RefreshXboxPlayOnlyState();
		TryInitIntroductionParam();
		RequestGameStatsShow();
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (PlatformSdkBase != null)
		{
			PlatformSdkBase.SetGamePadMode(Info.Instance.IsInGamepad());
		}
	}

	private void OnSdkRefreshNoticeRedDot()
	{
		CheckNoticeRedDot(0f);
	}

	private void OnLoginSuccess(string account)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<Pay> currentRegionPayConfigList = PayItemConfig.Instance.GetCurrentRegionPayConfigList();
		List<string> list = new List<string>();
		if (currentRegionPayConfigList != null)
		{
			foreach (Pay item in currentRegionPayConfigList)
			{
				Pay current = item;
				list.Add(current.ProductId);
			}
		}
		PayItemController.Instance.QueryProductInfoAsync(list);
		InitNoticeCheckTimer();
	}

	public void RequestGameStatsShow()
	{
		if (!CanUseSdk() || !Platform.Instance.IsAndroidPlatform() || !GetIfGlobalSdk() || PlatformSdkBase == null)
		{
			return;
		}
		Net.Instance.Call((ERequestMessageId)26137, (IMessage)(object)GameStatsShowRequest.Create(), (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			IMessage? obj = ((msg is GameStatsShowResponse) ? msg : null);
			GoogleGameStatsShow val = ((obj != null) ? ((GameStatsShowResponse)obj).GoogleGameStatsShow : null);
			if (val == null)
			{
				Log.Instance.Warn((ELogModule)116, (ELogAuthor)28, "获取游戏统计信息失败", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				ReportGameStatistics(val);
			}
		}), 0);
	}

	private void ReportGameStatistics(GoogleGameStatsShow statistics)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		(EGameStatisticId, int)[] array = new (EGameStatisticId, int)[5]
		{
			(EGameStatisticId.TeleportActivated, statistics.TeleportNumber),
			(EGameStatisticId.BoxOpened, statistics.BoxOpenNumber),
			(EGameStatisticId.RoleUnlocked, statistics.ActiveRoleNumber),
			(EGameStatisticId.ActiveDays, statistics.ActiveDays),
			(EGameStatisticId.FetterMonsterUnlocked, statistics.FetterUnLockMonsters)
		};
		List<SdkEventData> list = new List<SdkEventData>(array.Length);
		(EGameStatisticId, int)[] array2 = array;
		int num = 0;
		while (num < array2.Length)
		{
			(EGameStatisticId, int) tuple = array2[num];
			EGameStatisticId item = tuple.Item1;
			int item2 = tuple.Item2;
			Nullable config = ConfigGameStatisticById.GetConfig((int)item, true);
			if (config.HasValue)
			{
				GameStatistic value = config.Value;
				if (!string.IsNullOrWhiteSpace(value.GoogleGameKey))
				{
					value = config.Value;
					if (!string.IsNullOrWhiteSpace(value.GooglePropertyName) && item2 >= 0)
					{
						SdkEventData sdkEventData = new SdkEventData();
						value = config.Value;
						sdkEventData.EventName = value.GoogleGameKey;
						Dictionary<string, int> dictionary = new Dictionary<string, int>();
						value = config.Value;
						string googlePropertyName = value.GooglePropertyName;
						dictionary[googlePropertyName] = item2;
						sdkEventData.Properties = dictionary;
						list.Add(sdkEventData);
						num++;
						continue;
					}
				}
			}
			Log.Instance.Warn((ELogModule)116, (ELogAuthor)28, "游戏统计配置或数值无效，取消整批上报", new ReadOnlySpan<(string, object)>(("id", (object)item)));
			return;
		}
		PlatformSdkBase?.RecordEvents(list);
	}

	private void InitNoticeCheckTimer()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		bool flag = IfNeedPostWebViewOnClient();
		if ((CheckNoticeRedDotTimerId == null) & flag)
		{
			CheckNoticeRedDotTimerId = TimerSystem.Instance.Forever((TTimerAction)CheckNoticeRedDot, 600000f, 1f, (Stat)null, (string)null, false);
			CheckNoticeRedDot(0f);
		}
	}

	private void RemoveNoticeCheckTimer()
	{
		if (CheckNoticeRedDotTimerId != null)
		{
			TimerSystem.Instance.Remove(CheckNoticeRedDotTimerId);
			CheckNoticeRedDotTimerId = null;
		}
	}

	private void OnSetLoginServerId()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn || (CanUseSdk() && IfGlobalSdk))
		{
			PostKuroSdkEvent(EKuroSdkEventKey.KUROINITIALIZEPOSTWEBVIEW);
		}
	}

	private void InitPlatformSdkInstance()
	{
		if (PlatformSdkBase != null)
		{
			return;
		}
		if (Platform.Instance.IsAndroidPlatform() && !GetIfGlobalSdk())
		{
			PlatformSdkBase = new PlatformSdkAndroid();
		}
		else if (Platform.Instance.IsAndroidPlatform() && GetIfGlobalSdk())
		{
			PlatformSdkBase = new PlatformSdkAndroidGlobal();
		}
		else if (Platform.Instance.IsIOSPlatform() && GetIfGlobalSdk())
		{
			PlatformSdkBase = new PlatformSdkIosGlobal();
		}
		else if (Platform.Instance.IsIOSPlatform() && !GetIfGlobalSdk())
		{
			PlatformSdkBase = new PlatformSdkIos();
		}
		else if (Platform.Instance.IsWindowsOnlyPlatform() && !GetIfGlobalSdk())
		{
			if (Platform.Instance.IsCloudGame())
			{
				if (!CloudGameManager.Instance.IsWebPlatform)
				{
					if (Platform.Instance.CloudGamePlatform == "Android")
					{
						Log.Instance.Info((ELogModule)228, (ELogAuthor)59, "云游戏Android SDK初始化", default(ReadOnlySpan<(string, object)>));
						PlatformSdkBase = new PlatformCloudSdkAndroid();
					}
					else if (Platform.Instance.CloudGamePlatform == "IOS" || Platform.Instance.CloudGamePlatform == "Mac")
					{
						Log.Instance.Info((ELogModule)228, (ELogAuthor)59, "云游戏Ios SDK初始化", default(ReadOnlySpan<(string, object)>));
						PlatformSdkBase = new PlatformCloudSdkIos();
					}
					else
					{
						PlatformSdkBase = new PlatformSdkWindows();
					}
				}
				else
				{
					Log.Instance.Info((ELogModule)228, (ELogAuthor)59, "云游戏Web SDK初始化", default(ReadOnlySpan<(string, object)>));
					PlatformSdkBase = new PlatformCloudSdkWeb();
				}
			}
			else
			{
				PlatformSdkBase = new PlatformSdkWindows();
			}
		}
		else if (Platform.Instance.IsWindowsOnlyPlatform() && GetIfGlobalSdk())
		{
			PlatformSdkBase = new PlatformSdkWindowsGlobal();
		}
		else if (Platform.Instance.IsMacPlatform() && !GetIfGlobalSdk())
		{
			PlatformSdkBase = new PlatformSdkMac();
		}
		else if (Platform.Instance.IsMacPlatform() && GetIfGlobalSdk())
		{
			PlatformSdkBase = new PlatformSdkMacGlobal();
		}
		else if ((Platform.Instance.IsXSXPlatform() || Platform.Instance.IsWinGDKPlatform()) && GetIfGlobalSdk())
		{
			PlatformSdkBase = new PlatformXSXGlobal();
		}
		else if (Platform.Instance.IsOpenHarmonyPlatform())
		{
			PlatformSdkBase = new PlatformSdkOpenHarmony();
		}
		else
		{
			Log.Instance.Error((ELogModule)116, (ELogAuthor)28, "未找到合适的PlatformSdk实例", default(ReadOnlySpan<(string, object)>));
		}
	}

	public bool GetIfGlobalSdk()
	{
		if (!IfGlobalSdk)
		{
			if (PlatformSdkManagerNew.Instance.IsSdkOn)
			{
				return PlatformSdkConfig.Instance.IsGlobal;
			}
			return false;
		}
		return true;
	}

	public string GetChannelId()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().GetChannelId();
		}
		return PlatformSdkBase?.GetChannelId() ?? "";
	}

	public string GetDeviceDid()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().GetDeviceId();
		}
		return PlatformSdkBase?.GetDeviceDid() ?? "";
	}

	public string? GetPackageId()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().GetPackageId();
		}
		return PlatformSdkBase?.GetPackageId();
	}

	public bool CheckIfSdkLogin()
	{
		if (CanUseSdk())
		{
			return GetCurrentLoginInfo().Uid != "0";
		}
		return false;
	}

	public FLoginStruct GetCurrentLoginInfo()
	{
		return UKuroSDKManager.GetCurrentLoginInfo();
	}

	private void ReadIfGlobalSdk()
	{
		IfGlobalSdk = PublicUtil.Instance.GetIfGlobalSdk();
	}

	public SdkAgreementLinkData[]? GetAgreement()
	{
		return PlatformSdkBase?.GetAgreement();
	}

	public void TestOpenWnd()
	{
		SdkOpenUrlWnd("用户协议", "https://wutheringwaves.kurogame.com/p/agreement_public.html");
	}

	public bool CanUseSdk()
	{
		if (!PlatformSdkManagerNew.Instance.IsSdkOn && UKuroStaticLibrary.IsModuleLoaded("KuroSDK"))
		{
			return BaseConfigController.Instance.GetPublicValue("UseSDK") == "1";
		}
		return false;
	}

	public void PostKuroSdkEvent(EKuroSdkEventKey eventKey)
	{
		if (PlatformSdkBase == null && !PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			if (eventKey == EKuroSdkEventKey.KUROSDKEXIT)
			{
				ExitGame();
			}
			return;
		}
		switch (eventKey)
		{
		case EKuroSdkEventKey.KUROSDKLOGIN:
			PlatformSdkBase?.SdkLogin();
			break;
		case EKuroSdkEventKey.KUROSDKKICK:
			PlatformSdkBase?.SdkKick();
			break;
		case EKuroSdkEventKey.KUROSDKSELECTROLE:
			ReportSelectRole();
			break;
		case EKuroSdkEventKey.KUROSDKCREATEROLE:
			ReportCreateRole();
			break;
		case EKuroSdkEventKey.KUROSDKLEVEUPROLE:
			ReportLevelUpRole();
			break;
		case EKuroSdkEventKey.KUROSDKEXIT:
			PlatformSdkBase?.SdkExit();
			break;
		case EKuroSdkEventKey.KUROSDKLOGOUT:
			PlatformSdkBase?.SdkLogout();
			break;
		case EKuroSdkEventKey.KUROSDKOPENLOGINWND:
			SdkOpenLoginWnd();
			break;
		case EKuroSdkEventKey.KUROINITIALIZEPOSTWEBVIEW:
			InitPostWebView();
			break;
		case EKuroSdkEventKey.KUROOPENPOSTWEBVIEW:
			OpenPostWebView();
			break;
		case EKuroSdkEventKey.KuroOpenUserCenter:
			OpenUserCenter();
			break;
		case EKuroSdkEventKey.KuroReadProductInfo:
			PlatformSdkBase?.ReadProductInfo();
			break;
		case EKuroSdkEventKey.KuroNotiLanguage:
			NotifyLanguage();
			break;
		case EKuroSdkEventKey.KuroOpenPrivacyClauseWnd:
			PlatformSdkBase?.KuroOpenPrivacyClauseWnd();
			break;
		case EKuroSdkEventKey.KuroShowAgreement:
			PlatformSdkBase?.ShowAgreement();
			break;
		case EKuroSdkEventKey.KUROSDKPAY:
		case EKuroSdkEventKey.KUROSDKOPENSDKWND:
		case EKuroSdkEventKey.KuroDoInit:
			break;
		}
	}

	private void NotifyLanguage()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			string packageLanguage = LanguageSystem.Instance.PackageLanguage;
			PlatformSdkManagerNew.Instance.GetPlatformSdk().NotifyCurrentLanguage(packageLanguage);
		}
		else
		{
			PlatformSdkBase?.NotifyLanguage();
		}
	}

	private void SdkOpenLoginWnd()
	{
		PlatformSdkBase?.SdkOpenLoginWnd();
	}

	public void OpenUserCenter()
	{
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "OpenUserCenter", default(ReadOnlySpan<(string, object)>));
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			string text = LoginModel.Instance.GetSdkLoginConfig()?.Uid;
			if (text != null)
			{
				PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenUserCenter(text, (Action)(() =>
				{
					EventSystem.Instance.Emit(EEventName.SdkRefreshAccessToken);
				}));
				return;
			}
			Log.Instance.Error((ELogModule)116, (ELogAuthor)28, "OpenUserCenter", new ReadOnlySpan<(string, object)>(("userId", (object)text)));
			PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenUserCenter("test", (Action)(() =>
			{
				EventSystem.Instance.Emit(EEventName.SdkRefreshAccessToken);
			}));
		}
		else
		{
			PlatformSdkBase?.OpenUserCenter();
		}
	}

	private void ExitGame()
	{
		if (GlobalData.IsPlayInEditor)
		{
			UKismetSystemLibrary.QuitGame((UObject)(object)GlobalData.World, (APlayerController)null, (EQuitPreference)0, false);
		}
		else if (!CanUseSdk())
		{
			KuroApplication.ExitWithReason(false, "SDK");
		}
	}

	public void SdkPay(int payId, string orderId, string name, string desc, string callBackUrl)
	{
		ISDKPayment sdkPayProduct = KuroSdkControllerTool.GetSdkPayProduct(payId, orderId, name, desc, callBackUrl);
		SdkPay(sdkPayProduct);
	}

	public void SdkPay(ISDKPayment paymentInfo)
	{
		if (CanUseSdk())
		{
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "SdkPay", new ReadOnlySpan<(string, object)>(("SdkPay", (object)paymentInfo)));
			StartSdkPayEvent startSdkPayEvent = new StartSdkPayEvent();
			startSdkPayEvent.s_sdk_pay_order = paymentInfo.cpOrderId;
			startSdkPayEvent.s_sdk_callback_url = paymentInfo.callbackUrl ?? "";
			LogReportController.Instance.LogReport(startSdkPayEvent);
			KuroSdkModel.Instance.CurrentPayingOrderId = paymentInfo.cpOrderId;
			PlatformSdkBase?.SdkPay(paymentInfo);
			KuroSdkModel.Instance.CurrentPayItemName = paymentInfo.goodsName;
			KuroSdkPaymentBindFunction(OnSdkPayEnd);
		}
	}

	public void OnSdkPayEnd(bool payResult, string str)
	{
		if (payResult && KuroSdkModel.Instance.CurrentPayItemName != "")
		{
			StartWaitPayItemTimer();
		}
		EventSystem.Instance.Emit<ESdkDialogResult>(EEventName.SdkPayEnd, (ESdkDialogResult)(payResult ? 2 : 0));
	}

	public void OpenNotice(EOpenNoticeStage stage = EOpenNoticeStage.Normal)
	{
		OpenPostWebView(stage);
	}

	public void OpenFeedback()
	{
		PlatformSdkBase?.OpenFeedback();
	}

	public void SdkOpenUrlWnd(string title, string url, bool isLandscape = true, bool transparent = true, bool webAccelerated = true)
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenWebView(url, (Action)null);
		}
		else
		{
			PlatformSdkBase?.SdkOpenUrlWnd(title, url, isLandscape, transparent, webAccelerated);
		}
	}

	public void OpenExternalUrl(string url)
	{
		PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenExternalUrl(url);
	}

	[AsyncStateMachine(typeof(_003CQueryProductByProductId_003Ed__69))]
	public UniTask<bool> QueryProductByProductId(string[] productList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryProductByProductId_003Ed__69 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.productList = productList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryProductByProductId_003Ed__69>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShareByteData(ShareData shareData, TArray<byte> data)
	{
		PlatformSdkBase?.ShareByteData(shareData, data);
	}

	public void Share(ShareData shareData, string imagePath)
	{
		PlatformSdkBase?.Share(shareData, imagePath);
	}

	public void ShareTexture(ShareData shareData, string texturePath)
	{
		PlatformSdkBase?.ShareTexture(shareData, texturePath);
	}

	private string GetCurrentQueryChannel()
	{
		return "";
	}

	public void OpenWebView(string title, string url, bool isLandscape, WebViewOpenSource openSource, bool webAccelerated = true, string identifier = "Default")
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenWebView(url, (Action)null);
			return;
		}
		bool webViewTransparent = GetWebViewTransparent(openSource);
		PlatformSdkBase?.OpenWebView(title, url, isLandscape, webViewTransparent, webAccelerated, identifier);
	}

	private static bool GetWebViewTransparent(WebViewOpenSource openSource)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (openSource.Type == EWebViewOpenSource.H5Activity)
		{
			Nullable config = ConfigH5JumpActivityById.GetConfig(openSource.Id, true);
			if (!config.HasValue)
			{
				return true;
			}
			H5JumpActivity valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.WebViewTransparent;
		}
		return true;
	}

	public void KuroSdkLoginBindFunction(Action<FLoginStruct> loginFunction)
	{
		PlatformSdkBase?.KuroSdkLoginBindFunction(loginFunction);
	}

	public void KuroSdkLoginBindFunction(Action<ILoginInfo> loginFunction)
	{
		PlatformSdkBase?.KuroSdkLoginBindFunction(loginFunction);
	}

	public void KuroSdkKickBindFunction()
	{
		PlatformSdkBase?.KuroSdkKickBindFunction();
	}

	public void KuroSdkLogoutBindFunction(Action callback)
	{
		PlatformSdkBase?.KuroSdkLogoutBindFunction(callback);
	}

	public void KuroSdkPaymentBindFunction(Action<bool, string> paymentFunction)
	{
		PlatformSdkBase?.KuroSdkPaymentBindFunction(paymentFunction);
	}

	public void JoinSessionBindFunction(Action<string, string> callback)
	{
		PlatformSdkBase?.JoinSessionBindFunction(callback);
	}

	public void SetPostWebViewRedPointState(bool state)
	{
		CurrentPostViewRedPointState = state;
	}

	public void SetCustomerServiceRedPointState(bool state)
	{
		PlatformSdkBase?.SetCustomerServiceShowState(state);
	}

	public bool GetPostWebViewRedPointState()
	{
		if (IfNeedPostWebViewOnClient())
		{
			return KuroSdkModel.Instance.NoticeRedDotState;
		}
		return CurrentPostViewRedPointState;
	}

	public bool NeedShowCustomerService()
	{
		return ChannelController.Instance.CheckCustomerServiceOpen();
	}

	public bool GetCustomerServiceRedPointState()
	{
		if (PlatformSdkBase != null)
		{
			return PlatformSdkBase.GetCustomerServiceShowState();
		}
		return false;
	}

	public void OpenCustomerService(EKuroSdkOpenCustomerServerType fromType)
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenCustomerService();
			return;
		}
		PlatformSdkBase?.ResetCustomServerRedDot();
		PlatformSdkBase?.OpenCustomerService(fromType);
	}

	public bool GetIfCanQRCodeLogin()
	{
		if (!CanUseSdk())
		{
			return false;
		}
		return PlatformSdkBase?.GetIsQRCodeLogin() ?? false;
	}

	public void DoQRCodeLogin()
	{
		if (CanUseSdk())
		{
			PlatformSdkBase?.QRCodeLogin();
		}
	}

	public bool CheckPhotoPermission()
	{
		if (!CanUseSdk() || PlatformSdkBase == null)
		{
			return true;
		}
		return PlatformSdkBase?.CheckPhotoPermission() ?? true;
	}

	public void RequestPhotoPermission(Action<bool> callBack)
	{
		if (CanUseSdk())
		{
			PlatformSdkBase?.RequestPhotoPermission(callBack);
		}
	}

	public void CancelCurrentWaitPayItemTimer(bool clearPayItem = true)
	{
		if (clearPayItem)
		{
			KuroSdkModel.Instance.CurrentPayItemName = "";
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "CancelCurrentWaitPayItemTimer clearPayItem", default(ReadOnlySpan<(string, object)>));
		}
		if (WaitPayResponseTimerId != null)
		{
			TimerSystem.Instance.Remove(WaitPayResponseTimerId);
			WaitPayResponseTimerId = null;
		}
	}

	public void CancelQueryProductTimer()
	{
		if (CheckQueryProductTimerId != null)
		{
			TimerSystem.Instance.Remove(CheckQueryProductTimerId);
			CheckQueryProductTimerId = null;
		}
	}

	private void StartQueryProductTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		CancelQueryProductTimer();
		CheckQueryProductTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			CustomPromise<bool>? queryPromise = KuroSdkModel.Instance.QueryPromise;
			if (queryPromise != null && queryPromise.IsPending)
			{
				KuroSdkModel.Instance.QueryPromise.SetResult(false);
			}
			CheckQueryProductTimerId = null;
		}), 10000f, (Stat)null, (string)null, true, 1f);
	}

	public void StartWaitPayItemTimer()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		CancelCurrentWaitPayItemTimer(clearPayItem: false);
		int? waitPaySuccessTime = PayItemConfig.Instance.GetWaitPaySuccessTime();
		WaitPayResponseTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			string currentPayItemName = KuroSdkModel.Instance.CurrentPayItemName;
			if (StringUtils.IsBlank(currentPayItemName))
			{
				WaitPayResponseTimerId = null;
			}
			else
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PayResTimeOut);
				confirmBoxDataNew.SetTextArgs(currentPayItemName);
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				WaitPayResponseTimerId = null;
			}
		}), (float)waitPaySuccessTime.Value, (Stat)null, (string)null, true, 1f);
	}

	public void RequestServerPlayOnlyState()
	{
		PsnSettingRequest val = PsnSettingRequest.Create();
		Net.Instance.Call((ERequestMessageId)28686, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PsnSettingResponse val3 = (PsnSettingResponse)msg;
			KuroSdkModel.Instance.SetPlayStationPlayOnlyState(val3.MatchPsnUser);
		}), 0);
		XboxSettingRequest val2 = XboxSettingRequest.Create();
		Net.Instance.Call((ERequestMessageId)28668, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			XboxSettingResponse val3 = (XboxSettingResponse)msg;
			KuroSdkModel.Instance.SetXboxPlayOnlyState(val3.MatchXboxUser);
		}), 0);
	}

	public void RequestWebSign()
	{
		PlayerGameTokenRequest val = PlayerGameTokenRequest.Create();
		Net.Instance.Call((ERequestMessageId)23070, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PlayerGameTokenResponse val2 = (PlayerGameTokenResponse)msg;
			KuroSdkModel.Instance.NoticeSign = ((val2 != null) ? val2.GameToken : null) ?? "";
			CheckNoticeRedDot(0f);
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestUpdatePlatformBlockAccount_003Ed__98))]
	public UniTask RequestUpdatePlatformBlockAccount()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestUpdatePlatformBlockAccount_003Ed__98 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestUpdatePlatformBlockAccount_003Ed__98>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestChangeServerPlayStationPlayOnlyState(bool state)
	{
		PsnSettingUpdateRequest val = PsnSettingUpdateRequest.Create();
		val.MatchPsnUser = state;
		Net.Instance.Call((ERequestMessageId)17329, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			PsnSettingUpdateResponse val2 = (PsnSettingUpdateResponse)msg;
			if (val2 == null || (int)val2.ErrorCode > 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21812);
			}
			else
			{
				KuroSdkModel.Instance.SetPlayStationPlayOnlyState(state);
			}
		}), 0);
	}

	public void RequestChangeServerXboxPlayOnlyState(bool state)
	{
		XboxSettingUpdateRequest val = XboxSettingUpdateRequest.Create();
		val.MatchXboxUser = state;
		val.XboxBlockUserCreatedContentViewing = !CheckPrivilege(ESdkPrivilege.UserGeneratedContent);
		Net.Instance.Call((ERequestMessageId)27837, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			XboxSettingUpdateResponse val2 = (XboxSettingUpdateResponse)msg;
			if (val2 == null || (int)val2.ErrorCode > 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21812);
			}
			KuroSdkModel.Instance.SetXboxPlayOnlyState(state);
		}), 0);
	}

	private bool CheckIfCanOpenReviewView()
	{
		if (!KuroSdkModel.Instance.NeedOpenReviewState)
		{
			return false;
		}
		return true;
	}

	public void TryOpenReview()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		if (!CheckIfCanOpenReviewView())
		{
			return;
		}
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			double global = LocalStorage.GetGlobal(ELocalStorageGlobalKey.LastReviewTime, 0.0);
			int valueOrDefault = CommonConfig.Instance.GetReviewCd().GetValueOrDefault();
			double serverTime = TimeUtil.Instance.GetServerTime();
			if (serverTime - global > (double)valueOrDefault)
			{
				LocalStorage.SetGlobal(ELocalStorageGlobalKey.LastReviewTime, serverTime);
				OpenReview();
			}
			else
			{
				KuroSdkModel.Instance.NeedOpenReviewState = false;
			}
		}), (float)KuroSdkModel.Instance.ReviewDelay, (Stat)null, (string)null, true, 1f);
	}

	private void OpenReview()
	{
		if (KuroSdkModel.Instance.NeedReviewConfirmBox)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ShowReviewConfirm);
			confirmBoxDataNew.SetCloseFunction(() =>
			{
				if (PlatformSdkBase != null)
				{
					PlatformSdkBase.OpenReview(KuroSdkModel.Instance.CurrentReviewId);
					KuroSdkModel.Instance.NeedOpenReviewState = false;
				}
			});
			ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
		}
		else if (PlatformSdkBase != null)
		{
			PlatformSdkBase.OpenReview(KuroSdkModel.Instance.CurrentReviewId);
			KuroSdkModel.Instance.NeedOpenReviewState = false;
		}
	}

	private void OnAppGradeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AppGradeNotify val = (AppGradeNotify)msg;
		KuroSdkModel.Instance.NeedOpenReviewState = true;
		KuroSdkModel.Instance.ReviewDelay = val.Delay;
		KuroSdkModel.Instance.CurrentReviewId = val.Id;
		if (val.Type != 1)
		{
			TryOpenReview();
		}
	}

	public void ClientOpenReview()
	{
		KuroSdkModel.Instance.NeedOpenReviewState = true;
		KuroSdkModel.Instance.ReviewDelay = 1000;
		TryOpenReview();
	}

	public void SetCursor(string path)
	{
		if (PlatformSdkBase != null)
		{
			PlatformSdkBase.SetCursor(path);
		}
	}

	private void ReportSelectRole()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToServer((EReportRoleDataType)1, ConvertRoleInfoData(KuroSdkControllerTool.GetRoleInfoData()));
		}
		else
		{
			PlatformSdkBase?.SdkSelectRole();
		}
	}

	private void ReportCreateRole()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToServer((EReportRoleDataType)0, ConvertRoleInfoData(KuroSdkControllerTool.GetCreateRoleInfoData()));
		}
		else
		{
			PlatformSdkBase?.SdkCreateRole();
		}
	}

	private void ReportLevelUpRole()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToServer((EReportRoleDataType)2, ConvertRoleInfoData(KuroSdkControllerTool.GetRoleInfoData()));
		}
		else
		{
			PlatformSdkBase?.SdkLevelUpRole();
		}
	}

	private ReportRoleData ConvertRoleInfoData(RoleInfoSdk roleInfoData)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		return new ReportRoleData
		{
			roleId = roleInfoData.RoleId,
			roleLevel = roleInfoData.RoleLevel,
			roleName = roleInfoData.RoleName,
			serverId = roleInfoData.ServerId,
			serverName = roleInfoData.ServerName
		};
	}

	private void BindWebViewCloseDelegate()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().BindOnWebViewCloseCallBack((Action)(() =>
			{
				EventSystem.Instance.Emit(EEventName.SdkRefreshNoticeRedDot);
			}));
		}
		else
		{
			PlatformSdkBase?.BindWebViewCloseDelegate(() =>
			{
				EventSystem.Instance.Emit(EEventName.SdkRefreshNoticeRedDot);
			});
		}
	}

	private bool IfNeedPostWebViewOnClient()
	{
		return true;
	}

	private void InitPostWebView()
	{
		if (!IfNeedPostWebViewOnClient())
		{
			PlatformSdkBase?.InitializePostWebView();
		}
		else
		{
			TryInitPostWebView();
		}
	}

	private void OpenPostWebView(EOpenNoticeStage stage = EOpenNoticeStage.Normal)
	{
		NoticeClickLogEvent logData = new NoticeClickLogEvent();
		LogReportController.Instance.LogReport(logData);
		if (IfNeedPostWebViewOnClient())
		{
			OpenPostWebViewOnClient(stage);
		}
		else
		{
			PlatformSdkBase?.OpenPostWebView();
		}
	}

	private void OpenPostWebViewOnClient(EOpenNoticeStage stage = EOpenNoticeStage.Normal)
	{
		HttpGetNoticeH5Data((bool state, int urlIndex) =>
		{
			if (state)
			{
				string noticeUrl = KuroSdkModel.Instance.GetNoticeUrl(urlIndex, stage);
				OpenWebView("", noticeUrl, isLandscape: true, WebViewOpenSource.Notice);
				Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "OpenPostWebViewOnClient", new ReadOnlySpan<(string, object)>(("urlIndex", (object)urlIndex)));
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("state", state);
				buffer[1] = ("urlIndex", urlIndex);
				instance.Error((ELogModule)116, (ELogAuthor)28, "OpenPostWebViewOnClientFail", (ReadOnlySpan<(string, object)>)buffer);
			}
		});
	}

	private void HttpGetNoticeH5Data(Action<bool, int> callBack, int currentIndex = 0)
	{
		if (KuroSdkModel.Instance.GetEntryPointData() == null)
		{
			callBack(arg1: false, currentIndex);
			return;
		}
		if (currentIndex >= KuroSdkModel.Instance.GetEntryPointData().h5AppUrl.Length)
		{
			callBack(arg1: false, currentIndex);
			return;
		}
		Http.Get(KuroSdkModel.Instance.GetNoticeUrl(currentIndex), (Dictionary<string, string>)null, (Action<bool, int, string>)((bool success, int code, string data) =>
		{
			if (!success || code != 200)
			{
				HttpGetNoticeH5Data(callBack, currentIndex + 1);
			}
			else
			{
				callBack(arg1: true, currentIndex);
			}
		}), (float?)null);
	}

	private void HttpGetInfo(string url, Action<bool, int, string> callBack, int currentTryCount = 0)
	{
		Http.Get(url, (Dictionary<string, string>)null, (Action<bool, int, string>)((bool success, int code, string data) =>
		{
			if (!success || code != 200)
			{
				int num = currentTryCount + 1;
				if (num < 3)
				{
					HttpGetInfo(url, callBack, num);
				}
				else
				{
					callBack(arg1: false, code, data);
				}
			}
			else
			{
				callBack(arg1: true, code, data);
			}
		}), (float?)null);
	}

	public void TryInitIntroductionParam()
	{
		if (TryInitIntroductionParamState)
		{
			return;
		}
		string introductionVersionUrl = KuroSdkModel.Instance.GetIntroductionVersionUrl();
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "TryInitIntroductionParam", new ReadOnlySpan<(string, object)>(("url", (object)introductionVersionUrl)));
		HttpGetInfo(introductionVersionUrl, (bool state, int code, string data) =>
		{
			if (!state)
			{
				string introductionVersionUrl2 = KuroSdkModel.Instance.GetIntroductionVersionUrl();
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("state", state);
				buffer[1] = ("code", code);
				buffer[2] = ("url", introductionVersionUrl2);
				instance.Info((ELogModule)116, (ELogAuthor)28, "TryInitIntroductionParam fail", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				IntroductionData introductionData = Json.Decode<IntroductionData>(data, (JsonSerializerOptions)null);
				KuroSdkModel.Instance.SetIntroductionData(introductionData);
			}
			TryInitIntroductionParamState = false;
		});
	}

	private void TryInitPostWebView()
	{
		if (!IfNeedPostWebViewOnClient())
		{
			return;
		}
		string currentLoginServerId = LoginServerModel.Instance.GetCurrentLoginServerId();
		if (currentLoginServerId == "" || currentLoginServerId == "0" || TryInitPostWebViewState)
		{
			return;
		}
		TryInitPostWebViewState = true;
		string entryPointUrl = KuroSdkModel.Instance.GetEntryPointUrl();
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "TryInitPostWebView", new ReadOnlySpan<(string, object)>(("url", (object)entryPointUrl)));
		HttpGetInfo(entryPointUrl, (bool state, int code, string data) =>
		{
			if (!state)
			{
				string entryPointUrl2 = KuroSdkModel.Instance.GetEntryPointUrl();
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("state", state);
				buffer[1] = ("code", code);
				buffer[2] = ("url", entryPointUrl2);
				instance.Info((ELogModule)116, (ELogAuthor)28, "TryInitPostWebView fail", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				PostWebViewEntryPointData entryPointData = Json.Decode<PostWebViewEntryPointData>(data, (JsonSerializerOptions)null);
				KuroSdkModel.Instance.SetEntryPointData(entryPointData);
			}
			TryInitPostWebViewState = false;
		});
	}

	private void CheckNoticeRedDot(float delta)
	{
		GameModeModel instance = GameModeModel.Instance;
		if (instance == null || instance.LoadingPhase != ELoadingPhase.Finished || KuroSdkModel.Instance.NoticeSign == "")
		{
			return;
		}
		HttpGetNoticeRedDotState((bool state, int code, string data) =>
		{
			if (state)
			{
				NoticeRedDotData noticeRedDotData = Json.Decode<NoticeRedDotData>(data, (JsonSerializerOptions)null);
				KuroSdkModel.Instance.NoticeRedDotState = noticeRedDotData.data;
				EventSystem.Instance.Emit(EEventName.SdkPostWebViewRedPointRefresh);
			}
			else
			{
				KuroSdkModel.Instance.NoticeRedDotState = false;
				EventSystem.Instance.Emit(EEventName.SdkPostWebViewRedPointRefresh);
			}
		});
	}

	private void HttpGetNoticeRedDotState(Action<bool, int, string> callBack, int currentIndex = 0)
	{
		if (KuroSdkModel.Instance.GetEntryPointData() == null)
		{
			callBack(arg1: false, 0, "");
			return;
		}
		if (currentIndex >= KuroSdkModel.Instance.GetEntryPointData().apiUrls.Length)
		{
			callBack(arg1: false, 0, "");
			return;
		}
		Http.Get(KuroSdkModel.Instance.GetQueryNoticeRedDotStateUrl(currentIndex), (Dictionary<string, string>)null, (Action<bool, int, string>)((bool success, int code, string data) =>
		{
			if (!success || code != 200)
			{
				HttpGetNoticeRedDotState(callBack, currentIndex + 1);
			}
			else
			{
				callBack(success, code, data);
			}
		}), (float?)null);
	}

	private void HttpGetNoticeContentData(Action<bool, int, string> callBack, int currentIndex = 0)
	{
		if (KuroSdkModel.Instance.GetEntryPointData() == null)
		{
			callBack(arg1: false, 0, "");
			return;
		}
		if (currentIndex >= KuroSdkModel.Instance.GetEntryPointData().contentUrl.Length)
		{
			callBack(arg1: false, 0, "");
			return;
		}
		Http.Get(KuroSdkModel.Instance.GetNoticeContentUrl(currentIndex), (Dictionary<string, string>)null, (Action<bool, int, string>)((bool success, int code, string data) =>
		{
			if (!success || code != 200)
			{
				HttpGetNoticeContentData(callBack, currentIndex + 1);
			}
			else
			{
				callBack(success, code, data);
			}
		}), (float?)null);
	}

	public void RecoverSdkData()
	{
		PlatformSdkBase?.RecoverSdkData();
	}

	public void ShowExternalLogin()
	{
		PlatformSdkBase?.ShowExternalLogin();
	}

	public void UnlockSdkTrophy(string id)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().UnlockSdkTrophy(int.Parse(id));
		}
		else
		{
			PlatformSdkBase?.UnlockSdkTrophy(id);
		}
	}

	public bool CheckIfPioneer()
	{
		string packageId = GetPackageId();
		if (packageId == null || packageId == "")
		{
			return false;
		}
		IReadOnlyList<string> pioneerPkgIdList = CommonConfig.Instance.GetPioneerPkgIdList();
		for (int i = 0; i < pioneerPkgIdList.Count; i++)
		{
			if (pioneerPkgIdList[i] == packageId)
			{
				return true;
			}
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CGetCommunicationRestrictedAsync_003Ed__128))]
	public UniTask<ESdkCommunicationRestricted> GetCommunicationRestrictedAsync(string? accountId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetCommunicationRestrictedAsync_003Ed__128 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ESdkCommunicationRestricted>.Create();
		obj._003C_003E4__this = this;
		obj.accountId = accountId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetCommunicationRestrictedAsync_003Ed__128>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenMessageBox_003Ed__129))]
	public UniTask<bool> OpenMessageBox(string accountId, ESdkMessageBoxMode dialogMode, ESdkMessageBoxType msgType, ESdkPrivilege sdkPrivilege = ESdkPrivilege.Invalid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003COpenMessageBox_003Ed__129 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.accountId = accountId;
		obj.dialogMode = dialogMode;
		obj.msgType = msgType;
		obj.sdkPrivilege = sdkPrivilege;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenMessageBox_003Ed__129>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetThirdPartyLoginInfoAsync_003Ed__130))]
	public UniTask<(string, string, string)> GetThirdPartyLoginInfoAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetThirdPartyLoginInfoAsync_003Ed__130 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(string, string, string)>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetThirdPartyLoginInfoAsync_003Ed__130>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetSdkBlockingUser_003Ed__131))]
	public UniTask<Dictionary<string, bool>> GetSdkBlockingUser()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkBlockingUser_003Ed__131 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<string, bool>>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkBlockingUser_003Ed__131>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetPlayOnly(bool state)
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().SetPlayOnly(state);
		}
		else
		{
			PlatformSdkBase?.SetPlayOnly(state);
		}
	}

	public bool NeedCheckPlayOnly()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().NeedCheckPlayOnly();
		}
		return PlatformSdkBase?.NeedCheckPlayOnly() ?? false;
	}

	public bool GetSdkFriendOnlyState()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().GetSdkFriendOnlyState();
		}
		return PlatformSdkBase?.GetSdkFriendOnlyState() ?? false;
	}

	public bool PlayOnly()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().PlayOnly();
		}
		return PlatformSdkBase?.PlayOnly() ?? false;
	}

	public void SaveSdkFriendOnlyState(bool state)
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().SaveSdkFriendOnlyState(state);
		}
		else
		{
			PlatformSdkBase?.SaveSdkFriendOnlyState(state);
		}
	}

	public bool SupportSwitchFriendShowType()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().SupportSwitchFriendShowType();
		}
		return PlatformSdkBase?.SupportSwitchFriendShowType() ?? false;
	}

	public bool NeedShowThirdPartyId()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().NeedShowThirdPartyId();
		}
		return PlatformSdkBase?.NeedShowThirdPartyId() ?? false;
	}

	public string CreatePlayerSession(int? id)
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			EPlayStationJoinAble gameJoinTypeToPlayStationJoinType = OnlineModel.Instance.GetGameJoinTypeToPlayStationJoinType();
			PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
			if (platformSdk == null)
			{
				return null;
			}
			return platformSdk.CreatePlayerSession((int)gameJoinTypeToPlayStationJoinType, id.GetValueOrDefault());
		}
		return "-1";
	}

	public void JoinPlayerSession(string playerSession)
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
			if (platformSdk != null)
			{
				platformSdk.JoinPlayerSession(playerSession);
			}
		}
	}

	public void SetMultiPlayerActivity(int currentPlayerCount, int maxPlayerCount, string playerSession, EXboxMultiplayerActivityJoinRestriction restriction)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkBase?.SetMultiPlayerActivity(currentPlayerCount, maxPlayerCount, playerSession, restriction);
		}
	}

	public void LeavePlayerSession()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
			if (platformSdk != null)
			{
				platformSdk.LeavePlayerSession();
			}
		}
	}

	public void LeaveMultiPlayerActivity()
	{
		if (!PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkBase?.LeaveMultiPlayerActivity();
		}
	}

	public void GetCommunicationRestricted(string? accountId, Action<ESdkCommunicationRestricted> callBack)
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().GetCommunicationRestricted(accountId, callBack);
			return;
		}
		if (PlatformSdkBase == null)
		{
			callBack((ESdkCommunicationRestricted)0);
			return;
		}
		bool flag = PlatformSdkBase?.CheckPrivilege(ESdkPrivilege.Communications) ?? true;
		callBack((ESdkCommunicationRestricted)(!flag));
	}

	public bool CheckPrivilege(ESdkPrivilege privilege)
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return true;
		}
		if (PlatformSdkBase == null)
		{
			return true;
		}
		return PlatformSdkBase?.CheckPrivilege(privilege) ?? true;
	}

	public string GetPlayerIdByPlayerSessionId(string playerSession)
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().GetPlayerIdByPlayerSessionId(playerSession);
		}
		return PlatformSdkBase?.GetSessionId(playerSession) ?? "-1";
	}

	public void OpenProfileCard(string id)
	{
		PlatformSdkBase?.OpenProfileCard(id);
	}

	public bool SupportSwitchFriendSearchByThirdPartyId()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().SupportSwitchFriendSearchByThirdPartyId();
		}
		return PlatformSdkBase?.SupportSwitchFriendSearchByThirdPartyId() ?? false;
	}

	public void UpdateRecentPlayer(string[] ids)
	{
		PlatformSdkBase?.UpdateRecentPlayer(ids);
	}

	public bool CheckIfSingleServerAfterSelect()
	{
		return PlatformSdkBase?.CheckIfSingleServerAfterSelect() ?? false;
	}

	[AsyncStateMachine(typeof(_003CSaveSingleServerRegion_003Ed__151))]
	public UniTask<bool> SaveSingleServerRegion(int loginType, string region, string userId, string userName, string token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CSaveSingleServerRegion_003Ed__151 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.loginType = loginType;
		obj.region = region;
		obj.userId = userId;
		obj.userName = userName;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSaveSingleServerRegion_003Ed__151>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnLogin_003Ed__152))]
	private UniTask OnLogin(FLoginStruct result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnLogin_003Ed__152 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.result = result;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnLogin_003Ed__152>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CQuerySingleServerRegion_003Ed__153))]
	public UniTask<string> QuerySingleServerRegion(ILoginInfo result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CQuerySingleServerRegion_003Ed__153 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj._003C_003E4__this = this;
		obj.result = result;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQuerySingleServerRegion_003Ed__153>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetUserGeneratedContentRestricted_003Ed__154))]
	public UniTask<ESdkCommunicationRestricted> GetUserGeneratedContentRestricted(string? accountId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetUserGeneratedContentRestricted_003Ed__154 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ESdkCommunicationRestricted>.Create();
		obj._003C_003E4__this = this;
		obj.accountId = accountId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetUserGeneratedContentRestricted_003Ed__154>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CheckPermission(string id, ESdkPermission permission, Action<bool> callback)
	{
		PlatformSdkBase?.CheckPermission(id, permission, callback);
	}

	public string GetExternalToken()
	{
		return PlatformSdkBase?.GetExternalToken() ?? "";
	}

	[AsyncStateMachine(typeof(_003CGetExternalCollectionId_003Ed__157))]
	public UniTask<string> GetExternalCollectionId()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetExternalCollectionId_003Ed__157 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetExternalCollectionId_003Ed__157>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshXboxPlayOnlyState()
	{
		if (Info.Instance.IsXboxPlatform())
		{
			bool flag = CheckPrivilege(ESdkPrivilege.CrossPlay);
			RequestChangeServerXboxPlayOnlyState(!flag);
		}
	}

	public static KuroSdkController GetOrCreateInstance()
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
		_Instance = new KuroSdkController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static KuroSdkController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
