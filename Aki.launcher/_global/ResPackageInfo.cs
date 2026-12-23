using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CSharpScript.Launcher;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ResPackageInfo : IStaticVariableResetter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass122_0
	{
		public Action<long> cb;

		public Action<int, int> verifyProgress;

		public int targetCount;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass122_1
	{
		public string hpName;

		public int verifyOffset;

		public _003C_003Ec__DisplayClass122_0 CS_0024_003C_003E8__locals1;

		internal void _003CExecutePatch_003Eb__1(int current, int _)
		{
			CS_0024_003C_003E8__locals1.verifyProgress?.Invoke(verifyOffset + current, CS_0024_003C_003E8__locals1.targetCount);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass122_2
	{
		public long mergeOffset;

		public _003C_003Ec__DisplayClass122_1 CS_0024_003C_003E8__locals2;

		internal void _003CExecutePatch_003Eb__0(long current)
		{
			SafePatchProgress(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.cb, mergeOffset + current, CS_0024_003C_003E8__locals2.hpName);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecutePatch_003Ed__122 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool, EKuroPatchResult, List<LocalFileInfo>)> _003C_003Et__builder;

		public Action<long> cb;

		public Action<int, int> verifyProgress;

		public ResPackageInfo _003C_003E4__this;

		private _003C_003Ec__DisplayClass122_0 _003C_003E8__1;

		private _003C_003Ec__DisplayClass122_2 _003C_003E8__2;

		private _003C_003Ec__DisplayClass122_1 _003C_003E8__3;

		private List<string> _003CshaderReadyFiles_003E5__2;

		private TsPatchApi _003CpatchObj_003E5__3;

		private List<LocalFileInfo> _003CmissFiles_003E5__4;

		private long _003CmergedSize_003E5__5;

		private int _003CverifiedCount_003E5__6;

		private Awaiter<(bool, EKuroPatchResult, List<LocalFileInfo>)> _003C_003Eu__1;

		private List<PatchParams>.Enumerator _003C_003E7__wrap6;

		private PatchParams _003Citem_003E5__8;

		private PatchTaskRecord _003Crecord_003E5__9;

		private Awaiter<(int, HashSet<string>)> _003C_003Eu__2;

		private Awaiter<List<LocalFileInfo>> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_08e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_090b: Unknown result type (might be due to invalid IL or missing references)
			//IL_090d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0926: Unknown result type (might be due to invalid IL or missing references)
			//IL_092b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0933: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResPackageInfo resPackageInfo = _003C_003E4__this;
			(bool, EKuroPatchResult, List<LocalFileInfo>) result;
			try
			{
				Awaiter<(bool, EKuroPatchResult, List<LocalFileInfo>)> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bc;
				}
				if ((uint)(num - 1) <= 1u)
				{
					goto IL_0195;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass122_0();
				_003C_003E8__1.cb = cb;
				_003C_003E8__1.verifyProgress = verifyProgress;
				if (!BaseConfigController.Instance.IsPatchRecoveryEnabled())
				{
					val = resPackageInfo.ExecutePatchLegacy(_003C_003E8__1.cb).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, EKuroPatchResult, List<LocalFileInfo>)>, _003CExecutePatch_003Ed__122>(ref val, ref this);
						return;
					}
					goto IL_00bc;
				}
				LauncherLog.Instance.Info("[PatchTask] 使用跨进程 Patch 流程", ("preDownload", (object)resPackageInfo.IsPreDownload));
				_003CshaderReadyFiles_003E5__2 = new List<string>();
				if (resPackageInfo.PatchOpParams.Count > 0)
				{
					_003CpatchObj_003E5__3 = new TsPatchApi();
					_003CmissFiles_003E5__4 = new List<LocalFileInfo>();
					_003CmergedSize_003E5__5 = 0L;
					_003CverifiedCount_003E5__6 = 0;
					_003C_003E8__1.targetCount = resPackageInfo.PatchTargetCount;
					_003C_003E7__wrap6 = resPackageInfo.PatchOpParams.GetEnumerator();
					goto IL_0195;
				}
				LauncherLog.Instance.Info("need not execute patch.", ("preDownload", (object)resPackageInfo.IsPreDownload));
				result = (true, EKuroPatchResult.HPATCH_SUCCESS, new List<LocalFileInfo>());
				goto end_IL_000e;
				IL_0195:
				try
				{
					if ((uint)(num - 1) <= 1u)
					{
						goto IL_0215;
					}
					goto IL_0e2b;
					IL_0e2b:
					while (_003C_003E7__wrap6.MoveNext())
					{
						_003Citem_003E5__8 = _003C_003E7__wrap6.Current;
						_003C_003E8__3 = new _003C_003Ec__DisplayClass122_1();
						_003C_003E8__3.CS_0024_003C_003E8__locals1 = _003C_003E8__1;
						if (_003Citem_003E5__8.PatchSuccess || _003Citem_003E5__8.DiffFile == null)
						{
							continue;
						}
						_003C_003E8__3.hpName = UBlueprintPathsLibrary.GetCleanFilename(_003Citem_003E5__8.DiffFile.FilePath);
						_003Crecord_003E5__9 = null;
						goto IL_0215;
					}
					goto end_IL_0195;
					IL_0215:
					try
					{
						if (num == 1)
						{
							goto IL_054b;
						}
						Awaiter<List<LocalFileInfo>> val2;
						if (num == 2)
						{
							val2 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0942;
						}
						if (!resPackageInfo.ReturnedPatchTasks.TryGetValue(_003C_003E8__3.hpName, out _003Crecord_003E5__9))
						{
							_003Crecord_003E5__9 = resPackageInfo.CreatePatchTaskRecord(_003C_003E8__3.hpName, _003Citem_003E5__8);
							if (!resPackageInfo.TrySavePatchRecord(_003Crecord_003E5__9, "创建任务"))
							{
								resPackageInfo.FallbackPatchToDownload(_003C_003E8__3.hpName, _003Citem_003E5__8, _003Crecord_003E5__9, _003CmissFiles_003E5__4, "保存任务记录失败");
							}
							else if (UBlueprintPathsLibrary.DirectoryExists(_003Crecord_003E5__9.StageDirectory) && !UKuroLauncherLibrary.DeleteDirectory(_003Crecord_003E5__9.StageDirectory))
							{
								resPackageInfo.FallbackPatchToDownload(_003C_003E8__3.hpName, _003Citem_003E5__8, _003Crecord_003E5__9, _003CmissFiles_003E5__4, "清理旧暂存目录失败");
							}
							else
							{
								if (UKuroLauncherLibrary.MakeDirectory(_003Crecord_003E5__9.StageDirectory))
								{
									LauncherLog instance = LauncherLog.Instance;
									_003C_003Ey__InlineArray2<(string, object)> buffer = default;
									buffer[0] = ("hp", _003C_003E8__3.hpName);
									buffer[1] = ("stage", _003Crecord_003E5__9.StageDirectory);
									instance.Info("[PatchTask] 已创建任务记录与暂存目录", buffer);
									goto IL_04a5;
								}
								resPackageInfo.FallbackPatchToDownload(_003C_003E8__3.hpName, _003Citem_003E5__8, _003Crecord_003E5__9, _003CmissFiles_003E5__4, "创建暂存目录失败");
							}
						}
						else
						{
							LauncherLog instance2 = LauncherLog.Instance;
							_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
							buffer2[0] = ("hp", _003C_003E8__3.hpName);
							buffer2[1] = ("isPatching", _003Crecord_003E5__9.IsPatching);
							buffer2[2] = ("result", _003Crecord_003E5__9.ResultCode);
							buffer2[3] = ("successCount", _003Crecord_003E5__9.SuccessFiles.Count);
							instance2.Info("[PatchTask] 使用分析阶段恢复的任务", buffer2);
							if (UBlueprintPathsLibrary.DirectoryExists(_003Crecord_003E5__9.StageDirectory) || UKuroLauncherLibrary.MakeDirectory(_003Crecord_003E5__9.StageDirectory))
							{
								goto IL_04a5;
							}
							resPackageInfo.FallbackPatchToDownload(_003C_003E8__3.hpName, _003Citem_003E5__8, _003Crecord_003E5__9, _003CmissFiles_003E5__4, "恢复暂存目录失败");
						}
						goto end_IL_0215;
						IL_0892:
						resPackageInfo.ReturnedPatchTasks[_003C_003E8__3.hpName] = _003Crecord_003E5__9;
						_003C_003E8__3.verifyOffset = _003CverifiedCount_003E5__6;
						val2 = resPackageInfo.VerifyAndPublishPatch(_003Crecord_003E5__9, _003Citem_003E5__8.AllDestFiles, (int num3, int _) =>
						{
							_003C_003E8__3.CS_0024_003C_003E8__locals1.verifyProgress?.Invoke(_003C_003E8__3.verifyOffset + num3, _003C_003E8__3.CS_0024_003C_003E8__locals1.targetCount);
						}, _003CshaderReadyFiles_003E5__2).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<LocalFileInfo>>, _003CExecutePatch_003Ed__122>(ref val2, ref this);
							return;
						}
						goto IL_0942;
						IL_04a5:
						if (_003Crecord_003E5__9.IsPatching)
						{
							_003C_003E8__2 = new _003C_003Ec__DisplayClass122_2();
							_003C_003E8__2.CS_0024_003C_003E8__locals2 = _003C_003E8__3;
							LauncherLog instance3 = LauncherLog.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
							buffer3[0] = ("hp", _003C_003E8__2.CS_0024_003C_003E8__locals2.hpName);
							buffer3[1] = ("stage", _003Crecord_003E5__9.StageDirectory);
							instance3.Warn("[PatchTask] 检测到进程中断，保留暂存目录并接着执行一次 Patch", buffer3);
							_003C_003E8__2.mergeOffset = _003CmergedSize_003E5__5;
							goto IL_054b;
						}
						LauncherLog instance4 = LauncherLog.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
						buffer4[0] = ("hp", _003C_003E8__3.hpName);
						buffer4[1] = ("result", _003Crecord_003E5__9.ResultCode);
						buffer4[2] = ("successCount", _003Crecord_003E5__9.SuccessFiles.Count);
						instance4.Info("[PatchTask] 已有 Patch 返回结果，不再执行原生 Patch，直接校验发布", buffer4);
						goto IL_0892;
						IL_0942:
						List<LocalFileInfo> result2 = val2.GetResult();
						_003CmissFiles_003E5__4.AddRange(result2);
						bool flag = true;
						if (UBlueprintPathsLibrary.FileExists(_003Citem_003E5__8.DiffFile.FilePath))
						{
							flag = UKuroLauncherLibrary.DeleteFile(_003Citem_003E5__8.DiffFile.FilePath);
						}
						if (!flag)
						{
							LauncherLog instance5 = LauncherLog.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
							buffer5[0] = ("hp", _003C_003E8__3.hpName);
							buffer5[1] = ("path", _003Citem_003E5__8.DiffFile.FilePath);
							instance5.Warn("[PatchTask] 校验发布后删除 hp 失败，保留任务记录", buffer5);
						}
						else
						{
							LauncherLog instance6 = LauncherLog.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer6 = default;
							buffer6[0] = ("hp", _003C_003E8__3.hpName);
							buffer6[1] = ("path", _003Citem_003E5__8.DiffFile.FilePath);
							instance6.Info("[PatchTask] 校验发布完成后删除 hp", buffer6);
							if (result2.Count == 0)
							{
								_003Crecord_003E5__9.Clear();
								resPackageInfo.ReturnedPatchTasks.Remove(_003C_003E8__3.hpName);
								LauncherLog.Instance.Info("[PatchTask] 全部目标已校验发布，删除任务记录", ("hp", (object)_003C_003E8__3.hpName));
							}
						}
						goto IL_0bad;
						IL_054b:
						try
						{
							Awaiter<(int, HashSet<string>)> val3;
							if (num != 1)
							{
								val3 = _003CpatchObj_003E5__3.Patch(_003Citem_003E5__8.DiffFile.FilePath, _003Citem_003E5__8.OldDir, _003Crecord_003E5__9.StageDirectory.Replace('\\', '/') + "/", (long num3) =>
								{
									SafePatchProgress(_003C_003E8__2.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.cb, _003C_003E8__2.mergeOffset + num3, _003C_003E8__2.CS_0024_003C_003E8__locals2.hpName);
								}).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, HashSet<string>)>, _003CExecutePatch_003Ed__122>(ref val3, ref this);
									return;
								}
							}
							else
							{
								val3 = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								num = (_003C_003E1__state = -1);
							}
							var (num2, hashSet) = val3.GetResult();
							_003Crecord_003E5__9.ResultCode = num2;
							_003Crecord_003E5__9.SuccessFiles = hashSet ?? new HashSet<string>();
							_003Crecord_003E5__9.IsPatching = false;
							if (resPackageInfo.TrySavePatchRecord(_003Crecord_003E5__9, "保存原生 Patch 结果"))
							{
								if (num2 != 0)
								{
									LauncherLog instance7 = LauncherLog.Instance;
									_003C_003Ey__InlineArray3<(string, object)> buffer7 = default;
									buffer7[0] = ("hp", _003C_003E8__2.CS_0024_003C_003E8__locals2.hpName);
									buffer7[1] = ("result", num2);
									buffer7[2] = ("successCount", _003Crecord_003E5__9.SuccessFiles.Count);
									instance7.Warn("[PatchTask] Patch 单次执行未成功，按成功文件校验后转普通下载", buffer7);
								}
								goto end_IL_054b;
							}
							resPackageInfo.FallbackPatchToDownload(_003C_003E8__2.CS_0024_003C_003E8__locals2.hpName, _003Citem_003E5__8, _003Crecord_003E5__9, _003CmissFiles_003E5__4, "保存原生 Patch 结果失败");
							goto end_IL_0215;
							end_IL_054b:;
						}
						catch (Exception item)
						{
							_003Crecord_003E5__9.ResultCode = -1;
							_003Crecord_003E5__9.SuccessFiles.Clear();
							_003Crecord_003E5__9.IsPatching = false;
							if (resPackageInfo.TrySavePatchRecord(_003Crecord_003E5__9, "保存原生 Patch 异常"))
							{
								LauncherLog instance8 = LauncherLog.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer8 = default;
								buffer8[0] = ("hp", _003C_003E8__2.CS_0024_003C_003E8__locals2.hpName);
								buffer8[1] = ("nativeException", item);
								instance8.Error("[PatchTask] 原生 Patch 异常，视为本次失败并转普通下载，不重试", buffer8);
								goto end_IL_0722;
							}
							resPackageInfo.FallbackPatchToDownload(_003C_003E8__2.CS_0024_003C_003E8__locals2.hpName, _003Citem_003E5__8, _003Crecord_003E5__9, _003CmissFiles_003E5__4, "保存原生 Patch 异常失败");
							goto end_IL_0215;
							end_IL_0722:;
						}
						_003C_003E8__2 = null;
						goto IL_0892;
						end_IL_0215:;
					}
					catch (Exception item2)
					{
						LauncherLog instance9 = LauncherLog.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer9 = default;
						buffer9[0] = ("hp", _003C_003E8__3.hpName);
						buffer9[1] = ("record", _003Crecord_003E5__9);
						buffer9[2] = ("exception", item2);
						instance9.Error("[PatchTask] Patch 任务处理异常，保留恢复依据并中止本次热更", buffer9);
						result = (false, EKuroPatchResult.HPATCH_HPATCH_ERROR, new List<LocalFileInfo>());
						goto end_IL_000e;
					}
					finally
					{
						if (num < 0)
						{
							_003CverifiedCount_003E5__6 += _003Citem_003E5__8.AllDestFiles.Count;
							_003CmergedSize_003E5__5 += _003Citem_003E5__8.NewRefSize;
							SafePatchProgress(_003C_003E8__3.CS_0024_003C_003E8__locals1.cb, _003CmergedSize_003E5__5, _003C_003E8__3.hpName);
						}
					}
					goto IL_0e2b;
					IL_0bad:
					_003Citem_003E5__8.PatchSuccess = true;
					if (!resPackageInfo.IsPreDownload && _003Citem_003E5__8.OldDelete.Count > 0)
					{
						Dictionary<string, LocalFileInfo>.Enumerator enumerator = _003Citem_003E5__8.OldDelete.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								KeyValuePair<string, LocalFileInfo> current = enumerator.Current;
								resPackageInfo.ToDelOldFile(current.Key, current.Value.FilePath);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						resPackageInfo.PostAnalyzeClear();
					}
					if (resPackageInfo.VersionInfo is ShaderVersionInfo && _003Citem_003E5__8.OldModify.Count > 0)
					{
						LauncherLog instance10 = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer10 = default;
						buffer10[0] = ("hp", _003C_003E8__3.hpName);
						buffer10[1] = ("count", _003Citem_003E5__8.OldModify.Count);
						instance10.Info("[PatchTask] 保留 Shader 旧输入，随旧版本目录清理", buffer10);
					}
					List<LocalFileInfo>.Enumerator enumerator2 = _003Citem_003E5__8.OldModify.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							LocalFileInfo current2 = enumerator2.Current;
							if (resPackageInfo.VersionInfo is ShaderVersionInfo || current2.IsRestartRequiredAfterHotPatchChunk || !UBlueprintPathsLibrary.FileExists(current2.FilePath))
							{
								continue;
							}
							try
							{
								if (!UKuroLauncherLibrary.DeleteFile(current2.FilePath))
								{
									LauncherLog instance11 = LauncherLog.Instance;
									_003C_003Ey__InlineArray2<(string, object)> buffer11 = default;
									buffer11[0] = ("hp", _003C_003E8__3.hpName);
									buffer11[1] = ("path", current2.FilePath);
									instance11.Warn("[PatchTask] 释放旧输入文件失败，保留文件待后续清理", buffer11);
								}
							}
							catch (Exception item3)
							{
								LauncherLog instance12 = LauncherLog.Instance;
								_003C_003Ey__InlineArray3<(string, object)> buffer12 = default;
								buffer12[0] = ("hp", _003C_003E8__3.hpName);
								buffer12[1] = ("path", current2.FilePath);
								buffer12[2] = ("exception", item3);
								instance12.Warn("[PatchTask] 释放旧输入文件异常，保留文件待后续清理", buffer12);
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
					_003C_003E8__3 = null;
					_003Crecord_003E5__9 = null;
					_003Citem_003E5__8 = null;
					goto IL_0e2b;
					end_IL_0195:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap6/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap6 = default;
				if (_003CshaderReadyFiles_003E5__2.Count > 0)
				{
					resPackageInfo.ReportShaderPatchFilesReady(_003CshaderReadyFiles_003E5__2);
				}
				result = (true, EKuroPatchResult.HPATCH_SUCCESS, _003CmissFiles_003E5__4);
				goto end_IL_000e;
				IL_00bc:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CshaderReadyFiles_003E5__2 = null;
				_003CpatchObj_003E5__3 = null;
				_003CmissFiles_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CshaderReadyFiles_003E5__2 = null;
			_003CpatchObj_003E5__3 = null;
			_003CmissFiles_003E5__4 = null;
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
	private struct _003CExecutePatchLegacy_003Ed__123 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool, EKuroPatchResult, List<LocalFileInfo>)> _003C_003Et__builder;

		public ResPackageInfo _003C_003E4__this;

		public Action<long> cb;

		private bool _003CbEarlyCompile_003E5__2;

		private List<string> _003CshaderReadyFiles_003E5__3;

		private TsPatchApi _003CpatchObj_003E5__4;

		private Dictionary<string, LocalFileInfo> _003CtmpMap_003E5__5;

		private List<LocalFileInfo> _003CmissFiles_003E5__6;

		private List<PatchParams>.Enumerator _003C_003E7__wrap6;

		private PatchParams _003Citem_003E5__8;

		private Awaiter<(int, HashSet<string>)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResPackageInfo resPackageInfo = _003C_003E4__this;
			(bool, EKuroPatchResult, List<LocalFileInfo>) result;
			try
			{
				if (num == 0)
				{
					goto IL_00e0;
				}
				LauncherLog.Instance.Info("try to execute old patch func.", ("preDownload", (object)resPackageInfo.IsPreDownload));
				if (resPackageInfo.PatchOpParams.Count > 0)
				{
					_003CbEarlyCompile_003E5__2 = UKuroShaderReadinessLibrary.IsEnabled();
					_003CshaderReadyFiles_003E5__3 = new List<string>();
					_003CpatchObj_003E5__4 = new TsPatchApi();
					_003CtmpMap_003E5__5 = new Dictionary<string, LocalFileInfo>();
					_003CmissFiles_003E5__6 = new List<LocalFileInfo>();
					int num2 = 0;
					HashSet<string> hashSet = new HashSet<string>();
					_003C_003E7__wrap6 = resPackageInfo.PatchOpParams.GetEnumerator();
					goto IL_00e0;
				}
				LauncherLog.Instance.Info("need not execute patch.", ("preDownload", (object)resPackageInfo.IsPreDownload));
				result = (true, EKuroPatchResult.HPATCH_SUCCESS, new List<LocalFileInfo>());
				goto end_IL_000e;
				IL_00e0:
				try
				{
					if (num != 0)
					{
						goto IL_04be;
					}
					Awaiter<(int, HashSet<string>)> val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a8;
					IL_04b7:
					_003Citem_003E5__8 = null;
					goto IL_04be;
					IL_04be:
					if (_003C_003E7__wrap6.MoveNext())
					{
						_003Citem_003E5__8 = _003C_003E7__wrap6.Current;
						if (!_003Citem_003E5__8.PatchSuccess && _003Citem_003E5__8.DiffFile != null)
						{
							val = _003CpatchObj_003E5__4.Patch(_003Citem_003E5__8.DiffFile.FilePath, _003Citem_003E5__8.OldDir, _003Citem_003E5__8.NewDir, cb).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, HashSet<string>)>, _003CExecutePatchLegacy_003Ed__123>(ref val, ref this);
								return;
							}
							goto IL_01a8;
						}
						goto IL_04b7;
					}
					goto end_IL_00e0;
					IL_01a8:
					var (num2, hashSet) = val.GetResult();
					if (num2 != 0)
					{
						LauncherLog.Instance.Error("patch res 出错", ("ret", (object)num2));
					}
					Dictionary<string, LocalFileInfo>.Enumerator enumerator;
					if (!resPackageInfo.IsPreDownload && _003Citem_003E5__8.OldDelete.Count > 0)
					{
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("diffFile", _003Citem_003E5__8.DiffFile.FilePath);
						buffer[1] = ("deleteCount", _003Citem_003E5__8.OldDelete.Count);
						buffer[2] = ("ret", num2);
						instance.Info("patch item finished, cleanup del files.", buffer);
						enumerator = _003Citem_003E5__8.OldDelete.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								KeyValuePair<string, LocalFileInfo> current = enumerator.Current;
								resPackageInfo.ToDelOldFile(current.Key, current.Value.FilePath);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						resPackageInfo.PostAnalyzeClear();
					}
					if (resPackageInfo.VersionInfo is ShaderVersionInfo && _003Citem_003E5__8.OldModify.Count > 0)
					{
						LauncherLog.Instance.Info("[PatchTask] 保留 Shader 旧输入，随旧版本目录清理", ("count", (object)_003Citem_003E5__8.OldModify.Count));
					}
					List<LocalFileInfo>.Enumerator enumerator2 = _003Citem_003E5__8.OldModify.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							LocalFileInfo current2 = enumerator2.Current;
							if (!(resPackageInfo.VersionInfo is ShaderVersionInfo) && !current2.IsRestartRequiredAfterHotPatchChunk && UBlueprintPathsLibrary.FileExists(current2.FilePath))
							{
								UKuroLauncherLibrary.DeleteFile(current2.FilePath);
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
					UKuroLauncherLibrary.DeleteFile(_003Citem_003E5__8.DiffFile.FilePath);
					_003Citem_003E5__8.PatchSuccess = true;
					HashSet<string>.Enumerator enumerator3 = hashSet.GetEnumerator();
					try
					{
						while (enumerator3.MoveNext())
						{
							string current3 = enumerator3.Current;
							if (_003Citem_003E5__8.AllDestFiles.TryGetValue(current3, out LocalFileInfo value))
							{
								_003Citem_003E5__8.AllDestFiles.Remove(current3);
								if (_003CbEarlyCompile_003E5__2 && value != null && IsShaderReadinessFile(value.FilePath))
								{
									_003CshaderReadyFiles_003E5__3.Add(value.FilePath);
								}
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
					enumerator = _003Citem_003E5__8.AllDestFiles.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, LocalFileInfo> current4 = enumerator.Current;
							string key = current4.Key;
							LocalFileInfo value2 = current4.Value;
							_003CtmpMap_003E5__5[key] = value2;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					goto IL_04b7;
					end_IL_00e0:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap6/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap6 = default;
				Dictionary<string, LocalFileInfo>.ValueCollection.Enumerator enumerator4 = _003CtmpMap_003E5__5.Values.GetEnumerator();
				try
				{
					while (enumerator4.MoveNext())
					{
						LocalFileInfo current5 = enumerator4.Current;
						_003CmissFiles_003E5__6.Add(current5);
						if (UBlueprintPathsLibrary.FileExists(current5.FilePath))
						{
							UKuroLauncherLibrary.DeleteFile(current5.FilePath);
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (_003CshaderReadyFiles_003E5__3.Count > 0)
				{
					resPackageInfo.ReportShaderPatchFilesReady(_003CshaderReadyFiles_003E5__3);
				}
				result = (true, EKuroPatchResult.HPATCH_SUCCESS, _003CmissFiles_003E5__6);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CshaderReadyFiles_003E5__3 = null;
				_003CpatchObj_003E5__4 = null;
				_003CtmpMap_003E5__5 = null;
				_003CmissFiles_003E5__6 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CshaderReadyFiles_003E5__3 = null;
			_003CpatchObj_003E5__4 = null;
			_003CtmpMap_003E5__5 = null;
			_003CmissFiles_003E5__6 = null;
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
	private struct _003CVerifyAndPublishPatch_003Ed__114 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<LocalFileInfo>> _003C_003Et__builder;

		public PatchTaskRecord record;

		public Dictionary<string, LocalFileInfo> targets;

		public List<string> readyFiles;

		public Action<int, int> progress;

		private List<LocalFileInfo> _003Cmissing_003E5__2;

		private Stopwatch _003Ctimer_003E5__3;

		private int _003Ccompleted_003E5__4;

		private Dictionary<string, LocalFileInfo>.Enumerator _003C_003E7__wrap4;

		private KeyValuePair<string, LocalFileInfo> _003Cpair_003E5__6;

		private LocalFileInfo _003Cfile_003E5__7;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0713: Unknown result type (might be due to invalid IL or missing references)
			//IL_0715: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_072e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0733: Unknown result type (might be due to invalid IL or missing references)
			//IL_073b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			List<LocalFileInfo> result;
			try
			{
				if ((uint)num > 1u)
				{
					_003Cmissing_003E5__2 = new List<LocalFileInfo>();
					_003Ctimer_003E5__3 = Stopwatch.StartNew();
					_003Ccompleted_003E5__4 = 0;
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("hp", record.HpName);
					buffer[1] = ("targetCount", targets.Count);
					instance.Info("[PatchVerify] 开始校验发布", buffer);
					_003C_003E7__wrap4 = targets.GetEnumerator();
				}
				try
				{
					Awaiter val;
					if (num != 0)
					{
						if (num != 1)
						{
							goto IL_0764;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_074a;
					}
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0130;
					IL_074a:
					val.GetResult();
					_003Cfile_003E5__7 = null;
					_003Cpair_003E5__6 = default;
					goto IL_0764;
					IL_0764:
					YieldAwaitable val2;
					if (_003C_003E7__wrap4.MoveNext())
					{
						_003Cpair_003E5__6 = _003C_003E7__wrap4.Current;
						_003Cfile_003E5__7 = _003Cpair_003E5__6.Value;
						val2 = UniTask.Yield();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CVerifyAndPublishPatch_003Ed__114>(ref val, ref this);
							return;
						}
						goto IL_0130;
					}
					goto end_IL_00a5;
					IL_0130:
					val.GetResult();
					try
					{
						if (!record.SuccessFiles.Contains(_003Cpair_003E5__6.Key))
						{
							LauncherLog instance2 = LauncherLog.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
							buffer2[0] = ("hp", record.HpName);
							buffer2[1] = ("file", _003Cpair_003E5__6.Key);
							instance2.Info("[PatchVerify] 文件不在 Patch 成功集合中，转普通下载", buffer2);
							_003Cmissing_003E5__2.Add(_003Cfile_003E5__7);
							goto IL_0764;
						}
						string hash = _003Cfile_003E5__7.GetHash();
						if (hash.Length != 40)
						{
							LauncherLog instance3 = LauncherLog.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
							buffer3[0] = ("hp", record.HpName);
							buffer3[1] = ("file", _003Cpair_003E5__6.Key);
							buffer3[2] = ("hash", hash);
							instance3.Warn("[PatchVerify] 目标缺少合法 SHA1，转普通下载", buffer3);
							_003Cmissing_003E5__2.Add(_003Cfile_003E5__7);
						}
						else if (UKuroLauncherLibrary.GetFileSize(_003Cfile_003E5__7.FilePath) != _003Cfile_003E5__7.ExpectSize || !UKuroLauncherLibrary.CheckFileSha1(_003Cfile_003E5__7.FilePath, hash))
						{
							string stageFile = record.GetStageFile(_003Cpair_003E5__6.Key);
							bool flag = UBlueprintPathsLibrary.FileExists(stageFile) && UKuroLauncherLibrary.GetFileSize(stageFile) == _003Cfile_003E5__7.ExpectSize && UKuroLauncherLibrary.CheckFileSha1(stageFile, hash);
							if (flag)
							{
								if (UBlueprintPathsLibrary.FileExists(_003Cfile_003E5__7.FilePath) && !UKuroLauncherLibrary.DeleteFile(_003Cfile_003E5__7.FilePath))
								{
									LauncherLog instance4 = LauncherLog.Instance;
									_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
									buffer4[0] = ("hp", record.HpName);
									buffer4[1] = ("file", _003Cpair_003E5__6.Key);
									buffer4[2] = ("path", _003Cfile_003E5__7.FilePath);
									instance4.Warn("[PatchVerify] 发布前删除无效正式文件失败，转普通下载", buffer4);
									_003Cmissing_003E5__2.Add(_003Cfile_003E5__7);
									goto IL_0764;
								}
								if (!UKuroLauncherLibrary.MoveFile(_003Cfile_003E5__7.FilePath, stageFile))
								{
									LauncherLog instance5 = LauncherLog.Instance;
									_003C_003Ey__InlineArray3<(string, object)> buffer5 = default;
									buffer5[0] = ("hp", record.HpName);
									buffer5[1] = ("file", _003Cpair_003E5__6.Key);
									buffer5[2] = ("path", _003Cfile_003E5__7.FilePath);
									instance5.Warn("[PatchVerify] 发布 Patch 产物失败，转普通下载", buffer5);
									_003Cmissing_003E5__2.Add(_003Cfile_003E5__7);
								}
								else if (IsShaderReadinessFile(_003Cfile_003E5__7.FilePath))
								{
									readyFiles?.Add(_003Cfile_003E5__7.FilePath);
								}
							}
							else
							{
								if (UBlueprintPathsLibrary.FileExists(_003Cfile_003E5__7.FilePath) && !UKuroLauncherLibrary.DeleteFile(_003Cfile_003E5__7.FilePath))
								{
									LauncherLog instance6 = LauncherLog.Instance;
									_003C_003Ey__InlineArray3<(string, object)> buffer6 = default;
									buffer6[0] = ("hp", record.HpName);
									buffer6[1] = ("file", _003Cpair_003E5__6.Key);
									buffer6[2] = ("path", _003Cfile_003E5__7.FilePath);
									instance6.Warn("[PatchVerify] 删除损坏 Patch 产物失败，转普通下载", buffer6);
								}
								_003Cmissing_003E5__2.Add(_003Cfile_003E5__7);
							}
							LauncherLog instance7 = LauncherLog.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer7 = default;
							buffer7[0] = ("hp", record.HpName);
							buffer7[1] = ("file", _003Cpair_003E5__6.Key);
							buffer7[2] = ("published", flag);
							instance7.Info("[PatchVerify] 目标处理完成", buffer7);
						}
						else if (IsShaderReadinessFile(_003Cfile_003E5__7.FilePath))
						{
							readyFiles?.Add(_003Cfile_003E5__7.FilePath);
						}
					}
					catch (Exception item)
					{
						LauncherLog instance8 = LauncherLog.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer8 = default;
						buffer8[0] = ("hp", record.HpName);
						buffer8[1] = ("file", _003Cpair_003E5__6.Key);
						buffer8[2] = ("exception", item);
						instance8.Error("[PatchVerify] 校验发布目标异常，转普通下载", buffer8);
						_003Cmissing_003E5__2.Add(_003Cfile_003E5__7);
					}
					finally
					{
						if (num < 0)
						{
							SafeVerifyProgress(progress, ++_003Ccompleted_003E5__4, targets.Count, record.HpName);
						}
					}
					val2 = UniTask.Yield();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CVerifyAndPublishPatch_003Ed__114>(ref val, ref this);
						return;
					}
					goto IL_074a;
					end_IL_00a5:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap4/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap4 = default;
				LauncherLog instance9 = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer9 = default;
				buffer9[0] = ("hp", record.HpName);
				buffer9[1] = ("missing", _003Cmissing_003E5__2.Count);
				buffer9[2] = ("elapsedMs", _003Ctimer_003E5__3.ElapsedMilliseconds);
				instance9.Info("[PatchVerify] 校验发布完成", buffer9);
				result = _003Cmissing_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmissing_003E5__2 = null;
				_003Ctimer_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmissing_003E5__2 = null;
			_003Ctimer_003E5__3 = null;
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

	private static AppPathMisc PathMisc;

	private static ResPackageInfo Launcher;

	private static ResPackageInfo Resource;

	private static ResPackageInfo? Shader;

	[StaticVariableRuleIgnore]
	private static bool HasCheckedShaderDirectoryCleanup;

	private static Dictionary<string, ResPackageInfo> Languages;

	private static Dictionary<string, ResPackageInfo> OptionalDownLoad;

	private static ResPackageInfo? AggregatedManifest;

	private static Dictionary<string, ResPackageInfo> RoleVoices;

	private static List<ResPackageInfo> TierPacks;

	private string LatestVersion = "";

	private string ManifestRoute = "";

	private string ManifestSavePath = "";

	private PatchManifestJson Manifest;

	private PatchManifestJson RevertManifest;

	private bool NeedReboot;

	public bool HadDeletion;

	private readonly bool HotFixOrRepair;

	private readonly List<LocalFileInfo> DownloadList = new List<LocalFileInfo>();

	private readonly Dictionary<string, PakFilePair> LatestPakPairs = new Dictionary<string, PakFilePair>();

	private readonly Dictionary<string, PakFilePair> OldPakPairs = new Dictionary<string, PakFilePair>();

	private readonly List<PatchParams> PatchOpParams = new List<PatchParams>();

	private readonly List<MoveParams> MoveOpParams = new List<MoveParams>();

	private bool HasPreAnalyzeClear;

	public readonly PackageSpaceModel SpaceModel = new PackageSpaceModel();

	private readonly Dictionary<ETier, ResPackageInfo> TierPackageInfos = new Dictionary<ETier, ResPackageInfo>();

	private readonly Dictionary<string, string> SameFileSources = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private static Regex? ShaderPakName;

	private readonly string ResUri;

	private readonly ResVersionInfo VersionInfo;

	private readonly bool IsPreDownload;

	private readonly Dictionary<string, PatchTaskRecord> ReturnedPatchTasks = new Dictionary<string, PatchTaskRecord>();

	private readonly Dictionary<string, PatchTaskRecord> PatchTaskRecordSnapshot = new Dictionary<string, PatchTaskRecord>(StringComparer.Ordinal);

	private readonly HashSet<string> PatchTaskRecordReadFailures = new HashSet<string>(StringComparer.Ordinal);

	private readonly HashSet<string> AnalyzedPatchTaskHpNames = new HashSet<string>(StringComparer.Ordinal);

	private readonly Dictionary<string, long> ReusablePatchStageSizeCache = new Dictionary<string, long>(StringComparer.Ordinal);

	private bool PatchTaskRecordSnapshotAvailable = true;

	public static ResPackageInfo LauncherInfo => Launcher;

	public static ResPackageInfo ResourceInfo => Resource;

	public static ResPackageInfo? ShaderInfo => Shader;

	public static Dictionary<string, ResPackageInfo> OptionalDownLoadInfo => OptionalDownLoad;

	public static ResPackageInfo? AggregatedManifestInfo => AggregatedManifest;

	public static Dictionary<string, ResPackageInfo> RoleVoiceInfos => RoleVoices;

	public int PatchTargetCount
	{
		get
		{
			int num = 0;
			foreach (PatchParams patchOpParam in PatchOpParams)
			{
				num += patchOpParam.AllDestFiles.Count;
			}
			return num;
		}
	}

	public ResVersionInfo ResourceVersionInfo => VersionInfo;

	static ResPackageInfo()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		PathMisc = null;
		Launcher = null;
		Resource = null;
		Shader = null;
		Languages = new Dictionary<string, ResPackageInfo>();
		OptionalDownLoad = new Dictionary<string, ResPackageInfo>();
		AggregatedManifest = null;
		RoleVoices = new Dictionary<string, ResPackageInfo>();
		TierPacks = new List<ResPackageInfo>();
		ShaderPakName = new Regex("^pakchunk(0|1|19)(?=[-_.]).*\\.pak$", RegexOptions.IgnoreCase);
	}

	public static void ResetStaticDefaultValue()
	{
		Languages = null;
		PathMisc = null;
		Launcher = null;
		Resource = null;
		Shader = null;
		OptionalDownLoad = null;
		AggregatedManifest = null;
		RoleVoices = null;
		TierPacks = null;
		ShaderPakName = null;
	}

	public static void Init(AppPathMisc pathMisc)
	{
		LauncherLog.Instance.Info("init all res versions.", default(ReadOnlySpan<(string, object)>));
		PathMisc = pathMisc;
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		if (!RemoteInfo.Instance.NewConfig.ResVersions.TryGetValue("launcher", out VersionItem value))
		{
			throw new Exception("远程版本配置中，没有launcher的信息");
		}
		string resUri = BaseConfigController.Instance.GetResUri();
		Launcher = new ResPackageInfo(resUri, new LauncherVersionInfo(appVersion, value.Version, value.IndexSha1));
		if (!RemoteInfo.Instance.NewConfig.ResVersions.TryGetValue("resource", out VersionItem value2))
		{
			throw new Exception("远程版本配置中，没有resource的信息");
		}
		Resource = new ResPackageInfo(resUri, new ResourceVersionInfo(appVersion, value2.Version, value2.IndexSha1));
		Shader = null;
		if (RemoteInfo.Instance.NewConfig.ResVersions.TryGetValue("shader", out VersionItem value3))
		{
			if (value3 == null || !CSharpScript.Launcher.BaseConfig.VersionInfo.TryParse(value3.Version).Item1 || value3.IndexSha1 == null || !value3.IndexSha1.TryGetValue(value3.Version, out string value4) || string.IsNullOrWhiteSpace(value4))
			{
				throw new Exception("远程版本配置中，shader 缺少有效 Version 或对应的 IndexSha1 哈希");
			}
			Shader = new ResPackageInfo(resUri, new ShaderVersionInfo(appVersion, value3.Version, value3.IndexSha1));
		}
		foreach (LaunchLangDefine allLanguageDefine in LauncherLanguageLib.Instance.GetAllLanguageDefines())
		{
			if (!Languages.ContainsKey(allLanguageDefine.AudioCode))
			{
				if (!RemoteInfo.Instance.NewConfig.ResVersions.TryGetValue(allLanguageDefine.AudioCode, out VersionItem value5))
				{
					throw new Exception("远程版本配置中，没有多语言" + allLanguageDefine.AudioCode + "的信息");
				}
				ResPackageInfo value6 = new ResPackageInfo(resUri, new LanguageVersionInfo(appVersion, value5.Version, value5.IndexSha1, allLanguageDefine.AudioCode));
				Languages[allLanguageDefine.AudioCode] = value6;
			}
		}
		foreach (KeyValuePair<string, VersionItem> resVersion in RemoteInfo.Instance.NewConfig.ResVersions)
		{
			if (resVersion.Key.StartsWith("Option_"))
			{
				string text = resVersion.Key.Replace("Option_", "");
				ResPackageInfo value7 = new ResPackageInfo(resUri, new OptionalDownloadVersionInfo(appVersion, resVersion.Value.Version, resVersion.Value.IndexSha1, text));
				OptionalDownLoad[text] = value7;
			}
		}
		AggregatedManifest = null;
		if (RemoteInfo.Instance.NewConfig.ResVersions.TryGetValue("ManifestAggregated", out VersionItem value8))
		{
			AggregatedManifest = new ResPackageInfo(resUri, new AggregatedManifestVersionInfo(appVersion, value8.Version, value8.IndexSha1));
		}
		TierPacks.Clear();
		foreach (KeyValuePair<ETier, RemoteVersionConfig> item in RemoteInfo.Instance.NewTierConfig)
		{
			ETier key = item.Key;
			List<ResPackageInfo> list = BuildTierPacks(item.Value, LauncherDeviceTierLib.TierToLabel(key));
			if (key != RemoteInfo.Instance.ActiveTier)
			{
				continue;
			}
			foreach (ResPackageInfo item2 in list)
			{
				TierPacks.Add(item2);
			}
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("tier", LauncherDeviceTierLib.TierToLabel(key));
			buffer[1] = ("count", list.Count);
			instance.Info("已构建分级档位包", buffer);
		}
	}

	public static List<ResPackageInfo> BuildTierPacks(RemoteVersionConfig tierConfig, string tierLabel)
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		string resUri = BaseConfigController.Instance.GetResUri();
		ETier tier = LauncherDeviceTierLib.LabelToTier(tierLabel);
		if (tierConfig.ResVersions.TryGetValue("resource", out VersionItem value))
		{
			ResPackageInfo resPackageInfo = new ResPackageInfo(resUri, new TierResourceVersionInfo(appVersion, value.Version, value.IndexSha1, tierLabel));
			list.Add(resPackageInfo);
			Resource?.SetTierPackageInfo(tier, resPackageInfo);
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (LaunchLangDefine allLanguageDefine in LauncherLanguageLib.Instance.GetAllLanguageDefines())
		{
			if (!hashSet.Contains(allLanguageDefine.AudioCode) && tierConfig.ResVersions.TryGetValue(allLanguageDefine.AudioCode, out VersionItem value2))
			{
				hashSet.Add(allLanguageDefine.AudioCode);
				ResPackageInfo resPackageInfo2 = new ResPackageInfo(resUri, new TierLanguageVersionInfo(appVersion, value2.Version, value2.IndexSha1, allLanguageDefine.AudioCode, tierLabel));
				list.Add(resPackageInfo2);
				if (Languages.TryGetValue(allLanguageDefine.AudioCode, out ResPackageInfo value3))
				{
					value3?.SetTierPackageInfo(tier, resPackageInfo2);
				}
			}
		}
		foreach (KeyValuePair<string, VersionItem> resVersion in tierConfig.ResVersions)
		{
			string key = resVersion.Key;
			VersionItem value4 = resVersion.Value;
			if (key.StartsWith("Option_"))
			{
				string text = key.Replace("Option_", "");
				ResPackageInfo resPackageInfo3 = new ResPackageInfo(resUri, new TierOptionalDownloadVersionInfo(appVersion, value4.Version, value4.IndexSha1, text, tierLabel));
				list.Add(resPackageInfo3);
				if (OptionalDownLoad.TryGetValue(text, out ResPackageInfo value5))
				{
					value5?.SetTierPackageInfo(tier, resPackageInfo3);
				}
			}
		}
		return list;
	}

	public static List<ResPackageInfo> GetAllTierInfos()
	{
		return TierPacks;
	}

	public static List<ResPackageInfo> GetAllTierableBaseInfos()
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		list.Add(Resource);
		foreach (ResPackageInfo value in Languages.Values)
		{
			list.Add(value);
		}
		foreach (ResPackageInfo value2 in OptionalDownLoad.Values)
		{
			list.Add(value2);
		}
		return list;
	}

	public static List<ResPackageInfo> EnumerateWithTierChild(IReadOnlyList<ResPackageInfo> packs, ETier tier)
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		HashSet<ResPackageInfo> hashSet = new HashSet<ResPackageInfo>();
		foreach (ResPackageInfo pack in packs)
		{
			if (!hashSet.Contains(pack))
			{
				hashSet.Add(pack);
				list.Add(pack);
			}
			ResPackageInfo tierPackageInfo = pack.GetTierPackageInfo(tier);
			if (tierPackageInfo != null && !hashSet.Contains(tierPackageInfo))
			{
				hashSet.Add(tierPackageInfo);
				list.Add(tierPackageInfo);
			}
		}
		return list;
	}

	public static List<ResPackageInfo> GetAllRoleVoiceInfos()
	{
		return new List<ResPackageInfo>(RoleVoices.Values);
	}

	public static ResPackageInfo? GetRoleVoiceInfo(string packKey)
	{
		RoleVoices.TryGetValue(packKey, out ResPackageInfo value);
		return value;
	}

	public static void BuildAggregatedItems(string combinedText, string? revertCombinedText = null)
	{
		if (AggregatedManifest != null)
		{
			Dictionary<string, PatchManifestJson>? entries = LauncherJson.Parse<Dictionary<string, PatchManifestJson>>(combinedText);
			Dictionary<string, PatchManifestJson> revertEntries = ((revertCombinedText != null) ? LauncherJson.Parse<Dictionary<string, PatchManifestJson>>(revertCombinedText) : null);
			BuildRoleVoiceItems(entries, revertEntries);
		}
	}

	private static void BuildRoleVoiceItems(Dictionary<string, PatchManifestJson> entries, Dictionary<string, PatchManifestJson>? revertEntries = null)
	{
		RoleVoices.Clear();
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		string resUri = BaseConfigController.Instance.GetResUri();
		string latestVersion = AggregatedManifest.ResourceVersionInfo.LatestVersion;
		string manifestHash = AggregatedManifest.ResourceVersionInfo.ManifestHash;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!string.IsNullOrEmpty(manifestHash))
		{
			dictionary[latestVersion] = manifestHash;
		}
		foreach (string key in entries.Keys)
		{
			if (key.StartsWith("role_lang_"))
			{
				ResPackageInfo resPackageInfo = new ResPackageInfo(resUri, new RoleVoiceItemVersionInfo(appVersion, latestVersion, dictionary, key));
				PatchManifestJson value = null;
				if (revertEntries != null && !revertEntries.TryGetValue(key, out value))
				{
					value = new PatchManifestJson();
					value.DiffPatch = new PatchManifest();
				}
				resPackageInfo.SetManifest(entries[key], value);
				resPackageInfo.CollectAllFiles();
				RoleVoices[key] = resPackageInfo;
			}
		}
		LauncherLog.Instance.Info("BuildRoleVoiceItems done.", ("count", (object)RoleVoices.Count));
	}

	public void SetPathMisc(AppPathMisc pathMisc)
	{
		if (PathMisc == null)
		{
			PathMisc = pathMisc;
		}
	}

	public static ResPackageInfo GetLanguageInfo(string lang)
	{
		Languages.TryGetValue(lang, out ResPackageInfo value);
		return value;
	}

	public static List<ResPackageInfo> GetLanguageInfos(string[] langArr)
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		foreach (string key in langArr)
		{
			if (Languages.TryGetValue(key, out ResPackageInfo value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public static List<ResPackageInfo> GetAllLanguageInfos()
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		foreach (ResPackageInfo value in Languages.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public static List<ResPackageInfo> GetAllOptionalDownLoadInfo()
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		foreach (ResPackageInfo value in OptionalDownLoad.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public static string GetResSaveDir()
	{
		return PathMisc.GetPatchSaveDir();
	}

	public static (long, long) GetTotalAndFreeSpace(string dirPath)
	{
		return PathMisc.GetTotalAndFreeSpace(dirPath);
	}

	public ResPackageInfo(string ResUri, ResVersionInfo VersionInfo, bool IsPreDownload = false)
	{
		this.VersionInfo = VersionInfo;
		this.ResUri = ResUri;
		this.IsPreDownload = IsPreDownload;
		this.VersionInfo.Init();
		LatestVersion = this.VersionInfo.LatestVersion;
		HotFixOrRepair = LatestVersion != this.VersionInfo.RecordVersion;
	}

	public bool NeedProcessUpdate(bool bForceUpdate)
	{
		if (bForceUpdate)
		{
			return VersionInfo.HasContentOnRemote();
		}
		if (VersionInfo.HasContentOnRemote())
		{
			return !VersionInfo.SkipUpdate();
		}
		return false;
	}

	public bool MustRevertVersion()
	{
		return VersionInfo.NeedRevertVersion;
	}

	public bool NeedRebootModuleOrApp()
	{
		return NeedReboot;
	}

	public void SetBasePatchOperate(PatchParams patchOp)
	{
		PatchOpParams.Add(patchOp);
	}

	public bool IsHotFixOrNot()
	{
		return HotFixOrRepair;
	}

	public string GetRemoteManifestRoute()
	{
		if (LatestVersion != VersionInfo.LatestVersion)
		{
			ResetCache();
		}
		if (!string.IsNullOrWhiteSpace(ManifestRoute))
		{
			return ManifestRoute;
		}
		ManifestRoute = PathMisc.GetManifestRoute(ResUri, VersionInfo.LatestVersion, VersionInfo.GetManifestFileName());
		return ManifestRoute;
	}

	public void SetRemoteManifestRoute(string route)
	{
		ManifestRoute = route;
	}

	public string GetRemoteRevertManifestRoute()
	{
		return PathMisc.GetManifestRoute(ResUri, VersionInfo.RecordVersion, VersionInfo.GetManifestFileName());
	}

	public string GetManifestSavePath()
	{
		if (LatestVersion != VersionInfo.LatestVersion)
		{
			ResetCache();
		}
		if (!string.IsNullOrWhiteSpace(ManifestSavePath))
		{
			return ManifestSavePath;
		}
		ManifestSavePath = PathMisc.GetManifestPath(VersionInfo.GetPackageVersion(), VersionInfo.LatestVersion, VersionInfo.GetManifestFileName());
		return ManifestSavePath;
	}

	public void SetManifestSavePath(string manifestPath)
	{
		ManifestSavePath = manifestPath;
	}

	public string GetRevertManifestPath()
	{
		return PathMisc.GetManifestPath(VersionInfo.GetPackageVersion(), VersionInfo.RecordVersion, VersionInfo.GetManifestFileName());
	}

	public string GetManifestHash()
	{
		return VersionInfo.ManifestHash;
	}

	public string GetRevertManifestHash()
	{
		return VersionInfo.RevertManifestHash;
	}

	public bool IsAggregatedManifest()
	{
		return VersionInfo is AggregatedManifestVersionInfo;
	}

	public void SetManifest(PatchManifestJson patchManifest, PatchManifestJson revertManifest)
	{
		Manifest = patchManifest;
		RevertManifest = revertManifest;
	}

	public void SetTierPackageInfo(ETier tier, ResPackageInfo info)
	{
		TierPackageInfos[tier] = info;
	}

	public ResPackageInfo? GetTierPackageInfo(ETier tier)
	{
		if (tier == ETier.None)
		{
			return null;
		}
		TierPackageInfos.TryGetValue(tier, out ResPackageInfo value);
		return value;
	}

	public bool HasTierPackageInfo(ETier tier)
	{
		if (tier != ETier.None)
		{
			return TierPackageInfos.ContainsKey(tier);
		}
		return false;
	}

	public List<ResPackageInfo> GetAllTierPackageInfos()
	{
		return new List<ResPackageInfo>(TierPackageInfos.Values);
	}

	public IReadOnlyList<ChangedShaderPak> GetShaderPaks()
	{
		List<ChangedShaderPak> list = new List<ChangedShaderPak>();
		foreach (PakFilePair value2 in LatestPakPairs.Values)
		{
			if (value2.Pak != null)
			{
				string fileName = Path.GetFileName(value2.Pak.FilePath.Replace('\\', '/'));
				Match match = ShaderPakName.Match(fileName);
				if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
				{
					SameFileSources.TryGetValue(NormalizeShaderPath(value2.Pak.FilePath), out string value);
					list.Add(new ChangedShaderPak(result, value2, value));
				}
			}
		}
		return list.AsReadOnly();
	}

	private static string NormalizeShaderPath(string path)
	{
		return path.Replace('\\', '/');
	}

	private static bool IsShaderPakPath(string filePath)
	{
		string fileName = Path.GetFileName(NormalizeShaderPath(filePath));
		if (ShaderPakName != null)
		{
			return ShaderPakName.IsMatch(fileName);
		}
		return false;
	}

	private bool ShouldCopySameFile(LocalFileInfo oldFile)
	{
		if (!(VersionInfo is ShaderVersionInfo))
		{
			return oldFile.IsRestartRequiredAfterHotPatchChunk;
		}
		return true;
	}

	private void RecordSameFileSource(string finalPath, string sourcePath)
	{
		SameFileSources[NormalizeShaderPath(finalPath)] = NormalizeShaderPath(sourcePath);
	}

	public void EnumerateExpectedTargetFiles(Action<string, string, long, string> visitor)
	{
		if (Manifest == null || Manifest.DiffPatch == null)
		{
			return;
		}
		string packageVersion = VersionInfo.GetPackageVersion();
		string resType = VersionInfo.GetResType();
		string latestVersion = VersionInfo.LatestVersion;
		List<ResFileInfo> baseFiles = Manifest.DiffPatch.BaseFiles;
		if (baseFiles != null)
		{
			foreach (ResFileInfo item in baseFiles)
			{
				if (!string.IsNullOrWhiteSpace(item.Hash))
				{
					visitor(item.Name, item.Hash, item.Size, PathMisc.GetResFilePath(packageVersion, "Base", resType, item.Name));
				}
			}
		}
		List<ResFileInfo> patchFiles = Manifest.DiffPatch.PatchFiles;
		if (patchFiles == null)
		{
			return;
		}
		foreach (ResFileInfo item2 in patchFiles)
		{
			if (!string.IsNullOrWhiteSpace(item2.Hash))
			{
				visitor(item2.Name, item2.Hash, item2.Size, PathMisc.GetResFilePath(packageVersion, latestVersion, resType, item2.Name));
			}
		}
	}

	public virtual void UpdateRecord()
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("res", VersionInfo.GetResType());
		buffer[1] = ("preDownload", IsPreDownload);
		instance.Info("update manifest and record.", buffer);
		if (VersionInfo.NeedRecordMount())
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string text = "::Mount::\n";
			List<(string, string)> list = new List<(string, string)>();
			foreach (string key2 in LatestPakPairs.Keys)
			{
				int num = key2.LastIndexOf('/');
				string item = ((num >= 0) ? key2.Substring(num) : key2);
				if (num < 0)
				{
					LauncherLog.Instance.Warn("SaveManifest: key has no '/', fallback to full key.", ("key", (object)key2));
				}
				else
				{
					list.Add((item, key2));
				}
			}
			list.Sort(((string, string) a, (string, string) b) =>
			{
				if (a.Item1.CompareTo(b.Item1) < 0)
				{
					return -1;
				}
				return (a.Item1.CompareTo(b.Item1) > 0) ? 1 : 0;
			});
			foreach (var item3 in list)
			{
				string item2 = item3.Item2;
				if (LatestPakPairs.TryGetValue(item2, out PakFilePair value))
				{
					text += $"{item2},{value.MountOrder},{value.Pak.GetHash()},{((value.Sig != null) ? value.Sig.GetHash() : "")},,\n";
					if (value.Pak.IsRestartRequiredAfterHotPatchChunk)
					{
						dictionary[item2] = value.Pak.GetHash() + "," + ((value.Sig != null) ? value.Sig.GetHash() : "") + ",,";
					}
				}
			}
			text += "::Del::\n";
			foreach (PakFilePair value4 in OldPakPairs.Values)
			{
				if (value4.Pak != null)
				{
					text = text + value4.Pak.FilePath + "\n";
				}
				if (value4.Sig != null)
				{
					text = text + value4.Sig.FilePath + "\n";
				}
			}
			string mountManifestPath = PathMisc.GetMountManifestPath(VersionInfo.GetPackageVersion(), VersionInfo.GetMountFileName());
			if (dictionary.Count > 0)
			{
				if (!UBlueprintPathsLibrary.FileExists(mountManifestPath))
				{
					NeedReboot = true;
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("res", VersionInfo.GetResType());
					buffer2[1] = ("preDownload", IsPreDownload);
					instance2.Info("need reboot because mount manifest is not exist.", buffer2);
				}
				else
				{
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					TArray<string> val = UKuroStaticLibrary.LoadFileToStringArray(mountManifestPath);
					int num2 = val.Num();
					for (int num3 = 0; num3 < num2; num3++)
					{
						string text2 = val.Get(num3);
						string[] array = text2.Split(',');
						dictionary2[array[0].Trim()] = text2;
					}
					foreach (KeyValuePair<string, string> item4 in dictionary)
					{
						string key = item4.Key;
						string value2 = item4.Value;
						if (!dictionary2.TryGetValue(key, out var value3) || value3 == null || !value3.Contains(value2))
						{
							NeedReboot = true;
							LauncherLog instance3 = LauncherLog.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
							buffer3[0] = ("res", VersionInfo.GetResType());
							buffer3[1] = ("preDownload", IsPreDownload);
							instance3.Info("need reboot because mount manifest need update.", buffer3);
							break;
						}
					}
				}
			}
			UKuroStaticLibrary.SaveStringToFile(text, mountManifestPath, false);
		}
		VersionInfo.UpdateVersionRecord();
		if (VersionInfo is ShaderVersionInfo)
		{
			HasCheckedShaderDirectoryCleanup = true;
		}
		string text3 = $"{UKuroLauncherLibrary.GameSavedDir()}Resources/{VersionInfo.GetPackageVersion()}/{VersionInfo.GetResType()}/";
		TArray<string> directories = UKuroStaticLibrary.GetDirectories(text3);
		int num4 = directories.Num();
		for (int num5 = 0; num5 < num4; num5++)
		{
			string text4 = directories.Get(num5);
			if (!string.Equals(text4, "Base", StringComparison.OrdinalIgnoreCase) && !(text4 == VersionInfo.LatestVersion))
			{
				if (VersionInfo is LauncherVersionInfo)
				{
					LauncherLog.Instance.Info("保留 Launcher 旧目录，待热更流程完成后清理", ("version", (object)text4));
					continue;
				}
				if (VersionInfo is ShaderVersionInfo)
				{
					LauncherLog.Instance.Info("保留 Shader 旧目录，待下次启动清理", ("version", (object)text4));
					continue;
				}
				UKuroLauncherLibrary.DeleteDirectory(text3 + text4);
				HadDeletion = true;
			}
		}
		string text5 = $"{UKuroLauncherLibrary.GameSavedDir()}Resources/{VersionInfo.GetPackageVersion()}/Diff/{VersionInfo.GetResType()}";
		if (UBlueprintPathsLibrary.DirectoryExists(text5))
		{
			UKuroLauncherLibrary.DeleteDirectory(text5);
			HadDeletion = true;
		}
	}

	public bool SkipLangUpdateButMountFileModify()
	{
		if (VersionInfo.SkipUpdate())
		{
			string mountManifestPath = PathMisc.GetMountManifestPath(VersionInfo.GetPackageVersion(), VersionInfo.GetMountFileName());
			if (UBlueprintPathsLibrary.FileExists(mountManifestPath))
			{
				UKuroLauncherLibrary.DeleteFile(mountManifestPath);
				return true;
			}
		}
		return false;
	}

	public void ClearRecord()
	{
		VersionInfo.ClearVersionRecord();
	}

	public virtual void CollectAllFiles()
	{
		LatestPakPairs.Clear();
		CollectAllFilesByVersion(PathMisc.GetResFileDir(VersionInfo.GetPackageVersion(), "Base", VersionInfo.GetResType()), "Base", VersionInfo.GetPackageVersion(), Manifest.DiffPatch.BaseFiles);
		CollectAllFilesByVersion(PathMisc.GetResFileDir(VersionInfo.GetPackageVersion(), VersionInfo.LatestVersion, VersionInfo.GetResType()), VersionInfo.LatestVersion, VersionInfo.LatestVersion, Manifest.DiffPatch.PatchFiles);
		int num = 0;
		string text = KuroApplication.IniPlatformNameIncludeEditor();
		foreach (KeyValuePair<string, PakFilePair> latestPakPair in LatestPakPairs)
		{
			string key = latestPakPair.Key;
			PakFilePair value = latestPakPair.Value;
			if (value.Pak == null)
			{
				LauncherLog.Instance.Error("manifest miss pak file info.", ("file", (object)key));
				num++;
			}
			switch (text)
			{
			case "PS4":
			case "PS5":
			case "XSX":
				continue;
			}
			if (value.Sig == null)
			{
				LauncherLog.Instance.Error("manifest miss sig file info.", ("file", (object)key));
				num++;
			}
		}
		if (num > 0)
		{
			throw new Exception("manifest miss file info. count:" + num);
		}
	}

	public virtual (List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) AnalyzeRequireFiles(bool bForceDownload = false, ETier tier = ETier.None)
	{
		(List<RequireFileInfo>, long, long, long, long, long, long, long, int) tuple = AnalyzeSelfRequireFiles(bForceDownload);
		ResPackageInfo tierPackageInfo = GetTierPackageInfo(tier);
		if (tierPackageInfo == null)
		{
			if (tier != ETier.None)
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("res", VersionInfo.GetResType());
				buffer[1] = ("tier", LauncherDeviceTierLib.TierToLabel(tier));
				instance.Info("AnalyzeRequireFiles 无对应档位子包, 按 base 分析.", buffer);
			}
			return tuple;
		}
		(List<RequireFileInfo>, long, long, long, long, long, long, long, int) b = tierPackageInfo.AnalyzeSelfRequireFiles(bForceDownload);
		(List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) result = MergeAnalyzeResult(tuple, b);
		SpaceModel.DownloadSize += tierPackageInfo.SpaceModel.DownloadSize;
		SpaceModel.SavedSize += tierPackageInfo.SpaceModel.SavedSize;
		SpaceModel.PatchPeak += tierPackageInfo.SpaceModel.PatchPeak;
		SpaceModel.PatchNetDelta += tierPackageInfo.SpaceModel.PatchNetDelta;
		SpaceModel.CopySize += tierPackageInfo.SpaceModel.CopySize;
		return result;
	}

	private static (List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) MergeAnalyzeResult((List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) a, (List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) b)
	{
		List<RequireFileInfo> list = new List<RequireFileInfo>();
		list.AddRange(a.requireFiles);
		list.AddRange(b.requireFiles);
		return (requireFiles: list, localSavedSize: a.localSavedSize + b.localSavedSize, totalDownloadSize: a.totalDownloadSize + b.totalDownloadSize, totalNeedSpace: a.totalNeedSpace + b.totalNeedSpace, totalDownloadAndPatch: a.totalDownloadAndPatch + b.totalDownloadAndPatch, allResSize: a.allResSize + b.allResSize, allFileExpectSize: a.allFileExpectSize + b.allFileExpectSize, allFileSavedSize: a.allFileSavedSize + b.allFileSavedSize, allFileCount: a.allFileCount + b.allFileCount);
	}

	protected (List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) AnalyzeSelfRequireFiles(bool bForceDownload = false)
	{
		if (!BaseConfigController.Instance.IsPatchRecoveryEnabled())
		{
			return AnalyzeSelfRequireFilesWithoutRecovery(bForceDownload);
		}
		SameFileSources.Clear();
		if (IsAggregatedManifest())
		{
			SpaceModel.Reset();
			return (requireFiles: new List<RequireFileInfo>(), localSavedSize: 0L, totalDownloadSize: 0L, totalNeedSpace: 0L, totalDownloadAndPatch: 0L, allResSize: 0L, allFileExpectSize: 0L, allFileSavedSize: 0L, allFileCount: 0);
		}
		if (Manifest == null || Manifest.DiffPatch == null)
		{
			LauncherLog.Instance.Warn("AnalyzeRequireFiles skipped: Manifest not loaded yet.", ("res", (object)VersionInfo.GetResType()));
			SpaceModel.Reset();
			return (requireFiles: new List<RequireFileInfo>(), localSavedSize: 0L, totalDownloadSize: 0L, totalNeedSpace: 0L, totalDownloadAndPatch: 0L, allResSize: 0L, allFileExpectSize: 0L, allFileSavedSize: 0L, allFileCount: 0);
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("forceDownload", bForceDownload);
		buffer[1] = ("preDownload", IsPreDownload);
		instance.Info("analyze res files.", buffer);
		LoadPatchTaskRecordSnapshot();
		ReturnedPatchTasks.Clear();
		AnalyzedPatchTaskHpNames.Clear();
		ReusablePatchStageSizeCache.Clear();
		DownloadList.Clear();
		PatchOpParams.Clear();
		if (VersionInfo is ShaderVersionInfo)
		{
			MoveOpParams.Clear();
		}
		PreAnalyzeClear();
		AnalyzePatch(Manifest.DiffPatch.BaseDiffMap, VersionInfo.RecordPackageVersion, VersionInfo.GetPackageVersion(), bIsBase: true, bForceDownload);
		AnalyzePatch(MustRevertVersion() ? RevertManifest.DiffPatch.RevertMap : Manifest.DiffPatch.CurDiffMap, VersionInfo.RecordVersion, VersionInfo.LatestVersion, bIsBase: false, bForceDownload, MustRevertVersion());
		CleanupStalePatchTaskRecords();
		PostAnalyzeClear();
		var (item, item2, item3, item4, item5, item6, item7, item8, item9) = AnalyzeSpaceInfo();
		return (requireFiles: item, localSavedSize: item2, totalDownloadSize: item3, totalNeedSpace: item4, totalDownloadAndPatch: item5, allResSize: item6, allFileExpectSize: item7, allFileSavedSize: item8, allFileCount: item9);
	}

	private (List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) AnalyzeSelfRequireFilesWithoutRecovery(bool bForceDownload = false)
	{
		SameFileSources.Clear();
		if (IsAggregatedManifest())
		{
			SpaceModel.Reset();
			return (requireFiles: new List<RequireFileInfo>(), localSavedSize: 0L, totalDownloadSize: 0L, totalNeedSpace: 0L, totalDownloadAndPatch: 0L, allResSize: 0L, allFileExpectSize: 0L, allFileSavedSize: 0L, allFileCount: 0);
		}
		if (Manifest == null || Manifest.DiffPatch == null)
		{
			LauncherLog.Instance.Warn("AnalyzeRequireFiles skipped: Manifest not loaded yet.", ("res", (object)VersionInfo.GetResType()));
			SpaceModel.Reset();
			return (requireFiles: new List<RequireFileInfo>(), localSavedSize: 0L, totalDownloadSize: 0L, totalNeedSpace: 0L, totalDownloadAndPatch: 0L, allResSize: 0L, allFileExpectSize: 0L, allFileSavedSize: 0L, allFileCount: 0);
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("forceDownload", bForceDownload);
		buffer[1] = ("preDownload", IsPreDownload);
		instance.Info("analyze res files.", buffer);
		DownloadList.Clear();
		PatchOpParams.Clear();
		if (VersionInfo is ShaderVersionInfo)
		{
			MoveOpParams.Clear();
		}
		PreAnalyzeClear();
		AnalyzePatchLegacy(Manifest.DiffPatch.BaseDiffMap, VersionInfo.RecordPackageVersion, VersionInfo.GetPackageVersion(), bIsBase: true, bForceDownload);
		AnalyzePatchLegacy(MustRevertVersion() ? RevertManifest.DiffPatch.RevertMap : Manifest.DiffPatch.CurDiffMap, VersionInfo.RecordVersion, VersionInfo.LatestVersion, bIsBase: false, bForceDownload, MustRevertVersion());
		PostAnalyzeClear();
		return AnalyzeSpaceInfo();
	}

	private void LoadPatchTaskRecordSnapshot()
	{
		PatchTaskRecordSnapshot.Clear();
		PatchTaskRecordReadFailures.Clear();
		PatchTaskRecordSnapshotAvailable = true;
		List<string> deviceSavedKeysEndingWith;
		try
		{
			deviceSavedKeysEndingWith = LauncherStorageLib.Instance.GetDeviceSavedKeysEndingWith(".hp");
		}
		catch (Exception item)
		{
			PatchTaskRecordSnapshotAvailable = false;
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("res", VersionInfo.GetResType());
			buffer[1] = ("exception", item);
			instance.Error("[PatchTask] 一次性读取任务索引失败，本次不新建或覆盖任务记录", buffer);
			return;
		}
		foreach (string item3 in deviceSavedKeysEndingWith)
		{
			PatchTaskRecord record;
			switch (PatchTaskRecord.TryLoad(item3, out record))
			{
			case PatchTaskLoadStatus.Loaded:
				if (record != null)
				{
					PatchTaskRecordSnapshot[item3] = record;
				}
				break;
			case PatchTaskLoadStatus.ReadFailed:
				PatchTaskRecordReadFailures.Add(item3);
				LauncherLog.Instance.Warn("[PatchTask] 读取任务记录失败，保留记录和暂存目录", ("hp", (object)item3));
				break;
			case PatchTaskLoadStatus.Invalid:
				try
				{
					record?.CleanStage("任务记录损坏");
				}
				catch (Exception item2)
				{
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("hp", item3);
					buffer2[1] = ("exception", item2);
					instance2.Warn("[PatchTask] 清理损坏任务暂存目录失败", buffer2);
				}
				PatchTaskRecord.DeleteSavedRecord(item3);
				break;
			case PatchTaskLoadStatus.NotFound:
				PatchTaskRecord.DeleteSavedRecord(item3);
				break;
			}
		}
		LauncherLog instance3 = LauncherLog.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
		buffer3[0] = ("res", VersionInfo.GetResType());
		buffer3[1] = ("keyCount", deviceSavedKeysEndingWith.Count);
		buffer3[2] = ("loadedCount", PatchTaskRecordSnapshot.Count);
		buffer3[3] = ("readFailedCount", PatchTaskRecordReadFailures.Count);
		instance3.Info("[PatchTask] 任务记录快照读取完成", buffer3);
	}

	private PatchTaskLoadStatus GetPatchTaskSnapshotStatus(string hpName, out PatchTaskRecord? record)
	{
		if (!PatchTaskRecordSnapshotAvailable || PatchTaskRecordReadFailures.Contains(hpName))
		{
			record = null;
			return PatchTaskLoadStatus.ReadFailed;
		}
		if (PatchTaskRecordSnapshot.TryGetValue(hpName, out record))
		{
			return PatchTaskLoadStatus.Loaded;
		}
		return PatchTaskLoadStatus.NotFound;
	}

	private void CleanupStalePatchTaskRecords()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, PatchTaskRecord> item in PatchTaskRecordSnapshot)
		{
			PatchTaskRecord value = item.Value;
			bool flag = value.TargetVersion != VersionInfo.LatestVersion;
			bool flag2 = AnalyzedPatchTaskHpNames.Contains(item.Key) && !ReturnedPatchTasks.ContainsKey(item.Key);
			if (value.PackageVersion == VersionInfo.GetPackageVersion() && value.ResourceType == VersionInfo.GetResType() && (flag | flag2))
			{
				list.Add(item.Key);
			}
		}
		foreach (string item2 in list)
		{
			if (PatchTaskRecordSnapshot.TryGetValue(item2, out PatchTaskRecord value2))
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("hp", item2);
				buffer[1] = ("targetVersion", value2.TargetVersion);
				buffer[2] = ("currentTargetVersion", VersionInfo.LatestVersion);
				buffer[3] = ("targetVersionChanged", value2.TargetVersion != VersionInfo.LatestVersion);
				buffer[4] = ("analyzedButNotRecovered", AnalyzedPatchTaskHpNames.Contains(item2));
				instance.Warn("[PatchTask] 任务记录与当前清单不匹配，清理旧记录和暂存目录", buffer);
				value2.Clear();
				PatchTaskRecordSnapshot.Remove(item2);
			}
		}
		LauncherLog instance2 = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("res", VersionInfo.GetResType());
		buffer2[1] = ("count", list.Count);
		instance2.Info("[PatchTask] 陈旧任务记录清理完成", buffer2);
	}

	private static void SafePatchProgress(Action<long>? progress, long current, string hpName)
	{
		if (progress == null)
		{
			return;
		}
		try
		{
			progress(current);
		}
		catch (Exception item)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("hp", hpName);
			buffer[1] = ("current", current);
			buffer[2] = ("exception", item);
			instance.Error("[PatchTask] 合成进度回调异常，已忽略并继续", buffer);
		}
	}

	private static void SafeVerifyProgress(Action<int, int>? progress, int current, int total, string hpName)
	{
		if (progress == null)
		{
			return;
		}
		try
		{
			progress(current, total);
		}
		catch (Exception item)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("hp", hpName);
			buffer[1] = ("current", current);
			buffer[2] = ("total", total);
			buffer[3] = ("exception", item);
			instance.Error("[PatchVerify] 校验进度回调异常，已忽略并继续", buffer);
		}
	}

	private long GetReusablePatchStageSize(PatchParams operation)
	{
		if (!BaseConfigController.Instance.IsPatchRecoveryEnabled() || operation.DiffFile == null)
		{
			return 0L;
		}
		string cleanFilename = UBlueprintPathsLibrary.GetCleanFilename(operation.DiffFile.FilePath);
		if (ReusablePatchStageSizeCache.TryGetValue(cleanFilename, out var value))
		{
			return value;
		}
		if (!ReturnedPatchTasks.TryGetValue(cleanFilename, out PatchTaskRecord value2) || !PatchRecordMatchesTargets(value2, operation.AllDestFiles))
		{
			ReusablePatchStageSizeCache[cleanFilename] = 0L;
			return 0L;
		}
		long num = 0L;
		int num2 = 0;
		try
		{
			foreach (PatchTaskTarget target in value2.Targets)
			{
				long fileSize = UKuroLauncherLibrary.GetFileSize(value2.GetStageFile(target.Name));
				if (fileSize > 0 && fileSize <= target.Size)
				{
					num += fileSize;
					num2++;
				}
			}
		}
		catch (Exception item)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("hp", cleanFilename);
			buffer[1] = ("exception", item);
			instance.Warn("[PatchTask] 统计可复用暂存文件失败，按不可复用处理", buffer);
			num = 0L;
			num2 = 0;
		}
		ReusablePatchStageSizeCache[cleanFilename] = num;
		LauncherLog instance2 = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("hp", cleanFilename);
		buffer2[1] = ("fileCount", num2);
		buffer2[2] = ("stageSize", num);
		instance2.Info("[PatchTask] 可复用暂存文件统计完成", buffer2);
		return num;
	}

	private bool PatchRecordMatchesTargets(PatchTaskRecord record, Dictionary<string, LocalFileInfo> targets)
	{
		if (record.Targets.Count != targets.Count)
		{
			return false;
		}
		foreach (PatchTaskTarget target in record.Targets)
		{
			if (!targets.TryGetValue(target.Name, out LocalFileInfo value) || target.FilePath != value.FilePath || target.Size != value.ExpectSize || target.RemoteRoute != ((value is DestFileInfo destFileInfo) ? destFileInfo.RemoteRoute : "") || !string.Equals(target.Hash, value.GetHash(), StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
		}
		return true;
	}

	private bool PatchRecordMatchesOperation(PatchTaskRecord record, PatchParams operation, PatchInfo patchInfo)
	{
		if (!(operation.DiffFile is DestFileInfo destFileInfo) || record.HpName != UBlueprintPathsLibrary.GetCleanFilename(destFileInfo.FilePath) || record.PackageVersion != VersionInfo.GetPackageVersion() || record.ResourceType != VersionInfo.GetResType() || record.TargetVersion != VersionInfo.LatestVersion || record.DiffFilePath != destFileInfo.FilePath || record.DiffSize != destFileInfo.ExpectSize || !string.Equals(record.DiffHash, destFileInfo.ExpectHash, StringComparison.OrdinalIgnoreCase) || record.DiffRemoteRoute != destFileInfo.RemoteRoute || record.OldDir != operation.OldDir || record.NewDir != operation.NewDir || record.NewRefSize != operation.NewRefSize || record.CopySize != operation.CopySize || !PatchRecordMatchesTargets(record, operation.AllDestFiles))
		{
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (string modFile in patchInfo.ModFiles)
		{
			string text = operation.OldDir + modFile;
			if (!ChunkTool.IsRestartRequiredAfterHotPatchChunk(text))
			{
				hashSet.Add(text);
			}
		}
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.Ordinal);
		foreach (string item in record.OldModify)
		{
			if (!hashSet.Contains(item) || !hashSet2.Add(item))
			{
				return false;
			}
		}
		foreach (LocalFileInfo item2 in operation.OldModify)
		{
			if (!hashSet2.Contains(item2.FilePath))
			{
				return false;
			}
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (string delFile in patchInfo.DelFiles)
		{
			string text2 = operation.OldDir + delFile;
			if (!ChunkTool.IsRestartRequiredAfterHotPatchChunk(text2) && (text2.EndsWith(EResFile.PAK.ToEnumString()) || text2.EndsWith(EResFile.SIG.ToEnumString())))
			{
				dictionary[delFile] = text2;
			}
		}
		if (record.OldDelete.Count != dictionary.Count)
		{
			return false;
		}
		foreach (KeyValuePair<string, string> item3 in dictionary)
		{
			if (!record.OldDelete.TryGetValue(item3.Key, out string value) || value != item3.Value)
			{
				return false;
			}
		}
		return true;
	}

	private bool TryRestorePatchOperation(PatchParams currentOperation, PatchInfo patchInfo, out PatchParams? restoredOperation)
	{
		restoredOperation = null;
		if (currentOperation.DiffFile == null)
		{
			return false;
		}
		string cleanFilename = UBlueprintPathsLibrary.GetCleanFilename(currentOperation.DiffFile.FilePath);
		if (GetPatchTaskSnapshotStatus(cleanFilename, out PatchTaskRecord record) != PatchTaskLoadStatus.Loaded || record == null || !PatchRecordMatchesOperation(record, currentOperation, patchInfo))
		{
			return false;
		}
		List<LocalFileInfo> list = new List<LocalFileInfo>();
		foreach (string item in record.OldModify)
		{
			list.Add(new LocalFileInfo(UBlueprintPathsLibrary.GetCleanFilename(item), item, 0L));
		}
		Dictionary<string, LocalFileInfo> dictionary = new Dictionary<string, LocalFileInfo>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, string> item2 in record.OldDelete)
		{
			dictionary[item2.Key] = new LocalFileInfo(item2.Key, item2.Value, 0L);
		}
		restoredOperation = new PatchParams(currentOperation.DiffFile, record.OldDir, record.NewDir, list, currentOperation.AllDestFiles, record.CopySize, record.NewRefSize);
		restoredOperation.PatchAlreadyReturned = !record.IsPatching;
		foreach (KeyValuePair<string, LocalFileInfo> item3 in dictionary)
		{
			restoredOperation.OldDelete[item3.Key] = item3.Value;
		}
		ReturnedPatchTasks[cleanFilename] = record;
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("hp", cleanFilename);
		buffer[1] = ("isPatching", record.IsPatching);
		buffer[2] = ("result", record.ResultCode);
		buffer[3] = ("successCount", record.SuccessFiles.Count);
		buffer[4] = ("targetCount", record.Targets.Count);
		buffer[5] = ("stage", record.StageDirectory);
		instance.Info("[PatchTask] 恢复上次 Patch 任务", buffer);
		return true;
	}

	private PatchTaskRecord CreatePatchTaskRecord(string hpName, PatchParams operation)
	{
		PatchTaskRecord patchTaskRecord = new PatchTaskRecord
		{
			HpName = hpName,
			IsPatching = true,
			PackageVersion = VersionInfo.GetPackageVersion(),
			ResourceType = VersionInfo.GetResType(),
			TargetVersion = VersionInfo.LatestVersion,
			DiffFilePath = operation.DiffFile.FilePath,
			DiffSize = operation.DiffFile.ExpectSize,
			DiffHash = operation.DiffFile.GetHash(),
			DiffRemoteRoute = ((operation.DiffFile is DestFileInfo destFileInfo) ? destFileInfo.RemoteRoute : ""),
			OldDir = operation.OldDir,
			NewDir = operation.NewDir,
			NewRefSize = operation.NewRefSize,
			CopySize = operation.CopySize
		};
		foreach (LocalFileInfo item in operation.OldModify)
		{
			patchTaskRecord.OldModify.Add(item.FilePath);
		}
		foreach (KeyValuePair<string, LocalFileInfo> item2 in operation.OldDelete)
		{
			patchTaskRecord.OldDelete[item2.Key] = item2.Value.FilePath;
		}
		foreach (KeyValuePair<string, LocalFileInfo> allDestFile in operation.AllDestFiles)
		{
			patchTaskRecord.Targets.Add(new PatchTaskTarget
			{
				Name = allDestFile.Key,
				FilePath = allDestFile.Value.FilePath,
				RemoteRoute = ((allDestFile.Value is DestFileInfo destFileInfo2) ? destFileInfo2.RemoteRoute : ""),
				Size = allDestFile.Value.ExpectSize,
				Hash = allDestFile.Value.GetHash()
			});
		}
		return patchTaskRecord;
	}

	private static bool IsShaderReadinessFile(string finalPath)
	{
		if (string.IsNullOrEmpty(finalPath))
		{
			return false;
		}
		string fileName = Path.GetFileName(finalPath.Replace('\\', '/'));
		if (!Regex.IsMatch(fileName, "^pakchunk(?:0|1|19)(?=[-_.])", RegexOptions.IgnoreCase))
		{
			return false;
		}
		if (!fileName.EndsWith(".pak", StringComparison.OrdinalIgnoreCase) && !fileName.EndsWith(".sig", StringComparison.OrdinalIgnoreCase) && !fileName.EndsWith(".utoc", StringComparison.OrdinalIgnoreCase))
		{
			return fileName.EndsWith(".ucas", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private void ReportShaderPatchFilesReady(List<string> finalPaths)
	{
		if (!UKuroShaderReadinessLibrary.IsEnabled())
		{
			LauncherLog.Instance.Info("[PatchTask] 提前编译未启用，跳过 shader 就绪上报", ("count", (object)finalPaths.Count));
			return;
		}
		try
		{
			TArray<string> val = new TArray<string>();
			foreach (string finalPath in finalPaths)
			{
				val.Add(finalPath);
			}
			UKuroShaderReadinessLibrary.ReportRestoredFiles(ref val);
			LauncherLog.Instance.Info("[PatchTask] shader 类型补丁处理完成，已上报就绪", ("count", (object)val.Num()));
		}
		catch (Exception item)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("count", finalPaths.Count);
			buffer[1] = ("exception", item);
			instance.Error("[PatchTask] shader 类型就绪上报失败", buffer);
		}
	}

	[AsyncStateMachine(typeof(_003CVerifyAndPublishPatch_003Ed__114))]
	private UniTask<List<LocalFileInfo>> VerifyAndPublishPatch(PatchTaskRecord record, Dictionary<string, LocalFileInfo> targets, Action<int, int>? progress, List<string>? readyFiles)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CVerifyAndPublishPatch_003Ed__114 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<LocalFileInfo>>.Create();
		obj.record = record;
		obj.targets = targets;
		obj.progress = progress;
		obj.readyFiles = readyFiles;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CVerifyAndPublishPatch_003Ed__114>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CompletePatchTasks()
	{
		if (!BaseConfigController.Instance.IsPatchRecoveryEnabled())
		{
			return;
		}
		try
		{
			foreach (PatchTaskRecord value in ReturnedPatchTasks.Values)
			{
				value.Clear();
			}
		}
		finally
		{
			ReturnedPatchTasks.Clear();
		}
	}

	public virtual bool NeedPatch()
	{
		return PatchOpParams.Count > 0;
	}

	public long PatchTotalSize()
	{
		long num = 0L;
		foreach (PatchParams patchOpParam in PatchOpParams)
		{
			num += patchOpParam.NewRefSize;
		}
		return num;
	}

	private bool TrySavePatchRecord(PatchTaskRecord record, string step)
	{
		try
		{
			record.Save();
			return true;
		}
		catch (Exception item)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("hp", record.HpName);
			buffer[1] = ("step", step);
			buffer[2] = ("isPatching", record.IsPatching);
			buffer[3] = ("stage", record.StageDirectory);
			buffer[4] = ("exception", item);
			instance.Error("[PatchTask] 保存任务记录失败，保留 hp 与暂存目录等待下次恢复", buffer);
			return false;
		}
	}

	private void FallbackPatchToDownload(string hpName, PatchParams operation, PatchTaskRecord? record, List<LocalFileInfo> missFiles, string reason)
	{
		if (record != null)
		{
			ReturnedPatchTasks[hpName] = record;
		}
		foreach (LocalFileInfo value in operation.AllDestFiles.Values)
		{
			missFiles.Add(value);
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("hp", hpName);
		buffer[1] = ("reason", reason);
		buffer[2] = ("targetCount", operation.AllDestFiles.Count);
		buffer[3] = ("successCount", record?.SuccessFiles.Count ?? 0);
		buffer[4] = ("stage", record?.StageDirectory ?? "");
		instance.Warn("[PatchTask] Patch 无法继续，当前任务目标改走普通下载", buffer);
	}

	[AsyncStateMachine(typeof(_003CExecutePatch_003Ed__122))]
	public UniTask<(bool, EKuroPatchResult, List<LocalFileInfo>)> ExecutePatch(Action<long> cb, Action<int, int>? verifyProgress = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecutePatch_003Ed__122 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(bool, EKuroPatchResult, List<LocalFileInfo>)>.Create();
		obj._003C_003E4__this = this;
		obj.cb = cb;
		obj.verifyProgress = verifyProgress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecutePatch_003Ed__122>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecutePatchLegacy_003Ed__123))]
	private UniTask<(bool, EKuroPatchResult, List<LocalFileInfo>)> ExecutePatchLegacy(Action<long> cb)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecutePatchLegacy_003Ed__123 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(bool, EKuroPatchResult, List<LocalFileInfo>)>.Create();
		obj._003C_003E4__this = this;
		obj.cb = cb;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecutePatchLegacy_003Ed__123>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool MoveFiles()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		LauncherLog.Instance.Info("move file after patch.", ("preDownload", (object)IsPreDownload));
		HashSet<string> hashSet = null;
		foreach (MoveParams moveOpParam in MoveOpParams)
		{
			if (ShouldCopySameFile(moveOpParam.OldFile) || !IsShaderPakPath(moveOpParam.OldFile.FilePath))
			{
				continue;
			}
			hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			TArray<string> val = new TArray<string>();
			UKuroLauncherLibrary.GetMountedPaks(ref val);
			if (val == null)
			{
				break;
			}
			Enumerator<string> enumerator2 = val.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					string current2 = enumerator2.Current;
					hashSet.Add(NormalizeShaderPath(current2));
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
			}
			break;
		}
		bool flag = false;
		foreach (MoveParams moveOpParam2 in MoveOpParams)
		{
			if (!UBlueprintPathsLibrary.FileExists(moveOpParam2.OldFile.FilePath))
			{
				continue;
			}
			if (!ShouldCopySameFile(moveOpParam2.OldFile))
			{
				if (moveOpParam2.OldFile.FilePath.EndsWith(EResFile.PAK.ToEnumString()))
				{
					if (hashSet != null && IsShaderPakPath(moveOpParam2.OldFile.FilePath) && hashSet.Contains(NormalizeShaderPath(moveOpParam2.OldFile.FilePath)))
					{
						if (!flag)
						{
							flag = true;
							LauncherLog instance = LauncherLog.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer = default;
							buffer[0] = ("res", VersionInfo.GetResType());
							buffer[1] = ("oldPath", moveOpParam2.OldFile.FilePath);
							buffer[2] = ("newPath", moveOpParam2.NewFile.FilePath);
							instance.Info("stop and drain shader precompile before moving mounted shader pak.", buffer);
							UKuroShaderReadinessLibrary.Cancel();
						}
						NeedReboot = true;
						LauncherLog instance2 = LauncherLog.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
						buffer2[0] = ("res", VersionInfo.GetResType());
						buffer2[1] = ("oldPath", moveOpParam2.OldFile.FilePath);
						buffer2[2] = ("newPath", moveOpParam2.NewFile.FilePath);
						instance2.Info("need reboot because mounted shader pak was moved.", buffer2);
					}
					UKuroPakMountStatic.UnmountPak(moveOpParam2.OldFile.FilePath);
				}
				if (!UKuroLauncherLibrary.MoveFile(moveOpParam2.NewFile.FilePath, moveOpParam2.OldFile.FilePath))
				{
					return false;
				}
			}
			else if (!UKuroLauncherLibrary.CopyFile(moveOpParam2.NewFile.FilePath, moveOpParam2.OldFile.FilePath))
			{
				if (VersionInfo is ShaderVersionInfo)
				{
					LauncherLog instance3 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("source", Path.GetFileName(moveOpParam2.OldFile.FilePath));
					buffer3[1] = ("target", Path.GetFileName(moveOpParam2.NewFile.FilePath));
					instance3.Warn("复制 Shader 复用文件失败，保留旧文件", buffer3);
				}
				return false;
			}
			if (UKuroShaderReadinessLibrary.IsEnabled() && UKuroLauncherLibrary.GetFileSize(moveOpParam2.NewFile.FilePath) == moveOpParam2.NewFile.ExpectSize)
			{
				TArray<string> val2 = new TArray<string>();
				val2.Add(moveOpParam2.NewFile.FilePath);
				UKuroShaderReadinessLibrary.ReportRestoredFiles(ref val2);
			}
		}
		return true;
	}

	public virtual (List<string>, List<(string, string, int)>) GetMountInfos()
	{
		List<string> list = new List<string>();
		List<(string, string, int)> list2 = new List<(string, string, int)>();
		foreach (PakFilePair value in OldPakPairs.Values)
		{
			if (value.Pak != null)
			{
				list.Add(value.Pak.FilePath);
			}
		}
		foreach (PakFilePair value2 in LatestPakPairs.Values)
		{
			if (value2.Pak != null)
			{
				(string, string, int) item = (value2.Pak.FilePath, value2.Pak.GetHash(), value2.MountOrder);
				list2.Add(item);
			}
		}
		return (list, list2);
	}

	public void DeleteLocalFiles()
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("res", VersionInfo.GetResType());
		buffer[1] = ("preDownload", IsPreDownload);
		instance.Info("delete lang res.", buffer);
		string mountManifestPath = PathMisc.GetMountManifestPath(VersionInfo.GetPackageVersion(), VersionInfo.GetMountFileName());
		if (UBlueprintPathsLibrary.FileExists(mountManifestPath))
		{
			UKuroLauncherLibrary.DeleteFile(mountManifestPath);
		}
		foreach (PakFilePair value in LatestPakPairs.Values)
		{
			if (value.Pak != null)
			{
				UKuroPakMountStatic.UnmountPak(value.Pak.FilePath);
				value.Pak.DeleteAll();
			}
			if (value.Sig != null)
			{
				value.Sig.DeleteAll();
			}
		}
		ClearRecord();
	}

	public static string GetPlatformName()
	{
		return PathMisc.GetPlatform();
	}

	public List<string> DeleteTierLocalFiles()
	{
		string resType = VersionInfo.GetResType();
		string mountFileName = VersionInfo.GetMountFileName();
		HashSet<string> hashSet = new HashSet<string> { VersionInfo.GetPackageVersion() };
		string deviceSaved = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadConfig, "");
		if (!string.IsNullOrEmpty(deviceSaved))
		{
			hashSet.Add(deviceSaved);
		}
		List<string> list = new List<string>();
		foreach (string item in hashSet)
		{
			string text = $"{UKuroLauncherLibrary.GameSavedDir()}Resources/{item}/{resType}/";
			string text2 = $"{UKuroLauncherLibrary.GameSavedDir()}Resources/{item}/Diff/{resType}/";
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("res", resType);
			buffer[1] = ("dir", text);
			instance.Info("删除档位包本地资源", buffer);
			TArray<string> filesRecursive = UKuroStaticLibrary.GetFilesRecursive(text, "*.pak", true, false);
			int num = filesRecursive.Num();
			for (int i = 0; i < num; i++)
			{
				string text3 = filesRecursive.Get(i);
				LauncherLog.Instance.Info("开始删旧档位文件", ("file", (object)text3));
				UKuroPakMountStatic.UnmountPak(text3);
				UKuroLauncherLibrary.DeleteFile(text3);
			}
			UKuroLauncherLibrary.DeleteDirectory(text);
			UKuroLauncherLibrary.DeleteDirectory(text2);
			if (mountFileName.Length > 0)
			{
				string mountManifestPath = PathMisc.GetMountManifestPath(item, mountFileName);
				if (UBlueprintPathsLibrary.FileExists(mountManifestPath))
				{
					UKuroLauncherLibrary.DeleteFile(mountManifestPath);
				}
			}
			list.Add(text);
			list.Add(text2);
		}
		return list;
	}

	public virtual (long, long) CalculateSavedSizeAndTotalSize()
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("res", VersionInfo.GetResType());
		buffer[1] = ("preDownload", IsPreDownload);
		instance.Info("calculate all size of lang res.", buffer);
		if (LatestPakPairs.Count <= 0)
		{
			LauncherLog.Instance.Info("first time to calculate all size of lang res.", ("preDownload", (object)IsPreDownload));
			if (Manifest == null)
			{
				string manifestSavePath = GetManifestSavePath();
				string text = null;
				if (!UKuroStaticLibrary.LoadFileToString(ref text, manifestSavePath))
				{
					LauncherLog.Instance.Warn("清单文件不存在", ("file", (object)manifestSavePath));
					return (0L, 1L);
				}
				string text2 = null;
				if (!UKuroLauncherLibrary.Decrypt(text, ref text2))
				{
					LauncherLog.Instance.Warn("清单文件内容无法解析", ("file", (object)manifestSavePath));
					return (0L, 1L);
				}
				string text3 = text2.Trim();
				if (string.IsNullOrWhiteSpace(text3))
				{
					LauncherLog.Instance.Warn("清单文件内容为空", ("file", (object)manifestSavePath));
					return (0L, 1L);
				}
				Manifest = LauncherJson.Parse<PatchManifestJson>(text3);
			}
			CollectAllFiles();
		}
		long num = 0L;
		long num2 = 0L;
		foreach (PakFilePair value in LatestPakPairs.Values)
		{
			if (value.Pak != null)
			{
				num2 += value.Pak.ExpectSize;
				num += value.Pak.GetLocalSize();
			}
			if (value.Sig != null)
			{
				num2 += value.Sig.ExpectSize;
				num += value.Sig.GetLocalSize();
			}
		}
		return (num, num2);
	}

	public virtual bool IsCompleteUpdate()
	{
		return VersionInfo.LatestVersion == VersionInfo.RecordVersion;
	}

	public virtual bool IsCompleteDownload()
	{
		if (!IsCompleteUpdate())
		{
			return false;
		}
		var (num, num2) = CalculateSavedSizeAndTotalSize();
		return num >= num2;
	}

	private void PreAnalyzeClear()
	{
		if (!IsPreDownload && !HasPreAnalyzeClear && !(VersionInfo.GetResType() == EResType.Launcher.ToEnumString()) && !string.IsNullOrWhiteSpace(VersionInfo.RecordVersion))
		{
			LauncherFileLib.ClearOldPackageResDir(VersionInfo.RecordPackageVersion);
			if (LauncherFileLib.HadDeletion)
			{
				HadDeletion = true;
			}
			HashSet<string> hashSet = new HashSet<string>();
			hashSet.Add("Base");
			hashSet.Add(VersionInfo.RecordVersion);
			hashSet.Add(VersionInfo.LatestVersion);
			string resDir = $"{UKuroLauncherLibrary.GameSavedDir()}Resources/{VersionInfo.GetPackageVersion()}/{VersionInfo.GetResType()}/";
			if (VersionInfo is ShaderVersionInfo)
			{
				ClearOldShaderDirectories(resDir, hashSet);
			}
			else
			{
				LauncherFileLib.ClearResDirs(resDir, hashSet);
			}
			if (LauncherFileLib.HadDeletion)
			{
				HadDeletion = true;
			}
			LauncherFileLib.ClearResDirs($"{UKuroLauncherLibrary.GameSavedDir()}Resources/{VersionInfo.GetPackageVersion()}/Diff/{VersionInfo.GetResType()}/", hashSet);
			if (LauncherFileLib.HadDeletion)
			{
				HadDeletion = true;
			}
			HasPreAnalyzeClear = true;
		}
	}

	private void ClearOldShaderDirectories(string resDir, ISet<string> retainVersions)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !HasCheckedShaderDirectoryCleanup && UKuroLauncherLibrary.IsFirstIntoLauncher();
		HasCheckedShaderDirectoryCleanup = true;
		string recordVersion = VersionInfo.RecordVersion;
		if (flag && (!UKuroLauncherLibrary.IsStartupMountSuccess() || !Version.TryParse(recordVersion, out Version result) || result.Build < 0 || result.Revision >= 0))
		{
			LauncherLog.Instance.Info("跳过 Shader 旧目录清理：启动挂载或本地版本未确认", ("version", (object)recordVersion));
			return;
		}
		bool flag2 = !flag;
		if (flag2)
		{
			string text = KuroApplication.IniPlatformNameIncludeEditor();
			bool flag3 = ((text == "Android" || text == "IOS") ? true : false);
			flag2 = flag3;
		}
		if (flag2)
		{
			LauncherLog.Instance.Info("跳过同进程 Shader 旧目录清理：无法确认私有 Pak 已停止读取", ("version", (object)recordVersion));
			return;
		}
		TArray<string> val = new TArray<string>();
		UKuroLauncherLibrary.GetMountedPaks(ref val);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (val != null)
		{
			Enumerator<string> enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					hashSet.Add(FullPakPath(current));
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		if (flag)
		{
			string packageVersion = VersionInfo.GetPackageVersion();
			string mountManifestPath = PathMisc.GetMountManifestPath(packageVersion, VersionInfo.GetMountFileName());
			if (!UBlueprintPathsLibrary.FileExists(mountManifestPath))
			{
				LauncherLog.Instance.Info("跳过 Shader 旧目录清理：缺少挂载清单", ("version", (object)recordVersion));
				return;
			}
			string text2 = PathMisc.GetPatchSaveDir() + packageVersion + "/";
			TArray<string> val2 = UKuroStaticLibrary.LoadFileToStringArray(mountManifestPath);
			bool flag4 = false;
			for (int i = 0; i < val2.Num(); i++)
			{
				string text3 = val2.Get(i).Trim();
				if (text3 == "::Del::")
				{
					break;
				}
				if (!(text3 == "::Mount::") && text3.Length != 0)
				{
					string[] array = text3.Split(',');
					string text4 = NormalizeShaderPath(array[0].Trim());
					string[] array2 = text4.Split('/');
					bool flag5 = array2.Length == 3 && array2[1] == recordVersion;
					if (array.Length < 6 || array2.Length != 3 || array2[2].Length == 0 || !string.Equals(array2[0], VersionInfo.GetResType(), StringComparison.OrdinalIgnoreCase) || (!flag5 && !string.Equals(array2[1], "Base", StringComparison.OrdinalIgnoreCase)) || !hashSet.Contains(FullPakPath(text2 + text4 + ".pak")))
					{
						LauncherLog.Instance.Info("跳过 Shader 旧目录清理：挂载清单与本地版本或挂载状态不一致", ("version", (object)recordVersion));
						return;
					}
					flag4 = true;
				}
			}
			if (!flag4)
			{
				LauncherLog.Instance.Info("跳过 Shader 旧目录清理：清单没有已确认挂载的 Shader Pak", ("version", (object)recordVersion));
				return;
			}
		}
		else
		{
			string text5 = FullPakPath(resDir).TrimEnd('/') + "/";
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string item in hashSet)
			{
				if (item.StartsWith(text5, StringComparison.OrdinalIgnoreCase))
				{
					string text = item;
					int length = text5.Length;
					string[] array3 = text.Substring(length, text.Length - length).Split('/');
					if (array3.Length == 2 && Version.TryParse(array3[0], out Version result2) && result2.Build >= 0 && result2.Revision < 0 && array3[1].StartsWith("pakchunk0-", StringComparison.OrdinalIgnoreCase) && array3[1].EndsWith("_P.pak", StringComparison.OrdinalIgnoreCase))
					{
						hashSet2.Add(array3[0]);
					}
				}
			}
			if (hashSet2.Count == 0)
			{
				LauncherLog.Instance.Info("跳过同进程 Shader 旧目录清理：未找到已挂载的 Shader pak0 补丁", ("version", (object)recordVersion));
				return;
			}
			retainVersions.UnionWith(hashSet2);
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("mountedVersions", string.Join(",", hashSet2));
			buffer[1] = ("latestVersion", VersionInfo.LatestVersion);
			instance.Info("同进程清理 Shader 旧目录：保留已挂载 pak0 的版本", buffer);
		}
		TArray<string> directories = UKuroStaticLibrary.GetDirectories(resDir);
		for (int j = 0; j < directories.Num(); j++)
		{
			string text6 = directories.Get(j);
			if (retainVersions.Contains(text6) || !Version.TryParse(text6, out Version result3) || result3.Build < 0 || result3.Revision >= 0)
			{
				continue;
			}
			string text7 = resDir + text6;
			string value = FullPakPath(text7).TrimEnd('/') + "/";
			bool flag6 = false;
			foreach (string item2 in hashSet)
			{
				if (item2.StartsWith(value, StringComparison.OrdinalIgnoreCase))
				{
					flag6 = true;
					break;
				}
			}
			if (flag6)
			{
				LauncherLog.Instance.Info("保留仍有 Pak 挂载的 Shader 旧目录", ("version", (object)text6));
				continue;
			}
			bool flag7 = UKuroLauncherLibrary.DeleteDirectory(text7);
			HadDeletion |= flag7;
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("version", text6);
			buffer2[1] = ("coldStart", flag);
			buffer2[2] = ("success", flag7);
			instance2.Info("清理 Shader 旧目录", buffer2);
		}
		static string FullPakPath(string path)
		{
			return NormalizeShaderPath(UBlueprintPathsLibrary.ConvertRelativePathToFull(NormalizeShaderPath(path), ""));
		}
	}

	private void PostAnalyzeClear()
	{
		if (IsPreDownload)
		{
			return;
		}
		foreach (PakFilePair value in OldPakPairs.Values)
		{
			string text;
			if (value.Pak != null)
			{
				text = value.Pak.FilePath;
			}
			else
			{
				text = ((value.Sig != null) ? value.Sig.FilePath : "");
			}
			if (text == null || text == "")
			{
				continue;
			}
			if (!text.EndsWith(EResFile.PAK.ToEnumString()))
			{
				int num = text.LastIndexOf('.');
				if (num <= 0)
				{
					LauncherLog.Instance.Warn("UnmountPak: tmpPath has no extension, fallback to append.", ("tmpPath", (object)text));
					continue;
				}
				text = text.Substring(0, num) + EResFile.PAK.ToEnumString();
			}
			UKuroPakMountStatic.UnmountPak(text);
			if (value.Pak != null)
			{
				value.Pak.DeleteAll();
			}
			if (value.Sig != null)
			{
				value.Sig.DeleteAll();
			}
		}
		OldPakPairs.Clear();
	}

	private (List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) AnalyzeSpaceInfo()
	{
		List<RequireFileInfo> list = new List<RequireFileInfo>();
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		long num4 = 0L;
		long num5 = 0L;
		long num6 = 0L;
		long num7 = 0L;
		int num8 = 0;
		foreach (PatchParams patchOpParam in PatchOpParams)
		{
			if (!patchOpParam.PatchAlreadyReturned)
			{
				num += patchOpParam.DiffFile.ExpectSize;
				num2 += patchOpParam.DiffFile.GetLocalSize();
				num6 += patchOpParam.DiffFile.ExpectSize;
				num7 += patchOpParam.DiffFile.GetLocalSize();
				if (!patchOpParam.DiffFile.IsCompleteFile())
				{
					list.Add(patchOpParam.DiffFile.GetRequireInfo());
				}
				num8++;
			}
			if (!(VersionInfo is ShaderVersionInfo))
			{
				num4 += patchOpParam.CopySize;
			}
			long num9 = 0L;
			foreach (LocalFileInfo value in patchOpParam.AllDestFiles.Values)
			{
				num9 += value.GetSelfSize();
			}
			long num10;
			if (BaseConfigController.Instance.IsPatchRecoveryEnabled())
			{
				long reusablePatchStageSize = GetReusablePatchStageSize(patchOpParam);
				num10 = Math.Max(0L, patchOpParam.NewRefSize - num9 - reusablePatchStageSize);
				if (reusablePatchStageSize > 0)
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("hp", UBlueprintPathsLibrary.GetCleanFilename(patchOpParam.DiffFile.FilePath));
					buffer[1] = ("reusableStageSize", reusablePatchStageSize);
					buffer[2] = ("thisPatchNeedSpace", num10);
					instance.Info("[PatchTask] 空间分析抵扣当前任务暂存产物", buffer);
				}
			}
			else
			{
				num10 = patchOpParam.NewRefSize - num9;
			}
			num5 += num10;
			if (num3 < num5)
			{
				num3 = num5;
			}
			if (!patchOpParam.PatchAlreadyReturned)
			{
				num5 -= patchOpParam.DiffFile.ExpectSize;
			}
			if (VersionInfo is ShaderVersionInfo)
			{
				continue;
			}
			foreach (LocalFileInfo item3 in patchOpParam.OldModify)
			{
				num5 -= item3.GetSelfSize();
			}
		}
		if (VersionInfo is ShaderVersionInfo)
		{
			foreach (MoveParams moveOpParam in MoveOpParams)
			{
				num4 += moveOpParam.NewFile.ExpectSize;
			}
		}
		foreach (LocalFileInfo download in DownloadList)
		{
			num += download.ExpectSize;
			num2 += download.GetLocalSize();
			list.Add(download.GetRequireInfo());
		}
		long num11 = 0L;
		if (num5 >= 0)
		{
			num11 = num4;
		}
		else
		{
			long num12 = num4 + num5;
			num11 = ((num12 >= 0) ? num12 : 0);
		}
		long item = num + num3 + num11;
		long item2 = num - num2 + num3 + num11;
		SpaceModel.DownloadSize = num;
		SpaceModel.SavedSize = num2;
		SpaceModel.PatchPeak = num3;
		SpaceModel.PatchNetDelta = num5;
		SpaceModel.CopySize = num4;
		long num13 = 0L;
		foreach (PakFilePair value2 in LatestPakPairs.Values)
		{
			num13 += value2.Pak.ExpectSize;
			num6 += value2.Pak.ExpectSize;
			num7 += value2.Pak.GetLocalSize();
			num8++;
			if (value2.Sig != null)
			{
				num13 += value2.Sig.ExpectSize;
				num6 += value2.Sig.ExpectSize;
				num7 += value2.Sig.GetLocalSize();
				num8++;
			}
		}
		return (requireFiles: list, localSavedSize: num2, totalDownloadSize: num, totalNeedSpace: item2, totalDownloadAndPatch: item, allResSize: num13, allFileExpectSize: num6, allFileSavedSize: num7, allFileCount: num8);
	}

	private void AddToPakPairs(string key, LocalFileInfo info, Dictionary<string, PakFilePair> pakMap, int order = 0)
	{
		if (!pakMap.TryGetValue(key, out PakFilePair value))
		{
			value = new PakFilePair();
			value.MountOrder = order;
			pakMap[key] = value;
		}
		if (info.FilePath.EndsWith(EResFile.PAK.ToEnumString()))
		{
			value.Pak = info;
		}
		if (info.FilePath.EndsWith(EResFile.SIG.ToEnumString()))
		{
			value.Sig = info;
		}
		if (info.FilePath.EndsWith(EResFile.UTOC.ToEnumString()))
		{
			value.Utoc = info;
		}
		if (info.FilePath.EndsWith(EResFile.UCAS.ToEnumString()))
		{
			value.Ucas = info;
		}
	}

	private string GetNewPakPairKey(string dirName, string fileName)
	{
		int num = fileName.LastIndexOf('.');
		if (num <= 0)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("dirName", dirName);
			buffer[1] = ("fileName", fileName);
			instance.Warn("GetNewPakPairKey: fileName has no extension, fallback to full name.", buffer);
			return "";
		}
		return $"{VersionInfo.GetResType()}/{dirName}/{fileName.Substring(0, num)}";
	}

	private void CollectAllFilesByVersion(string dir, string localVerDirName, string ver, List<ResFileInfo> files)
	{
		int order = ((localVerDirName == "Base") ? 4 : VersionInfo.GetMountOrder());
		foreach (ResFileInfo file in files)
		{
			DestFileInfo info = new DestFileInfo(file.Name, dir + file.Name, file.Size, PathMisc.GetResFileRoute(ResUri, ver, file.Name), file.Hash);
			string newPakPairKey = GetNewPakPairKey(localVerDirName, file.Name);
			AddToPakPairs(newPakPairKey, info, LatestPakPairs, order);
		}
	}

	private LocalFileInfo? GetFileInfoFromNewPakPairs(string dirName, string fileName)
	{
		string newPakPairKey = GetNewPakPairKey(dirName, fileName);
		if (LatestPakPairs.TryGetValue(newPakPairKey, out PakFilePair value))
		{
			if (fileName.EndsWith(EResFile.PAK.ToEnumString()))
			{
				return value.Pak;
			}
			if (fileName.EndsWith(EResFile.SIG.ToEnumString()))
			{
				return value.Sig;
			}
			if (fileName.EndsWith(EResFile.UTOC.ToEnumString()))
			{
				return value.Utoc;
			}
			if (fileName.EndsWith(EResFile.UCAS.ToEnumString()))
			{
				return value.Ucas;
			}
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("file", fileName);
		buffer[1] = ("dirName", dirName);
		instance.Warn("manifest miss patch file!", buffer);
		return null;
	}

	private LocalFileInfo? ToDelOldFile(string fileName, string filePath)
	{
		LocalFileInfo localFileInfo = new LocalFileInfo(fileName, filePath, 0L);
		if (VersionInfo is ShaderVersionInfo)
		{
			LauncherLog.Instance.Info("保留 Shader 旧文件，跳过本轮删除", ("file", (object)fileName));
			return localFileInfo;
		}
		if (ChunkTool.IsRestartRequiredAfterHotPatchChunk(filePath))
		{
			return localFileInfo;
		}
		if (IsPreDownload)
		{
			return localFileInfo;
		}
		int num = fileName.LastIndexOf('.');
		if (num <= 0)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("fileName", fileName);
			buffer[1] = ("filePath", filePath);
			instance.Warn("ToDelOldFile: fileName has no extension, fallback to full name.", buffer);
			return null;
		}
		string key = fileName.Substring(0, num);
		AddToPakPairs(key, localFileInfo, OldPakPairs);
		return localFileInfo;
	}

	private void DeleteOldDir(string oldDir, bool isBase)
	{
		if (isBase)
		{
			if (!IsPreDownload && UBlueprintPathsLibrary.DirectoryExists(oldDir))
			{
				UKuroLauncherLibrary.DeleteDirectory(oldDir);
			}
			return;
		}
		TArray<string> files = UKuroStaticLibrary.GetFiles(oldDir, "");
		int num = files.Num();
		for (int i = 0; i < num; i++)
		{
			string text = files.Get(i);
			string filePath = oldDir + text;
			ToDelOldFile(text, filePath);
		}
	}

	private void CollectPakDownloadFiles(PakFilePair pakPair)
	{
		if (pakPair.Pak.GetSelfSize() != pakPair.Pak.ExpectSize)
		{
			pakPair.Pak.DeleteSelf();
			DownloadList.Add(pakPair.Pak);
		}
		if (pakPair.Sig != null && pakPair.Sig.GetSelfSize() != pakPair.Sig.ExpectSize)
		{
			pakPair.Sig.DeleteSelf();
			DownloadList.Add(pakPair.Sig);
		}
	}

	private void CollectDownloadFiles(bool isBase)
	{
		if (isBase)
		{
			foreach (KeyValuePair<string, PakFilePair> latestPakPair in LatestPakPairs)
			{
				string key = latestPakPair.Key;
				PakFilePair value = latestPakPair.Value;
				if (key.Contains("/Base/"))
				{
					CollectPakDownloadFiles(value);
				}
			}
			return;
		}
		foreach (KeyValuePair<string, PakFilePair> latestPakPair2 in LatestPakPairs)
		{
			string key2 = latestPakPair2.Key;
			PakFilePair value2 = latestPakPair2.Value;
			if (!key2.Contains("/Base/"))
			{
				CollectPakDownloadFiles(value2);
			}
		}
	}

	private void ClearDiffAndCollectDownload(PatchInfo patch, string oldDir, string newDir, bool isBase, bool preservePatchRecoveryState = false)
	{
		string text = (isBase ? VersionInfo.GetPackageVersion() : VersionInfo.LatestVersion);
		string dirName = (isBase ? "Base" : text);
		if (!preservePatchRecoveryState && patch.DiffFile != null && patch.DiffFile.Size > 0)
		{
			LauncherFileLib.RemoveDownloadFile(PathMisc.GetDiffFilePath(VersionInfo.GetPackageVersion(), isBase ? "Base" : text, VersionInfo.GetResType(), patch.DiffFile.Name));
		}
		foreach (string newFile in patch.NewFiles)
		{
			LocalFileInfo fileInfoFromNewPakPairs = GetFileInfoFromNewPakPairs(dirName, newFile);
			if (fileInfoFromNewPakPairs != null && !fileInfoFromNewPakPairs.IsCompleteFile())
			{
				fileInfoFromNewPakPairs.DeleteSelf();
				DownloadList.Add(fileInfoFromNewPakPairs);
			}
		}
		foreach (string modFile in patch.ModFiles)
		{
			if (!IsPreDownload && !preservePatchRecoveryState && !(VersionInfo is ShaderVersionInfo))
			{
				if (isBase)
				{
					LauncherFileLib.RemoveDownloadFile(oldDir + modFile);
				}
				else
				{
					ToDelOldFile(modFile, oldDir + modFile);
				}
			}
			LocalFileInfo fileInfoFromNewPakPairs2 = GetFileInfoFromNewPakPairs(dirName, modFile);
			if (fileInfoFromNewPakPairs2 != null && !fileInfoFromNewPakPairs2.IsCompleteFile())
			{
				fileInfoFromNewPakPairs2.DeleteSelf();
				DownloadList.Add(fileInfoFromNewPakPairs2);
			}
		}
		if (!IsPreDownload && !preservePatchRecoveryState)
		{
			foreach (string delFile in patch.DelFiles)
			{
				if (VersionInfo is ShaderVersionInfo)
				{
					LauncherLog.Instance.Info("保留 Shader 旧文件，跳过本轮删除", ("file", (object)delFile));
				}
				else if (isBase)
				{
					LauncherFileLib.RemoveDownloadFile(oldDir + delFile);
				}
				else
				{
					ToDelOldFile(delFile, oldDir + delFile);
				}
			}
			{
				foreach (IdenticalPair sameFile in patch.SameFiles)
				{
					LocalFileInfo fileInfoFromNewPakPairs3 = GetFileInfoFromNewPakPairs(dirName, sameFile.DestFile);
					if (fileInfoFromNewPakPairs3 == null)
					{
						continue;
					}
					string text2 = oldDir + sameFile.SrcFile;
					RecordSameFileSource(fileInfoFromNewPakPairs3.FilePath, text2);
					LocalFileInfo localFileInfo = new LocalFileInfo(sameFile.SrcFile, text2, fileInfoFromNewPakPairs3.ExpectSize);
					if (VersionInfo is ShaderVersionInfo)
					{
						if (!fileInfoFromNewPakPairs3.IsCompleteFile())
						{
							if (localFileInfo.IsCompleteFile())
							{
								MoveOpParams.Add(new MoveParams(localFileInfo, fileInfoFromNewPakPairs3));
								continue;
							}
							fileInfoFromNewPakPairs3.DeleteSelf();
							DownloadList.Add(fileInfoFromNewPakPairs3);
						}
					}
					else if (isBase)
					{
						if (fileInfoFromNewPakPairs3.IsCompleteFile())
						{
							localFileInfo.DeleteAll();
						}
						else if (UBlueprintPathsLibrary.FileExists(text2))
						{
							UKuroLauncherLibrary.MoveFile(newDir + sameFile.DestFile, text2);
						}
						else if (!fileInfoFromNewPakPairs3.IsCompleteFile())
						{
							fileInfoFromNewPakPairs3.DeleteSelf();
							DownloadList.Add(fileInfoFromNewPakPairs3);
						}
					}
					else if (fileInfoFromNewPakPairs3.IsCompleteFile())
					{
						if (!localFileInfo.IsRestartRequiredAfterHotPatchChunk)
						{
							int num = sameFile.SrcFile.LastIndexOf('.');
							string key;
							if (num <= 0)
							{
								LauncherLog instance = LauncherLog.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("srcFile", sameFile.SrcFile);
								buffer[1] = ("filePath", localFileInfo.FilePath);
								instance.Warn("AnalyzePatch: SrcFile has no extension, fallback to full name.", buffer);
								key = sameFile.SrcFile;
							}
							else
							{
								key = sameFile.SrcFile.Substring(0, num);
							}
							AddToPakPairs(key, localFileInfo, OldPakPairs);
						}
					}
					else if (localFileInfo.IsCompleteFile())
					{
						MoveOpParams.Add(new MoveParams(localFileInfo, fileInfoFromNewPakPairs3));
					}
					else if (!fileInfoFromNewPakPairs3.IsCompleteFile())
					{
						fileInfoFromNewPakPairs3.DeleteSelf();
						DownloadList.Add(fileInfoFromNewPakPairs3);
					}
				}
				return;
			}
		}
		if (!preservePatchRecoveryState)
		{
			return;
		}
		foreach (IdenticalPair sameFile2 in patch.SameFiles)
		{
			LocalFileInfo fileInfoFromNewPakPairs4 = GetFileInfoFromNewPakPairs(dirName, sameFile2.DestFile);
			if (fileInfoFromNewPakPairs4 != null && !fileInfoFromNewPakPairs4.IsCompleteFile())
			{
				fileInfoFromNewPakPairs4.DeleteSelf();
				DownloadList.Add(fileInfoFromNewPakPairs4);
			}
		}
	}

	private void AnalyzePatch(Dictionary<string, List<PatchInfo>> remotePatchMap, string oldVersion, string latestVersion, bool bIsBase, bool bForceDownload = false, bool bRevert = false)
	{
		bool flag = oldVersion == latestVersion;
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("bIsBase", bIsBase);
		buffer[1] = ("oldVersion", oldVersion);
		buffer[2] = ("latestVersion", latestVersion);
		buffer[3] = ("isSameVer", flag);
		buffer[4] = ("bForceDownload", bForceDownload);
		buffer[5] = ("bIsPreDownload", IsPreDownload);
		buffer[6] = ("map", remotePatchMap);
		instance.Info("begin analyze and print the info", buffer);
		if (flag)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("res", VersionInfo.GetResType());
			buffer2[1] = ("preDownload", IsPreDownload);
			instance2.Info("collect all files if local is miss", buffer2);
			CollectDownloadFiles(bIsBase);
			return;
		}
		string resFileDir = PathMisc.GetResFileDir(VersionInfo.GetPackageVersion(), bIsBase ? "Base" : latestVersion, VersionInfo.GetResType());
		string oldDir = PathMisc.GetResFileDir(bIsBase ? oldVersion : VersionInfo.GetPackageVersion(), bIsBase ? "Base" : oldVersion, VersionInfo.GetResType());
		if (!remotePatchMap.TryGetValue(oldVersion, out List<PatchInfo> value))
		{
			value = new List<PatchInfo>();
		}
		if (value.Count <= 0)
		{
			LauncherLog instance3 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("res", VersionInfo.GetResType());
			buffer3[1] = ("preDownload", IsPreDownload);
			instance3.Info("there is no diff info at remote. clear old dir and collect all new files.", buffer3);
			DeleteOldDir(oldDir, bIsBase);
			CollectDownloadFiles(bIsBase);
			return;
		}
		LauncherLog instance4 = LauncherLog.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
		buffer4[0] = ("diffCount", value.Count);
		buffer4[1] = ("forceDownload", bForceDownload);
		buffer4[2] = ("res", VersionInfo.GetResType());
		buffer4[3] = ("preDownload", IsPreDownload);
		instance4.Info("1st. use bin patch or not?", buffer4);
		foreach (PatchInfo item in value)
		{
			PatchInfo patchInfo = item;
			_ = patchInfo.Group;
			if (!patchInfo.Group)
			{
				continue;
			}
			int num = 0;
			Dictionary<string, LocalFileInfo> dictionary = new Dictionary<string, LocalFileInfo>();
			List<LocalFileInfo> list = new List<LocalFileInfo>();
			if (UBlueprintPathsLibrary.DirectoryExists(oldDir))
			{
				foreach (string modFile in patchInfo.ModFiles)
				{
					LocalFileInfo fileInfoFromNewPakPairs = GetFileInfoFromNewPakPairs(bIsBase ? "Base" : latestVersion, modFile);
					if (fileInfoFromNewPakPairs == null)
					{
						continue;
					}
					dictionary[modFile] = fileInfoFromNewPakPairs;
					string filePath = oldDir + modFile;
					LocalFileInfo localFileInfo = new LocalFileInfo(modFile, filePath, 0L);
					if (localFileInfo.IsCompleteFile())
					{
						num++;
						if (!localFileInfo.IsRestartRequiredAfterHotPatchChunk)
						{
							list.Add(localFileInfo);
						}
					}
				}
			}
			foreach (string newFile in patchInfo.NewFiles)
			{
				LocalFileInfo fileInfoFromNewPakPairs2 = GetFileInfoFromNewPakPairs(bIsBase ? "Base" : latestVersion, newFile);
				if (fileInfoFromNewPakPairs2 != null)
				{
					dictionary[newFile] = fileInfoFromNewPakPairs2;
				}
			}
			long num2 = 0L;
			if (!IsPreDownload)
			{
				foreach (IdenticalPair sameFile in patchInfo.SameFiles)
				{
					LocalFileInfo fileInfoFromNewPakPairs3 = GetFileInfoFromNewPakPairs(bIsBase ? "Base" : latestVersion, sameFile.DestFile);
					if (fileInfoFromNewPakPairs3 != null)
					{
						string text = oldDir + sameFile.SrcFile;
						LocalFileInfo localFileInfo2 = new LocalFileInfo(sameFile.SrcFile, text, fileInfoFromNewPakPairs3.ExpectSize);
						if (!fileInfoFromNewPakPairs3.IsCompleteFile() && localFileInfo2.IsCompleteFile() && ChunkTool.IsRestartRequiredAfterHotPatchChunk(text))
						{
							num2 += fileInfoFromNewPakPairs3.ExpectSize;
						}
					}
				}
			}
			DestFileInfo destFileInfo = null;
			string latestVersion2 = (bRevert ? oldVersion : latestVersion);
			if (patchInfo.DiffFile != null && patchInfo.DiffFile.Size > 0)
			{
				string diffFilePath = PathMisc.GetDiffFilePath(VersionInfo.GetPackageVersion(), bIsBase ? "Base" : latestVersion, VersionInfo.GetResType(), patchInfo.DiffFile.Name);
				string resFileRoute = PathMisc.GetResFileRoute(ResUri, latestVersion2, patchInfo.DiffFile.Name);
				destFileInfo = new DestFileInfo(patchInfo.DiffFile.Name, diffFilePath, patchInfo.DiffFile.Size, resFileRoute, patchInfo.DiffFile.Hash);
			}
			PatchParams patchParams = null;
			bool flag2 = false;
			bool flag3 = false;
			if (destFileInfo != null)
			{
				string cleanFilename = UBlueprintPathsLibrary.GetCleanFilename(destFileInfo.FilePath);
				AnalyzedPatchTaskHpNames.Add(cleanFilename);
				flag3 = GetPatchTaskSnapshotStatus(cleanFilename, out PatchTaskRecord _) == PatchTaskLoadStatus.ReadFailed;
				PatchParams currentOperation = new PatchParams(destFileInfo, oldDir, resFileDir, list, dictionary, num2, patchInfo.NewRefSize);
				if (TryRestorePatchOperation(currentOperation, patchInfo, out PatchParams restoredOperation) && restoredOperation != null)
				{
					patchParams = restoredOperation;
					flag2 = true;
					PatchOpParams.Add(patchParams);
					LauncherLog instance5 = LauncherLog.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer5 = default;
					buffer5[0] = ("group", patchInfo.GroupName);
					buffer5[1] = ("hp", UBlueprintPathsLibrary.GetCleanFilename(destFileInfo.FilePath));
					buffer5[2] = ("oldFileCount", num);
					buffer5[3] = ("forceDownload", bForceDownload);
					instance5.Info("[PatchTask] 分析阶段已恢复 Patch 任务，跳过直下判定", buffer5);
				}
			}
			if (!flag2 & flag3)
			{
				LauncherLog instance6 = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer6 = default;
				buffer6[0] = ("group", patchInfo.GroupName);
				buffer6[1] = ("res", VersionInfo.GetResType());
				buffer6[2] = ("preDownload", IsPreDownload);
				instance6.Warn("[PatchTask] 任务记录读取失败，保留 hp 与暂存目录，本组改走普通下载", buffer6);
				ClearDiffAndCollectDownload(patchInfo, oldDir, resFileDir, bIsBase, preservePatchRecoveryState: true);
				continue;
			}
			if (!flag2)
			{
				if (bForceDownload)
				{
					LauncherLog instance7 = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer7 = default;
					buffer7[0] = ("group", patchInfo.GroupName);
					buffer7[1] = ("res", VersionInfo.GetResType());
					buffer7[2] = ("preDownload", IsPreDownload);
					instance7.Info("force download, clear diff and collect miss files.", buffer7);
					ClearDiffAndCollectDownload(patchInfo, oldDir, resFileDir, bIsBase);
					continue;
				}
				bool flag4 = num > 0;
				LauncherLog instance8 = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer8 = default;
				buffer8[0] = ("useDiff", flag4);
				buffer8[1] = ("group", patchInfo.GroupName);
				buffer8[2] = ("res", VersionInfo.GetResType());
				buffer8[3] = ("preDownload", IsPreDownload);
				instance8.Info("2nd. use bin patch or not in each group?", buffer8);
				if (!flag4)
				{
					LauncherLog instance9 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer9 = default;
					buffer9[0] = ("res", VersionInfo.GetResType());
					buffer9[1] = ("preDownload", IsPreDownload);
					instance9.Info("cant use diff, clear diff and collect miss files.", buffer9);
					ClearDiffAndCollectDownload(patchInfo, oldDir, resFileDir, bIsBase);
					continue;
				}
				long copySize = CollectSameFiles();
				if (destFileInfo == null)
				{
					foreach (LocalFileInfo value2 in dictionary.Values)
					{
						DownloadList.Add(value2);
					}
				}
				else
				{
					long num3 = 0L;
					List<LocalFileInfo> list2 = new List<LocalFileInfo>();
					foreach (LocalFileInfo value3 in dictionary.Values)
					{
						if (!value3.IsCompleteFile())
						{
							num3 += value3.ExpectSize;
							list2.Add(value3);
						}
					}
					if (!destFileInfo.IsCompleteFile() && num3 <= patchInfo.DiffFile.Size)
					{
						foreach (LocalFileInfo item2 in list2)
						{
							DownloadList.Add(item2);
						}
						if (!IsPreDownload && !(VersionInfo is ShaderVersionInfo))
						{
							foreach (LocalFileInfo item3 in list)
							{
								if (!item3.IsRestartRequiredAfterHotPatchChunk && UBlueprintPathsLibrary.FileExists(item3.FilePath))
								{
									UKuroLauncherLibrary.DeleteFile(item3.FilePath);
								}
							}
						}
					}
					else
					{
						patchParams = new PatchParams(destFileInfo, oldDir, resFileDir, list, dictionary, copySize, patchInfo.NewRefSize);
						PatchOpParams.Add(patchParams);
					}
				}
			}
			if (flag2 && !IsPreDownload)
			{
				CollectSameFiles();
			}
			if (IsPreDownload)
			{
				continue;
			}
			foreach (string delFile in patchInfo.DelFiles)
			{
				string text2 = oldDir + delFile;
				if (patchParams == null)
				{
					ToDelOldFile(delFile, text2);
				}
				else if (!ChunkTool.IsRestartRequiredAfterHotPatchChunk(text2) && (text2.EndsWith(EResFile.PAK.ToEnumString()) || text2.EndsWith(EResFile.SIG.ToEnumString())))
				{
					patchParams.OldDelete[delFile] = new LocalFileInfo(delFile, text2, 0L);
				}
			}
			long CollectSameFiles()
			{
				long num4 = 0L;
				if (IsPreDownload)
				{
					return num4;
				}
				foreach (IdenticalPair sameFile2 in patchInfo.SameFiles)
				{
					LocalFileInfo fileInfoFromNewPakPairs4 = GetFileInfoFromNewPakPairs(bIsBase ? "Base" : latestVersion, sameFile2.DestFile);
					if (fileInfoFromNewPakPairs4 != null)
					{
						string text3 = oldDir + sameFile2.SrcFile;
						RecordSameFileSource(fileInfoFromNewPakPairs4.FilePath, text3);
						LocalFileInfo localFileInfo3 = new LocalFileInfo(sameFile2.SrcFile, text3, fileInfoFromNewPakPairs4.ExpectSize);
						if (fileInfoFromNewPakPairs4.IsCompleteFile())
						{
							if (!(VersionInfo is ShaderVersionInfo))
							{
								localFileInfo3.DeleteAll();
							}
						}
						else if (localFileInfo3.IsCompleteFile())
						{
							MoveOpParams.Add(new MoveParams(localFileInfo3, fileInfoFromNewPakPairs4));
							if (ChunkTool.IsRestartRequiredAfterHotPatchChunk(text3))
							{
								num4 += fileInfoFromNewPakPairs4.ExpectSize;
							}
						}
						else
						{
							if (!(VersionInfo is ShaderVersionInfo))
							{
								localFileInfo3.DeleteAll();
							}
							fileInfoFromNewPakPairs4.DeleteSelf();
							DownloadList.Add(fileInfoFromNewPakPairs4);
						}
					}
				}
				return num4;
			}
		}
	}

	private void AnalyzePatchLegacy(Dictionary<string, List<PatchInfo>> remotePatchMap, string oldVersion, string latestVersion, bool bIsBase, bool bForceDownload = false, bool bRevert = false)
	{
		bool flag = oldVersion == latestVersion;
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("bIsBase", bIsBase);
		buffer[1] = ("oldVersion", oldVersion);
		buffer[2] = ("latestVersion", latestVersion);
		buffer[3] = ("isSameVer", flag);
		buffer[4] = ("bForceDownload", bForceDownload);
		buffer[5] = ("bIsPreDownload", IsPreDownload);
		buffer[6] = ("map", remotePatchMap);
		instance.Info("begin legacy analyze and print the info", buffer);
		if (flag)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("res", VersionInfo.GetResType());
			buffer2[1] = ("preDownload", IsPreDownload);
			instance2.Info("collect all files if local is miss", buffer2);
			CollectDownloadFiles(bIsBase);
			return;
		}
		string resFileDir = PathMisc.GetResFileDir(VersionInfo.GetPackageVersion(), bIsBase ? "Base" : latestVersion, VersionInfo.GetResType());
		string resFileDir2 = PathMisc.GetResFileDir(bIsBase ? oldVersion : VersionInfo.GetPackageVersion(), bIsBase ? "Base" : oldVersion, VersionInfo.GetResType());
		if (!remotePatchMap.TryGetValue(oldVersion, out List<PatchInfo> value))
		{
			value = new List<PatchInfo>();
		}
		bool flag2 = (value.Count <= 0) | bForceDownload;
		LauncherLog instance3 = LauncherLog.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
		buffer3[0] = ("useDiff", !flag2);
		buffer3[1] = ("diffCount", value.Count);
		buffer3[2] = ("forceDownload", bForceDownload);
		buffer3[3] = ("res", VersionInfo.GetResType());
		buffer3[4] = ("preDownload", IsPreDownload);
		instance3.Info("1st. use bin patch or not?", buffer3);
		if (flag2)
		{
			if (value.Count <= 0)
			{
				LauncherLog instance4 = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("res", VersionInfo.GetResType());
				buffer4[1] = ("preDownload", IsPreDownload);
				instance4.Info("there is no diff info at remote. clear old dir and collect all new files.", buffer4);
				DeleteOldDir(resFileDir2, bIsBase);
				CollectDownloadFiles(bIsBase);
				return;
			}
			LauncherLog instance5 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
			buffer5[0] = ("res", VersionInfo.GetResType());
			buffer5[1] = ("preDownload", IsPreDownload);
			instance5.Info("force download, clear diff and collect miss files.", buffer5);
			{
				foreach (PatchInfo item in value)
				{
					ClearDiffAndCollectDownload(item, resFileDir2, resFileDir, bIsBase);
				}
				return;
			}
		}
		foreach (PatchInfo item2 in value)
		{
			_ = item2.Group;
			if (!item2.Group)
			{
				continue;
			}
			bool flag3 = true;
			int num = 0;
			Dictionary<string, LocalFileInfo> dictionary = new Dictionary<string, LocalFileInfo>();
			List<LocalFileInfo> list = new List<LocalFileInfo>();
			if (UBlueprintPathsLibrary.DirectoryExists(resFileDir2))
			{
				foreach (string modFile in item2.ModFiles)
				{
					LocalFileInfo fileInfoFromNewPakPairs = GetFileInfoFromNewPakPairs(bIsBase ? "Base" : latestVersion, modFile);
					if (fileInfoFromNewPakPairs == null)
					{
						continue;
					}
					dictionary[modFile] = fileInfoFromNewPakPairs;
					string filePath = resFileDir2 + modFile;
					LocalFileInfo localFileInfo = new LocalFileInfo(modFile, filePath, 0L);
					if (localFileInfo.IsCompleteFile())
					{
						num++;
						if (!localFileInfo.IsRestartRequiredAfterHotPatchChunk)
						{
							list.Add(localFileInfo);
						}
					}
				}
			}
			flag3 = num > 0;
			LauncherLog instance6 = LauncherLog.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer6 = default;
			buffer6[0] = ("useDiff", flag3);
			buffer6[1] = ("group", item2.GroupName);
			buffer6[2] = ("res", VersionInfo.GetResType());
			buffer6[3] = ("preDownload", IsPreDownload);
			instance6.Info("2nd. use bin patch or not in each group?", buffer6);
			if (!flag3)
			{
				LauncherLog instance7 = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer7 = default;
				buffer7[0] = ("res", VersionInfo.GetResType());
				buffer7[1] = ("preDownload", IsPreDownload);
				instance7.Info("cant use diff, clear diff and collect miss files.", buffer7);
				ClearDiffAndCollectDownload(item2, resFileDir2, resFileDir, bIsBase);
				continue;
			}
			foreach (string newFile in item2.NewFiles)
			{
				LocalFileInfo fileInfoFromNewPakPairs2 = GetFileInfoFromNewPakPairs(bIsBase ? "Base" : latestVersion, newFile);
				if (fileInfoFromNewPakPairs2 != null)
				{
					dictionary[newFile] = fileInfoFromNewPakPairs2;
				}
			}
			long num2 = 0L;
			PatchParams patchParams = null;
			if (!IsPreDownload)
			{
				foreach (IdenticalPair sameFile in item2.SameFiles)
				{
					LocalFileInfo fileInfoFromNewPakPairs3 = GetFileInfoFromNewPakPairs(bIsBase ? "Base" : latestVersion, sameFile.DestFile);
					if (fileInfoFromNewPakPairs3 == null)
					{
						continue;
					}
					string text = resFileDir2 + sameFile.SrcFile;
					RecordSameFileSource(fileInfoFromNewPakPairs3.FilePath, text);
					LocalFileInfo localFileInfo2 = new LocalFileInfo(sameFile.SrcFile, text, fileInfoFromNewPakPairs3.ExpectSize);
					if (fileInfoFromNewPakPairs3.IsCompleteFile())
					{
						if (!(VersionInfo is ShaderVersionInfo))
						{
							localFileInfo2.DeleteAll();
						}
						continue;
					}
					if (localFileInfo2.IsCompleteFile())
					{
						MoveOpParams.Add(new MoveParams(localFileInfo2, fileInfoFromNewPakPairs3));
						if (ChunkTool.IsRestartRequiredAfterHotPatchChunk(text))
						{
							num2 += fileInfoFromNewPakPairs3.ExpectSize;
						}
						continue;
					}
					if (!(VersionInfo is ShaderVersionInfo))
					{
						localFileInfo2.DeleteAll();
					}
					fileInfoFromNewPakPairs3.DeleteSelf();
					DownloadList.Add(fileInfoFromNewPakPairs3);
				}
			}
			if (item2.DiffFile != null && item2.DiffFile.Size > 0)
			{
				string diffFilePath = PathMisc.GetDiffFilePath(VersionInfo.GetPackageVersion(), bIsBase ? "Base" : latestVersion, VersionInfo.GetResType(), item2.DiffFile.Name);
				string resFileRoute = PathMisc.GetResFileRoute(ResUri, bRevert ? oldVersion : latestVersion, item2.DiffFile.Name);
				DestFileInfo destFileInfo = new DestFileInfo(item2.DiffFile.Name, diffFilePath, item2.DiffFile.Size, resFileRoute, item2.DiffFile.Hash);
				long num3 = 0L;
				List<LocalFileInfo> list2 = new List<LocalFileInfo>();
				foreach (LocalFileInfo value2 in dictionary.Values)
				{
					if (!value2.IsCompleteFile())
					{
						num3 += value2.ExpectSize;
						list2.Add(value2);
					}
				}
				if (!destFileInfo.IsCompleteFile() && num3 <= item2.DiffFile.Size)
				{
					foreach (LocalFileInfo item3 in list2)
					{
						DownloadList.Add(item3);
					}
					if (!IsPreDownload && !(VersionInfo is ShaderVersionInfo))
					{
						foreach (LocalFileInfo item4 in list)
						{
							if (!item4.IsRestartRequiredAfterHotPatchChunk && UBlueprintPathsLibrary.FileExists(item4.FilePath))
							{
								UKuroLauncherLibrary.DeleteFile(item4.FilePath);
							}
						}
					}
				}
				else
				{
					patchParams = new PatchParams(destFileInfo, resFileDir2, resFileDir, list, dictionary, num2, item2.NewRefSize);
					PatchOpParams.Add(patchParams);
				}
			}
			else
			{
				foreach (LocalFileInfo value3 in dictionary.Values)
				{
					DownloadList.Add(value3);
				}
			}
			if (IsPreDownload)
			{
				continue;
			}
			foreach (string delFile in item2.DelFiles)
			{
				string text2 = resFileDir2 + delFile;
				if (patchParams == null)
				{
					ToDelOldFile(delFile, text2);
				}
				else if (!ChunkTool.IsRestartRequiredAfterHotPatchChunk(text2) && (text2.EndsWith(EResFile.PAK.ToEnumString()) || text2.EndsWith(EResFile.SIG.ToEnumString())))
				{
					patchParams.OldDelete[delFile] = new LocalFileInfo(delFile, text2, 0L);
				}
			}
		}
	}

	private void ResetCache()
	{
		LatestVersion = VersionInfo.LatestVersion;
		ManifestRoute = "";
		ManifestSavePath = "";
	}
}
