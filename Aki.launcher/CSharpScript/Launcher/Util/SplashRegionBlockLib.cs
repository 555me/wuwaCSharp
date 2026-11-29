using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.NetworkDetection;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Launcher.Util;

[StaticVariableRuleIgnore]
public class SplashRegionBlockLib
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPrepareAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<string?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				try
				{
					Awaiter<string> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00a9;
					}
					if (IsInited && IsFeatureEffective())
					{
						long num2 = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
						if (CachedRegion == null || num2 - CachedTimestampSecs >= SplashRegionBlockConfig.CacheTtlSecs)
						{
							val = QueryRegionByIpAsync().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CPrepareAsync_003Ed__7>(ref val, ref this);
								return;
							}
							goto IL_00a9;
						}
					}
					goto end_IL_000a;
					IL_00a9:
					string result = val.GetResult();
					if (result != null)
					{
						SetCache(result, (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
					}
					end_IL_000a:;
				}
				catch (Exception error)
				{
					LauncherLog.Instance.ErrorWithStack("[SplashRegionBlock]PrepareAsync 异常", error, default(ReadOnlySpan<(string, object)>));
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
	private struct _003CQueryRegionByIpAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		private SplashRegionGeoIpProvider[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private SplashRegionGeoIpProvider _003Cprovider_003E5__4;

		private Awaiter<string?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			string result;
			try
			{
				Awaiter<string> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				}
				string text = SplashRegionBlockConfig.TestForcedRegion.ToUpper();
				if (!IsTestModeOn() || !IsValidCountryCode(text))
				{
					_003C_003E7__wrap1 = SplashRegionBlockConfig.GeoIpProviders;
					_003C_003E7__wrap2 = 0;
					goto IL_0139;
				}
				result = text;
				goto end_IL_0007;
				IL_0139:
				if (_003C_003E7__wrap2 < _003C_003E7__wrap1.Length)
				{
					_003Cprovider_003E5__4 = _003C_003E7__wrap1[_003C_003E7__wrap2];
					val = TryOneProviderAsync(_003Cprovider_003E5__4).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CQueryRegionByIpAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00b8;
				}
				_003C_003E7__wrap1 = null;
				LauncherLog.Instance.Warn("[SplashRegionBlock]查询失败, 所有 Provider 均未返回有效国家码", default(ReadOnlySpan<(string, object)>));
				result = null;
				goto end_IL_0007;
				IL_00b8:
				string result2 = val.GetResult();
				if (result2 == null)
				{
					_003Cprovider_003E5__4 = null;
					_003C_003E7__wrap2++;
					goto IL_0139;
				}
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("provider", _003Cprovider_003E5__4.Name);
				buffer[1] = ("region", result2);
				instance.Info("[SplashRegionBlock]查询成功", buffer);
				result = result2;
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
	private struct _003CTryOneProviderAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public SplashRegionGeoIpProvider provider;

		private Awaiter<IHttpPostResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			string result2;
			try
			{
				Awaiter<IHttpPostResult> val;
				if (num != 0)
				{
					val = LauncherHttp.GetAsync(provider.Url, new Dictionary<string, string>(), SplashRegionBlockConfig.RequestTimeoutSecs).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IHttpPostResult>, _003CTryOneProviderAsync_003Ed__15>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IHttpPostResult result = val.GetResult();
				if (!result.Success)
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("provider", provider.Name);
					buffer[1] = ("code", result.Code);
					instance.Warn("[SplashRegionBlock]Provider HTTP 失败", buffer);
					result2 = null;
				}
				else
				{
					Match match = provider.CountryRegex.Match(result.Data);
					if (!match.Success)
					{
						LauncherLog.Instance.Warn("[SplashRegionBlock]Provider 响应未匹配", ("provider", (object)provider.Name));
						result2 = null;
					}
					else
					{
						string text = (match.Groups["code"]?.Value ?? "").ToUpper();
						result2 = (IsValidCountryCode(text) ? text : null);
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

	private const int COUNTRY_CODE_LENGTH = 2;

	private const int CHAR_CODE_UPPER_A = 65;

	private const int CHAR_CODE_UPPER_Z = 90;

	private static bool IsInited;

	private static string? CachedRegion;

	private static int CachedTimestampSecs;

	public static void Initialize()
	{
		if (!IsInited)
		{
			IsInited = true;
			if (IsFeatureEffective())
			{
				LoadCache();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPrepareAsync_003Ed__7))]
	public static UniTask PrepareAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static bool ShouldBlockPhaseOne()
	{
		if (!IsInited || !IsFeatureEffective())
		{
			return false;
		}
		string cachedRegion = CachedRegion;
		if (cachedRegion == null)
		{
			bool fallbackBlockOnFailure = SplashRegionBlockConfig.FallbackBlockOnFailure;
			LauncherLog.Instance.Warn("[SplashRegionBlock]无 Region, 走兜底", ("fallback", (object)fallbackBlockOnFailure));
			return fallbackBlockOnFailure;
		}
		bool flag = Array.IndexOf(SplashRegionBlockConfig.BlockedRegions, cachedRegion) >= 0;
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("region", cachedRegion);
		buffer[1] = ("blocked", flag);
		instance.Info("[SplashRegionBlock]", buffer);
		return flag;
	}

	private static bool IsFeatureEffective()
	{
		if (!SplashRegionBlockConfig.Enabled)
		{
			return false;
		}
		if (IsTestModeOn())
		{
			return true;
		}
		if (!IsGlobalPackage())
		{
			return false;
		}
		return true;
	}

	private static bool IsGlobalPackage()
	{
		return BaseConfigController.Instance.GetPublicValue("SdkArea") != "CN";
	}

	private static bool IsTestModeOn()
	{
		return SplashRegionBlockConfig.TestMode;
	}

	private static void LoadCache()
	{
		string text = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.SplashRegionBlockRegion, "") ?? "";
		if (IsValidCountryCode(text))
		{
			int deviceSaved = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.SplashRegionBlockTimestampSecs, 0);
			if (deviceSaved > 0)
			{
				CachedRegion = text;
				CachedTimestampSecs = deviceSaved;
			}
		}
	}

	private static void SetCache(string region, int timestampSecs)
	{
		CachedRegion = region;
		CachedTimestampSecs = timestampSecs;
		LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.SplashRegionBlockRegion, region);
		LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.SplashRegionBlockTimestampSecs, timestampSecs);
	}

	[AsyncStateMachine(typeof(_003CQueryRegionByIpAsync_003Ed__14))]
	private static UniTask<string?> QueryRegionByIpAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryRegionByIpAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryRegionByIpAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTryOneProviderAsync_003Ed__15))]
	private static UniTask<string?> TryOneProviderAsync(SplashRegionGeoIpProvider provider)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryOneProviderAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj.provider = provider;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryOneProviderAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static bool IsValidCountryCode(string code)
	{
		if (code.Length != 2)
		{
			return false;
		}
		foreach (int num in code)
		{
			if (num < 65 || num > 90)
			{
				return false;
			}
		}
		return true;
	}
}
