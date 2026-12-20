using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlayStation5Sdk : PlatformSdkNew
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass110_0
	{
		public PlayStation5Sdk _003C_003E4__this;

		public string checkStr;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetCommunicationRestrictedAsync_003Ed__98 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ESdkCommunicationRestricted> _003C_003Et__builder;

		public PlayStation5Sdk _003C_003E4__this;

		public string accountId;

		private Awaiter<ESdkCommunicationRestricted> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStation5Sdk playStation5Sdk = _003C_003E4__this;
			ESdkCommunicationRestricted result;
			try
			{
				Awaiter<ESdkCommunicationRestricted> val;
				if (num != 0)
				{
					UniTaskCompletionSource<ESdkCommunicationRestricted> tcs = new UniTaskCompletionSource<ESdkCommunicationRestricted>();
					playStation5Sdk.GetCommunicationRestricted(accountId, (ESdkCommunicationRestricted ret) =>
					{
						tcs.TrySetResult(ret);
					});
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESdkCommunicationRestricted>, _003CGetCommunicationRestrictedAsync_003Ed__98>(ref val, ref this);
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
	private struct _003CGetPlayStationAccountId_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IPlayStationAccountData> _003C_003Et__builder;

		public string userId;

		private Awaiter<IPlayStationAccountData> _003C_003Eu__1;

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
			IPlayStationAccountData result;
			try
			{
				Awaiter<IPlayStationAccountData> val;
				if (num != 0)
				{
					string accountIdByUserId = UKuroStaticPS5Library.GetAccountIdByUserId(ref userId);
					val = UniTask.FromResult<IPlayStationAccountData>(new IPlayStationAccountData
					{
						AccountId = accountIdByUserId,
						ResultCode = 0
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IPlayStationAccountData>, _003CGetPlayStationAccountId_003Ed__60>(ref val, ref this);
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
	private struct _003CGetPlayStationOnlineId_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IPlayStationOnlineData> _003C_003Et__builder;

		public string userId;

		private Awaiter<IPlayStationOnlineData> _003C_003Eu__1;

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
			IPlayStationOnlineData result;
			try
			{
				Awaiter<IPlayStationOnlineData> val;
				if (num != 0)
				{
					string onlineIdByUserId = UKuroStaticPS5Library.GetOnlineIdByUserId(ref userId);
					val = UniTask.FromResult<IPlayStationOnlineData>(new IPlayStationOnlineData
					{
						OnlineId = onlineIdByUserId,
						ResultCode = 0
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IPlayStationOnlineData>, _003CGetPlayStationOnlineId_003Ed__59>(ref val, ref this);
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
	private struct _003CGetPsnStoreProducts_003Ed__83 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<TArray<FProductData>> _003C_003Et__builder;

		public PlayStation5Sdk _003C_003E4__this;

		private Awaiter<TArray<FProductData>?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStation5Sdk playStation5Sdk = _003C_003E4__this;
			TArray<FProductData> result2;
			try
			{
				Awaiter<TArray<FProductData>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				}
				PlayStation5Sdk playStation5Sdk2 = _003C_003E4__this;
				long num2 = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
				if (num2 - playStation5Sdk.LastGetStoreProductsTime > 30000)
				{
					playStation5Sdk.LastGetStoreProductsTime = num2;
					int offset = 0;
					TArray<FProductData> result = new TArray<FProductData>();
					UniTaskCompletionSource<TArray<FProductData>?> tcs = new UniTaskCompletionSource<TArray<FProductData>>();
					playStation5Sdk.GetPsnStoreProductsWithParams(offset, playStation5Sdk.GetProductCount, result, (TArray<FProductData> products) =>
					{
						playStation5Sdk2.PsnProducts = products;
						tcs.TrySetResult(playStation5Sdk2.PsnProducts);
					});
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TArray<FProductData>>, _003CGetPsnStoreProducts_003Ed__83>(ref val, ref this);
						return;
					}
					goto IL_00f6;
				}
				result2 = playStation5Sdk.PsnProducts;
				goto end_IL_000e;
				IL_00f6:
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
	private struct _003CGetSdkAccountId_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, string>> _003C_003Et__builder;

		public List<string> userIdList;

		public PlayStation5Sdk _003C_003E4__this;

		private Dictionary<string, string> _003CresultMap_003E5__2;

		private int _003Ci_003E5__3;

		private string _003CuserId_003E5__4;

		private Awaiter<IPlayStationAccountData> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStation5Sdk playStation5Sdk = _003C_003E4__this;
			Dictionary<string, string> result2;
			try
			{
				if (num != 0)
				{
					_003CresultMap_003E5__2 = new Dictionary<string, string>();
					_003Ci_003E5__3 = 0;
					goto IL_00e0;
				}
				Awaiter<IPlayStationAccountData> val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00a0;
				IL_00a0:
				IPlayStationAccountData result = val.GetResult();
				if (result.ResultCode == 0)
				{
					_003CresultMap_003E5__2[_003CuserId_003E5__4] = result.AccountId;
				}
				_003CuserId_003E5__4 = null;
				_003Ci_003E5__3++;
				goto IL_00e0;
				IL_00e0:
				if (_003Ci_003E5__3 < userIdList.Count)
				{
					_003CuserId_003E5__4 = userIdList[_003Ci_003E5__3];
					val = playStation5Sdk.GetPlayStationAccountId(_003CuserId_003E5__4).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IPlayStationAccountData>, _003CGetSdkAccountId_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				}
				result2 = _003CresultMap_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CresultMap_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CresultMap_003E5__2 = null;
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
	private struct _003CGetSdkBlockingUser_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, bool>> _003C_003Et__builder;

		public PlayStation5Sdk _003C_003E4__this;

		private Awaiter<Dictionary<string, bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStation5Sdk playStation5Sdk = _003C_003E4__this;
			Dictionary<string, bool> result;
			try
			{
				Awaiter<Dictionary<string, bool>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0146;
				}
				PlayStation5Sdk playStation5Sdk2 = _003C_003E4__this;
				long num2 = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
				UniTaskCompletionSource<Dictionary<string, bool>> tcs;
				if (num2 - playStation5Sdk.LastGetBlockTime >= 120000 || !playStation5Sdk.FirstTimeGetBlockState)
				{
					playStation5Sdk.LastGetBlockTime = num2;
					LauncherLog.Instance.Debug("GetSdkBlockingUser", default(ReadOnlySpan<(string, object)>));
					playStation5Sdk.CacheBlockMap = new Dictionary<string, bool>();
					tcs = new UniTaskCompletionSource<Dictionary<string, bool>>();
					int num3 = 0;
					int num4 = 2000;
					FPlayStationGetBlockResult val2 = DelegateUtils.ToManualReleaseDelegate<FPlayStationGetBlockResult>((Delegate)new Action<FBlockUserData>(OnGetBlockUserData));
					UKuroStaticPS5Library.GetBlockUserListAsync(ref num3, ref num4, ref val2);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, bool>>, _003CGetSdkBlockingUser_003Ed__54>(ref val, ref this);
						return;
					}
					goto IL_0146;
				}
				LauncherLog.Instance.Debug("频繁调用，直接返回缓存的屏蔽用户列表", default(ReadOnlySpan<(string, object)>));
				result = playStation5Sdk.CacheBlockMap;
				goto end_IL_000e;
				IL_0146:
				result = val.GetResult();
				end_IL_000e:
				void OnGetBlockUserData(FBlockUserData data)
				{
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<FBlockUserData>(OnGetBlockUserData));
					LauncherLog.Instance.Debug("当前获取的blockingUser", ("num", (object)data.blockUsers.Num()));
					if ((UnrealScriptStructProxy)(object)data != (UnrealScriptStructProxy)null && data.blockUsers != null)
					{
						int num5 = data.blockUsers.Num();
						for (int i = 0; i < num5; i++)
						{
							playStation5Sdk2.CacheBlockMap[data.blockUsers.Get(i)] = true;
						}
					}
					playStation5Sdk2.FirstTimeGetBlockState = true;
					tcs.TrySetResult(playStation5Sdk2.CacheBlockMap);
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
	private struct _003CGetSdkOnlineId_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, string>> _003C_003Et__builder;

		public List<string> userIdList;

		public PlayStation5Sdk _003C_003E4__this;

		private Dictionary<string, string> _003CresultMap_003E5__2;

		private int _003Ci_003E5__3;

		private string _003CuserId_003E5__4;

		private Awaiter<IPlayStationOnlineData> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStation5Sdk playStation5Sdk = _003C_003E4__this;
			Dictionary<string, string> result2;
			try
			{
				if (num != 0)
				{
					_003CresultMap_003E5__2 = new Dictionary<string, string>();
					_003Ci_003E5__3 = 0;
					goto IL_00e3;
				}
				Awaiter<IPlayStationOnlineData> val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00a0;
				IL_00a0:
				IPlayStationOnlineData result = val.GetResult();
				if (result.ResultCode == 0)
				{
					_003CresultMap_003E5__2[_003CuserId_003E5__4] = result.OnlineId;
				}
				_003CuserId_003E5__4 = null;
				_003Ci_003E5__3++;
				goto IL_00e3;
				IL_00e3:
				if (_003Ci_003E5__3 < userIdList.Count)
				{
					_003CuserId_003E5__4 = userIdList[_003Ci_003E5__3];
					val = playStation5Sdk.GetPlayStationOnlineId(_003CuserId_003E5__4).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IPlayStationOnlineData>, _003CGetSdkOnlineId_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				}
				LauncherLog.Instance.Debug("当前获取的onlineIdMap", ("map", (object)_003CresultMap_003E5__2));
				result2 = _003CresultMap_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CresultMap_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CresultMap_003E5__2 = null;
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
	private struct _003CGetSdkTrophyInfo_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<ISdkTrophyInfo>> _003C_003Et__builder;

		public PlayStation5Sdk _003C_003E4__this;

		public int offset;

		public int length;

		private Awaiter<List<ISdkTrophyInfo>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStation5Sdk playStation5Sdk = _003C_003E4__this;
			List<ISdkTrophyInfo> result;
			try
			{
				Awaiter<List<ISdkTrophyInfo>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008a;
				}
				if (playStation5Sdk.PlayStationTrophy != null)
				{
					val = playStation5Sdk.PlayStationTrophy.GetSdkTrophyInfo(offset, length).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<ISdkTrophyInfo>>, _003CGetSdkTrophyInfo_003Ed__61>(ref val, ref this);
						return;
					}
					goto IL_008a;
				}
				result = new List<ISdkTrophyInfo>();
				goto end_IL_000e;
				IL_008a:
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
	private struct _003CGetSdkUserIdByAccountId_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		private void MoveNext()
		{
			string result;
			try
			{
				result = "";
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
	private struct _003CGetSelfAccountId_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public PlayStation5Sdk _003C_003E4__this;

		private Awaiter<Dictionary<string, string>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStation5Sdk playStation5Sdk = _003C_003E4__this;
			string selfAccountId;
			try
			{
				Awaiter<Dictionary<string, string>> val;
				if (num != 0)
				{
					if (!(playStation5Sdk.SelfAccountId == ""))
					{
						goto IL_00af;
					}
					List<string> userIdList = new List<string> { playStation5Sdk.GetUserId() };
					val = playStation5Sdk.GetSdkAccountId(userIdList).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, string>>, _003CGetSelfAccountId_003Ed__50>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult().TryGetValue(playStation5Sdk.GetUserId(), out var value))
				{
					playStation5Sdk.SelfAccountId = value;
				}
				goto IL_00af;
				IL_00af:
				selfAccountId = playStation5Sdk.SelfAccountId;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(selfAccountId);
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
	private struct _003CGetTargetRelation_003Ed__110 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, ESdkRelation>> _003C_003Et__builder;

		public PlayStation5Sdk _003C_003E4__this;

		public List<string> accountIdList;

		private _003C_003Ec__DisplayClass110_0 _003C_003E8__1;

		private Awaiter<string> _003C_003Eu__1;

		private Awaiter<Dictionary<string, ESdkRelation>> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStation5Sdk playStation5Sdk = _003C_003E4__this;
			Dictionary<string, ESdkRelation> result;
			try
			{
				Awaiter<string> val2;
				Awaiter<Dictionary<string, ESdkRelation>> val;
				string result2;
				List<string> list;
				List<string> list2;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass110_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					val2 = playStation5Sdk.GetSelfAccountId().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CGetTargetRelation_003Ed__110>(ref val2, ref this);
						return;
					}
					goto IL_0097;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0250;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0250:
					val.GetResult();
					LauncherLog.Instance.Debug("任务结束", default(ReadOnlySpan<(string, object)>));
					result = playStation5Sdk.CacheBlockRelationMap;
					goto end_IL_000e;
					IL_0097:
					result2 = val2.GetResult();
					list = new List<string>();
					for (int i = 0; i < accountIdList.Count; i++)
					{
						if (accountIdList[i] != result2)
						{
							list.Add(accountIdList[i]);
						}
					}
					list2 = new List<string>();
					for (int j = 0; j < list.Count; j++)
					{
						string text = list[j];
						if (!playStation5Sdk.CacheBlockRelationMap.ContainsKey(text))
						{
							list2.Add(text);
						}
					}
					if (list2.Count == 0)
					{
						result = playStation5Sdk.CacheBlockRelationMap;
					}
					else
					{
						list2.RemoveAll((string item) => item == "");
						if (list2.Count == 0)
						{
							result = playStation5Sdk.CacheBlockRelationMap;
						}
						else
						{
							_003C_003E8__1.checkStr = string.Join(",", list2);
							LauncherLog.Instance.Debug("GetTargetRelation", ("checkStr", (object)_003C_003E8__1.checkStr));
							if (playStation5Sdk.GetBlockRelationMissionPromiseMap.TryGetValue(_003C_003E8__1.checkStr, out UniTaskCompletionSource<Dictionary<string, ESdkRelation>> value))
							{
								LauncherLog.Instance.Debug("重复获取,等待任务结束", default(ReadOnlySpan<(string, object)>));
								val = value.Task.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, ESdkRelation>>, _003CGetTargetRelation_003Ed__110>(ref val, ref this);
									return;
								}
								goto IL_0250;
							}
							UniTaskCompletionSource<Dictionary<string, ESdkRelation>> val3 = new UniTaskCompletionSource<Dictionary<string, ESdkRelation>>();
							playStation5Sdk.GetBlockRelationMissionPromiseMap[_003C_003E8__1.checkStr] = val3;
							LauncherLog.Instance.Debug("开始获取任务", default(ReadOnlySpan<(string, object)>));
							AuthCodeData authCode = playStation5Sdk.GetAuthCode(EPlayStaionScope.Login);
							if (authCode != null)
							{
								LauncherLog.Instance.Debug("AuthCode", ("authCode", (object)authCode));
								string param = $"&access_token={playStation5Sdk.CurrentAccessToken}&psnEnvIssuerId={authCode.IssuerId}&accountIds={_003C_003E8__1.checkStr}";
								PlatformSdkServer.Instance.GetSdkRelation(param, Callback);
								val = val3.Task.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__2 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<string, ESdkRelation>>, _003CGetTargetRelation_003Ed__110>(ref val, ref this);
									return;
								}
								break;
							}
							LauncherLog.Instance.Error("[PlatformSdkNew][PlayStation5Sdk] Login failed, empty authCode", default(ReadOnlySpan<(string, object)>));
							playStation5Sdk.GetBlockRelationMissionPromiseMap.Remove(_003C_003E8__1.checkStr);
							result = playStation5Sdk.CacheBlockRelationMap;
						}
					}
					goto end_IL_000e;
				}
				result = val.GetResult();
				end_IL_000e:;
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
			_003C_003Et__builder.SetResult(result);
			void Callback(bool success, IBlockResponseData? data)
			{
				if (success && data != null && data.data != null && data.data.blockList != null)
				{
					for (int k = 0; k < data.data.blockList.Count; k++)
					{
						IBlockDataContent blockDataContent = data.data.blockList[k];
						ESdkRelation value2 = ((blockDataContent.isBlocked || blockDataContent.isBlocking) ? ESdkRelation.Blocking : ESdkRelation.NotSet);
						((_003C_003Ec__DisplayClass110_0)(object)this)._003C_003E4__this.CacheBlockRelationMap[blockDataContent.accountId] = value2;
					}
				}
				if (((_003C_003Ec__DisplayClass110_0)(object)this)._003C_003E4__this.GetBlockRelationMissionPromiseMap.TryGetValue(((_003C_003Ec__DisplayClass110_0)(object)this).checkStr, out UniTaskCompletionSource<Dictionary<string, ESdkRelation>> value3))
				{
					value3.TrySetResult(((_003C_003Ec__DisplayClass110_0)(object)this)._003C_003E4__this.CacheBlockRelationMap);
					((_003C_003Ec__DisplayClass110_0)(object)this)._003C_003E4__this.GetBlockRelationMissionPromiseMap.Remove(((_003C_003Ec__DisplayClass110_0)(object)this).checkStr);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenMessageBox_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlayStation5Sdk _003C_003E4__this;

		public string accountId;

		public ESdkMessageBoxMode dialogMode;

		public ESdkMessageBoxType msgType;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				PlayStation5Sdk playStation5Sdk;
				UniTaskCompletionSource<bool> tcs;
				Awaiter<bool> val2;
				if (num != 0)
				{
					playStation5Sdk = _003C_003E4__this;
					LauncherLog.Instance.Debug("打开messageBox", default(ReadOnlySpan<(string, object)>));
					tcs = new UniTaskCompletionSource<bool>();
					ref string reference = ref accountId;
					ESdkMessageBoxMode eSdkMessageBoxMode = dialogMode;
					ESdkMessageBoxType eSdkMessageBoxType = msgType;
					FPlayStationOpenDialogCallBack val = DelegateUtils.ToManualReleaseDelegate<FPlayStationOpenDialogCallBack>((Delegate)new Action<int>(OnOpenMessage));
					UKuroStaticPS5Library.OpenMessageDialog(ref reference, (int)eSdkMessageBoxMode, (int)eSdkMessageBoxType, ref val);
					val2 = tcs.Task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenMessageBox_003Ed__96>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val2.GetResult();
				void OnOpenMessage(int ret)
				{
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<int>(OnOpenMessage));
					bool flag = ret == 0;
					tcs.TrySetResult(flag);
					if (flag)
					{
						playStation5Sdk.CacheMessageBoxState = ESdkMessageBoxState.None;
						playStation5Sdk.AddTickCallBack(() =>
						{
							playStation5Sdk.GetMessageBoxCurrentState((ESdkMessageBoxState state) =>
							{
								playStation5Sdk.CacheMessageBoxState = state;
								if (state == ESdkMessageBoxState.Finished)
								{
									playStation5Sdk.TerminateMessageBox();
								}
							});
							return (playStation5Sdk.CacheMessageBoxState == ESdkMessageBoxState.Finished) ? (-1) : 0;
						});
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
	private struct _003CQueryProductInfo_003Ed__85 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IQueryProductResult> _003C_003Et__builder;

		public PlayStation5Sdk _003C_003E4__this;

		public List<string> productIds;

		private TArray<FProductData> _003CpsnProducts_003E5__2;

		private Awaiter<TArray<FProductData>?> _003C_003Eu__1;

		private Awaiter<(string, bool, List<IQueryGoodsResponseData>?)> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStation5Sdk playStation5Sdk = _003C_003E4__this;
			IQueryProductResult result2;
			try
			{
				Awaiter<(string, bool, List<IQueryGoodsResponseData>)> val;
				Awaiter<TArray<FProductData>> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_027b;
					}
					PlatformReportGetEntitlementLabelList eventData = new PlatformReportGetEntitlementLabelList();
					playStation5Sdk.ReportToThirdParty(eventData);
					val2 = playStation5Sdk.GetPsnStoreProducts().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TArray<FProductData>>, _003CQueryProductInfo_003Ed__85>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TArray<FProductData> result = val2.GetResult();
				_003CpsnProducts_003E5__2 = result;
				if (_003CpsnProducts_003E5__2 != null && _003CpsnProducts_003E5__2.Num() != 0)
				{
					for (int i = 0; i < _003CpsnProducts_003E5__2.Num(); i++)
					{
						FProductData val3 = _003CpsnProducts_003E5__2.Get(i);
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("index", i);
						buffer[1] = ("id", val3.id);
						buffer[2] = ("displayName", val3.displayName);
						buffer[3] = ("displayPrice", val3.displayPrice);
						instance.Debug("[PlatformSdkNew][PlayStation5Sdk] QueryProductInfo psnProducts", buffer);
					}
					string text = string.Join(",", productIds);
					int count = productIds.Count;
					playStation5Sdk.ReportToThirdParty(new PlatformReportGetEntitlementLabelListSuccess
					{
						channel_goodsid = text,
						channel_goodsid_count = count
					});
					playStation5Sdk.ReportGetGoodsList(text, count);
					val = playStation5Sdk.QueryStoreProductsInBatches(productIds).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(string, bool, List<IQueryGoodsResponseData>)>, _003CQueryProductInfo_003Ed__85>(ref val, ref this);
						return;
					}
					goto IL_027b;
				}
				LauncherLog.Instance.Error("[PlatformSdkNew][PlayStation5Sdk] QueryProductInfo error, psnProducts is empty", default(ReadOnlySpan<(string, object)>));
				playStation5Sdk.ReportToThirdParty(new PlatformReportGetEntitlementLabelListFail
				{
					code = "-1",
					msg = "psnProducts is empty"
				});
				result2 = new IQueryProductResult
				{
					FailReason = "psnProducts is empty",
					NeedReLogin = false,
					DataList = null
				};
				goto end_IL_000e;
				IL_027b:
				var (failReason, needReLogin, list) = val.GetResult();
				if (list == null)
				{
					result2 = new IQueryProductResult
					{
						FailReason = failReason,
						NeedReLogin = needReLogin,
						DataList = null
					};
				}
				else
				{
					LauncherLog.Instance.Debug("[PlatformSdkNew][PlayStation5Sdk] QueryProductInfo", ("serverData", (object)list));
					List<DisplayProductInfo> list2 = playStation5Sdk.MergeProductInfo(_003CpsnProducts_003E5__2, list);
					LauncherLog.Instance.Debug("[PlatformSdkNew][PlayStation5Sdk] QueryProductInfo result", ("resultList", (object)list2));
					result2 = new IQueryProductResult
					{
						FailReason = failReason,
						NeedReLogin = false,
						DataList = list2
					};
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpsnProducts_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpsnProducts_003E5__2 = null;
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
	private struct _003CQueryStoreProductsInBatches_003Ed__87 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(string, bool, List<IQueryGoodsResponseData>?)> _003C_003Et__builder;

		public List<string> productIds;

		public PlayStation5Sdk _003C_003E4__this;

		private string _003CproductId_003E5__2;

		private string _003Cversion_003E5__3;

		private string _003CsdkVersion_003E5__4;

		private TMap<string, string> _003CpayHeader_003E5__5;

		private string _003CchannelId_003E5__6;

		private string _003Cpkg_003E5__7;

		private int _003Clength_003E5__8;

		private List<IQueryGoodsResponseData> _003CserverData_003E5__9;

		private int _003CbatchStart_003E5__10;

		private int _003CbatchCount_003E5__11;

		private Awaiter<(string, bool, List<IQueryGoodsResponseData>?)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStation5Sdk playStation5Sdk = _003C_003E4__this;
			(string, bool, List<IQueryGoodsResponseData>) result2;
			try
			{
				string item;
				if (num != 0)
				{
					_003CproductId_003E5__2 = PlatformSdkConfig.Instance.GetProductId();
					_003Cversion_003E5__3 = PlatformSdkConfig.Instance.GetVersion();
					_003CsdkVersion_003E5__4 = PlatformSdkConfig.Instance.GetSdkVersion();
					_003CpayHeader_003E5__5 = PlatformSdkServer.Instance.GeneratePayHeader(_003CproductId_003E5__2, _003Cversion_003E5__3, _003CsdkVersion_003E5__4);
					_003CchannelId_003E5__6 = PlatformSdkConfig.Instance.GetChannelId();
					_003Cpkg_003E5__7 = PlatformSdkConfig.Instance.GetPlatformPkg();
					_003Clength_003E5__8 = productIds.Count;
					item = "";
					_003CserverData_003E5__9 = new List<IQueryGoodsResponseData>();
					_003CbatchStart_003E5__10 = 0;
					goto IL_02b9;
				}
				Awaiter<(string, bool, List<IQueryGoodsResponseData>)> val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_01e8;
				IL_01e8:
				(string, bool, List<IQueryGoodsResponseData>) result = val.GetResult();
				string item2 = result.Item1;
				bool item3 = result.Item2;
				List<IQueryGoodsResponseData> item4 = result.Item3;
				item = item2;
				if (item4 != null)
				{
					for (int i = 0; i < item4.Count; i++)
					{
						_003CserverData_003E5__9.Add(item4[i]);
					}
					_003CbatchStart_003E5__10 += 50;
					goto IL_02b9;
				}
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("batchStart", _003CbatchStart_003E5__10);
				buffer[1] = ("batchCount", _003CbatchCount_003E5__11);
				instance.Error("[PlatformSdkNew][PlayStation5Sdk] QueryProductInfo error, serverData is undefined", buffer);
				result2 = (item2, item3, null);
				goto end_IL_000e;
				IL_02b9:
				if (_003CbatchStart_003E5__10 < _003Clength_003E5__8)
				{
					_003CbatchCount_003E5__11 = Math.Min(50, _003Clength_003E5__8 - _003CbatchStart_003E5__10);
					string text = string.Join(",", productIds.GetRange(_003CbatchStart_003E5__10, _003CbatchCount_003E5__11));
					val = PlatformSdkServer.Instance.QueryStoreProductsAsync(_003CpayHeader_003E5__5, "productId", _003CproductId_003E5__2, "channelId", _003CchannelId_003E5__6, "dn", playStation5Sdk.GetDeviceId(), "pkg", _003Cpkg_003E5__7, "vn", _003Cversion_003E5__3, "svn", _003CsdkVersion_003E5__4, "plat", 4, "goodsIds", text).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(string, bool, List<IQueryGoodsResponseData>)>, _003CQueryStoreProductsInBatches_003Ed__87>(ref val, ref this);
						return;
					}
					goto IL_01e8;
				}
				result2 = (item, false, _003CserverData_003E5__9);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CproductId_003E5__2 = null;
				_003Cversion_003E5__3 = null;
				_003CsdkVersion_003E5__4 = null;
				_003CpayHeader_003E5__5 = null;
				_003CchannelId_003E5__6 = null;
				_003Cpkg_003E5__7 = null;
				_003CserverData_003E5__9 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CproductId_003E5__2 = null;
			_003Cversion_003E5__3 = null;
			_003CsdkVersion_003E5__4 = null;
			_003CpayHeader_003E5__5 = null;
			_003CchannelId_003E5__6 = null;
			_003Cpkg_003E5__7 = null;
			_003CserverData_003E5__9 = null;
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
	private struct _003CRequestEmailCode_003Ed__112 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RequestEmailCodeResponse> _003C_003Et__builder;

		public string emailAddress;

		private Awaiter<RequestEmailCodeResponse> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RequestEmailCodeResponse result;
			try
			{
				UniTaskCompletionSource<RequestEmailCodeResponse> tcs;
				Awaiter<RequestEmailCodeResponse> val;
				if (num != 0)
				{
					string param = "&actionType=PSN_EMAIL_LOGIN&emailTo=" + emailAddress;
					tcs = new UniTaskCompletionSource<RequestEmailCodeResponse>();
					PlatformSdkServer.Instance.RequestEmailAddressCode(param, Callback);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RequestEmailCodeResponse>, _003CRequestEmailCode_003Ed__112>(ref val, ref this);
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
				void Callback(bool success, int code, string msg, long timestamp)
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("success", success);
					buffer[1] = ("msg", msg);
					buffer[2] = ("timestamp", timestamp);
					instance.Debug("RequestEmailCode", buffer);
					RequestEmailCodeResponse requestEmailCodeResponse = new RequestEmailCodeResponse
					{
						Code = code,
						Msg = msg,
						IfSuccess = success
					};
					tcs.TrySetResult(requestEmailCodeResponse);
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
	private struct _003CUnlockSdkTrophy_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlayStation5Sdk _003C_003E4__this;

		public int trophyId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStation5Sdk playStation5Sdk = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0080;
				}
				if (playStation5Sdk.PlayStationTrophy != null)
				{
					val = playStation5Sdk.PlayStationTrophy.UnlockSdkTrophy(trophyId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUnlockSdkTrophy_003Ed__62>(ref val, ref this);
						return;
					}
					goto IL_0080;
				}
				result = false;
				goto end_IL_000e;
				IL_0080:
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
	private struct _003CUpdateSdkTrophyProgress_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlayStation5Sdk _003C_003E4__this;

		public int trophyId;

		public int progress;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStation5Sdk playStation5Sdk = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0086;
				}
				if (playStation5Sdk.PlayStationTrophy != null)
				{
					val = playStation5Sdk.PlayStationTrophy.UpdateSdkTrophyProgress(trophyId, progress).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateSdkTrophyProgress_003Ed__63>(ref val, ref this);
						return;
					}
					goto IL_0086;
				}
				result = false;
				goto end_IL_000e;
				IL_0086:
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

	private const int SDKMAXBLOCKUSER = 2000;

	private const string CACHEAGREEKEY = "AgreeState";

	private const string AGREEVALUE = "1";

	private const int EXIT_WAIT_TIME = 1;

	private const int MAX_PENDING_LOG = 1000;

	private const int SEND_HTTP_TIMEOUT = 10000;

	private const int CALIBRATE_INTERVAL = 10;

	private const bool CALIBRATE_STOP_TIMER = true;

	private UniversalDataSystemManager? UniversalDataSystemManager;

	private PlayStationTrophy? PlayStationTrophy;

	private AuthCodeData? AuthCodeData;

	private bool CacheAgreeState;

	private Dictionary<string, bool> CacheBlockMap = new Dictionary<string, bool>();

	private long LastGetBlockTime;

	private readonly Dictionary<string, ESdkRelation> CacheBlockRelationMap = new Dictionary<string, ESdkRelation>();

	private readonly Dictionary<string, UniTaskCompletionSource<Dictionary<string, ESdkRelation>>> GetBlockRelationMissionPromiseMap = new Dictionary<string, UniTaskCompletionSource<Dictionary<string, ESdkRelation>>>();

	private string SelfAccountId = "";

	private UKuroTickManager? Ticker;

	private Action<float>? TickDelegate;

	private readonly Dictionary<int, Func<int>> OnTickCallBackMap = new Dictionary<int, Func<int>>();

	private int TickUpdateId;

	private ESdkMessageBoxState CacheMessageBoxState;

	private string DeviceId = "";

	private readonly int PlatStationReportIndex = 50;

	private string CurrentGameLanguage = "";

	private List<PlatformSdkReportBaseData> CacheReportArray = new List<PlatformSdkReportBaseData>();

	private bool FirstTimeGetBlockState;

	private string CurrentPayChannelGoodsId = "";

	private string CurrentPayProductId = "";

	private TArray<FProductData>? PsnProducts;

	private long LastGetStoreProductsTime;

	private readonly int GetProductCount = 20;

	private readonly int LabelId;

	private const int QueryProductBatchSize = 50;

	protected override bool OnInit()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		AuthCodeData authCode = GetAuthCode(EPlayStaionScope.Login);
		if (authCode == null)
		{
			return false;
		}
		string userId = GetUserId();
		UniversalDataSystemManager = new UniversalDataSystemManager();
		UniversalDataSystemManager.Initialize(userId);
		UniversalDataSystemManager.Start();
		PlayStationTrophy = new PlayStationTrophy();
		UniTaskExtensions.Forget(PlayStationTrophy.Init(UniversalDataSystemManager, this));
		AuthCodeData = authCode;
		string cacheMapElement = UKuroStaticPS5Library.GetCacheMapElement("AgreeState");
		if (cacheMapElement != null && cacheMapElement == "1")
		{
			CacheAgreeState = true;
		}
		PlatformReportLaunchGame eventData = new PlatformReportLaunchGame();
		ReportToThirdParty(eventData);
		return true;
	}

	protected override void InitPlatformSdkReportData()
	{
		string productId = PlatformSdkConfig.Instance.GetProductId();
		string platformPkg = PlatformSdkConfig.Instance.GetPlatformPkg();
		string channelId = PlatformSdkConfig.Instance.GetChannelId();
		string channel_name = "PlayStation";
		string channel_op = "";
		string runningOnlyCode = GetRunningOnlyCode();
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		string sdkVersion = PlatformSdkConfig.Instance.GetSdkVersion();
		string playStationToken = GetPlayStationToken();
		string language = GetLanguage();
		string initTime = InitTime.ToString();
		string gameId = GetGameId();
		string thirdUnionId = ThirdUnionId;
		PlatformSdkReportBaseData.InitSdkBaseValue(productId, platformPkg, channelId, channel_name, channel_op, language, runningOnlyCode, appVersion, sdkVersion, playStationToken, initTime, gameId, thirdUnionId);
	}

	protected override void OnInitDataReport()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected Obj, but got Unknown
		bool flag = UThinkingAnalytics.HasInstanceInitialized(PlatStationReportIndex);
		bool flag2 = UKuroAnalytics.HasInstanceInitialized(PlatStationReportIndex);
		if (flag & flag2)
		{
			ReportCacheReportData();
			return;
		}
		if (!flag)
		{
			string dataReportUrl = PlatformSdkConfig.Instance.GetDataReportUrl();
			string dataReportId = PlatformSdkConfig.Instance.GetDataReportId();
			string accountId = PlatformSdkReportBaseData.GetPuid().ToString();
			FCreateInstanceParam val = new FCreateInstanceParam
			{
				Index = PlatStationReportIndex,
				ServerUrl = dataReportUrl,
				AppId = dataReportId,
				DistinctId = UThinkingAnalytics.GetMachineID(),
				AccountId = accountId,
				LogDisplayName = "SdkData",
				SaveDBPath = "",
				MaxNumInBatch = 1000,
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
				bEnableCompressPlusOneLen = false
			};
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("url", dataReportUrl);
			buffer[1] = ("appId", dataReportId);
			instance.Debug("[PlatformSdkNew][PlayStation5Sdk] InitThinkingDataReport", buffer);
			UThinkingAnalytics.CreateSimpleInstance(ref val);
		}
		if (!flag2)
		{
			string kuroDataReportUrl = PlatformSdkConfig.Instance.GetKuroDataReportUrl();
			string dataReportId2 = PlatformSdkConfig.Instance.GetDataReportId();
			string accountId2 = PlatformSdkReportBaseData.GetPuid().ToString();
			FKACreateInstanceParam val2 = new FKACreateInstanceParam
			{
				Index = PlatStationReportIndex,
				ServerUrl = kuroDataReportUrl,
				AppId = dataReportId2,
				DistinctId = UKuroAnalytics.GetMachineID(),
				AccountId = accountId2,
				LogDisplayName = "SdkData",
				SaveDBPath = "",
				MaxNumInBatch = 1000,
				Mode = (KAMode)0,
				SaveMode = (EKASaveMode)0,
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
				bEnableCompressPlusOneLen = false
			};
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("url", kuroDataReportUrl);
			buffer2[1] = ("appId", dataReportId2);
			instance2.Debug("[PlatformSdkNew][PlayStation5Sdk] InitKuroDataReport", buffer2);
			UKuroAnalytics.CreateSimpleInstance(ref val2);
		}
		ReportCacheReportData();
	}

	private void ReportCacheReportData()
	{
		if (CacheReportArray.Count > 0)
		{
			for (int i = 0; i < CacheReportArray.Count; i++)
			{
				PlatformSdkReportBaseData eventData = CacheReportArray[i];
				ReportToThirdPartyInternal(eventData);
			}
			CacheReportArray.Clear();
		}
	}

	private string GetPlayStationToken()
	{
		string idToken = GetIdToken(EPlayStaionScope.DeviceId);
		if (idToken == null)
		{
			return "";
		}
		IIdTokenData idTokenData = TryDecodeJtwToken(idToken);
		if (idTokenData == null)
		{
			return "";
		}
		LauncherLog.Instance.Debug("[PlatformSdkNew][PlayStation5Sdk] DeviceId", ("DeviceId", (object)DeviceId));
		return idTokenData.duid;
	}

	private IIdTokenData? TryDecodeJtwToken(string token)
	{
		string[] array = token.Split('.');
		string text = ((array.Length > 1) ? array[1] : null);
		if (text == null)
		{
			return null;
		}
		string text2 = UKuroStaticLibrary.Base64Decode(text);
		LauncherLog.Instance.Info("[PlatformSdkNew][PlayStation5Sdk] TryDecodeJtwToken", ("decodedPayload", (object)text2));
		return LauncherJson.Parse<IIdTokenData>(text2);
	}

	private void AddTickCallBack(Func<int> callback)
	{
		TickUpdateId++;
		OnTickCallBackMap[TickUpdateId] = callback;
		StartTicker();
	}

	private void StartTicker()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		if (Ticker == null && TickInnerState)
		{
			Ticker = new UKuroTickManager((UnrealUObject)(object)WorldContext, (string)null, (EObjectFlags)0);
			TickDelegate = (float delta) =>
			{
				OnTick(delta);
			};
			Ticker.AddTick((ETickingGroup)0, DelegateUtils.ToManualReleaseDelegate<FTickHandler>((Delegate)TickDelegate), 0);
		}
	}

	private void OnTick(float delta)
	{
		if (OnTickCallBackMap.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, Func<int>> item in OnTickCallBackMap)
		{
			if (item.Value() == -1)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			OnTickCallBackMap.Remove(list[i]);
		}
		if (OnTickCallBackMap.Count == 0)
		{
			RemoveTicker();
		}
	}

	private void RemoveTicker()
	{
		if (Ticker != null && TickInnerState)
		{
			Ticker.ClearTick();
			Ticker = null;
		}
		if (TickDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(TickDelegate);
			TickDelegate = null;
		}
	}

	protected override void InitWebComponent()
	{
		string userId = GetUserId();
		UKuroStaticPS5Library.InitWebApi(ref userId);
	}

	protected override bool OnUnInit()
	{
		UniversalDataSystemManager?.Stop();
		return true;
	}

	public override void ConnectToServer(TSDKConnectCallback callback)
	{
		string platformPkg = PlatformSdkConfig.Instance.GetPlatformPkg();
		PlatformSdkServer.Instance.Connect("&pkg=" + platformPkg, FinalCallBack);
		void FinalCallBack(string msg, bool needReLogin, bool success)
		{
			callback(msg, needReLogin, success);
		}
	}

	private AuthCodeData? GetAuthCode(EPlayStaionScope scope)
	{
		string platformClientId = PlatformSdkConfig.Instance.GetPlatformClientId();
		string text = ((scope == EPlayStaionScope.Login) ? "psn:s2s openid id_token:psn.basic_claims" : "psn:s2s openid id_token:psn.basic_claims id_token:duid");
		string text2 = "";
		int num = 0;
		int authCode = UKuroStaticPS5Library.GetAuthCode(ref platformClientId, ref text, ref text2, ref num);
		if (authCode != 0)
		{
			LauncherLog.Instance.Error("[PlatformSdkNew][PlayStation5Sdk] GetAuthCode failed", ("result", (object)authCode));
			return null;
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("result", authCode);
		buffer[1] = ("authCode", text2);
		buffer[2] = ("issuerId", num);
		instance.Info("[PlatformSdkNew][PlayStation5Sdk] GetAuthCode", buffer);
		PlatformReportGetPsnAuth eventData = new PlatformReportGetPsnAuth();
		ReportToThirdParty(eventData);
		return new AuthCodeData(text2, num);
	}

	public string? GetIdToken(EPlayStaionScope scope)
	{
		string platformClientId = PlatformSdkConfig.Instance.GetPlatformClientId();
		string platformClientSecret = PlatformSdkConfig.Instance.GetPlatformClientSecret();
		string text = ((scope == EPlayStaionScope.Login) ? "psn:s2s openid id_token:psn.basic_claims" : "psn:s2s openid id_token:psn.basic_claims id_token:duid");
		string text2 = "";
		int idToken = UKuroStaticPS5Library.GetIdToken(ref platformClientId, ref platformClientSecret, ref text, ref text2);
		if (idToken != 0)
		{
			LauncherLog.Instance.Error("[PlatformSdkNew][PlayStation5Sdk] GetIdToken failed", ("result", (object)idToken));
			return null;
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("result", idToken);
		buffer[1] = ("idToken", text2);
		instance.Info("[PlatformSdkNew][PlayStation5Sdk] GetIdToken", buffer);
		PlatformReportPsnAccessId eventData = new PlatformReportPsnAccessId();
		ReportToThirdParty(eventData);
		return text2;
	}

	public override bool NeedPrivacyProtocol()
	{
		return true;
	}

	public override string GetDeviceId()
	{
		PlatformReportGetDid eventData = new PlatformReportGetDid();
		ReportToThirdParty(eventData);
		if (DeviceId == "")
		{
			string playStationToken = GetPlayStationToken();
			DeviceId = playStationToken;
			PlatformReportFirstGetDid platformReportFirstGetDid = new PlatformReportFirstGetDid();
			string projectId = PlatformSdkConfig.Instance.GetProjectId();
			string channelId = PlatformSdkConfig.Instance.GetChannelId();
			string deviceId = DeviceId;
			platformReportFirstGetDid.first_check_id = $"{projectId}_{channelId}_{deviceId}";
			ReportToThirdParty(platformReportFirstGetDid);
		}
		if (DeviceId == "")
		{
			LauncherLog.Instance.Debug("[PlatformSdkNew][PlayStation5Sdk] GetDeviceId failed, empty DeviceId", default(ReadOnlySpan<(string, object)>));
			return "";
		}
		PlatformReportGetDidSuccess eventData2 = new PlatformReportGetDidSuccess();
		ReportToThirdParty(eventData2);
		return DeviceId;
	}

	public override void Login(TSDKLoginCallback callback)
	{
		AuthCodeData authCode = GetAuthCode(EPlayStaionScope.Login);
		if (authCode == null)
		{
			LauncherLog.Instance.Error("[PlatformSdkNew][PlayStation5Sdk] Login failed, empty authCode", default(ReadOnlySpan<(string, object)>));
			callback(PlatformSdkServerMsg.PsnAuthFail.ToEnumString(), needReLogin: false, needSelectLoginFunction: false, null);
			return;
		}
		string platformPkg = PlatformSdkConfig.Instance.GetPlatformPkg();
		string clientId = PlatformSdkConfig.Instance.GetClientId();
		string param = $"&psnCode={authCode.AuthCode}&psnEnvIssuerId={authCode.IssuerId}&pkg={platformPkg}&client_id={clientId}&redirect_uri=1&response_type=code";
		PlatformSdkServer.Instance.Login(param, callback);
	}

	public override void BindAccountThenLogin(TSDKLoginCallback callback, string mailAddress = "", string mailCode = "")
	{
		AuthCodeData authCode = GetAuthCode(EPlayStaionScope.Login);
		if (authCode == null)
		{
			LauncherLog.Instance.Error("[PlatformSdkNew][PlayStation5Sdk] BindAccountThenLogin failed, empty authCode", default(ReadOnlySpan<(string, object)>));
			callback(PlatformSdkServerMsg.PsnAuthFail.ToEnumString(), needReLogin: false, needSelectLoginFunction: false, null);
			return;
		}
		string platformPkg = PlatformSdkConfig.Instance.GetPlatformPkg();
		string clientId = PlatformSdkConfig.Instance.GetClientId();
		string text = $"&psnCode={authCode.AuthCode}&psnEnvIssuerId={authCode.IssuerId}&pkg={platformPkg}&client_id={clientId}&redirect_uri=1&response_type=code";
		if (mailAddress != "" && mailCode != "")
		{
			text = text + "&email=" + mailAddress + "&emailCode=" + mailCode;
		}
		PlatformSdkServer.Instance.BindAccountThenLogin(text, callback);
	}

	public override void SetServerCommonParam()
	{
		string productId = PlatformSdkConfig.Instance.GetProductId();
		string projectId = PlatformSdkConfig.Instance.GetProjectId();
		string platform = PlatformSdkConfig.Instance.GetPlatform();
		string sdkVersion = PlatformSdkConfig.Instance.GetSdkVersion();
		string channelId = PlatformSdkConfig.Instance.GetChannelId();
		PlatformSdkServer.Instance.InitCommonParam($"productId={productId}&projectId={projectId}&deviceNum={GetDeviceId()}&platform={platform}&sdkVersion={sdkVersion}&channelId={channelId}");
	}

	public override string GetUserId()
	{
		return UKuroStaticPS5Library.GetUserId();
	}

	[AsyncStateMachine(typeof(_003CGetSelfAccountId_003Ed__50))]
	private UniTask<string> GetSelfAccountId()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSelfAccountId_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSelfAccountId_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool GetPrivacyAgreeState()
	{
		if (CacheAgreeState)
		{
			return true;
		}
		Dictionary<string, Dictionary<string, bool>> global = LauncherStorageLib.Instance.GetGlobal<Dictionary<string, Dictionary<string, bool>>>(ELauncherStorageGlobalKey.UserProtocolAgreeState);
		if (global == null)
		{
			return false;
		}
		LauncherStorageLib.Instance.SetGlobal(ELauncherStorageGlobalKey.UserProtocolAgreeState, global);
		string language = GetLanguage();
		if (!global.TryGetValue(GetUserId(), out var value))
		{
			return false;
		}
		if (!value.TryGetValue(language, out var value2))
		{
			return false;
		}
		if (value2)
		{
			UKuroStaticPS5Library.AddCacheMapElement("AgreeState", "1");
		}
		return value2;
	}

	public override void SavePrivacyAgreeState(bool state)
	{
		PlatformReportAgreementClick eventData = new PlatformReportAgreementClick();
		ReportToThirdParty(eventData);
		Dictionary<string, Dictionary<string, bool>> dictionary = LauncherStorageLib.Instance.GetGlobal<Dictionary<string, Dictionary<string, bool>>>(ELauncherStorageGlobalKey.UserProtocolAgreeState);
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, Dictionary<string, bool>>();
		}
		string language = GetLanguage();
		if (!dictionary.TryGetValue(GetUserId(), out var _))
		{
			dictionary[GetUserId()] = new Dictionary<string, bool>();
		}
		dictionary[GetUserId()][language] = state;
		LauncherStorageLib.Instance.SetGlobal(ELauncherStorageGlobalKey.UserProtocolAgreeState, dictionary);
		UKuroStaticPS5Library.AddCacheMapElement("AgreeState", "1");
	}

	[AsyncStateMachine(typeof(_003CGetSdkOnlineId_003Ed__53))]
	public override UniTask<Dictionary<string, string>> GetSdkOnlineId(List<string> userIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkOnlineId_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<string, string>>.Create();
		obj._003C_003E4__this = this;
		obj.userIdList = userIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkOnlineId_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetSdkBlockingUser_003Ed__54))]
	public override UniTask<Dictionary<string, bool>> GetSdkBlockingUser()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkBlockingUser_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<string, bool>>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkBlockingUser_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetSdkAccountId_003Ed__55))]
	public override UniTask<Dictionary<string, string>> GetSdkAccountId(List<string> userIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkAccountId_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<string, string>>.Create();
		obj._003C_003E4__this = this;
		obj.userIdList = userIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkAccountId_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetSdkUserIdByAccountId_003Ed__56))]
	public override UniTask<string> GetSdkUserIdByAccountId(string accountId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkUserIdByAccountId_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkUserIdByAccountId_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void ShowPlayStationStoreIcon(int positionType)
	{
		UKuroStaticPS5Library.ShowPsStoreIcon(positionType);
	}

	public override void HidePlayStationStoreIcon()
	{
		UKuroStaticPS5Library.HidePsStoreIcon();
	}

	[AsyncStateMachine(typeof(_003CGetPlayStationOnlineId_003Ed__59))]
	public UniTask<IPlayStationOnlineData> GetPlayStationOnlineId(string userId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetPlayStationOnlineId_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IPlayStationOnlineData>.Create();
		obj.userId = userId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetPlayStationOnlineId_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetPlayStationAccountId_003Ed__60))]
	public UniTask<IPlayStationAccountData> GetPlayStationAccountId(string userId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetPlayStationAccountId_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IPlayStationAccountData>.Create();
		obj.userId = userId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetPlayStationAccountId_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetSdkTrophyInfo_003Ed__61))]
	public override UniTask<List<ISdkTrophyInfo>> GetSdkTrophyInfo(int offset = 0, int length = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkTrophyInfo_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<ISdkTrophyInfo>>.Create();
		obj._003C_003E4__this = this;
		obj.offset = offset;
		obj.length = length;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkTrophyInfo_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUnlockSdkTrophy_003Ed__62))]
	public override UniTask<bool> UnlockSdkTrophy(int trophyId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUnlockSdkTrophy_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.trophyId = trophyId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUnlockSdkTrophy_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateSdkTrophyProgress_003Ed__63))]
	public override UniTask<bool> UpdateSdkTrophyProgress(int trophyId, int progress)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateSdkTrophyProgress_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.trophyId = trophyId;
		obj.progress = progress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateSdkTrophyProgress_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool NeedShowThirdPartyId()
	{
		return true;
	}

	public override bool SupportSwitchFriendSearchByThirdPartyId()
	{
		return true;
	}

	public override bool SupportSwitchFriendShowType()
	{
		return true;
	}

	public override bool GetSdkFriendOnlyState()
	{
		return LauncherStorageLib.Instance.GetGlobal(ELauncherStorageGlobalKey.PlayStationFriendOnly, defaultValue: false);
	}

	public override void SaveSdkFriendOnlyState(bool state)
	{
		LauncherStorageLib.Instance.SetGlobal(ELauncherStorageGlobalKey.PlayStationFriendOnly, state);
	}

	public override string GetProductId()
	{
		return PlatformSdkConfig.Instance.GetProductId();
	}

	public override void OpenWebView(string url, Action? endCallBack = null)
	{
		LauncherLog.Instance.Info("OpenWebView", ("url", (object)url));
		UKuroStaticPS5Library.OpenWebBrowser(ref url);
		AddTickCallBack(() =>
		{
			if (!PollWebViewClose())
			{
				return 0;
			}
			CallBack();
			return -1;
		});
		void CallBack()
		{
			endCallBack?.Invoke();
			OnWebViewCloseCallBack?.Invoke();
		}
	}

	public override void CloseWebView()
	{
		UKuroStaticPS5Library.CloseWebBrowser();
	}

	public override bool NeedCheckPlayOnly()
	{
		return true;
	}

	public override bool NeedShowShopIcon()
	{
		return true;
	}

	public override void StartActivity(string activityId)
	{
		UniversalDataSystemManager?.StartActivity(activityId);
	}

	public override void EndActivity(string activityId)
	{
		UniversalDataSystemManager?.EndActivity(activityId);
	}

	public override void ChangeActivityAvailability(TArray<string>? availableActivities, TArray<string>? unavailableActivities)
	{
		UniversalDataSystemManager?.ChangeActivityAvailability(availableActivities, unavailableActivities);
	}

	public override bool PollWebViewClose()
	{
		return UKuroStaticPS5Library.PollWebBrowser();
	}

	[AsyncStateMachine(typeof(_003CGetPsnStoreProducts_003Ed__83))]
	private UniTask<TArray<FProductData>?> GetPsnStoreProducts()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetPsnStoreProducts_003Ed__83 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<TArray<FProductData>>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetPsnStoreProducts_003Ed__83>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void GetPsnStoreProductsWithParams(int offset, int limit, TArray<FProductData> result, Action<TArray<FProductData>> callBack)
	{
		TArray<FProductData> storeProductsWithParams = UKuroStaticPS5Library.GetStoreProductsWithParams(LabelId, offset, limit);
		for (int i = 0; i < storeProductsWithParams.Num(); i++)
		{
			result.Add(storeProductsWithParams.Get(i));
		}
		if (storeProductsWithParams.Num() == 0 || storeProductsWithParams.Num() < limit)
		{
			callBack(result);
		}
		else
		{
			GetPsnStoreProductsWithParams(offset + limit, limit, result, callBack);
		}
	}

	[AsyncStateMachine(typeof(_003CQueryProductInfo_003Ed__85))]
	public override UniTask<IQueryProductResult> QueryProductInfo(List<string> productIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryProductInfo_003Ed__85 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IQueryProductResult>.Create();
		obj._003C_003E4__this = this;
		obj.productIds = productIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryProductInfo_003Ed__85>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ReportGetGoodsList(string goodsIdsStr, int length)
	{
		PlatformReportGetGoodsList platformReportGetGoodsList = new PlatformReportGetGoodsList();
		platformReportGetGoodsList.goodsid = goodsIdsStr;
		platformReportGetGoodsList.goodsid_count = length;
		ReportToThirdParty(platformReportGetGoodsList);
	}

	[AsyncStateMachine(typeof(_003CQueryStoreProductsInBatches_003Ed__87))]
	private UniTask<(string, bool, List<IQueryGoodsResponseData>?)> QueryStoreProductsInBatches(List<string> productIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryStoreProductsInBatches_003Ed__87 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(string, bool, List<IQueryGoodsResponseData>)>.Create();
		obj._003C_003E4__this = this;
		obj.productIds = productIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryStoreProductsInBatches_003Ed__87>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<DisplayProductInfo> MergeProductInfo(TArray<FProductData> psnProducts, List<IQueryGoodsResponseData> serverData)
	{
		bool flag = false;
		List<DisplayProductInfo> list = new List<DisplayProductInfo>();
		for (int i = 0; i < psnProducts.Num(); i++)
		{
			FProductData val = psnProducts.Get(i);
			string id = val.id;
			IQueryGoodsResponseData queryGoodsResponseData = null;
			for (int j = 0; j < serverData.Count; j++)
			{
				if (serverData[j].channelGoodsId == id)
				{
					queryGoodsResponseData = serverData[j];
					break;
				}
			}
			if (queryGoodsResponseData == null)
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("PSN商品信息 psnId", id);
				buffer[1] = ("PSN商品信息 displayName", val.displayName);
				buffer[2] = ("PSN商品信息 displayPrice", val.displayPrice);
				instance.Error("[PlatformSdkNew][PlayStation5Sdk] QueryProductInfo Error, PSN商品信息在SDK商品配置中找不到", buffer);
				flag = true;
			}
			else
			{
				DisplayProductInfo displayProductInfo = new DisplayProductInfo();
				displayProductInfo.GoodId = queryGoodsResponseData.goodsId;
				displayProductInfo.Price = ((object)val.displayPrice).ToString();
				displayProductInfo.ChannelGoodId = id;
				displayProductInfo.GoodLabel = ((object)val.label).ToString();
				displayProductInfo.Desc = ((object)val.description).ToString();
				displayProductInfo.Name = ((object)val.displayName).ToString();
				list.Add(displayProductInfo);
			}
		}
		if (flag)
		{
			LauncherLog.Instance.Error("QueryProductInfo Error, PSN商品信息与SDK商品配置不一致", ("SDK商品列表", (object)serverData));
			for (int k = 0; k < psnProducts.Num(); k++)
			{
				FProductData val2 = psnProducts.Get(k);
				LauncherLog instance2 = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("index", k);
				buffer2[1] = ("id", val2.id);
				buffer2[2] = ("displayName", val2.displayName);
				buffer2[3] = ("displayPrice", val2.displayPrice);
				instance2.Info("[PlatformSdkNew][PlayStation5Sdk] PSN商品列表", buffer2);
			}
		}
		return list;
	}

	public override bool OpenCheckoutDialog(string productLabel, string productId, string channelGoodsId)
	{
		PlatformReportOpenPsnCheckOut platformReportOpenPsnCheckOut = new PlatformReportOpenPsnCheckOut();
		platformReportOpenPsnCheckOut.product_id = channelGoodsId;
		platformReportOpenPsnCheckOut.goodsId = productId;
		platformReportOpenPsnCheckOut.psnenvlssuer = AuthCodeData.IssuerId.ToString();
		CurrentPayChannelGoodsId = channelGoodsId;
		CurrentPayProductId = productId;
		ReportToThirdParty(platformReportOpenPsnCheckOut);
		int num = UKuroStaticPS5Library.OpenCheckoutDialog(ref productLabel);
		LauncherLog.Instance.Debug("[PlatformSdkNew][PlayStation5Sdk] OpenCheckoutDialog", ("ret", (object)num));
		return num == 0;
	}

	public override ESdkDialogResult PollCheckoutDialogResult()
	{
		switch (UKuroStaticPS5Library.PollCheckoutDialogResult())
		{
		case -1:
			return ESdkDialogResult.Waiting;
		case 2:
			ReportPsnCheckoutClose();
			return ESdkDialogResult.Yes;
		default:
			ReportPsnCheckoutClose();
			return ESdkDialogResult.No;
		}
	}

	private void ReportPsnCheckoutClose()
	{
		PlatformReportClosePsnCheckOut platformReportClosePsnCheckOut = new PlatformReportClosePsnCheckOut();
		platformReportClosePsnCheckOut.product_id = CurrentPayChannelGoodsId;
		platformReportClosePsnCheckOut.goodsId = CurrentPayProductId;
		platformReportClosePsnCheckOut.psnenvlssuer = AuthCodeData.IssuerId.ToString();
		ReportToThirdParty(platformReportClosePsnCheckOut);
	}

	public override void RequestCheckoutProduct(ISdkRequestCheckoutProductParam param, TSdkCheckoutProductCallback callback, ECheckoutReason reason)
	{
		string productId = PlatformSdkConfig.Instance.GetProductId();
		string version = PlatformSdkConfig.Instance.GetVersion();
		string sdkVersion = PlatformSdkConfig.Instance.GetSdkVersion();
		TMap<string, string> payHeader = PlatformSdkServer.Instance.GeneratePayHeader(productId, version, sdkVersion);
		string channelId = PlatformSdkConfig.Instance.GetChannelId();
		string platformPkg = PlatformSdkConfig.Instance.GetPlatformPkg();
		int issuerId = AuthCodeData.IssuerId;
		PlatformSdkServer.Instance.RequestCheckoutProduct(reason, issuerId, callback, payHeader, "productId", productId, "channelId", channelId, "dn", GetDeviceId(), "pkg", platformPkg, "vn", version, "svn", sdkVersion, "plat", 4, "access_token", param.AccessToken, "psnEnvIssuerId", AuthCodeData.IssuerId, "serverId", param.ServerId, "serverName", param.ServerName, "roleId", param.RoleId, "roleName", param.RoleName);
	}

	public override bool NeedConfirmSdkProductInfo()
	{
		return true;
	}

	public override bool NeedShowSdkProductInfoBeforePay()
	{
		return true;
	}

	public override void GetMessageBoxCurrentState(Action<ESdkMessageBoxState> callBack)
	{
		FPlayStationGetDialogStatusCallBack val = DelegateUtils.ToManualReleaseDelegate<FPlayStationGetDialogStatusCallBack>((Delegate)new Action<int>(OnGetMessage));
		UKuroStaticPS5Library.GetMessageDialogStateAsync(ref val);
		void OnGetMessage(int ret)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<int>(OnGetMessage));
			callBack((ESdkMessageBoxState)ret);
		}
	}

	[AsyncStateMachine(typeof(_003COpenMessageBox_003Ed__96))]
	public override UniTask<bool> OpenMessageBox(string accountId, ESdkMessageBoxMode dialogMode, ESdkMessageBoxType msgType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COpenMessageBox_003Ed__96 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.accountId = accountId;
		obj.dialogMode = dialogMode;
		obj.msgType = msgType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenMessageBox_003Ed__96>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void GetCommunicationRestricted(string? accountId, Action<ESdkCommunicationRestricted> callBack)
	{
		if (accountId == null)
		{
			callBack(ESdkCommunicationRestricted.No);
			return;
		}
		FPlayStationGetCommunicationStatusCallBack val = DelegateUtils.ToManualReleaseDelegate<FPlayStationGetCommunicationStatusCallBack>((Delegate)new Action<int, int>(OnCommunicationResponse));
		UKuroStaticPS5Library.GetCommunicationRestrictionStatusAsync(ref accountId, ref val);
		void OnCommunicationResponse(int ret, int status)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<int, int>(OnCommunicationResponse));
			LauncherLog.Instance.Debug("GetCommunicationRestricted", ("ret", (object)ret));
			callBack((status == 1) ? ESdkCommunicationRestricted.Yes : ESdkCommunicationRestricted.No);
		}
	}

	[AsyncStateMachine(typeof(_003CGetCommunicationRestrictedAsync_003Ed__98))]
	public override UniTask<ESdkCommunicationRestricted> GetCommunicationRestrictedAsync(string? accountId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetCommunicationRestrictedAsync_003Ed__98 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ESdkCommunicationRestricted>.Create();
		obj._003C_003E4__this = this;
		obj.accountId = accountId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetCommunicationRestrictedAsync_003Ed__98>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool GetIfShowDefaultPrice()
	{
		return false;
	}

	public override int CheckUserPremium()
	{
		string userId = GetUserId();
		return UKuroStaticPS5Library.CheckUserPremium(ref userId);
	}

	public override void NotifyPlayStationPremium(bool isPlayStationOnly)
	{
		string userId = GetUserId();
		UKuroStaticPS5Library.NotifyPremiumFeature(ref userId, isPlayStationOnly);
	}

	public override void TerminateMessageBox()
	{
		UKuroStaticPS5Library.TerminateMessageDialog();
	}

	public override string CreatePlayerSession(int joinAbleUserType, int playerId)
	{
		string text = playerId.ToString();
		return UKuroStaticPS5Library.CreatePlayerSession(joinAbleUserType, ref text);
	}

	public override void SetPlayerSessionJoinAbleUserType(int joinAbleUserType)
	{
		UKuroStaticPS5Library.SetPlayerSessionJoinableUserType(joinAbleUserType);
	}

	public override void LeavePlayerSession()
	{
		UKuroStaticPS5Library.LeavePlayerSession();
	}

	public override void JoinPlayerSession(string playerSession)
	{
		UKuroStaticPS5Library.JoinPlayerSession(ref playerSession);
	}

	public override string CheckJoinSession()
	{
		return UKuroStaticPS5Library.CheckJoinSession();
	}

	public override string GetPlayerIdByPlayerSessionId(string playerSession)
	{
		return UKuroStaticPS5Library.GetPlayerIdByPlayerSessionId(ref playerSession);
	}

	public override bool IsPlatformNetworkReachable()
	{
		string userId = GetUserId();
		int num = 0;
		if (UKuroStaticPS5Library.SceNpGetNpReachabilityState(ref userId, ref num) != 0)
		{
			LauncherLog.Instance.Error("[PlatformSdkNew][PlayStation5Sdk] SceNpGetNpReachabilityState failed", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return num == 2;
	}

	[AsyncStateMachine(typeof(_003CGetTargetRelation_003Ed__110))]
	public override UniTask<Dictionary<string, ESdkRelation>> GetTargetRelation(List<string> accountIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetTargetRelation_003Ed__110 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<string, ESdkRelation>>.Create();
		obj._003C_003E4__this = this;
		obj.accountIdList = accountIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetTargetRelation_003Ed__110>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool GetIfNeedQueryProductInfoForce()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CRequestEmailCode_003Ed__112))]
	public override UniTask<RequestEmailCodeResponse> RequestEmailCode(string emailAddress)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestEmailCode_003Ed__112 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RequestEmailCodeResponse>.Create();
		obj.emailAddress = emailAddress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestEmailCode_003Ed__112>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool SupportExternalWebBrowser()
	{
		return false;
	}

	public override void OpenUserCenter(string sdkUid, Action? endCallBack = null)
	{
		PlatformReportClickAccountCenter eventData = new PlatformReportClickAccountCenter();
		ReportToThirdParty(eventData);
		string userCenterUrl = PlatformSdkServer.Instance.GetUserCenterUrl();
		string clientId = PlatformSdkConfig.Instance.GetClientId();
		string productId = PlatformSdkConfig.Instance.GetProductId();
		string projectId = PlatformSdkConfig.Instance.GetProjectId();
		string channelId = PlatformSdkConfig.Instance.GetChannelId();
		string language = GetLanguage();
		string platformPkg = PlatformSdkConfig.Instance.GetPlatformPkg();
		string currentAccessToken = CurrentAccessToken;
		string deviceId = GetDeviceId();
		string sdkVersion = PlatformSdkConfig.Instance.GetSdkVersion();
		string runningOnlyCode = GetRunningOnlyCode();
		string gameName = GetGameName();
		string text = $"{userCenterUrl}?__e__=1&accessToken={currentAccessToken}&response_type=code&redirect_uri=1&language={language}&isSDK=1&pkg={platformPkg}&userID={sdkUid}&client_id={clientId}&deviceNum={deviceId}&gameName={gameName}&channelId={channelId}&productId={productId}&accountType=0&projectId={projectId}&sdkVersion={sdkVersion}&loginId={runningOnlyCode}";
		LauncherLog.Instance.Info("打开用户中心开始", ("url", (object)text));
		OpenWebView(text, () =>
		{
			LauncherLog.Instance.Info("打开用户中心结束", default(ReadOnlySpan<(string, object)>));
			endCallBack?.Invoke();
		});
	}

	public override void OpenCustomerService()
	{
		PlatformReportClickCustomerService eventData = new PlatformReportClickCustomerService();
		ReportToThirdParty(eventData);
		if (PlatformSdkServer.Instance.IsCustomerServiceEnable == true)
		{
			string customServiceUrl = PlatformSdkConfig.Instance.GetCustomServiceUrl();
			string channelId = PlatformSdkConfig.Instance.GetChannelId();
			string language = GetLanguage();
			string currentAccessToken = CurrentAccessToken;
			string gameId = GetGameId();
			string value = Uri.EscapeDataString(JsonSerializer.Serialize(HotPatchLogReport.GetCustomerServiceDeviceInfo()));
			string text = $"{customServiceUrl}?channel_id={channelId}&language={language}&game_id={gameId}&token={currentAccessToken}&islogin=1&source=psn&extends_info={value}";
			LauncherLog.Instance.Info("打开客服", ("url", (object)text));
			OpenWebView(text);
		}
		else
		{
			LauncherLog.Instance.Info("关闭了客服", default(ReadOnlySpan<(string, object)>));
		}
	}

	public override void ReportToServer(EReportRoleDataType type, ReportRoleData data)
	{
		string param = LauncherJson.Stringify(data);
		string roleId = data.roleId;
		string roleName = data.roleName;
		string serverId = data.serverId;
		string serverName = data.serverName;
		PlatformSdkReportBaseData.InitSdkRoleValue(roleId, roleName, serverId, serverName);
		PlatformSdkServer.Instance.RequestReportData(CurrentAccessToken, param, (int code, string msg, long timestamp) =>
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("code", code);
			buffer[1] = ("msg", msg);
			buffer[2] = ("timestamp", timestamp);
			instance.Debug("ReportToServer", buffer);
		});
		switch (type)
		{
		case EReportRoleDataType.Create:
		{
			PlatformReportCreateRole eventData2 = new PlatformReportCreateRole();
			ReportToThirdParty(eventData2);
			break;
		}
		case EReportRoleDataType.LevelUp:
		{
			PlatformReportUpgradeRole eventData = new PlatformReportUpgradeRole();
			ReportToThirdParty(eventData);
			break;
		}
		case EReportRoleDataType.Select:
		{
			PlatformReportLoginRole platformReportLoginRole = new PlatformReportLoginRole();
			platformReportLoginRole.level = data.roleLevel;
			ReportToThirdParty(platformReportLoginRole);
			break;
		}
		}
	}

	public override void ReportToThirdParty(PlatformSdkReportBaseData eventData)
	{
		if (!DataReportInitState)
		{
			CacheReportArray.Add(eventData);
		}
		else
		{
			ReportToThirdPartyInternal(eventData);
		}
	}

	private void ReportToThirdPartyInternal(PlatformSdkReportBaseData eventData)
	{
		if (PlatformSdkServer.Instance.IsReportEnable == true)
		{
			string reportEventName = eventData.GetReportEventName();
			string reportData = eventData.GetReportData();
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("eventName", reportEventName);
			buffer[1] = ("data", reportData);
			instance.Debug("ReportToThirdParty", buffer);
			FThinkingAnalyticsForCSharp.Track(reportEventName, reportData, PlatStationReportIndex);
			FKuroAnalyticsForCSharp.Track(reportEventName, reportData, PlatStationReportIndex);
		}
		else
		{
			LauncherLog.Instance.Debug("关闭了数数上报", default(ReadOnlySpan<(string, object)>));
		}
	}

	public override void NotifyCurrentLanguage(string language)
	{
		PlatformReportGetGameLanguage eventData = new PlatformReportGetGameLanguage();
		ReportToThirdParty(eventData);
		PlatformSdkReportBaseData.ChangeLanguage(language);
		PlatformSdkServer.Instance.SetLanguage(language);
		CurrentGameLanguage = language;
	}

	private string GetLanguage()
	{
		if (CurrentGameLanguage == "")
		{
			return LauncherLanguageLib.Instance.PackageLanguage;
		}
		return CurrentGameLanguage;
	}

	public override bool BlockServerArea()
	{
		if (KuroApplication.GetAppReleaseType() == "Development")
		{
			return false;
		}
		LauncherLog.Instance.Info("开启了锁区，注意服务器列表配置（将CDN服务器region字段修改成当前国家码可显示）", default(ReadOnlySpan<(string, object)>));
		return true;
	}

	public override string GetChannelId()
	{
		return PlatformSdkConfig.Instance.GetChannelId();
	}

	public override string GetPackageId()
	{
		return PlatformSdkConfig.Instance.GetProductId();
	}

	public override string GetSdkCountry()
	{
		string userId = GetUserId();
		string countryCodeByUserId = UKuroStaticPS5Library.GetCountryCodeByUserId(ref userId);
		LauncherLog.Instance.Debug("GetSdkCountry", ("countryCode", (object)countryCodeByUserId));
		return countryCodeByUserId;
	}

	public override void Tick(double delta)
	{
		OnTick((float)delta);
	}

	public override bool NeedLimitUserInfoWhenSocialLimit()
	{
		return true;
	}
}
