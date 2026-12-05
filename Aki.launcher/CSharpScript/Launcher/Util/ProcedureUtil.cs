using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Launcher.Util;

public static class ProcedureUtil
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CwhetherRepeatDoOnFailed_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Func<IDoResult> doSomething;

		public Func<object?, Func<IDoResult>, UniTask<IDoResult>> postDoFailed;

		public bool doNotLoop;

		private IDoResult _003Cresult_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<IDoResult> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				UniTask val2;
				Awaiter val;
				bool flag = default;
				switch (num)
				{
				default:
					val2 = NearbyQuitGate.ParkIfPending();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CwhetherRepeatDoOnFailed_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_006f;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_006f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0126;
				case 2:
					{
						try
						{
							Awaiter<IDoResult> val3;
							if (num != 2)
							{
								val3 = postDoFailed((_003Cresult_003E5__2 != null) ? _003Cresult_003E5__2.Others : null, doSomething).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__2 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDoResult>, _003CwhetherRepeatDoOnFailed_003Ed__1>(ref val3, ref this);
									return;
								}
							}
							else
							{
								val3 = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								num = (_003C_003E1__state = -1);
							}
							IDoResult result = val3.GetResult();
							_003Cresult_003E5__2 = result;
						}
						catch (Exception ex)
						{
							LauncherLog.Instance.ErrorWithStack(ex.Message, ex, default(ReadOnlySpan<(string, object)>));
						}
						finally
						{
							if (num < 0)
							{
								flag = !doNotLoop && (_003Cresult_003E5__2 == null || !_003Cresult_003E5__2.Success);
							}
						}
						goto IL_020e;
					}
					IL_006f:
					val.GetResult();
					_003Cresult_003E5__2 = null;
					try
					{
						_003Cresult_003E5__2 = doSomething();
					}
					catch (Exception ex2)
					{
						LauncherLog.Instance.ErrorWithStack(ex2.Message, ex2, default(ReadOnlySpan<(string, object)>));
					}
					flag = _003Cresult_003E5__2 == null || !_003Cresult_003E5__2.Success;
					goto IL_020e;
					IL_020e:
					if (flag)
					{
						val2 = NearbyQuitGate.ParkIfPending();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CwhetherRepeatDoOnFailed_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_0126;
					}
					break;
					IL_0126:
					val.GetResult();
					goto case 2;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cresult_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cresult_003E5__2 = null;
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
	private struct _003CwhetherRepeatDoOnFailedAsync_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Func<UniTask<IDoResult>> doSomething;

		public Func<object?, Func<UniTask<IDoResult>>, UniTask<IDoResult>> postDoFailed;

		public bool doNotLoop;

		private IDoResult _003Cres_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<IDoResult> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				UniTask val2;
				Awaiter val;
				bool flag = default;
				switch (num)
				{
				default:
					val2 = NearbyQuitGate.ParkIfPending();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CwhetherRepeatDoOnFailedAsync_003Ed__0>(ref val, ref this);
						return;
					}
					goto IL_0073;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0073;
				case 1:
					try
					{
						Awaiter<IDoResult> val3;
						if (num != 1)
						{
							val3 = doSomething().GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDoResult>, _003CwhetherRepeatDoOnFailedAsync_003Ed__0>(ref val3, ref this);
								return;
							}
						}
						else
						{
							val3 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
						}
						IDoResult result = val3.GetResult();
						_003Cres_003E5__2 = result;
					}
					catch (Exception ex2)
					{
						LauncherLog.Instance.ErrorWithStack(ex2.Message, ex2, default(ReadOnlySpan<(string, object)>));
					}
					flag = _003Cres_003E5__2 == null || !_003Cres_003E5__2.Success;
					goto IL_0277;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018f;
				case 3:
					{
						try
						{
							Awaiter<IDoResult> val3;
							if (num != 3)
							{
								val3 = postDoFailed((_003Cres_003E5__2 != null) ? _003Cres_003E5__2.Others : null, doSomething).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__2 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDoResult>, _003CwhetherRepeatDoOnFailedAsync_003Ed__0>(ref val3, ref this);
									return;
								}
							}
							else
							{
								val3 = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								num = (_003C_003E1__state = -1);
							}
							IDoResult result = val3.GetResult();
							_003Cres_003E5__2 = result;
						}
						catch (Exception ex)
						{
							LauncherLog.Instance.ErrorWithStack(ex.Message, ex, default(ReadOnlySpan<(string, object)>));
						}
						finally
						{
							if (num < 0)
							{
								flag = !doNotLoop && (_003Cres_003E5__2 == null || !_003Cres_003E5__2.Success);
							}
						}
						goto IL_0277;
					}
					IL_0073:
					val.GetResult();
					_003Cres_003E5__2 = null;
					goto case 1;
					IL_0277:
					if (flag)
					{
						val2 = NearbyQuitGate.ParkIfPending();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CwhetherRepeatDoOnFailedAsync_003Ed__0>(ref val, ref this);
							return;
						}
						goto IL_018f;
					}
					break;
					IL_018f:
					val.GetResult();
					goto case 3;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cres_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cres_003E5__2 = null;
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

	[AsyncStateMachine(typeof(_003CwhetherRepeatDoOnFailedAsync_003Ed__0))]
	public static UniTask whetherRepeatDoOnFailedAsync(Func<UniTask<IDoResult>> doSomething, Func<object?, Func<UniTask<IDoResult>>, UniTask<IDoResult>> postDoFailed, bool doNotLoop = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CwhetherRepeatDoOnFailedAsync_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.doSomething = doSomething;
		obj.postDoFailed = postDoFailed;
		obj.doNotLoop = doNotLoop;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CwhetherRepeatDoOnFailedAsync_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CwhetherRepeatDoOnFailed_003Ed__1))]
	public static UniTask whetherRepeatDoOnFailed(Func<IDoResult> doSomething, Func<object?, Func<IDoResult>, UniTask<IDoResult>> postDoFailed, bool doNotLoop = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CwhetherRepeatDoOnFailed_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.doSomething = doSomething;
		obj.postDoFailed = postDoFailed;
		obj.doNotLoop = doNotLoop;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CwhetherRepeatDoOnFailed_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void randomArray<T>(IList<T> arr)
	{
		Random random = new Random();
		for (int num = arr.Count - 1; num >= 0; num--)
		{
			if (num > 0)
			{
				int num2 = random.Next(num + 1);
				if (num2 != num)
				{
					T value = arr[num2];
					arr[num2] = arr[num];
					arr[num] = value;
				}
			}
		}
	}

	public static bool IsFirstTimeUpdateForPackage()
	{
		string deviceSaved = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PatchVersion, "");
		if (deviceSaved == null || deviceSaved == "")
		{
			return true;
		}
		string text = RemoteInfo.Instance?.NewConfig?.PackageVersion;
		var (flag, versionInfo) = VersionInfo.TryParse(deviceSaved);
		var (flag2, versionInfo2) = VersionInfo.TryParse(text);
		if (!flag || !flag2)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("localVer", deviceSaved);
			buffer[1] = ("remoteVer", text);
			instance.Error("package version is invalid", buffer);
			return false;
		}
		if (versionInfo2.Major > versionInfo.Major || versionInfo2.Minor > versionInfo.Minor)
		{
			return true;
		}
		return false;
	}
}
