using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlayStationTrophy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateTrophyContextAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public PlayStationTrophy _003C_003E4__this;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStationTrophy playStationTrophy = _003C_003E4__this;
			int result;
			try
			{
				UniTaskCompletionSource<int> tcs;
				Awaiter<int> val2;
				if (num != 0)
				{
					tcs = new UniTaskCompletionSource<int>();
					string userId = playStationTrophy.PlatformSource.GetUserId();
					FPlayStationCreateContextCallBack val = DelegateUtils.ToManualReleaseDelegate<FPlayStationCreateContextCallBack>((Delegate)new Action<int, int>(OnCreateContext));
					UKuroStaticPS5Library.CreateTrophyContextAsync(userId, 0, "0", ref val);
					val2 = tcs.Task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CCreateTrophyContextAsync_003Ed__18>(ref val2, ref this);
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
				void OnCreateContext(int ret, int num2)
				{
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<int, int>(OnCreateContext));
					if (ret == 0)
					{
						tcs.TrySetResult(num2);
					}
					else
					{
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("ret", ret);
						buffer[1] = ("result", num2);
						instance.Error("CreateTrophyContextAsync failed", buffer);
						tcs.TrySetResult(-1);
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
	private struct _003CCreateTrophyHandleAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			int result;
			try
			{
				UniTaskCompletionSource<int> tcs;
				Awaiter<int> val2;
				if (num != 0)
				{
					tcs = new UniTaskCompletionSource<int>();
					FPlayStationCreateHandleCallBack val = DelegateUtils.ToManualReleaseDelegate<FPlayStationCreateHandleCallBack>((Delegate)new Action<int, int>(OnCreateHandle));
					UKuroStaticPS5Library.CreateTrophyHandleAsync(ref val);
					val2 = tcs.Task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CCreateTrophyHandleAsync_003Ed__19>(ref val2, ref this);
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
				void OnCreateHandle(int ret, int num2)
				{
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<int, int>(OnCreateHandle));
					if (ret == 0)
					{
						tcs.TrySetResult(num2);
					}
					else
					{
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("ret", ret);
						buffer[1] = ("result", num2);
						instance.Error("CreateTrophyHandleAsync failed", buffer);
						tcs.TrySetResult(-1);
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
	private struct _003CDestroyTrophyContextAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int contextId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_00a6;
				}
				UniTaskCompletionSource<bool> tcs;
				if (contextId != 0)
				{
					tcs = new UniTaskCompletionSource<bool>();
					ref int reference = ref contextId;
					FPlayStationDestroyContextCallBack val2 = DelegateUtils.ToManualReleaseDelegate<FPlayStationDestroyContextCallBack>((Delegate)new Action<int>(OnDestroyContext));
					UKuroStaticPS5Library.DestroyTrophyContextAsync(ref reference, ref val2);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDestroyTrophyContextAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00a6;
				}
				result = true;
				goto end_IL_0007;
				IL_00a6:
				result = val.GetResult();
				end_IL_0007:
				void OnDestroyContext(int data)
				{
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<int>(OnDestroyContext));
					LauncherLog.Instance.Debug("DestroyCurrentContext", ("data", (object)data));
					tcs.TrySetResult(true);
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
	private struct _003CDestroyTrophyHandleAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int handleId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_00a6;
				}
				UniTaskCompletionSource<bool> tcs;
				if (handleId != 0)
				{
					tcs = new UniTaskCompletionSource<bool>();
					ref int reference = ref handleId;
					FPlayStationDestroyHandleCallBack val2 = DelegateUtils.ToManualReleaseDelegate<FPlayStationDestroyHandleCallBack>((Delegate)new Action<int>(OnDestroyHandle));
					UKuroStaticPS5Library.DestroyTrophyHandleAsync(ref reference, ref val2);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDestroyTrophyHandleAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00a6;
				}
				result = true;
				goto end_IL_0007;
				IL_00a6:
				result = val.GetResult();
				end_IL_0007:
				void OnDestroyHandle(int ret)
				{
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<int>(OnDestroyHandle));
					if (ret == 0)
					{
						tcs.TrySetResult(true);
					}
					else
					{
						LauncherLog.Instance.Error("DestroyTrophyHandleAsync failed", ("ret", (object)ret));
						tcs.TrySetResult(false);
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
	private struct _003CGetSdkTrophyInfo_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<ISdkTrophyInfo>> _003C_003Et__builder;

		public PlayStationTrophy _003C_003E4__this;

		public int offset;

		public int length;

		private Awaiter<List<ISdkTrophyInfo>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStationTrophy playStationTrophy = _003C_003E4__this;
			List<ISdkTrophyInfo> result;
			try
			{
				Awaiter<List<ISdkTrophyInfo>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0105;
				}
				PlayStationTrophy playStationTrophy2 = _003C_003E4__this;
				UniTaskCompletionSource<List<ISdkTrophyInfo>> tcs;
				if (playStationTrophy.CurrentTrophyInfo != null)
				{
					result = playStationTrophy.CurrentTrophyInfo;
				}
				else
				{
					if (playStationTrophy.TrophyContextId != 0 && playStationTrophy.TrophyHandleId != 0)
					{
						playStationTrophy.CurrentTrophyInfo = new List<ISdkTrophyInfo>();
						playStationTrophy.CurrentTrophyMap.Clear();
						tcs = new UniTaskCompletionSource<List<ISdkTrophyInfo>>();
						ref int reference = ref offset;
						int num2 = length;
						int trophyContextId = playStationTrophy.TrophyContextId;
						int trophyHandleId = playStationTrophy.TrophyHandleId;
						FGetTrophyCallBack val2 = DelegateUtils.ToManualReleaseDelegate<FGetTrophyCallBack>((Delegate)new Action<FTrophyInfoData>(OnGetTrophyCallBack));
						UKuroStaticPS5Library.GetTrophyListWithContextIdAndHandleIdAsync(ref reference, num2, trophyContextId, trophyHandleId, ref val2);
						val = tcs.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<ISdkTrophyInfo>>, _003CGetSdkTrophyInfo_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_0105;
					}
					result = new List<ISdkTrophyInfo>();
				}
				goto end_IL_000e;
				IL_0105:
				result = val.GetResult();
				end_IL_000e:
				void OnGetTrophyCallBack(FTrophyInfoData data)
				{
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<FTrophyInfoData>(OnGetTrophyCallBack));
					List<ISdkTrophyInfo> list = new List<ISdkTrophyInfo>();
					if ((UnrealScriptStructProxy)(object)data != (UnrealScriptStructProxy)null && data.trophyDetail != null)
					{
						for (int i = 0; i < data.trophyDetail.Num(); i++)
						{
							FTrophyDetailData val3 = data.trophyDetail.Get(i);
							FTrophyData val4 = data.trophyData.Get(i);
							ISdkTrophyInfo sdkTrophyInfo = new ISdkTrophyInfo
							{
								TrophyId = val3.trophyId.ToString(),
								Progress = val3.progress,
								Unlocked = val4.unlocked,
								ProgressType = val4.progressType,
								DataProgress = val4.progress
							};
							list.Add(sdkTrophyInfo);
							playStationTrophy2.CurrentTrophyMap[val3.trophyId] = sdkTrophyInfo;
							LauncherLog.Instance.Debug("GetSdkTrophyInfo", ("trophy.name", (object)val3.name));
						}
					}
					playStationTrophy2.CurrentTrophyInfo = list;
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("result", list);
					buffer[1] = ("trophyList", data);
					buffer[2] = ("count", data.count);
					buffer[3] = ("offset", data.offset);
					instance.Debug("GetSdkTrophyInfo", buffer);
					tcs.TrySetResult(list);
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
	private struct _003CInit_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlayStationTrophy _003C_003E4__this;

		public UniversalDataSystemManager uds;

		public PlatformSdkNew sdkSource;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStationTrophy playStationTrophy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					playStationTrophy.UniversalDataSystemManager = uds;
					playStationTrophy.PlatformSource = sdkSource;
					UniTask val = playStationTrophy.InitTrophy();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__11>(ref val2, ref this);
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
	private struct _003CInitTrophy_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlayStationTrophy _003C_003E4__this;

		private string _003CcacheHandle_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStationTrophy playStationTrophy = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter<int> val;
				int result;
				switch (num)
				{
				default:
				{
					string cacheMapElement = UKuroStaticPS5Library.GetCacheMapElement("TrophyContextId");
					_003CcacheHandle_003E5__2 = UKuroStaticPS5Library.GetCacheMapElement("TrophyHandleId");
					if (!(cacheMapElement != "") || !(_003CcacheHandle_003E5__2 != ""))
					{
						if (cacheMapElement != "")
						{
							int num2 = int.Parse(cacheMapElement);
							if (num2 != 0)
							{
								val2 = playStationTrophy.DestroyTrophyContextAsync(num2).GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitTrophy_003Ed__12>(ref val2, ref this);
									return;
								}
								goto IL_0151;
							}
						}
						goto IL_0159;
					}
					playStationTrophy.TrophyContextId = int.Parse(cacheMapElement);
					playStationTrophy.TrophyHandleId = int.Parse(_003CcacheHandle_003E5__2);
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("cacheContext", cacheMapElement);
					buffer[1] = ("cacheHandle", _003CcacheHandle_003E5__2);
					instance.Info("InitTrophy", buffer);
					goto end_IL_000e;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0151;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d9;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_023c;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02bd;
				case 4:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0159:
					if (_003CcacheHandle_003E5__2 != "")
					{
						int num3 = int.Parse(_003CcacheHandle_003E5__2);
						if (num3 != 0)
						{
							val2 = playStationTrophy.DestroyTrophyHandleAsync(num3).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitTrophy_003Ed__12>(ref val2, ref this);
								return;
							}
							goto IL_01d9;
						}
					}
					goto IL_01e1;
					IL_01e1:
					val = playStationTrophy.CreateTrophyContextAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CInitTrophy_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_023c;
					IL_0151:
					val2.GetResult();
					goto IL_0159;
					IL_02bd:
					result = val.GetResult();
					playStationTrophy.TrophyHandleId = result;
					UKuroStaticPS5Library.AddCacheMapElement("TrophyHandleId", playStationTrophy.TrophyHandleId.ToString());
					val = playStationTrophy.RegistTrophyContextAsync(playStationTrophy.TrophyContextId, playStationTrophy.TrophyHandleId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CInitTrophy_003Ed__12>(ref val, ref this);
						return;
					}
					break;
					IL_023c:
					result = val.GetResult();
					playStationTrophy.TrophyContextId = result;
					UKuroStaticPS5Library.AddCacheMapElement("TrophyContextId", playStationTrophy.TrophyContextId.ToString());
					val = playStationTrophy.CreateTrophyHandleAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CInitTrophy_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_02bd;
					IL_01d9:
					val2.GetResult();
					goto IL_01e1;
				}
				int result2 = val.GetResult();
				if (result2 != 0)
				{
					LauncherLog.Instance.Error("InitTrophy failed", ("registResult", (object)result2));
				}
				else
				{
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("TrophyContextId", playStationTrophy.TrophyContextId);
					buffer2[1] = ("TrophyHandleId", playStationTrophy.TrophyHandleId);
					instance2.Info("InitTrophy success", buffer2);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcacheHandle_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcacheHandle_003E5__2 = null;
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
	private struct _003CRegistTrophyContextAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public int contextId;

		public int handleId;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			int result;
			try
			{
				UniTaskCompletionSource<int> tcs;
				Awaiter<int> val2;
				if (num != 0)
				{
					tcs = new UniTaskCompletionSource<int>();
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("contextId", contextId);
					buffer[1] = ("handleId", handleId);
					instance.Debug("RegistTrophyContextAsync", buffer);
					ref int reference = ref contextId;
					ref int reference2 = ref handleId;
					FPlayStationRegisterContextCallBack val = DelegateUtils.ToManualReleaseDelegate<FPlayStationRegisterContextCallBack>((Delegate)new Action<int>(OnRegistContext));
					UKuroStaticPS5Library.RegisterTrophyContextAsync(ref reference, ref reference2, "0", ref val);
					val2 = tcs.Task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CRegistTrophyContextAsync_003Ed__17>(ref val2, ref this);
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
				void OnRegistContext(int ret)
				{
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<int>(OnRegistContext));
					if (ret == 0)
					{
						tcs.TrySetResult(ret);
					}
					else
					{
						LauncherLog.Instance.Error("RegistTrophyContextAsync failed", ("ret", (object)ret));
						tcs.TrySetResult(-1);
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
	private struct _003CUnlockSdkTrophy_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlayStationTrophy _003C_003E4__this;

		public int trophyId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStationTrophy playStationTrophy = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d7;
				}
				if (!playStationTrophy.CurrentTrophyMap.TryGetValue(trophyId, out ISdkTrophyInfo value) || !value.Unlocked)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					playStationTrophy.UnlockQueue.Add((trophyId, (bool flag) =>
					{
						tcs.TrySetResult(flag);
					}));
					if (!playStationTrophy.IsUnlocking)
					{
						playStationTrophy.ProcessUnlockQueue();
					}
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUnlockSdkTrophy_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00d7;
				}
				result = true;
				goto end_IL_000e;
				IL_00d7:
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
	private struct _003CUpdateSdkTrophyProgress_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlayStationTrophy _003C_003E4__this;

		public int trophyId;

		public int progress;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayStationTrophy playStationTrophy = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0108;
				}
				if (!playStationTrophy.CurrentTrophyMap.TryGetValue(trophyId, out ISdkTrophyInfo value))
				{
					goto IL_0064;
				}
				if (value.ProgressType == 0)
				{
					result = true;
				}
				else
				{
					if (value.ProgressType != 1 || int.Parse(value.Progress) != progress)
					{
						goto IL_0064;
					}
					result = true;
				}
				goto end_IL_000e;
				IL_0108:
				result = val.GetResult();
				goto end_IL_000e;
				IL_0064:
				UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
				int context = playStationTrophy.UniversalDataSystemManager.GetContext();
				int handle = playStationTrophy.UniversalDataSystemManager.GetHandle();
				int num2 = trophyId;
				int num3 = progress;
				FPlayStationUpdateTrophyCallBack val2 = DelegateUtils.ToManualReleaseDelegate<FPlayStationUpdateTrophyCallBack>((Delegate)new Action<int>(OnUpdateProgress));
				UKuroStaticPS5Library.UpdateTrophyProgressWithContextIdAndHandleIdAsync(context, handle, num2, num3, ref val2);
				val = tcs.Task.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateSdkTrophyProgress_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_0108;
				end_IL_000e:
				void OnUpdateProgress(int ret)
				{
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<int>(OnUpdateProgress));
					LauncherLog.Instance.Debug("UpdateSdkTrophyProgress", ("result", (object)ret));
					tcs.TrySetResult(ret == 0);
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

	private const int DEFAULTLABEL = 0;

	private const int PROGRESSTYPEPROGRESS = 1;

	private const int PROGRESSTYPEUNLOCK = 0;

	private UniversalDataSystemManager? UniversalDataSystemManager;

	private PlatformSdkNew? PlatformSource;

	private int TrophyContextId;

	private int TrophyHandleId;

	private List<ISdkTrophyInfo>? CurrentTrophyInfo;

	private readonly Dictionary<int, ISdkTrophyInfo> CurrentTrophyMap = new Dictionary<int, ISdkTrophyInfo>();

	private readonly List<(int TrophyId, Action<bool> Task)> UnlockQueue = new List<(int, Action<bool>)>();

	private bool IsUnlocking;

	[AsyncStateMachine(typeof(_003CInit_003Ed__11))]
	public UniTask Init(UniversalDataSystemManager uds, PlatformSdkNew sdkSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uds = uds;
		obj.sdkSource = sdkSource;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTrophy_003Ed__12))]
	private UniTask InitTrophy()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTrophy_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTrophy_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetSdkTrophyInfo_003Ed__13))]
	public UniTask<List<ISdkTrophyInfo>> GetSdkTrophyInfo(int offset = 0, int length = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkTrophyInfo_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<ISdkTrophyInfo>>.Create();
		obj._003C_003E4__this = this;
		obj.offset = offset;
		obj.length = length;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkTrophyInfo_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUnlockSdkTrophy_003Ed__14))]
	public UniTask<bool> UnlockSdkTrophy(int trophyId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUnlockSdkTrophy_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.trophyId = trophyId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUnlockSdkTrophy_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ProcessUnlockQueue()
	{
		if (UnlockQueue.Count == 0)
		{
			IsUnlocking = false;
			return;
		}
		IsUnlocking = true;
		(int TrophyId, Action<bool> Task) data = UnlockQueue[0];
		UnlockQueue.RemoveAt(0);
		int context = UniversalDataSystemManager.GetContext();
		int handle = UniversalDataSystemManager.GetHandle();
		int item = data.TrophyId;
		FPlayStationUnlockTrophyCallBack val = DelegateUtils.ToManualReleaseDelegate<FPlayStationUnlockTrophyCallBack>((Delegate)new Action<int>(OnUnlockTrophy));
		UKuroStaticPS5Library.UnlockTrophyWithContextIdAndHandleIdAsync(context, handle, item, ref val);
		void OnUnlockTrophy(int ret)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<int>(OnUnlockTrophy));
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("result", ret);
			buffer[1] = ("trophyId", data.TrophyId);
			instance.Debug("UnlockSdkTrophy", buffer);
			data.Task(ret == 0);
			ProcessUnlockQueue();
		}
	}

	[AsyncStateMachine(typeof(_003CUpdateSdkTrophyProgress_003Ed__16))]
	public UniTask<bool> UpdateSdkTrophyProgress(int trophyId, int progress)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateSdkTrophyProgress_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.trophyId = trophyId;
		obj.progress = progress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateSdkTrophyProgress_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRegistTrophyContextAsync_003Ed__17))]
	private UniTask<int> RegistTrophyContextAsync(int contextId, int handleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRegistTrophyContextAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		obj.contextId = contextId;
		obj.handleId = handleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRegistTrophyContextAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTrophyContextAsync_003Ed__18))]
	private UniTask<int> CreateTrophyContextAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTrophyContextAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTrophyContextAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTrophyHandleAsync_003Ed__19))]
	private UniTask<int> CreateTrophyHandleAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTrophyHandleAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTrophyHandleAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDestroyTrophyHandleAsync_003Ed__20))]
	private UniTask<bool> DestroyTrophyHandleAsync(int handleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyTrophyHandleAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.handleId = handleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyTrophyHandleAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDestroyTrophyContextAsync_003Ed__21))]
	private UniTask<bool> DestroyTrophyContextAsync(int contextId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyTrophyContextAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.contextId = contextId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyTrophyContextAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Clear()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(DestroyTrophyHandleAsync(TrophyHandleId));
		UniTaskExtensions.Forget<bool>(DestroyTrophyContextAsync(TrophyContextId));
	}
}
