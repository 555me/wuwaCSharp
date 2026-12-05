using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.DiffPatch.Update;

public static class TierPrefetch
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCalcTierDownloadSize_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<long> _003C_003Et__builder;

		public string tierLabel;

		private DiffUpdate _003Cdiff_003E5__2;

		private Awaiter<RemoteVersionConfig?> _003C_003Eu__1;

		private Awaiter<List<RequestFileInfo>> _003C_003Eu__2;

		private Awaiter<bool> _003C_003Eu__3;

		private Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> _003C_003Eu__4;

		private void MoveNext()
		{
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_037a: Unknown result type (might be due to invalid IL or missing references)
			//IL_037f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			long result;
			try
			{
				if ((uint)num > 4u && string.IsNullOrEmpty(tierLabel))
				{
					result = 0L;
				}
				else
				{
					try
					{
						RemoteVersionConfig value;
						Awaiter<RemoteVersionConfig> val4;
						Awaiter<List<RequestFileInfo>> val3;
						Awaiter<bool> val2;
						Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> val;
						bool flag;
						List<RequestFileInfo> result2;
						switch (num)
						{
						default:
						{
							ETier eTier = LauncherDeviceTierLib.LabelToTier(tierLabel);
							if (eTier == ETier.None || eTier != RemoteInfo.Instance.ActiveTier)
							{
								if (!RemoteInfo.Instance.NewTierConfig.TryGetValue(eTier, out value))
								{
									val4 = FetchTierConfig(tierLabel).GetAwaiter();
									if (!val4.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val4;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RemoteVersionConfig>, _003CCalcTierDownloadSize_003Ed__1>(ref val4, ref this);
										return;
									}
									goto IL_0140;
								}
								goto IL_0149;
							}
							long num2 = 0L;
							long num3 = 0L;
							List<ResPackageInfo>.Enumerator enumerator = ResPackageInfo.GetAllTierInfos().GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									(long, long) tuple = enumerator.Current.CalculateSavedSizeAndTotalSize();
									long item = tuple.Item1;
									long item2 = tuple.Item2;
									num2 += item;
									num3 += item2;
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							result = ((num3 > num2) ? (num3 - num2) : 0);
							goto end_IL_0021;
						}
						case 0:
							val4 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0140;
						case 1:
							val3 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_021e;
						case 2:
							val2 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0299;
						case 3:
							val2 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0338;
						case 4:
							{
								val = _003C_003Eu__4;
								_003C_003Eu__4 = default;
								num = (_003C_003E1__state = -1);
								break;
							}
							IL_02a5:
							if (!flag)
							{
								val2 = _003Cdiff_003E5__2.ResolveManifests().GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__3 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCalcTierDownloadSize_003Ed__1>(ref val2, ref this);
									return;
								}
								goto IL_0338;
							}
							LauncherLog.Instance.Warn("目标档位清单下载失败，下载大小按0处理", ("tier", (object)tierLabel));
							result = 0L;
							goto end_IL_0021;
							IL_021e:
							result2 = val3.GetResult();
							flag = result2.Count > 0;
							if (flag)
							{
								val2 = _003Cdiff_003E5__2.DownloadManifests(result2).GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__3 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCalcTierDownloadSize_003Ed__1>(ref val2, ref this);
									return;
								}
								goto IL_0299;
							}
							goto IL_02a5;
							IL_0140:
							value = val4.GetResult();
							goto IL_0149;
							IL_0338:
							if (val2.GetResult())
							{
								val = _003Cdiff_003E5__2.AnalyzeRequireFiles(EUpdateMode.Diff).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 4);
									_003C_003Eu__4 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)>, _003CCalcTierDownloadSize_003Ed__1>(ref val, ref this);
									return;
								}
								break;
							}
							LauncherLog.Instance.Warn("目标档位清单解析失败，下载大小按0处理", ("tier", (object)tierLabel));
							result = 0L;
							goto end_IL_0021;
							IL_0299:
							flag = !val2.GetResult();
							goto IL_02a5;
							IL_0149:
							if (value != null && !(value.PackageVersion != RemoteInfo.Instance.NewConfig.PackageVersion))
							{
								List<ResPackageInfo> resPackageInfos = ResPackageInfo.BuildTierPacks(value, tierLabel);
								_003Cdiff_003E5__2 = new DiffUpdate(resPackageInfos, new UrlPrefixDownload(), null, null);
								val3 = _003Cdiff_003E5__2.HasContentOnRemote().GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<RequestFileInfo>>, _003CCalcTierDownloadSize_003Ed__1>(ref val3, ref this);
									return;
								}
								goto IL_021e;
							}
							LauncherLog.Instance.Warn("目标档位配置拉取失败或母包版本不一致，下载大小按0处理", ("tier", (object)tierLabel));
							result = 0L;
							goto end_IL_0021;
						}
						(bool, List<RequireFileInfo>, long, EUpdateMode, long, long) result3 = val.GetResult();
						long item3 = result3.Item5;
						long item4 = result3.Item6;
						result = ((item4 > item3) ? (item4 - item3) : 0);
						end_IL_0021:;
					}
					catch (Exception ex)
					{
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("tier", tierLabel);
						buffer[1] = ("err", ex.ToString());
						instance.Error("计算目标档位下载大小异常", buffer);
						result = 0L;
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
	private struct _003CFetchTierConfig_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RemoteVersionConfig> _003C_003Et__builder;

		public string tierLabel;

		private string _003Curl_003E5__2;

		private RemoteVersionConfig _003Cnewest_003E5__3;

		private List<string>.Enumerator _003C_003E7__wrap3;

		private Awaiter<IResponse> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RemoteVersionConfig result2;
			try
			{
				if (num != 0)
				{
					string mixUri = BaseConfigController.Instance.GetMixUri();
					_003Curl_003E5__2 = $"{mixUri}/{ResPackageInfo.GetPlatformName()}/config_{tierLabel.ToLowerInvariant()}.json";
					_003Cnewest_003E5__3 = null;
					_003C_003E7__wrap3 = UrlPrefixSelector.Instance.GetAllPrefixList().GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_01ad;
					}
					Awaiter<IResponse> val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
					IL_010e:
					IResponse result = val.GetResult();
					if (result.Code == 200)
					{
						string text = null;
						if (UKuroLauncherLibrary.Decrypt(result.Result, ref text))
						{
							RemoteVersionConfig remoteVersionConfig = LauncherJson.Parse<RemoteVersionConfig>(text);
							if (remoteVersionConfig != null)
							{
								RemoteVersionConfig remoteVersionConfig2 = new RemoteVersionConfig(new Partial<RemoteVersionConfig>(remoteVersionConfig));
								if (remoteVersionConfig2.UpdateTime.HasValue && (_003Cnewest_003E5__3 == null || _003Cnewest_003E5__3.UpdateTime < remoteVersionConfig2.UpdateTime))
								{
									_003Cnewest_003E5__3 = remoteVersionConfig2;
								}
							}
						}
					}
					goto IL_01ad;
					IL_01ad:
					if (_003C_003E7__wrap3.MoveNext())
					{
						val = UrlPrefixHttpRequest.httpRequest(_003C_003E7__wrap3.Current + _003Curl_003E5__2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CFetchTierConfig_003Ed__0>(ref val, ref this);
							return;
						}
						goto IL_010e;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap3/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap3 = default;
				result2 = _003Cnewest_003E5__3;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Curl_003E5__2 = null;
				_003Cnewest_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Curl_003E5__2 = null;
			_003Cnewest_003E5__3 = null;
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

	[AsyncStateMachine(typeof(_003CFetchTierConfig_003Ed__0))]
	public static UniTask<RemoteVersionConfig?> FetchTierConfig(string tierLabel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFetchTierConfig_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RemoteVersionConfig>.Create();
		obj.tierLabel = tierLabel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFetchTierConfig_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCalcTierDownloadSize_003Ed__1))]
	public static UniTask<long> CalcTierDownloadSize(string? tierLabel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCalcTierDownloadSize_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<long>.Create();
		obj.tierLabel = tierLabel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCalcTierDownloadSize_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
