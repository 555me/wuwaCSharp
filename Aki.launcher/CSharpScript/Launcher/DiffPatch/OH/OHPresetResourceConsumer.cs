using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.DiffPatch.OH;

public class OHPresetResourceConsumer
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public Dictionary<string, IWantedTarget> wantedByName;

		public Action<string, string, long, string> _003C_003E9__1;

		internal void _003CConsumeAfterManifest_003Eb__0(string name, string hash, long size, string dest)
		{
			if (!string.IsNullOrWhiteSpace(hash) && !wantedByName.ContainsKey(name))
			{
				wantedByName.Add(name, new IWantedTarget
				{
					Hash = hash,
					DestPath = dest,
					Size = size
				});
			}
		}

		internal void _003CConsumeAfterManifest_003Eb__1(string name, string hash, long size, string dest)
		{
			if (!string.IsNullOrWhiteSpace(hash) && !wantedByName.ContainsKey(name))
			{
				wantedByName.Add(name, new IWantedTarget
				{
					Hash = hash,
					DestPath = dest,
					Size = size
				});
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CConsumeAfterManifest_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OHPresetResourceConsumer _003C_003E4__this;

		public DiffUpdate update;

		public bool bIsLauncher;

		public HotFixManager viewMgr;

		private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

		private Dictionary<string, HashSet<string>> _003CpresetFiles_003E5__2;

		private Dictionary<string, IWantedTarget> _003CvideoTargets_003E5__3;

		private List<string> _003CmatchedKeys_003E5__4;

		private int _003CmovedCount_003E5__5;

		private int _003CprocessCount_003E5__6;

		private int _003CmissedCount_003E5__7;

		private long _003CtotalMoved_003E5__8;

		private Awaiter _003C_003Eu__1;

		private List<string>.Enumerator _003C_003E7__wrap8;

		private string _003Ckey_003E5__10;

		private HashSet<string> _003CabsSrcSet_003E5__11;

		private void MoveNext()
		{
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0444: Unknown result type (might be due to invalid IL or missing references)
			//IL_0449: Unknown result type (might be due to invalid IL or missing references)
			//IL_0451: Unknown result type (might be due to invalid IL or missing references)
			//IL_0406: Unknown result type (might be due to invalid IL or missing references)
			//IL_040b: Unknown result type (might be due to invalid IL or missing references)
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0414: Unknown result type (might be due to invalid IL or missing references)
			//IL_0429: Unknown result type (might be due to invalid IL or missing references)
			//IL_042b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0772: Unknown result type (might be due to invalid IL or missing references)
			//IL_0777: Unknown result type (might be due to invalid IL or missing references)
			//IL_077b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0780: Unknown result type (might be due to invalid IL or missing references)
			//IL_0795: Unknown result type (might be due to invalid IL or missing references)
			//IL_0797: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OHPresetResourceConsumer oHPresetResourceConsumer = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass5_0();
					LauncherLog.Instance.Info("OH preset resource consumer.", default(ReadOnlySpan<(string, object)>));
					if (!oHPresetResourceConsumer.IsNearbyEnabled() && !oHPresetResourceConsumer.IsSysMgEnabled())
					{
						LauncherLog.Instance.Info("OH no preset resources.", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						_003CpresetFiles_003E5__2 = oHPresetResourceConsumer.EnumeratePresetFiles();
						if (_003CpresetFiles_003E5__2.Count == 0)
						{
							LauncherLog.Instance.Info("OH have no update files, not need preset resources.", default(ReadOnlySpan<(string, object)>));
							oHPresetResourceConsumer.Cleanup();
						}
						else
						{
							_003C_003E8__1.wantedByName = new Dictionary<string, IWantedTarget>();
							update.ForEachExpectedTargetFile((string name, string hash, long size, string dest) =>
							{
								if (!string.IsNullOrWhiteSpace(hash) && !_003C_003E8__1.wantedByName.ContainsKey(name))
								{
									_003C_003E8__1.wantedByName.Add(name, new IWantedTarget
									{
										Hash = hash,
										DestPath = dest,
										Size = size
									});
								}
							});
							if (!bIsLauncher)
							{
								List<ResPackageInfo> list = new List<ResPackageInfo>();
								list.AddRange(ResPackageInfo.OptionalDownLoadInfo.Values);
								list.AddRange(ResPackageInfo.RoleVoiceInfos.Values);
								List<ResPackageInfo>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										enumerator.Current.EnumerateExpectedTargetFiles((string name, string hash, long size, string dest) =>
										{
											if (!string.IsNullOrWhiteSpace(hash) && !_003C_003E8__1.wantedByName.ContainsKey(name))
											{
												_003C_003E8__1.wantedByName.Add(name, new IWantedTarget
												{
													Hash = hash,
													DestPath = dest,
													Size = size
												});
											}
										});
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
							_003CvideoTargets_003E5__3 = (bIsLauncher ? new Dictionary<string, IWantedTarget>() : oHPresetResourceConsumer.BuildWantedFromVideos());
							_003CmatchedKeys_003E5__4 = new List<string>();
							Dictionary<string, HashSet<string>>.KeyCollection.Enumerator enumerator2 = _003CpresetFiles_003E5__2.Keys.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									string current = enumerator2.Current;
									if (_003C_003E8__1.wantedByName.ContainsKey(current) || _003CvideoTargets_003E5__3.ContainsKey(current))
									{
										_003CmatchedKeys_003E5__4.Add(current);
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								}
							}
							if (_003CmatchedKeys_003E5__4.Count != 0)
							{
								LauncherLog instance = LauncherLog.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("matched", _003CmatchedKeys_003E5__4.Count);
								buffer[1] = ("total", _003CpresetFiles_003E5__2.Count);
								instance.Info("OH begin processing preset resources.", buffer);
								if (viewMgr != null)
								{
									val2 = viewMgr.ShowInfo(true, null);
									val = val2.GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CConsumeAfterManifest_003Ed__5>(ref val, ref this);
										return;
									}
									goto IL_031c;
								}
								goto IL_0323;
							}
							LauncherLog.Instance.Info("OH preset resources no manifest match, skip.", ("presetFiles", (object)_003CpresetFiles_003E5__2.Count));
						}
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_031c;
				case 1:
					try
					{
						if (num != 1)
						{
							goto IL_06d2;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0460;
						IL_0467:
						_003CprocessCount_003E5__6++;
						IWantedTarget wantedTarget = _003C_003E8__1.wantedByName.GetValueOrDefault(_003Ckey_003E5__10) ?? _003CvideoTargets_003E5__3.GetValueOrDefault(_003Ckey_003E5__10);
						bool flag = UBlueprintPathsLibrary.FileExists(wantedTarget.DestPath);
						bool flag2 = false;
						HashSet<string>.Enumerator enumerator3 = _003CabsSrcSet_003E5__11.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								string current2 = enumerator3.Current;
								if (flag | flag2)
								{
									oHPresetResourceConsumer.DeletePresetFile(current2);
									_003CmissedCount_003E5__7++;
									continue;
								}
								long fileSize = UKuroLauncherLibrary.GetFileSize(current2);
								if (fileSize != wantedTarget.Size)
								{
									oHPresetResourceConsumer.DeletePresetFile(current2);
									_003CmissedCount_003E5__7++;
									continue;
								}
								if (!UKuroLauncherLibrary.CheckFileSha1(current2, wantedTarget.Hash))
								{
									oHPresetResourceConsumer.DeletePresetFile(current2);
									_003CmissedCount_003E5__7++;
									continue;
								}
								int num2 = wantedTarget.DestPath.LastIndexOf('/');
								string text = ((num2 >= 0) ? wantedTarget.DestPath.Substring(0, num2 + 1) : "");
								if (text.Length > 0)
								{
									UKuroLauncherLibrary.MakeDirectory(text);
								}
								if (UKuroLauncherLibrary.MoveFile(wantedTarget.DestPath, current2))
								{
									LauncherLog instance2 = LauncherLog.Instance;
									_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
									buffer2[0] = ("file", current2);
									buffer2[1] = ("dest", wantedTarget.DestPath);
									instance2.Info("move oh preset file.", buffer2);
									flag2 = true;
									_003CmovedCount_003E5__5++;
									_003CtotalMoved_003E5__8 += ((fileSize >= 0) ? fileSize : 0);
								}
								else
								{
									oHPresetResourceConsumer.DeletePresetFile(current2);
									LauncherLog instance3 = LauncherLog.Instance;
									_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
									buffer3[0] = ("src", current2);
									buffer3[1] = ("dst", wantedTarget.DestPath);
									instance3.Warn("OH preset move failed", buffer3);
									_003CmissedCount_003E5__7++;
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							}
						}
						_003CabsSrcSet_003E5__11 = null;
						_003Ckey_003E5__10 = null;
						goto IL_06d2;
						IL_06d2:
						if (_003C_003E7__wrap8.MoveNext())
						{
							_003Ckey_003E5__10 = _003C_003E7__wrap8.Current;
							_003CabsSrcSet_003E5__11 = _003CpresetFiles_003E5__2[_003Ckey_003E5__10];
							float rate = (float)_003CprocessCount_003E5__6 * 1f / (float)_003CmatchedKeys_003E5__4.Count;
							if (viewMgr != null)
							{
								val2 = viewMgr.UpdateProgress(true, rate, "HotFix_OH_CheckPresetResFiles", $"{_003CprocessCount_003E5__6}", $"{_003CmatchedKeys_003E5__4.Count}");
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CConsumeAfterManifest_003Ed__5>(ref val, ref this);
									return;
								}
								goto IL_0460;
							}
							goto IL_0467;
						}
						goto end_IL_0352;
						IL_0460:
						val.GetResult();
						goto IL_0467;
						end_IL_0352:;
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap8/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap8 = default;
					if (viewMgr == null)
					{
						break;
					}
					val2 = viewMgr.UpdateProgress(true, 1f, "HotFix_OH_CheckPresetResFiles", $"{_003CmatchedKeys_003E5__4.Count}", $"{_003CmatchedKeys_003E5__4.Count}");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CConsumeAfterManifest_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_07cc;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_07cc;
					}
					IL_07cc:
					val.GetResult();
					break;
					IL_031c:
					val.GetResult();
					goto IL_0323;
					IL_0323:
					_003CmovedCount_003E5__5 = 0;
					_003CprocessCount_003E5__6 = 0;
					_003CmissedCount_003E5__7 = 0;
					_003CtotalMoved_003E5__8 = 0L;
					_003C_003E7__wrap8 = _003CmatchedKeys_003E5__4.GetEnumerator();
					goto case 1;
				}
				oHPresetResourceConsumer.Report(_003CmovedCount_003E5__5, _003CmissedCount_003E5__7, _003CtotalMoved_003E5__8);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CpresetFiles_003E5__2 = null;
				_003CvideoTargets_003E5__3 = null;
				_003CmatchedKeys_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CpresetFiles_003E5__2 = null;
			_003CvideoTargets_003E5__3 = null;
			_003CmatchedKeys_003E5__4 = null;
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

	private readonly string OhSystemManagedDownloadDir;

	private readonly string OhNearbyDir;

	public OHPresetResourceConsumer()
	{
		OhSystemManagedDownloadDir = "/data/storage/el2/base/haps/entry/cache/asset_acceleration/";
		OhNearbyDir = "/data/storage/el2/base/files/com.huawei.hms.gameservice.nearby.transfer/receive/UE4Game/Client/Client/Saved/Resources/";
	}

	public bool IsSysMgEnabled()
	{
		if (OhSystemManagedDownloadDir.Length > 0)
		{
			return UBlueprintPathsLibrary.DirectoryExists(OhSystemManagedDownloadDir);
		}
		return false;
	}

	public bool IsNearbyEnabled()
	{
		if (OhNearbyDir.Length > 0)
		{
			return UBlueprintPathsLibrary.DirectoryExists(OhNearbyDir);
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CConsumeAfterManifest_003Ed__5))]
	public UniTask ConsumeAfterManifest(DiffUpdate update, HotFixManager? viewMgr, bool bIsLauncher = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CConsumeAfterManifest_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.update = update;
		obj.viewMgr = viewMgr;
		obj.bIsLauncher = bIsLauncher;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CConsumeAfterManifest_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DeletePresetFile(string path)
	{
		if (UBlueprintPathsLibrary.FileExists(path))
		{
			UKuroLauncherLibrary.DeleteFile(path);
		}
	}

	public void Cleanup()
	{
		LauncherLog.Instance.Info("OH clean up preset resources.", default(ReadOnlySpan<(string, object)>));
		UKuroLauncherLibrary.DeleteDirectory(OhSystemManagedDownloadDir);
		UKuroLauncherLibrary.DeleteDirectory(OhNearbyDir);
	}

	private void Report(int moved, int missed, long totalMoved)
	{
		HotPatchLog hotPatchLog = new HotPatchLog();
		hotPatchLog.s_step_id = "oh_preset_consume";
		hotPatchLog.i_download_state = moved.ToString();
		HotPatchLogResult value = new HotPatchLogResult
		{
			success = true,
			info = new OHConsumeLogInfo
			{
				moved = moved,
				missed = missed,
				totalMoved = totalMoved
			}
		};
		hotPatchLog.s_step_result = LauncherJson.Stringify(value);
		HotPatchLogReport.Instance.Report(hotPatchLog);
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("moved", moved);
		buffer[1] = ("missed", missed);
		buffer[2] = ("totalMoved", totalMoved.ToString());
		instance.Info("OH preset consume done", buffer);
	}

	private void DirIterator(string dir, Dictionary<string, HashSet<string>> result)
	{
		TArray<string> filesRecursive = UKuroStaticLibrary.GetFilesRecursive(dir, "*", true, false);
		if (filesRecursive == null || filesRecursive.Num() <= 0)
		{
			return;
		}
		string value = (dir.EndsWith('/') ? dir : (dir + "/"));
		int num = filesRecursive.Num();
		for (int i = 0; i < num; i++)
		{
			string text = filesRecursive.Get(i).Replace("\\", "/");
			int num2 = text.LastIndexOf('/');
			string key = (text.StartsWith(value) ? text.Substring(num2 + 1) : text);
			HashSet<string> hashSet = result.GetValueOrDefault(key);
			if (hashSet == null)
			{
				hashSet = new HashSet<string>();
				result.Add(key, hashSet);
			}
			hashSet.Add(text);
		}
	}

	private Dictionary<string, HashSet<string>> EnumeratePresetFiles()
	{
		Dictionary<string, HashSet<string>> result = new Dictionary<string, HashSet<string>>();
		DirIterator(OhSystemManagedDownloadDir, result);
		DirIterator(OhNearbyDir, result);
		return result;
	}

	private Dictionary<string, IWantedTarget> BuildWantedFromVideos()
	{
		Dictionary<string, IWantedTarget> dictionary = new Dictionary<string, IWantedTarget>();
		foreach (VideoResourceInfo value in VideoResUpdate.Instance.VideoMap.Values)
		{
			dictionary[value.PakFileName] = new IWantedTarget
			{
				Hash = value.PakHash,
				DestPath = value.LocalPath + "/" + value.PakFileName,
				Size = value.PakSize
			};
			dictionary[value.SigFileName] = new IWantedTarget
			{
				Hash = value.SigHash,
				DestPath = value.LocalPath + "/" + value.SigFileName,
				Size = value.SigSize
			};
		}
		return dictionary;
	}
}
