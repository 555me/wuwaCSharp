using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.DiffPatch.Update;

public class DiffUpdate
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CDownloadManifests_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public object result;

			public _003C_003Ec__DisplayClass28_0 _003C_003E4__this;

			public Func<UniTask<IDoResult>> doFunc;

			private bool _003Cr_003E5__2;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter<IDoResult> _003C_003Eu__2;

			private Awaiter _003C_003Eu__3;

			private void MoveNext()
			{
				//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
				//IL_01db: Unknown result type (might be due to invalid IL or missing references)
				//IL_0272: Unknown result type (might be due to invalid IL or missing references)
				//IL_0277: Unknown result type (might be due to invalid IL or missing references)
				//IL_027f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0190: Unknown result type (might be due to invalid IL or missing references)
				//IL_0195: Unknown result type (might be due to invalid IL or missing references)
				//IL_0199: Unknown result type (might be due to invalid IL or missing references)
				//IL_019e: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
				//IL_012b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0130: Unknown result type (might be due to invalid IL or missing references)
				//IL_0138: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
				//IL_0237: Unknown result type (might be due to invalid IL or missing references)
				//IL_023c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0240: Unknown result type (might be due to invalid IL or missing references)
				//IL_0245: Unknown result type (might be due to invalid IL or missing references)
				//IL_0110: Unknown result type (might be due to invalid IL or missing references)
				//IL_0112: Unknown result type (might be due to invalid IL or missing references)
				//IL_025a: Unknown result type (might be due to invalid IL or missing references)
				//IL_025c: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass28_0 obj = _003C_003E4__this;
				IDoResult doResult;
				try
				{
					string text = default;
					Awaiter<IDoResult> val2;
					Awaiter val;
					UniTask val4;
					switch (num)
					{
					default:
					{
						EDownloadState eDownloadState = EDownloadState.None;
						int value = 0;
						if (result != null)
						{
							IDownloadResult downloadResult = result as IDownloadResult;
							_ = downloadResult.DownloadState;
							eDownloadState = downloadResult.DownloadState;
							_ = downloadResult.HttpCode;
							value = downloadResult.HttpCode;
						}
						text = ((eDownloadState == EDownloadState.HttpError) ? (LauncherTextLib.DownloadStateFormat(eDownloadState) + $"(http code: {value})") : LauncherTextLib.DownloadStateFormat(eDownloadState));
						_003Cr_003E5__2 = false;
						if (obj._003C_003E4__this.UiEvent != null)
						{
							goto case 0;
						}
						goto IL_0182;
					}
					case 0:
						try
						{
							Awaiter<bool> val3;
							if (num != 0)
							{
								val3 = obj._003C_003E4__this.UiEvent.ShowDialog(true, "HotFixTipsTitle", "DownloadIndexFileFailed", "HotFixQuit", "HotFixRetry", null, text).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CDownloadManifests_003Eb__0_003Ed>(ref val3, ref this);
									return;
								}
							}
							else
							{
								val3 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
							}
							bool flag = val3.GetResult();
							_003Cr_003E5__2 = flag;
						}
						catch (Exception item)
						{
							LauncherLog.Instance.Error("弹窗异常（下载Index文件失败）", ("exception", (object)item));
						}
						goto IL_0182;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ea;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_028e;
						}
						IL_0182:
						if (_003Cr_003E5__2)
						{
							val2 = doFunc().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDoResult>, _003C_003CDownloadManifests_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_01ea;
						}
						obj.success = false;
						if (obj._003C_003E4__this.UpdateType == EUpdateType.NormalUpdate)
						{
							AppUtil.QuitGame("DownloadIndexFile failed");
						}
						if (obj._003C_003E4__this.UiEvent == null)
						{
							break;
						}
						val4 = obj._003C_003E4__this.UiEvent.WaitFrame();
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CDownloadManifests_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_028e;
						IL_01ea:
						doResult = val2.GetResult();
						goto end_IL_000e;
						IL_028e:
						val.GetResult();
						break;
					}
					doResult = new IDoResult
					{
						Success = true
					};
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(doResult);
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
		private struct _003C_003CDownloadManifests_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass28_0 _003C_003E4__this;

			private Awaiter<IDownloadResult> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass28_0 obj = _003C_003E4__this;
				IDoResult result2;
				try
				{
					Awaiter<IDownloadResult> val;
					if (num != 0)
					{
						val = obj._003C_003E4__this.Downloader.RequestFiles(obj.requests, bRestUrl: true, 3).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDownloadResult>, _003C_003CDownloadManifests_003Eb__1_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IDownloadResult result = val.GetResult();
					result2 = new IDoResult
					{
						Success = result.Success,
						Others = result
					};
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

		public DiffUpdate _003C_003E4__this;

		public bool success;

		public List<RequestFileInfo> requests;

		[AsyncStateMachine(typeof(_003C_003CDownloadManifests_003Eb__0_003Ed))]
		internal UniTask<IDoResult> _003CDownloadManifests_003Eb__0(object? result, Func<UniTask<IDoResult>> doFunc)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CDownloadManifests_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj.result = result;
			obj.doFunc = doFunc;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CDownloadManifests_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CDownloadManifests_003Eb__1_003Ed))]
		internal UniTask<IDoResult> _003CDownloadManifests_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CDownloadManifests_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CDownloadManifests_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public float lastProgress;

		public DiffUpdate _003C_003E4__this;

		public long totalSize;

		public int totalFiles;

		public int completedFiles;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass38_1
	{
		public long mergeOffset;

		public long packageSize;

		public int fileOffset;

		public _003C_003Ec__DisplayClass38_0 CS_0024_003C_003E8__locals1;

		internal void _003CExecutePatch_003Eb__1(long current)
		{
			CS_0024_003C_003E8__locals1._003CExecutePatch_003Eg__UpdatePatchProgress_007C0(((CS_0024_003C_003E8__locals1.totalSize > 0) ? (0.8f * Math.Min(1f, (float)(mergeOffset + Math.Min(current, packageSize)) / (float)CS_0024_003C_003E8__locals1.totalSize)) : 0.8f) + ((CS_0024_003C_003E8__locals1.totalFiles > 0) ? (0.19f * (float)CS_0024_003C_003E8__locals1.completedFiles / (float)CS_0024_003C_003E8__locals1.totalFiles) : 0.19f));
		}

		internal void _003CExecutePatch_003Eb__2(int current, int total)
		{
			CS_0024_003C_003E8__locals1.completedFiles = Math.Min(CS_0024_003C_003E8__locals1.totalFiles, fileOffset + current);
			CS_0024_003C_003E8__locals1._003CExecutePatch_003Eg__UpdatePatchProgress_007C0(((CS_0024_003C_003E8__locals1.totalSize > 0) ? (0.8f * (float)(mergeOffset + packageSize) / (float)CS_0024_003C_003E8__locals1.totalSize) : 0.8f) + ((CS_0024_003C_003E8__locals1.totalFiles > 0) ? (0.19f * (float)CS_0024_003C_003E8__locals1.completedFiles / (float)CS_0024_003C_003E8__locals1.totalFiles) : 0.19f));
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CExecutePatchLegacy_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public object result;

			public _003C_003Ec__DisplayClass39_0 _003C_003E4__this;

			public Func<UniTask<IDoResult>> doFunc;

			private bool _003Cr_003E5__2;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter<IDoResult> _003C_003Eu__2;

			private Awaiter _003C_003Eu__3;

			private void MoveNext()
			{
				//IL_017a: Unknown result type (might be due to invalid IL or missing references)
				//IL_017f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0187: Unknown result type (might be due to invalid IL or missing references)
				//IL_021e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0223: Unknown result type (might be due to invalid IL or missing references)
				//IL_022b: Unknown result type (might be due to invalid IL or missing references)
				//IL_013c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0141: Unknown result type (might be due to invalid IL or missing references)
				//IL_0145: Unknown result type (might be due to invalid IL or missing references)
				//IL_014a: Unknown result type (might be due to invalid IL or missing references)
				//IL_015f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0161: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
				//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
				//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0092: Unknown result type (might be due to invalid IL or missing references)
				//IL_0097: Unknown result type (might be due to invalid IL or missing references)
				//IL_009b: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_0206: Unknown result type (might be due to invalid IL or missing references)
				//IL_0208: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass39_0 obj = _003C_003E4__this;
				IDoResult doResult;
				try
				{
					EKuroPatchResult eKuroPatchResult = default;
					Awaiter<IDoResult> val2;
					Awaiter val;
					UniTask val4;
					switch (num)
					{
					default:
						eKuroPatchResult = (EKuroPatchResult)result;
						_003Cr_003E5__2 = false;
						if (obj._003C_003E4__this.UiEvent != null)
						{
							goto case 0;
						}
						goto IL_0127;
					case 0:
						try
						{
							Awaiter<bool> val3;
							if (num != 0)
							{
								val3 = obj._003C_003E4__this.UiEvent.ShowDialog(true, "HotFixTipsTitle", "BinPatchFailed", "HotFixQuit", "HotFixRetry", null, Enum.GetName(typeof(EKuroPatchResult), eKuroPatchResult) ?? "").GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CExecutePatchLegacy_003Eb__1_003Ed>(ref val3, ref this);
									return;
								}
							}
							else
							{
								val3 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
							}
							bool flag = val3.GetResult();
							_003Cr_003E5__2 = flag;
						}
						catch (Exception item)
						{
							LauncherLog.Instance.Error("弹窗异常（二进制Patch失败）", ("exception", (object)item));
						}
						goto IL_0127;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0196;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_023a;
						}
						IL_0127:
						if (_003Cr_003E5__2)
						{
							obj.bNew = false;
							val2 = doFunc().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDoResult>, _003C_003CExecutePatchLegacy_003Eb__1_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_0196;
						}
						obj.success = false;
						if (obj._003C_003E4__this.UpdateType == EUpdateType.NormalUpdate)
						{
							AppUtil.QuitGame("bin patch failed");
						}
						if (obj._003C_003E4__this.UiEvent == null)
						{
							break;
						}
						val4 = obj._003C_003E4__this.UiEvent.WaitFrame();
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CExecutePatchLegacy_003Eb__1_003Ed>(ref val, ref this);
							return;
						}
						goto IL_023a;
						IL_0196:
						doResult = val2.GetResult();
						goto end_IL_000e;
						IL_023a:
						val.GetResult();
						break;
					}
					doResult = new IDoResult
					{
						Success = true
					};
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(doResult);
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

		public long curSize;

		public bool bNew;

		public long lastSize;

		public long totalSize;

		public DiffUpdate _003C_003E4__this;

		public bool success;

		public Action<long> cb;

		public List<LocalFileInfo> list;

		internal void _003CExecutePatchLegacy_003Eb__0(long cur)
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			if ((cur < curSize) & bNew)
			{
				lastSize += curSize;
			}
			curSize = cur;
			float num = (float)((double)(lastSize + curSize) / (double)totalSize);
			LauncherLog.Instance.Debug("patch 进度", ("progress", (object)num));
			string text = (num * 100f).ToString("F0") ?? "";
			if (_003C_003E4__this.UiEvent != null)
			{
				_003C_003E4__this.UiEvent.UpdateProgress(true, num, "BinPatchProgress", text);
			}
			if (_003C_003E4__this.UiEvent != null && _003C_003E4__this.UiEvent.IsCompatible())
			{
				_003C_003E4__this.UiEvent.UpdatePatchProgress(0L, lastSize + curSize, totalSize, 0L);
			}
		}

		[AsyncStateMachine(typeof(_003C_003CExecutePatchLegacy_003Eb__1_003Ed))]
		internal UniTask<IDoResult> _003CExecutePatchLegacy_003Eb__1(object? result, Func<UniTask<IDoResult>> doFunc)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CExecutePatchLegacy_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj.result = result;
			obj.doFunc = doFunc;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CExecutePatchLegacy_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_1
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CExecutePatchLegacy_003Eb__2_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass39_1 _003C_003E4__this;

			private Awaiter<(bool, EKuroPatchResult, List<LocalFileInfo>)> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass39_1 obj = _003C_003E4__this;
				IDoResult result;
				try
				{
					Awaiter<(bool, EKuroPatchResult, List<LocalFileInfo>)> val;
					if (num != 0)
					{
						val = obj.item.ExecutePatch(obj.CS_0024_003C_003E8__locals1.cb).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, EKuroPatchResult, List<LocalFileInfo>)>, _003C_003CExecutePatchLegacy_003Eb__2_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					var (flag, eKuroPatchResult, collection) = val.GetResult();
					if (flag)
					{
						obj.CS_0024_003C_003E8__locals1.list.AddRange(collection);
					}
					result = new IDoResult
					{
						Success = flag,
						Others = eKuroPatchResult
					};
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

		public ResPackageInfo item;

		public _003C_003Ec__DisplayClass39_0 CS_0024_003C_003E8__locals1;

		[AsyncStateMachine(typeof(_003C_003CExecutePatchLegacy_003Eb__2_003Ed))]
		internal UniTask<IDoResult> _003CExecutePatchLegacy_003Eb__2()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CExecutePatchLegacy_003Eb__2_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CExecutePatchLegacy_003Eb__2_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass41_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CMoveSameFiles_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass41_0 _003C_003E4__this;

			public Func<IDoResult> doFunc;

			private bool _003Cr_003E5__2;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_0181: Unknown result type (might be due to invalid IL or missing references)
				//IL_0186: Unknown result type (might be due to invalid IL or missing references)
				//IL_018e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0097: Unknown result type (might be due to invalid IL or missing references)
				//IL_009c: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_0146: Unknown result type (might be due to invalid IL or missing references)
				//IL_014b: Unknown result type (might be due to invalid IL or missing references)
				//IL_014f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0154: Unknown result type (might be due to invalid IL or missing references)
				//IL_007c: Unknown result type (might be due to invalid IL or missing references)
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0169: Unknown result type (might be due to invalid IL or missing references)
				//IL_016b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass41_0 obj = _003C_003E4__this;
				IDoResult result2;
				try
				{
					Awaiter val;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_019d;
						}
						_003Cr_003E5__2 = false;
						if (obj._003C_003E4__this.UiEvent == null)
						{
							goto IL_00ed;
						}
					}
					try
					{
						Awaiter<bool> val2;
						if (num != 0)
						{
							val2 = obj._003C_003E4__this.UiEvent.ShowDialog(true, "HotFixTipsTitle", "MoveFilesFailed", "HotFixQuit", "HotFixRetry", null).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CMoveSameFiles_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
						}
						else
						{
							val2 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						bool result = val2.GetResult();
						_003Cr_003E5__2 = result;
					}
					catch (Exception item)
					{
						LauncherLog.Instance.Error("弹窗异常（移动文件失败）", ("exception", (object)item));
					}
					goto IL_00ed;
					IL_00ed:
					if (!_003Cr_003E5__2)
					{
						obj.success = false;
						if (obj._003C_003E4__this.UpdateType == EUpdateType.NormalUpdate)
						{
							AppUtil.QuitGame("move file failed");
						}
						if (obj._003C_003E4__this.UiEvent != null)
						{
							UniTask val3 = obj._003C_003E4__this.UiEvent.WaitFrame();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CMoveSameFiles_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_019d;
						}
						goto IL_01a4;
					}
					result2 = doFunc();
					goto end_IL_000e;
					IL_01a4:
					result2 = new IDoResult
					{
						Success = true
					};
					goto end_IL_000e;
					IL_019d:
					val.GetResult();
					goto IL_01a4;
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

		public DiffUpdate _003C_003E4__this;

		public bool success;

		[AsyncStateMachine(typeof(_003C_003CMoveSameFiles_003Eb__0_003Ed))]
		internal UniTask<IDoResult> _003CMoveSameFiles_003Eb__0(object? result, Func<IDoResult> doFunc)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CMoveSameFiles_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj.doFunc = doFunc;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CMoveSameFiles_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass41_1
	{
		public ResPackageInfo item;

		public _003C_003Ec__DisplayClass41_0 CS_0024_003C_003E8__locals1;

		internal IDoResult _003CMoveSameFiles_003Eb__1()
		{
			CS_0024_003C_003E8__locals1.success = item.MoveFiles();
			return new IDoResult
			{
				Success = CS_0024_003C_003E8__locals1.success
			};
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass51_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CForegroundDownload_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass51_0 _003C_003E4__this;

			public object result;

			public Func<UniTask<IDoResult>> doFunc;

			private bool _003Cr_003E5__2;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter<IDoResult> _003C_003Eu__2;

			private Awaiter _003C_003Eu__3;

			private void MoveNext()
			{
				//IL_020f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0214: Unknown result type (might be due to invalid IL or missing references)
				//IL_021c: Unknown result type (might be due to invalid IL or missing references)
				//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
				//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
				//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
				//IL_01da: Unknown result type (might be due to invalid IL or missing references)
				//IL_01df: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
				//IL_016c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0171: Unknown result type (might be due to invalid IL or missing references)
				//IL_0179: Unknown result type (might be due to invalid IL or missing references)
				//IL_012e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0133: Unknown result type (might be due to invalid IL or missing references)
				//IL_0137: Unknown result type (might be due to invalid IL or missing references)
				//IL_013c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0278: Unknown result type (might be due to invalid IL or missing references)
				//IL_027d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0281: Unknown result type (might be due to invalid IL or missing references)
				//IL_0286: Unknown result type (might be due to invalid IL or missing references)
				//IL_0151: Unknown result type (might be due to invalid IL or missing references)
				//IL_0153: Unknown result type (might be due to invalid IL or missing references)
				//IL_029b: Unknown result type (might be due to invalid IL or missing references)
				//IL_029d: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass51_0 obj = _003C_003E4__this;
				IDoResult doResult;
				try
				{
					string text = default;
					Awaiter<IDoResult> val2;
					Awaiter val;
					UniTask val4;
					switch (num)
					{
					default:
						if (obj._003C_003E4__this.UpdateType == EUpdateType.NormalUpdate || !obj._003C_003E4__this.IsStopped)
						{
							EDownloadState eDownloadState = EDownloadState.None;
							int num2 = 0;
							if (result != null)
							{
								IDownloadResult obj2 = result as IDownloadResult;
								eDownloadState = obj2?.DownloadState ?? eDownloadState;
								num2 = obj2?.HttpCode ?? num2;
							}
							text = ((eDownloadState == EDownloadState.HttpError) ? (LauncherTextLib.DownloadStateFormat(eDownloadState) + $"(http code: {num2})") : LauncherTextLib.DownloadStateFormat(eDownloadState));
							if (eDownloadState == EDownloadState.NotEnoughSpace)
							{
								obj._003C_003E4__this.InvokeSpaceNotEnoughHandlers(0L, 0L, isRetry: false);
							}
							_003Cr_003E5__2 = false;
							if (obj._003C_003E4__this.UiEvent != null)
							{
								goto case 0;
							}
							goto IL_01c3;
						}
						obj.success = false;
						doResult = new IDoResult
						{
							Success = true
						};
						goto end_IL_000e;
					case 0:
						try
						{
							Awaiter<bool> val3;
							if (num != 0)
							{
								val3 = obj._003C_003E4__this.UiEvent.ShowDialog(true, "HotFixTipsTitle", "DownloadResourcePatchFailed", "HotFixQuit", "HotFixRetry", null, text).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CForegroundDownload_003Eb__1_003Ed>(ref val3, ref this);
									return;
								}
							}
							else
							{
								val3 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
							}
							bool flag = val3.GetResult();
							_003Cr_003E5__2 = flag;
						}
						catch (Exception item)
						{
							LauncherLog.Instance.Error("弹窗异常（下载资源文件失败）", ("exception", (object)item));
						}
						goto IL_01c3;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_022b;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02cf;
						}
						IL_01c3:
						if (_003Cr_003E5__2)
						{
							val2 = doFunc().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDoResult>, _003C_003CForegroundDownload_003Eb__1_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_022b;
						}
						obj.success = false;
						if (obj._003C_003E4__this.UpdateType == EUpdateType.NormalUpdate)
						{
							AppUtil.QuitGame("DownloadResFiles failed");
						}
						if (obj._003C_003E4__this.UiEvent == null)
						{
							break;
						}
						val4 = obj._003C_003E4__this.UiEvent.WaitFrame();
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CForegroundDownload_003Eb__1_003Ed>(ref val, ref this);
							return;
						}
						goto IL_02cf;
						IL_022b:
						doResult = val2.GetResult();
						goto end_IL_000e;
						IL_02cf:
						val.GetResult();
						break;
					}
					doResult = new IDoResult
					{
						Success = true
					};
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(doResult);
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
		private struct _003C_003CForegroundDownload_003Eb__2_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass51_0 _003C_003E4__this;

			private Awaiter<IDownloadResult> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0076: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass51_0 obj = _003C_003E4__this;
				IDoResult result2;
				try
				{
					Awaiter<IDownloadResult> val;
					if (num != 0)
					{
						val = obj._003C_003E4__this.Downloader.RequestFiles(obj.requests, bRestUrl: false, 3, obj.cb, bNeedEvaluate: true).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDownloadResult>, _003C_003CForegroundDownload_003Eb__2_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IDownloadResult result = val.GetResult();
					obj.success = result.Success;
					if (!result.Success)
					{
						string text = LauncherJson.Stringify(result);
						LauncherLog.Instance.Error("下载补丁文件失败!", ("err", (object)text));
						obj.log.s_step_result = text;
						if (obj._003C_003E4__this.ReportEvent != null)
						{
							obj._003C_003E4__this.ReportEvent.Event(obj.log);
						}
					}
					result2 = new IDoResult
					{
						Success = result.Success,
						Others = result
					};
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

		public Dictionary<string, long> sizeMap;

		public long totalDownloadSize;

		public long lastUpdateTime;

		public long speedUpdateInterval;

		public long startDownloadTime;

		public long downloadSpeed;

		public DiffUpdate _003C_003E4__this;

		public long lastSavedSize;

		public long totalSize;

		public bool success;

		public List<RequestFileInfo> requests;

		public TProgressType cb;

		public CSharpScript.Launcher.Define.HotPatchLog log;

		internal void _003CForegroundDownload_003Eb__0(string fileName, string showName, long thisTimeReceive, long receiveSize, long savedSize)
		{
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			sizeMap[fileName] = savedSize;
			long num = 0L;
			foreach (KeyValuePair<string, long> item in sizeMap)
			{
				num += item.Value;
			}
			totalDownloadSize += thisTimeReceive;
			long num2 = DateTime.Now.Ticks / 10000;
			long num3 = num2 - lastUpdateTime;
			speedUpdateInterval -= num3;
			if (speedUpdateInterval < 0 && num2 != startDownloadTime)
			{
				speedUpdateInterval = 500L;
				downloadSpeed = totalDownloadSize * 1000 / (num2 - startDownloadTime);
				totalDownloadSize = 0L;
				startDownloadTime = num2;
			}
			lastUpdateTime = num2;
			if (_003C_003E4__this.UiEvent != null)
			{
				long num4 = lastSavedSize + num;
				float rate = (float)(num4 * 100 / totalSize) / 100f;
				_003C_003E4__this.UiEvent.UpdatePatchDownProgress(bNeedWait: false, rate, showName, LauncherTextLib.DownloadSpeedFormat(downloadSpeed), LauncherTextLib.SpaceSizeFormat(num4), LauncherTextLib.SpaceSizeFormat(totalSize));
				if (_003C_003E4__this.UiEvent.IsCompatible())
				{
					_003C_003E4__this.UiEvent.UpdatePatchProgress(thisTimeReceive, num, totalSize, downloadSpeed);
				}
				if (_003C_003E4__this.UiEvent.TryShowNoticeWindowOnce != null)
				{
					string arg = "调用位置: DiffUpdate.ForegroundDownload";
					_003C_003E4__this.UiEvent.TryShowNoticeWindowOnce(totalSize, arg);
				}
			}
		}

		[AsyncStateMachine(typeof(_003C_003CForegroundDownload_003Eb__1_003Ed))]
		internal UniTask<IDoResult> _003CForegroundDownload_003Eb__1(object? result, Func<UniTask<IDoResult>> doFunc)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CForegroundDownload_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj.result = result;
			obj.doFunc = doFunc;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CForegroundDownload_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CForegroundDownload_003Eb__2_003Ed))]
		internal UniTask<IDoResult> _003CForegroundDownload_003Eb__2()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CForegroundDownload_003Eb__2_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CForegroundDownload_003Eb__2_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass52_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUseBgDownload_003Eb__3_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDownloadResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass52_0 _003C_003E4__this;

			private Awaiter<IEvaluateResult> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				//IL_007c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0084: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass52_0 obj = _003C_003E4__this;
				IDownloadResult result2;
				try
				{
					Awaiter<IEvaluateResult> val;
					if (num != 0)
					{
						obj._003C_003E4__this.Downloader = new UrlPrefixDownload();
						val = obj._003C_003E4__this.Downloader.StartEvaluatePrefix(obj.requestList, bNewDownloaderProxy: true, obj.evaluateCb).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IEvaluateResult>, _003C_003CUseBgDownload_003Eb__3_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IEvaluateResult result = val.GetResult();
					obj.bIsCompleteEvaluate = result.Complete;
					obj.startIndex = result.FileIndex;
					obj.evaluateSkipped = result.Skipped;
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("completeEvaluate", obj.bIsCompleteEvaluate);
					buffer[1] = ("startIndex", obj.startIndex);
					buffer[2] = ("fileCount", obj.requestList.Count);
					instance.Info("评估结束", buffer);
					if (obj.startIndex >= obj.requestList.Count)
					{
						obj.allDownloadSuccess = true;
						result2 = new IDownloadResult
						{
							Success = true,
							DownloadState = EDownloadState.Success,
							HttpCode = 0
						};
					}
					else
					{
						result2 = new IDownloadResult
						{
							Success = result.Complete,
							DownloadState = result.DownloadState,
							HttpCode = result.HttpCode
						};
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

		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUseBgDownload_003Eb__4_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass52_0 _003C_003E4__this;

			public string text;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
				//IL_014b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0150: Unknown result type (might be due to invalid IL or missing references)
				//IL_0158: Unknown result type (might be due to invalid IL or missing references)
				//IL_0110: Unknown result type (might be due to invalid IL or missing references)
				//IL_0115: Unknown result type (might be due to invalid IL or missing references)
				//IL_0119: Unknown result type (might be due to invalid IL or missing references)
				//IL_011e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0078: Unknown result type (might be due to invalid IL or missing references)
				//IL_007d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0081: Unknown result type (might be due to invalid IL or missing references)
				//IL_0086: Unknown result type (might be due to invalid IL or missing references)
				//IL_0133: Unknown result type (might be due to invalid IL or missing references)
				//IL_0135: Unknown result type (might be due to invalid IL or missing references)
				//IL_009b: Unknown result type (might be due to invalid IL or missing references)
				//IL_009d: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass52_0 obj = _003C_003E4__this;
				bool result2;
				try
				{
					bool flag;
					Awaiter<bool> val;
					bool result;
					if (num != 0)
					{
						if (num != 1)
						{
							obj._003C_003E4__this.Downloader = null;
							if (obj._003C_003E4__this.UiEvent == null)
							{
								flag = false;
								goto IL_0173;
							}
							if (obj._003C_003E4__this.UpdateType == EUpdateType.PreDownload)
							{
								val = obj._003C_003E4__this.UiEvent.ShowDialog(false, "HotFixTipsTitle", "EvaluateDownloadResourcePatchFailed", null, null, "ConfirmText", text).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CUseBgDownload_003Eb__4_003Ed>(ref val, ref this);
									return;
								}
								goto IL_00d2;
							}
							val = obj._003C_003E4__this.UiEvent.ShowDialog(true, "HotFixTipsTitle", "EvaluateDownloadResourcePatchFailed", "HotFixQuit", "HotFixRetry", null, text).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CUseBgDownload_003Eb__4_003Ed>(ref val, ref this);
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
						goto IL_0170;
					}
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d2;
					IL_00d2:
					result = val.GetResult();
					goto IL_0170;
					IL_0170:
					flag = result;
					goto IL_0173;
					IL_0173:
					result2 = flag;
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
		private struct _003C_003CUseBgDownload_003Eb__7_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDownloadResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass52_0 _003C_003E4__this;

			public bool retry;

			private Awaiter<(int, int)> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_018b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0190: Unknown result type (might be due to invalid IL or missing references)
				//IL_0198: Unknown result type (might be due to invalid IL or missing references)
				//IL_010d: Unknown result type (might be due to invalid IL or missing references)
				//IL_014d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0152: Unknown result type (might be due to invalid IL or missing references)
				//IL_0156: Unknown result type (might be due to invalid IL or missing references)
				//IL_015b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0170: Unknown result type (might be due to invalid IL or missing references)
				//IL_0172: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass52_0 obj = _003C_003E4__this;
				IDownloadResult result;
				try
				{
					Awaiter<(int, int)> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01a7;
					}
					if (obj._003C_003E4__this.BgDownloadOwner == obj.myOwner)
					{
						if (!retry && obj._003C_003E4__this.BgDownloader != null)
						{
							LauncherLog.Instance.Info("退役上一个后台下载器实例", default(ReadOnlySpan<(string, object)>));
							obj._003C_003E4__this.BgDownloader.Cancel();
						}
						obj._003C_003E4__this.BgDownloader = (retry ? obj._003C_003E4__this.BgDownloader : new UKuroBgPrefixDownload());
						val = obj._003C_003E4__this.BackgroundDownload(obj._003C_003E4__this.BgDownloader, obj.prefixList, obj.rDownloadInfoList, obj.bgCb, retry).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, int)>, _003C_003CUseBgDownload_003Eb__7_003Ed>(ref val, ref this);
							return;
						}
						goto IL_01a7;
					}
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("retry", retry);
					buffer[1] = ("updateType", Enum.GetName(typeof(EUpdateType), obj._003C_003E4__this.UpdateType));
					instance.Warn("后台下载已被新流程接管，本流程放弃启动/重试", buffer);
					result = new IDownloadResult
					{
						Success = false,
						DownloadState = EDownloadState.DownloadCanceled,
						HttpCode = 0
					};
					goto end_IL_000e;
					IL_01a7:
					(int, int) result2 = val.GetResult();
					int item = result2.Item1;
					int item2 = result2.Item2;
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("state", Enum.GetName(typeof(EDownloadState), item));
					buffer2[1] = ("httpCode", item2);
					instance2.Info("后台下载结束", buffer2);
					result = new IDownloadResult
					{
						Success = ((byte)item == 7),
						DownloadState = (EDownloadState)item,
						HttpCode = item2
					};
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
		private struct _003C_003CUseBgDownload_003Eb__8_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass52_0 _003C_003E4__this;

			public string text;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
				//IL_00af: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
				//IL_013f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0144: Unknown result type (might be due to invalid IL or missing references)
				//IL_014c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0104: Unknown result type (might be due to invalid IL or missing references)
				//IL_0109: Unknown result type (might be due to invalid IL or missing references)
				//IL_010d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0112: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0071: Unknown result type (might be due to invalid IL or missing references)
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0127: Unknown result type (might be due to invalid IL or missing references)
				//IL_0129: Unknown result type (might be due to invalid IL or missing references)
				//IL_008f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0091: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass52_0 obj = _003C_003E4__this;
				bool result2;
				try
				{
					bool flag;
					Awaiter<bool> val;
					bool result;
					if (num != 0)
					{
						if (num != 1)
						{
							if (obj._003C_003E4__this.UiEvent == null)
							{
								flag = false;
								goto IL_0167;
							}
							if (obj._003C_003E4__this.UpdateType == EUpdateType.PreDownload)
							{
								val = obj._003C_003E4__this.UiEvent.ShowDialog(false, "HotFixTipsTitle", "DownloadResourcePatchFailed", null, null, "ConfirmText", text).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CUseBgDownload_003Eb__8_003Ed>(ref val, ref this);
									return;
								}
								goto IL_00c6;
							}
							val = obj._003C_003E4__this.UiEvent.ShowDialog(true, "HotFixTipsTitle", "DownloadResourcePatchFailed", "HotFixQuit", "HotFixRetry", null, text).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CUseBgDownload_003Eb__8_003Ed>(ref val, ref this);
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
						goto IL_0164;
					}
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c6;
					IL_00c6:
					result = val.GetResult();
					goto IL_0164;
					IL_0164:
					flag = result;
					goto IL_0167;
					IL_0167:
					result2 = flag;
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

		public DiffUpdate _003C_003E4__this;

		public Dictionary<string, long> sizeMap;

		public long totalReceive;

		public long lastTotalDownSize;

		public long totalDownloadSize;

		public long lastUpdateTime;

		public long speedUpdateInterval;

		public long startDownloadTime;

		public long downloadSpeed;

		public long totalFileSize;

		public int progressStep;

		public CSharpScript.Launcher.Define.HotPatchLog slog;

		public long startTime;

		public List<RequestFileInfo> requestList;

		public TProgressType evaluateCb;

		public bool bIsCompleteEvaluate;

		public int startIndex;

		public bool evaluateSkipped;

		public bool allDownloadSuccess;

		public List<RequestFileInfo> pendingRequests;

		public object myOwner;

		public TArray<string> prefixList;

		public TArray<FKuroRequestDownloadInfo> rDownloadInfoList;

		public Action<int, long> bgCb;

		public Action<bool> _003C_003E9__10;

		internal void _003CUseBgDownload_003Eb__1(byte networkType)
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			LauncherLog.Instance.Info("监听到切换网络", ("state", (object)Enum.GetName(typeof(ENetworkType), networkType)));
			if (_003C_003E4__this.IsAllowCellDownload || _003C_003E4__this.LastNetworkType == ENetworkType.Cell || networkType != 3 || _003C_003E4__this.CanceledByNetworkChange)
			{
				return;
			}
			LauncherLog.Instance.Info("因网络切换为蜂窝数据，自动取消了下载，并弹窗提示玩家！", default(ReadOnlySpan<(string, object)>));
			_003C_003E4__this.CanceledByNetworkChange = true;
			_003C_003E4__this.UserAnsweredDialog = false;
			if (_003C_003E4__this.BgDownloader != null)
			{
				_003C_003E4__this.BgDownloader.Cancel();
			}
			if (_003C_003E4__this.Downloader != null)
			{
				_003C_003E4__this.Downloader.CancelDownload();
			}
			if (_003C_003E4__this.UiEvent == null)
			{
				return;
			}
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(_003C_003E4__this.UiEvent.ShowDialog(true, "HotFixTipsTitle", "HotFixNetworkChange", "HotFixQuit", "HotFixUseNetworkDownload", null), (Action<bool>)((bool ret) =>
			{
				LauncherLog.Instance.Info("用户确认了网络切为蜂窝数据确认框", ("result", (object)ret));
				_003C_003E4__this.UserAnsweredDialog = true;
				_003C_003E4__this.IsAllowCellDownload |= ret;
				if (_003C_003E4__this.DialogCb != null)
				{
					_003C_003E4__this.DialogCb(ret);
				}
			})));
		}

		internal void _003CUseBgDownload_003Eb__10(bool ret)
		{
			LauncherLog.Instance.Info("用户确认了网络切为蜂窝数据确认框", ("result", (object)ret));
			_003C_003E4__this.UserAnsweredDialog = true;
			_003C_003E4__this.IsAllowCellDownload |= ret;
			if (_003C_003E4__this.DialogCb != null)
			{
				_003C_003E4__this.DialogCb(ret);
			}
		}

		internal void _003CUseBgDownload_003Eb__2(string fileName, string showName, long thisTimeReceive, long receiveSize, long savedSize)
		{
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			sizeMap[fileName] = savedSize;
			totalReceive = 0L;
			foreach (KeyValuePair<string, long> item2 in sizeMap)
			{
				totalReceive += item2.Value;
			}
			lastTotalDownSize = totalReceive;
			totalDownloadSize += thisTimeReceive;
			long num = DateTime.Now.Ticks / 10000;
			long num2 = num - lastUpdateTime;
			speedUpdateInterval -= num2;
			if (speedUpdateInterval < 0 && num != startDownloadTime)
			{
				speedUpdateInterval = 500L;
				downloadSpeed = totalDownloadSize * 1000 / (num - startDownloadTime);
				totalDownloadSize = 0L;
				startDownloadTime = num;
			}
			lastUpdateTime = num;
			float num3 = (float)(totalReceive * 100 / totalFileSize) / 100f;
			if (_003C_003E4__this.UiEvent != null)
			{
				try
				{
					_003C_003E4__this.UiEvent.UpdatePatchDownProgress(bNeedWait: false, num3, showName, LauncherTextLib.DownloadSpeedFormat(downloadSpeed), LauncherTextLib.SpaceSizeFormat(totalReceive), LauncherTextLib.SpaceSizeFormat(totalFileSize));
				}
				catch (Exception item)
				{
					LauncherLog.Instance.Error("ui显示评估进度出现异常", ("exception", (object)item));
				}
				bool flag = false;
				if (num3 >= 1f && progressStep < 4)
				{
					flag = true;
					progressStep = 4;
					slog.i_type = 100;
				}
				else if ((double)num3 >= 0.75 && progressStep < 3)
				{
					flag = true;
					progressStep = 3;
					slog.i_type = 75;
				}
				else if ((double)num3 >= 0.5 && progressStep < 2)
				{
					flag = true;
					progressStep = 2;
					slog.i_type = 50;
				}
				else if ((double)num3 >= 0.25 && progressStep < 1)
				{
					flag = true;
					progressStep = 1;
					slog.i_type = 25;
				}
				if (flag)
				{
					slog.i_download_time = (int)((num - startTime) / 1000);
					slog.i_avg_speed = (int)((!(slog.i_download_time <= 0)) ? (totalReceive / (1024 * slog.i_download_time)).Value : 0);
					slog.i_resource_size = (int)(totalReceive / 1048576);
					_003C_003E4__this.ReportEvent?.Event(slog);
				}
			}
		}

		[AsyncStateMachine(typeof(_003C_003CUseBgDownload_003Eb__3_003Ed))]
		internal UniTask<IDownloadResult> _003CUseBgDownload_003Eb__3(bool retry)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUseBgDownload_003Eb__3_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDownloadResult>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUseBgDownload_003Eb__3_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CUseBgDownload_003Eb__4_003Ed))]
		internal UniTask<bool> _003CUseBgDownload_003Eb__4(string text)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUseBgDownload_003Eb__4_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj.text = text;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUseBgDownload_003Eb__4_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		internal void _003CUseBgDownload_003Eb__6(int requestIndex, long savedSize)
		{
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			if (requestIndex < 0 || requestIndex >= pendingRequests.Count)
			{
				return;
			}
			RequestFileInfo requestFileInfo = pendingRequests[requestIndex];
			string fileName = requestFileInfo.FileName;
			if (fileName == null)
			{
				return;
			}
			fileName = (KuroApplication.IsBuildShipping() ? requestFileInfo.HashString : fileName);
			long num = DateTime.Now.Ticks / 10000;
			long num2 = num - lastUpdateTime;
			speedUpdateInterval -= num2;
			if (speedUpdateInterval < 0)
			{
				speedUpdateInterval = 500L;
				downloadSpeed = _003C_003E4__this.BgDownloader.GetBpsSpeed();
			}
			lastUpdateTime = num;
			totalReceive = lastTotalDownSize + savedSize;
			float num3 = (float)(totalReceive * 100 / totalFileSize) / 100f;
			if (_003C_003E4__this.UiEvent != null)
			{
				try
				{
					_003C_003E4__this.UiEvent.UpdatePatchDownProgress(bNeedWait: false, num3, fileName, LauncherTextLib.DownloadSpeedFormat(downloadSpeed), LauncherTextLib.SpaceSizeFormat(totalReceive), LauncherTextLib.SpaceSizeFormat(totalFileSize));
				}
				catch (Exception item)
				{
					LauncherLog.Instance.Error("ui显示下载进度出现异常", ("exception", (object)item));
				}
				bool flag = false;
				if (num3 >= 1f && progressStep < 4)
				{
					flag = true;
					progressStep = 4;
					slog.i_type = 100;
				}
				else if ((double)num3 >= 0.75 && progressStep < 3)
				{
					flag = true;
					progressStep = 3;
					slog.i_type = 75;
				}
				else if ((double)num3 >= 0.5 && progressStep < 2)
				{
					flag = true;
					progressStep = 2;
					slog.i_type = 50;
				}
				else if ((double)num3 >= 0.25 && progressStep < 1)
				{
					flag = true;
					progressStep = 1;
					slog.i_type = 25;
				}
				if (flag)
				{
					slog.i_download_time = (int)((num - startTime) / 1000);
					slog.i_avg_speed = (int)((!(slog.i_download_time <= 0)) ? (totalReceive / (1024 * slog.i_download_time)).Value : 0);
					slog.i_resource_size = (int)(totalReceive / 1048576);
					_003C_003E4__this.ReportEvent?.Event(slog);
				}
			}
			if (_003C_003E4__this.UiEvent?.TryShowNoticeWindowOnce != null)
			{
				string arg = "调用位置: DiffUpdate.UseBgDownload";
				_003C_003E4__this.UiEvent.TryShowNoticeWindowOnce(totalFileSize, arg);
			}
		}

		[AsyncStateMachine(typeof(_003C_003CUseBgDownload_003Eb__7_003Ed))]
		internal UniTask<IDownloadResult> _003CUseBgDownload_003Eb__7(bool retry)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUseBgDownload_003Eb__7_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDownloadResult>.Create();
			obj._003C_003E4__this = this;
			obj.retry = retry;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUseBgDownload_003Eb__7_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CUseBgDownload_003Eb__8_003Ed))]
		internal UniTask<bool> _003CUseBgDownload_003Eb__8(string text)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUseBgDownload_003Eb__8_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj.text = text;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUseBgDownload_003Eb__8_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass53_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CDownloadRestrictByNetwork_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass53_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter _003C_003Eu__2;

			private Awaiter<IDownloadResult> _003C_003Eu__3;

			private void MoveNext()
			{
				//IL_0102: Unknown result type (might be due to invalid IL or missing references)
				//IL_0107: Unknown result type (might be due to invalid IL or missing references)
				//IL_010f: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_024d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0252: Unknown result type (might be due to invalid IL or missing references)
				//IL_025a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0212: Unknown result type (might be due to invalid IL or missing references)
				//IL_0217: Unknown result type (might be due to invalid IL or missing references)
				//IL_021b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0220: Unknown result type (might be due to invalid IL or missing references)
				//IL_0235: Unknown result type (might be due to invalid IL or missing references)
				//IL_0237: Unknown result type (might be due to invalid IL or missing references)
				//IL_0187: Unknown result type (might be due to invalid IL or missing references)
				//IL_018c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0190: Unknown result type (might be due to invalid IL or missing references)
				//IL_0195: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass53_0 CS_0024_003C_003E8__locals17 = _003C_003E4__this;
				IDoResult result;
				try
				{
					bool flag;
					Awaiter<bool> val3;
					Awaiter val2;
					Awaiter<IDownloadResult> val;
					switch (num)
					{
					default:
					{
						ENetworkType networkConnectionType = AppUtil.GetNetworkConnectionType();
						if (networkConnectionType == ENetworkType.Cell && CS_0024_003C_003E8__locals17._003C_003E4__this.LastNetworkType != networkConnectionType && CS_0024_003C_003E8__locals17._003C_003E4__this.OnChangeNetworkType != null)
						{
							CS_0024_003C_003E8__locals17._003C_003E4__this.OnChangeNetworkType((byte)networkConnectionType);
						}
						CS_0024_003C_003E8__locals17._003C_003E4__this.LastNetworkType = networkConnectionType;
						if (CS_0024_003C_003E8__locals17._003C_003E4__this.LastNetworkType == ENetworkType.Cell && !CS_0024_003C_003E8__locals17._003C_003E4__this.IsAllowCellDownload)
						{
							if (CS_0024_003C_003E8__locals17._003C_003E4__this.UserAnsweredDialog)
							{
								flag = CS_0024_003C_003E8__locals17._003C_003E4__this.IsAllowCellDownload;
								goto IL_0127;
							}
							val3 = UniTask.Create<bool>((Func<UniTask<bool>>)([AsyncStateMachine(typeof(_003C_003CDownloadRestrictByNetwork_003Eb__2_003Ed))] () =>
							{
								//IL_0002: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Unknown result type (might be due to invalid IL or missing references)
								//IL_0031: Unknown result type (might be due to invalid IL or missing references)
								_003C_003CDownloadRestrictByNetwork_003Eb__2_003Ed obj = default;
								obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
								obj._003C_003E4__this = CS_0024_003C_003E8__locals17;
								obj._003C_003E1__state = -1;
								obj._003C_003Et__builder.Start<_003C_003CDownloadRestrictByNetwork_003Eb__2_003Ed>(ref obj);
								return obj._003C_003Et__builder.Task;
							})).GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CDownloadRestrictByNetwork_003Eb__0_003Ed>(ref val3, ref this);
								return;
							}
							goto IL_011e;
						}
						goto IL_01fa;
					}
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011e;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01e1;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_011e:
						flag = val3.GetResult();
						goto IL_0127;
						IL_0127:
						if (!flag)
						{
							CS_0024_003C_003E8__locals17.success = false;
							if (CS_0024_003C_003E8__locals17._003C_003E4__this.UpdateType == EUpdateType.NormalUpdate)
							{
								LauncherLog.Instance.Info("退出应用", default(ReadOnlySpan<(string, object)>));
								AppUtil.QuitGame("Download failed");
							}
							if (CS_0024_003C_003E8__locals17._003C_003E4__this.UiEvent != null)
							{
								UniTask val4 = CS_0024_003C_003E8__locals17._003C_003E4__this.UiEvent.WaitFrame();
								val2 = val4.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CDownloadRestrictByNetwork_003Eb__0_003Ed>(ref val2, ref this);
									return;
								}
								goto IL_01e1;
							}
							goto IL_01e8;
						}
						goto IL_01fa;
						IL_01e1:
						val2.GetResult();
						goto IL_01e8;
						IL_01fa:
						CS_0024_003C_003E8__locals17._003C_003E4__this.CanceledByNetworkChange = false;
						val = CS_0024_003C_003E8__locals17.downloadFunc(CS_0024_003C_003E8__locals17.retry).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDownloadResult>, _003C_003CDownloadRestrictByNetwork_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						break;
						IL_01e8:
						result = new IDoResult
						{
							Success = false
						};
						goto end_IL_000e;
					}
					IDownloadResult result2 = val.GetResult();
					CS_0024_003C_003E8__locals17.success = result2.Success;
					result = new IDoResult
					{
						Success = result2.Success,
						Others = result2
					};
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
		private struct _003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass53_0 _003C_003E4__this;

			public object result;

			public Func<UniTask<IDoResult>> doFunc;

			private bool _003Cr2_003E5__2;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter<IDoResult> _003C_003Eu__2;

			private Awaiter _003C_003Eu__3;

			private void MoveNext()
			{
				//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
				//IL_0207: Unknown result type (might be due to invalid IL or missing references)
				//IL_028a: Unknown result type (might be due to invalid IL or missing references)
				//IL_028f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0297: Unknown result type (might be due to invalid IL or missing references)
				//IL_034a: Unknown result type (might be due to invalid IL or missing references)
				//IL_034f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0357: Unknown result type (might be due to invalid IL or missing references)
				//IL_0531: Unknown result type (might be due to invalid IL or missing references)
				//IL_0536: Unknown result type (might be due to invalid IL or missing references)
				//IL_053e: Unknown result type (might be due to invalid IL or missing references)
				//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_05be: Unknown result type (might be due to invalid IL or missing references)
				//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_065d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0662: Unknown result type (might be due to invalid IL or missing references)
				//IL_066a: Unknown result type (might be due to invalid IL or missing references)
				//IL_057b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0580: Unknown result type (might be due to invalid IL or missing references)
				//IL_0584: Unknown result type (might be due to invalid IL or missing references)
				//IL_0589: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
				//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_0501: Unknown result type (might be due to invalid IL or missing references)
				//IL_0449: Unknown result type (might be due to invalid IL or missing references)
				//IL_044e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0456: Unknown result type (might be due to invalid IL or missing references)
				//IL_040b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0410: Unknown result type (might be due to invalid IL or missing references)
				//IL_0414: Unknown result type (might be due to invalid IL or missing references)
				//IL_0419: Unknown result type (might be due to invalid IL or missing references)
				//IL_059e: Unknown result type (might be due to invalid IL or missing references)
				//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_0516: Unknown result type (might be due to invalid IL or missing references)
				//IL_0518: Unknown result type (might be due to invalid IL or missing references)
				//IL_024c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0251: Unknown result type (might be due to invalid IL or missing references)
				//IL_0255: Unknown result type (might be due to invalid IL or missing references)
				//IL_025a: Unknown result type (might be due to invalid IL or missing references)
				//IL_042e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0430: Unknown result type (might be due to invalid IL or missing references)
				//IL_0622: Unknown result type (might be due to invalid IL or missing references)
				//IL_0627: Unknown result type (might be due to invalid IL or missing references)
				//IL_062b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0630: Unknown result type (might be due to invalid IL or missing references)
				//IL_026f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0271: Unknown result type (might be due to invalid IL or missing references)
				//IL_0645: Unknown result type (might be due to invalid IL or missing references)
				//IL_0647: Unknown result type (might be due to invalid IL or missing references)
				//IL_030c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0311: Unknown result type (might be due to invalid IL or missing references)
				//IL_0315: Unknown result type (might be due to invalid IL or missing references)
				//IL_031a: Unknown result type (might be due to invalid IL or missing references)
				//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
				//IL_032f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0331: Unknown result type (might be due to invalid IL or missing references)
				//IL_01df: Unknown result type (might be due to invalid IL or missing references)
				//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass53_0 CS_0024_003C_003E8__locals26 = _003C_003E4__this;
				IDoResult doResult;
				try
				{
					string arg = default;
					Awaiter val;
					Awaiter<bool> val3;
					bool isAllowCellDownload;
					UniTask val4;
					Awaiter<IDoResult> val2;
					switch (num)
					{
					default:
						if (CS_0024_003C_003E8__locals26._003C_003E4__this.UpdateType == EUpdateType.NormalUpdate || !CS_0024_003C_003E8__locals26._003C_003E4__this.IsStopped)
						{
							LauncherLog.Instance.Info("下载失败，进入处理重试逻辑", default(ReadOnlySpan<(string, object)>));
							EDownloadState eDownloadState = EDownloadState.None;
							int value = 0;
							if (result != null)
							{
								IDownloadResult downloadResult = result as IDownloadResult;
								_ = downloadResult.DownloadState;
								eDownloadState = downloadResult.DownloadState;
								_ = downloadResult.HttpCode;
								value = downloadResult.HttpCode;
							}
							if (CS_0024_003C_003E8__locals26._003C_003E4__this.CanceledByNetworkChange || eDownloadState == EDownloadState.ChangeToCell)
							{
								LauncherLog instance = LauncherLog.Instance;
								_003C_003Ey__InlineArray4<(string, object)> buffer = default;
								buffer[0] = ("userAnsweredDialog", CS_0024_003C_003E8__locals26._003C_003E4__this.UserAnsweredDialog);
								buffer[1] = ("allowCellDownload", CS_0024_003C_003E8__locals26._003C_003E4__this.IsAllowCellDownload);
								buffer[2] = ("cancelByNetChange", CS_0024_003C_003E8__locals26._003C_003E4__this.CanceledByNetworkChange);
								buffer[3] = ("downloadState", eDownloadState.ToEnumString());
								instance.Info("切换网络导致的下载中断", buffer);
								if (CS_0024_003C_003E8__locals26._003C_003E4__this.UserAnsweredDialog)
								{
									isAllowCellDownload = CS_0024_003C_003E8__locals26._003C_003E4__this.IsAllowCellDownload;
									goto IL_021f;
								}
								val3 = UniTask.Create<bool>((Func<UniTask<bool>>)([AsyncStateMachine(typeof(_003C_003CDownloadRestrictByNetwork_003Eb__4_003Ed))] () =>
								{
									//IL_0002: Unknown result type (might be due to invalid IL or missing references)
									//IL_0007: Unknown result type (might be due to invalid IL or missing references)
									//IL_0031: Unknown result type (might be due to invalid IL or missing references)
									_003C_003CDownloadRestrictByNetwork_003Eb__4_003Ed obj = default;
									obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
									obj._003C_003E4__this = CS_0024_003C_003E8__locals26;
									obj._003C_003E1__state = -1;
									obj._003C_003Et__builder.Start<_003C_003CDownloadRestrictByNetwork_003Eb__4_003Ed>(ref obj);
									return obj._003C_003Et__builder.Task;
								})).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed>(ref val3, ref this);
									return;
								}
								goto IL_0216;
							}
							LauncherLog.Instance.Info("非网络切换导致的下载失败", default(ReadOnlySpan<(string, object)>));
							arg = ((eDownloadState == EDownloadState.HttpError) ? (LauncherTextLib.DownloadStateFormat(eDownloadState) + $"(http code: {value})") : LauncherTextLib.DownloadStateFormat(eDownloadState));
							if (eDownloadState == EDownloadState.NotEnoughSpace)
							{
								CS_0024_003C_003E8__locals26._003C_003E4__this.InvokeSpaceNotEnoughHandlers(0L, 0L, isRetry: false);
							}
							_003Cr2_003E5__2 = false;
							goto case 3;
						}
						CS_0024_003C_003E8__locals26.success = false;
						doResult = new IDoResult
						{
							Success = true
						};
						goto end_IL_000e;
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0216;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02a6;
					case 2:
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0366;
					case 3:
						try
						{
							if (num != 3)
							{
								val3 = CS_0024_003C_003E8__locals26.showFailedDialog(arg).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__1 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed>(ref val3, ref this);
									return;
								}
							}
							else
							{
								val3 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
							}
							isAllowCellDownload = val3.GetResult();
							_003Cr2_003E5__2 = isAllowCellDownload;
						}
						catch (Exception item)
						{
							LauncherLog.Instance.Error("弹窗提示失败异常", ("exception", (object)item));
						}
						if (CS_0024_003C_003E8__locals26._003C_003E4__this.UpdateType == EUpdateType.PreDownload)
						{
							LauncherLog.Instance.Info("预下载弹窗玩家点击后直接结束，是否继续交由玩家点击预下载UI", default(ReadOnlySpan<(string, object)>));
							CS_0024_003C_003E8__locals26.success = false;
							if (CS_0024_003C_003E8__locals26._003C_003E4__this.UiEvent != null)
							{
								val4 = CS_0024_003C_003E8__locals26._003C_003E4__this.UiEvent.WaitFrame();
								val = val4.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 4);
									_003C_003Eu__3 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed>(ref val, ref this);
									return;
								}
								goto IL_054d;
							}
							goto IL_0554;
						}
						if (_003Cr2_003E5__2)
						{
							CS_0024_003C_003E8__locals26.retry = true;
							val2 = doFunc().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 5);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDoResult>, _003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_05d5;
						}
						CS_0024_003C_003E8__locals26.success = false;
						if (CS_0024_003C_003E8__locals26._003C_003E4__this.UpdateType == EUpdateType.NormalUpdate)
						{
							AppUtil.QuitGame("Download failed");
						}
						if (CS_0024_003C_003E8__locals26._003C_003E4__this.UiEvent == null)
						{
							break;
						}
						val4 = CS_0024_003C_003E8__locals26._003C_003E4__this.UiEvent.WaitFrame();
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0679;
					case 4:
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_054d;
					case 5:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_05d5;
					case 6:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0679;
						}
						IL_0216:
						isAllowCellDownload = val3.GetResult();
						goto IL_021f;
						IL_05d5:
						doResult = val2.GetResult();
						goto end_IL_000e;
						IL_036d:
						doResult = new IDoResult
						{
							Success = true
						};
						goto end_IL_000e;
						IL_0679:
						val.GetResult();
						break;
						IL_0366:
						val.GetResult();
						goto IL_036d;
						IL_054d:
						val.GetResult();
						goto IL_0554;
						IL_02a6:
						doResult = val2.GetResult();
						goto end_IL_000e;
						IL_021f:
						if (isAllowCellDownload)
						{
							CS_0024_003C_003E8__locals26.retry = true;
							LauncherLog.Instance.Info("重试下载", default(ReadOnlySpan<(string, object)>));
							val2 = doFunc().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDoResult>, _003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_02a6;
						}
						CS_0024_003C_003E8__locals26.success = false;
						if (CS_0024_003C_003E8__locals26._003C_003E4__this.UpdateType == EUpdateType.NormalUpdate)
						{
							LauncherLog.Instance.Info("退出应用", default(ReadOnlySpan<(string, object)>));
							AppUtil.QuitGame("Download failed");
						}
						if (CS_0024_003C_003E8__locals26._003C_003E4__this.UiEvent != null)
						{
							val4 = CS_0024_003C_003E8__locals26._003C_003E4__this.UiEvent.WaitFrame();
							val = val4.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed>(ref val, ref this);
								return;
							}
							goto IL_0366;
						}
						goto IL_036d;
						IL_0554:
						doResult = new IDoResult
						{
							Success = true
						};
						goto end_IL_000e;
					}
					doResult = new IDoResult
					{
						Success = true
					};
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(doResult);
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
		private struct _003C_003CDownloadRestrictByNetwork_003Eb__2_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass53_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0096: Unknown result type (might be due to invalid IL or missing references)
				//IL_009b: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0080: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass53_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						LauncherLog.Instance.Info("等待用户做出选择(doDownload promise)...", default(ReadOnlySpan<(string, object)>));
						UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
						obj._003C_003E4__this.DialogCb = (bool flag) =>
						{
							tcs.TrySetResult(flag);
						};
						val = tcs.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CDownloadRestrictByNetwork_003Eb__2_003Ed>(ref val, ref this);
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
		private struct _003C_003CDownloadRestrictByNetwork_003Eb__4_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass53_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0096: Unknown result type (might be due to invalid IL or missing references)
				//IL_009b: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0080: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass53_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						LauncherLog.Instance.Info("等待用户做出选择(failedToRetry promise)...", default(ReadOnlySpan<(string, object)>));
						UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
						obj._003C_003E4__this.DialogCb = (bool flag) =>
						{
							tcs.TrySetResult(flag);
						};
						val = tcs.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CDownloadRestrictByNetwork_003Eb__4_003Ed>(ref val, ref this);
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

		public DiffUpdate _003C_003E4__this;

		public bool success;

		public Func<bool, UniTask<IDownloadResult>> downloadFunc;

		public bool retry;

		public Func<string, UniTask<bool>> showFailedDialog;

		public Func<UniTask<bool>> _003C_003E9__2;

		public Func<UniTask<bool>> _003C_003E9__4;

		[AsyncStateMachine(typeof(_003C_003CDownloadRestrictByNetwork_003Eb__0_003Ed))]
		internal UniTask<IDoResult> _003CDownloadRestrictByNetwork_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CDownloadRestrictByNetwork_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CDownloadRestrictByNetwork_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CDownloadRestrictByNetwork_003Eb__2_003Ed))]
		internal UniTask<bool> _003CDownloadRestrictByNetwork_003Eb__2()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CDownloadRestrictByNetwork_003Eb__2_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CDownloadRestrictByNetwork_003Eb__2_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed))]
		internal UniTask<IDoResult> _003CDownloadRestrictByNetwork_003Eb__1(object? result, Func<UniTask<IDoResult>> doFunc)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj.result = result;
			obj.doFunc = doFunc;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CDownloadRestrictByNetwork_003Eb__4_003Ed))]
		internal UniTask<bool> _003CDownloadRestrictByNetwork_003Eb__4()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CDownloadRestrictByNetwork_003Eb__4_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CDownloadRestrictByNetwork_003Eb__4_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass54_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CBackgroundDownload_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<(int, int)> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass54_0 _003C_003E4__this;

			private Awaiter<(int, int)> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0141: Unknown result type (might be due to invalid IL or missing references)
				//IL_0146: Unknown result type (might be due to invalid IL or missing references)
				//IL_014e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0106: Unknown result type (might be due to invalid IL or missing references)
				//IL_010b: Unknown result type (might be due to invalid IL or missing references)
				//IL_010f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0114: Unknown result type (might be due to invalid IL or missing references)
				//IL_0129: Unknown result type (might be due to invalid IL or missing references)
				//IL_012b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass54_0 obj = _003C_003E4__this;
				(int, int) result;
				try
				{
					Awaiter<(int, int)> val;
					if (num != 0)
					{
						UniTaskCompletionSource<(int, int)> tcs = new UniTaskCompletionSource<(int, int)>();
						((FMulticastScriptDelegate)obj.bgDownloader.ProgressDelegateNew).Clear();
						((FMulticastScriptDelegate)obj.bgDownloader.AllCompleteDelegate).Clear();
						obj.bgDownloader.ProgressDelegateNew.Add(obj.cb);
						obj.bgDownloader.AllCompleteDelegate.Add((Action<int, int>)((int state, int httpCode) =>
						{
							tcs.TrySetResult((state, httpCode));
						}));
						if (!obj.retry)
						{
							LauncherLog.Instance.Info("----->> ts start bg download.", default(ReadOnlySpan<(string, object)>));
							obj.bgDownloader.Start(".download", ref obj.prefixList, ref obj.requestInfos, 3, 3f, BaseConfigController.Instance.IsUseNewHttpApi(), obj._003C_003E4__this.IsAllowCellDownload);
						}
						else
						{
							LauncherLog.Instance.Info("----->> ts continue bg download.", default(ReadOnlySpan<(string, object)>));
							obj.bgDownloader.Continue(obj._003C_003E4__this.IsAllowCellDownload);
						}
						val = tcs.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, int)>, _003C_003CBackgroundDownload_003Eb__0_003Ed>(ref val, ref this);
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

		public UKuroBgPrefixDownload bgDownloader;

		public Action<int, long> cb;

		public bool retry;

		public TArray<string> prefixList;

		public TArray<FKuroRequestDownloadInfo> requestInfos;

		public DiffUpdate _003C_003E4__this;

		[AsyncStateMachine(typeof(_003C_003CBackgroundDownload_003Eb__0_003Ed))]
		internal UniTask<(int, int)> _003CBackgroundDownload_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CBackgroundDownload_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(int, int)>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CBackgroundDownload_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAnalyzeRequireFiles_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> _003C_003Et__builder;

		public DiffUpdate _003C_003E4__this;

		public EUpdateMode updateMode;

		public bool firstTimeUpdate;

		public bool bIsLauncher;

		private CSharpScript.Launcher.Define.HotPatchLog _003CendLog_003E5__2;

		private List<LocalFileInfo> _003CfileSpace_003E5__3;

		private List<RequireFileInfo> _003CrequireFiles_003E5__4;

		private long _003CtotalNeed_003E5__5;

		private long _003CsavedSize_003E5__6;

		private string _003CsaveDir_003E5__7;

		private long _003CneedSize_003E5__8;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			(bool, List<RequireFileInfo>, long, EUpdateMode, long, long) result;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				long num2;
				List<RequireFileInfo>.Enumerator enumerator;
				long allDownloadSize;
				long num3;
				(long, long) totalAndFreeSpace;
				List<ResPackageInfo>.Enumerator enumerator2;
				(long, long, long) tuple2;
				long item3;
				long item4;
				bool flag;
				switch (num)
				{
				default:
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("forceUpdate", diffUpdate.ForceUpdate);
					buffer[1] = ("updateType", Enum.GetName(typeof(EUpdateType), diffUpdate.UpdateType));
					instance.Info("analyze all resource files", buffer);
					string s_step_id = "diffUpdate_analyze_res_files";
					CSharpScript.Launcher.Define.HotPatchLog log = new CSharpScript.Launcher.Define.HotPatchLog
					{
						s_step_id = s_step_id
					};
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.Start(log);
					}
					_003CendLog_003E5__2 = new CSharpScript.Launcher.Define.HotPatchLog();
					_003CendLog_003E5__2.s_step_id = s_step_id;
					if (diffUpdate.UiEvent != null)
					{
						val3 = diffUpdate.UiEvent.ShowInfo(bWithProgress: true, null);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAnalyzeRequireFiles_003Ed__34>(ref val2, ref this);
							return;
						}
						goto IL_013f;
					}
					goto IL_0146;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013f;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b8;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_05ff;
					}
					IL_0525:
					if (!(CSharpScript.Launcher.Platform.Platform.Instance.IsMobilePlatform() & firstTimeUpdate) || bIsLauncher || updateMode != EUpdateMode.All)
					{
						break;
					}
					num2 = 0L;
					enumerator = _003CrequireFiles_003E5__4.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RequireFileInfo current = enumerator.Current;
							num2 += current.Size;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					allDownloadSize = num3;
					val = diffUpdate.CheckUsedPatch(_003CneedSize_003E5__8, num2, allDownloadSize).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAnalyzeRequireFiles_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_05ff;
					IL_05ff:
					if (!val.GetResult())
					{
						break;
					}
					LauncherLog.Instance.Info("Selected patch mode after cleaning space ", default(ReadOnlySpan<(string, object)>));
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
					}
					result = (true, _003CrequireFiles_003E5__4, _003CneedSize_003E5__8, EUpdateMode.Diff, _003CsavedSize_003E5__6, _003CtotalNeed_003E5__5);
					goto end_IL_000e;
					IL_01b8:
					val2.GetResult();
					goto IL_01bf;
					IL_01bf:
					num3 = 0L;
					_003CfileSpace_003E5__3 = new List<LocalFileInfo>();
					_003CrequireFiles_003E5__4 = new List<RequireFileInfo>();
					enumerator2 = diffUpdate.EnumeratePacksWithActiveTierChild().GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							ResPackageInfo current2 = enumerator2.Current;
							if (current2.NeedProcessUpdate(diffUpdate.ForceUpdate))
							{
								(List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) tuple = current2.AnalyzeRequireFiles();
								List<RequireFileInfo> item = tuple.requireFiles;
								long item2 = tuple.allResSize;
								num3 += item2;
								_003CrequireFiles_003E5__4.AddRange(item);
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
					_003CfileSpace_003E5__3.AddRange(diffUpdate.ExtraFileSpace);
					_003CrequireFiles_003E5__4.AddRange(diffUpdate.ExtraRequireFileInfo);
					tuple2 = diffUpdate.CalcTotalNeedAndSaved(_003CfileSpace_003E5__3);
					_003CtotalNeed_003E5__5 = tuple2.Item1;
					_003CsavedSize_003E5__6 = tuple2.Item2;
					_003CsaveDir_003E5__7 = ResPackageInfo.GetResSaveDir();
					totalAndFreeSpace = ResPackageInfo.GetTotalAndFreeSpace(_003CsaveDir_003E5__7);
					item3 = totalAndFreeSpace.Item1;
					item4 = totalAndFreeSpace.Item2;
					_003CneedSize_003E5__8 = Math.Max(0L, _003CtotalNeed_003E5__5 - _003CsavedSize_003E5__6) + 10485760;
					flag = item4 > _003CneedSize_003E5__8;
					if (updateMode != EUpdateMode.All && updateMode != EUpdateMode.Diff)
					{
						goto IL_0525;
					}
					if (flag)
					{
						if (diffUpdate.ReportEvent != null)
						{
							diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
						}
						result = (true, _003CrequireFiles_003E5__4, _003CneedSize_003E5__8, EUpdateMode.Diff, _003CsavedSize_003E5__6, _003CtotalNeed_003E5__5);
					}
					else
					{
						if (updateMode != EUpdateMode.Diff)
						{
							LauncherLog instance2 = LauncherLog.Instance;
							_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
							buffer2[0] = ("path", _003CsaveDir_003E5__7);
							buffer2[1] = ("totalSpace", item3);
							buffer2[2] = ("freeSpace", item4);
							buffer2[3] = ("needSpace", _003CneedSize_003E5__8);
							buffer2[4] = ("forceUpdate", diffUpdate.ForceUpdate);
							buffer2[5] = ("updateType", Enum.GetName(typeof(EUpdateType), diffUpdate.UpdateType));
							instance2.Info("re analyze all resource files, because space not enough.", buffer2);
							CSharpScript.Launcher.Define.HotPatchLog log2 = new CSharpScript.Launcher.Define.HotPatchLog
							{
								s_step_id = "diffUpdate_reanalyze_res_files",
								s_step_result = LauncherJson.Stringify(new Dictionary<string, object>
								{
									{ "Path", _003CsaveDir_003E5__7 },
									{ "TotalSpace", item3 },
									{ "FreeSpace", item4 },
									{ "NeedSpace", _003CneedSize_003E5__8 }
								})
							};
							if (diffUpdate.ReportEvent != null)
							{
								diffUpdate.ReportEvent.Event(log2);
							}
							goto IL_0525;
						}
						LauncherLog.Instance.Info("only analyze resource files for diff path.", default(ReadOnlySpan<(string, object)>));
						if (diffUpdate.ReportEvent != null)
						{
							diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
						}
						result = (false, _003CrequireFiles_003E5__4, _003CneedSize_003E5__8, EUpdateMode.Diff, _003CsavedSize_003E5__6, _003CtotalNeed_003E5__5);
					}
					goto end_IL_000e;
					IL_013f:
					val2.GetResult();
					goto IL_0146;
					IL_0146:
					if (diffUpdate.UiEvent != null)
					{
						val3 = diffUpdate.UiEvent.WaitFrame();
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAnalyzeRequireFiles_003Ed__34>(ref val2, ref this);
							return;
						}
						goto IL_01b8;
					}
					goto IL_01bf;
				}
				_003CfileSpace_003E5__3.Clear();
				_003CrequireFiles_003E5__4.Clear();
				enumerator2 = diffUpdate.EnumeratePacksWithActiveTierChild().GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						ResPackageInfo current3 = enumerator2.Current;
						if (current3.NeedProcessUpdate(diffUpdate.ForceUpdate))
						{
							List<RequireFileInfo> item5 = current3.AnalyzeRequireFiles(bForceDownload: true).requireFiles;
							_003CrequireFiles_003E5__4.AddRange(item5);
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
				_003CfileSpace_003E5__3.AddRange(diffUpdate.ExtraFileSpace);
				_003CrequireFiles_003E5__4.AddRange(diffUpdate.ExtraRequireFileInfo);
				tuple2 = diffUpdate.CalcTotalNeedAndSaved(_003CfileSpace_003E5__3);
				_003CtotalNeed_003E5__5 = tuple2.Item1;
				_003CsavedSize_003E5__6 = tuple2.Item2;
				(long, long) totalAndFreeSpace2 = ResPackageInfo.GetTotalAndFreeSpace(_003CsaveDir_003E5__7);
				item3 = totalAndFreeSpace2.Item1;
				item4 = totalAndFreeSpace2.Item2;
				_003CneedSize_003E5__8 = Math.Max(0L, _003CtotalNeed_003E5__5 - _003CsavedSize_003E5__6) + 10485760;
				flag = item4 > _003CneedSize_003E5__8;
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray8<(string, object)> buffer3 = default;
				buffer3[0] = ("path", _003CsaveDir_003E5__7);
				buffer3[1] = ("totalSpace", item3);
				buffer3[2] = ("freeSpace", item4);
				buffer3[3] = ("needSpace", _003CneedSize_003E5__8);
				buffer3[4] = ("savedSize", _003CsavedSize_003E5__6);
				buffer3[5] = ("totalNeed", _003CtotalNeed_003E5__5);
				buffer3[6] = ("forceUpdate", diffUpdate.ForceUpdate);
				buffer3[7] = ("updateType", Enum.GetName(typeof(EUpdateType), diffUpdate.UpdateType));
				instance3.Info("analyze space of all resource files is not enough.", buffer3);
				if (diffUpdate.ReportEvent != null)
				{
					diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
				}
				result = (flag, _003CrequireFiles_003E5__4, _003CneedSize_003E5__8, EUpdateMode.Full, _003CsavedSize_003E5__6, _003CtotalNeed_003E5__5);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CendLog_003E5__2 = null;
				_003CfileSpace_003E5__3 = null;
				_003CrequireFiles_003E5__4 = null;
				_003CsaveDir_003E5__7 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CendLog_003E5__2 = null;
			_003CfileSpace_003E5__3 = null;
			_003CrequireFiles_003E5__4 = null;
			_003CsaveDir_003E5__7 = null;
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
	private struct _003CBackgroundDownload_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(int, int)> _003C_003Et__builder;

		public UKuroBgPrefixDownload bgDownloader;

		public Action<int, long> cb;

		public bool retry;

		public TArray<string> prefixList;

		public TArray<FKuroRequestDownloadInfo> requestInfos;

		public DiffUpdate _003C_003E4__this;

		private Awaiter<(int, int)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			(int, int) result;
			try
			{
				Awaiter<(int, int)> val;
				if (num != 0)
				{
					_003C_003Ec__DisplayClass54_0 obj = new _003C_003Ec__DisplayClass54_0();
					obj.bgDownloader = bgDownloader;
					obj.cb = cb;
					obj.retry = retry;
					obj.prefixList = prefixList;
					obj.requestInfos = requestInfos;
					obj._003C_003E4__this = _003C_003E4__this;
					val = UniTask.Create<(int, int)>((Func<UniTask<(int, int)>>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass54_0._003C_003CBackgroundDownload_003Eb__0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass54_0._003C_003CBackgroundDownload_003Eb__0_003Ed obj2 = default;
						obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<(int, int)>.Create();
						obj2._003C_003E4__this = obj;
						obj2._003C_003E1__state = -1;
						obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass54_0._003C_003CBackgroundDownload_003Eb__0_003Ed>(ref obj2);
						return obj2._003C_003Et__builder.Task;
					})).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, int)>, _003CBackgroundDownload_003Ed__54>(ref val, ref this);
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
	private struct _003CCheckUsedPatch_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public long needSize;

		public long patchDownloadSize;

		public long allDownloadSize;

		public DiffUpdate _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0128;
				}
				bool flag;
				if (num != 1)
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("needSize", needSize);
					buffer[1] = ("patchDownloadSize", patchDownloadSize);
					buffer[2] = ("allDownloadSize", allDownloadSize);
					instance.Info("analyze whether space  is  enough for patch download.", buffer);
					if (diffUpdate.UiEvent == null)
					{
						throw new Exception("磁盘空间不足以patch！");
					}
					flag = false;
					if (diffUpdate.UiEvent.IsCompatible())
					{
						val = diffUpdate.UiEvent.ShowNotEnoughSpaceConfirmation(needSize).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckUsedPatch_003Ed__55>(ref val, ref this);
							return;
						}
						goto IL_0128;
					}
					val = diffUpdate.UiEvent.ShowDialog(true, "HotFixTipsTitle", "ConfirmBox_362_Content", "ConfirmBox_362_ButtonText_0", "ConfirmBox_362_ButtonText_1", null, LauncherTextLib.SpaceSizeFormat(needSize), LauncherTextLib.SpaceSizeFormat(patchDownloadSize), LauncherTextLib.SpaceSizeFormat(allDownloadSize)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckUsedPatch_003Ed__55>(ref val, ref this);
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
				int needSpace = (int)(needSize / 1048576);
				int diffSpace = (int)(patchDownloadSize / 1048576);
				int allSpace = (int)(allDownloadSize / 1048576);
				HotPatchLogReport.Instance.ReportVersionFirstDownloadType(!flag, diffSpace, allSpace, needSpace);
				result = !flag;
				goto end_IL_000e;
				IL_0128:
				flag = val.GetResult();
				result = false;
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
	private struct _003CDoesSavedDirHaveEnoughSpace_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public long needSize;

		public DiffUpdate _003C_003E4__this;

		private bool _003CbIsEnough_003E5__2;

		private long _003CfreeSize_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_0290: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0319: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				string text;
				long num2;
				long totalAndFreeSpace;
				CSharpScript.Launcher.Define.HotPatchLog hotPatchLog;
				Dictionary<string, object> value;
				bool flag;
				switch (num)
				{
				default:
					_003CbIsEnough_003E5__2 = false;
					goto IL_0027;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0207;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_029f;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0328;
					}
					IL_0027:
					text = UKuroLauncherLibrary.GameSavedDir();
					num2 = 0L;
					totalAndFreeSpace = UKuroLauncherLibrary.GetTotalAndFreeSpace(text, ref num2);
					_003CfreeSize_003E5__3 = num2;
					_003CbIsEnough_003E5__2 = _003CfreeSize_003E5__3 >= needSize;
					hotPatchLog = new CSharpScript.Launcher.Define.HotPatchLog
					{
						s_step_id = "check_have_enough_space"
					};
					value = new Dictionary<string, object>
					{
						{ "IsEnough", _003CbIsEnough_003E5__2 },
						{ "Path", text },
						{
							"NeedSize",
							needSize.ToString()
						},
						{
							"TotalSize",
							totalAndFreeSpace.ToString()
						},
						{
							"FreeSize",
							_003CfreeSize_003E5__3.ToString()
						}
					};
					hotPatchLog.s_step_result = LauncherJson.Stringify(value);
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.Event(hotPatchLog);
					}
					if (!_003CbIsEnough_003E5__2)
					{
						if (diffUpdate.UiEvent == null)
						{
							throw new Exception($"磁盘空间不足！path:{text}, total:{totalAndFreeSpace}, free:{_003CfreeSize_003E5__3}, need:{needSize}");
						}
						diffUpdate.InvokeSpaceNotEnoughHandlers(needSize, _003CfreeSize_003E5__3, isRetry: false);
						flag = false;
						if (diffUpdate.UiEvent.IsCompatible())
						{
							val2 = diffUpdate.UiEvent.ShowNotEnoughSpaceConfirmation(needSize).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDoesSavedDirHaveEnoughSpace_003Ed__56>(ref val2, ref this);
								return;
							}
							goto IL_0207;
						}
						val2 = diffUpdate.UiEvent.ShowDialog(true, "HotFixTipsTitle", "HotFixNotEnoughSpace", "HotFixCancel", "HotFixContinue", null, LauncherTextLib.SpaceSizeFormat(needSize)).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDoesSavedDirHaveEnoughSpace_003Ed__56>(ref val2, ref this);
							return;
						}
						goto IL_029f;
					}
					goto IL_0346;
					IL_0328:
					val.GetResult();
					result = false;
					break;
					IL_029f:
					flag = val2.GetResult();
					goto IL_02a8;
					IL_0207:
					flag = val2.GetResult();
					goto IL_02a8;
					IL_02a8:
					if (!flag)
					{
						if (diffUpdate.UpdateType == EUpdateType.NormalUpdate)
						{
							AppUtil.QuitGame("DoesSavedDirHaveEnoughSpace failed");
						}
						UniTask val3 = diffUpdate.UiEvent.WaitFrame();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoesSavedDirHaveEnoughSpace_003Ed__56>(ref val, ref this);
							return;
						}
						goto IL_0328;
					}
					diffUpdate.InvokeSpaceNotEnoughHandlers(needSize, _003CfreeSize_003E5__3, isRetry: true);
					goto IL_0346;
					IL_0346:
					if (_003CbIsEnough_003E5__2)
					{
						result = true;
						break;
					}
					goto IL_0027;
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
	private struct _003CDownloadFiles_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<RequireFileInfo> requireFiles;

		public bool bUseBgDownload;

		public DiffUpdate _003C_003E4__this;

		public long needSpace;

		private CSharpScript.Launcher.Define.HotPatchLog _003CendLog_003E5__2;

		private bool _003Csuccess_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private bool _003Cret_003E5__4;

		private void MoveNext()
		{
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_038d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0395: Unknown result type (might be due to invalid IL or missing references)
			//IL_042c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0431: Unknown result type (might be due to invalid IL or missing references)
			//IL_0439: Unknown result type (might be due to invalid IL or missing references)
			//IL_049f: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0522: Unknown result type (might be due to invalid IL or missing references)
			//IL_0527: Unknown result type (might be due to invalid IL or missing references)
			//IL_052f: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0633: Unknown result type (might be due to invalid IL or missing references)
			//IL_0638: Unknown result type (might be due to invalid IL or missing references)
			//IL_0640: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0603: Unknown result type (might be due to invalid IL or missing references)
			//IL_0572: Unknown result type (might be due to invalid IL or missing references)
			//IL_0577: Unknown result type (might be due to invalid IL or missing references)
			//IL_057b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0580: Unknown result type (might be due to invalid IL or missing references)
			//IL_0461: Unknown result type (might be due to invalid IL or missing references)
			//IL_0466: Unknown result type (might be due to invalid IL or missing references)
			//IL_046a: Unknown result type (might be due to invalid IL or missing references)
			//IL_046f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0507: Unknown result type (might be due to invalid IL or missing references)
			//IL_0509: Unknown result type (might be due to invalid IL or missing references)
			//IL_0618: Unknown result type (might be due to invalid IL or missing references)
			//IL_061a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0595: Unknown result type (might be due to invalid IL or missing references)
			//IL_0597: Unknown result type (might be due to invalid IL or missing references)
			//IL_0484: Unknown result type (might be due to invalid IL or missing references)
			//IL_0486: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			//IL_0413: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_034f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Unknown result type (might be due to invalid IL or missing references)
			//IL_036d: Unknown result type (might be due to invalid IL or missing references)
			//IL_036f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				UniTask val3;
				bool result2;
				switch (num)
				{
				default:
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("fileCount", requireFiles.Count);
					buffer[1] = ("bgDownload", bUseBgDownload);
					buffer[2] = ("forceUpdate", diffUpdate.ForceUpdate);
					buffer[3] = ("updateType", Enum.GetName(typeof(EUpdateType), diffUpdate.UpdateType));
					instance.Info("begin download files.", buffer);
					string s_step_id = "diffUpdate_download_files";
					CSharpScript.Launcher.Define.HotPatchLog log = new CSharpScript.Launcher.Define.HotPatchLog
					{
						s_step_id = s_step_id
					};
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.Start(log);
					}
					_003CendLog_003E5__2 = new CSharpScript.Launcher.Define.HotPatchLog();
					_003CendLog_003E5__2.s_step_id = s_step_id;
					if (diffUpdate.UpdateType != EUpdateType.PreDownload && diffUpdate.ResPackageInfos.Count > 1 && !diffUpdate.bReportNeedDownload)
					{
						diffUpdate.bReportNeedDownload = diffUpdate.bReportNeedDownload || requireFiles.Count > 0;
						if (diffUpdate.bReportNeedDownload)
						{
							CSharpScript.Launcher.Define.HotPatchLog log2 = new CSharpScript.Launcher.Define.HotPatchLog
							{
								s_step_id = "kuro_hotfix_update_need_download",
								i_need_update = 1
							};
							if (diffUpdate.ReportEvent != null)
							{
								diffUpdate.ReportEvent.Event(log2);
							}
						}
						string stepResult = (diffUpdate.bReportNeedDownload ? "NeedDownload" : "SkipDownload");
						HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.HotPatchSkippedEnterGame, stepResult);
						LauncherLog.Instance.Info("kuro_hotfix_update_need_download", ("i_need_update", (object)(diffUpdate.bReportNeedDownload ? 1 : 0)));
					}
					if (requireFiles.Count > 0)
					{
						(long need, long localSaved, long extra) tuple = diffUpdate.CalcRealtimeNeedSpace(requireFiles, bIncludePatchExtra: true);
						long item = tuple.need;
						long item2 = tuple.localSaved;
						long item3 = tuple.extra;
						LauncherLog instance2 = LauncherLog.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
						buffer2[0] = ("needSpace", needSpace);
						buffer2[1] = ("realtimeNeed", item);
						buffer2[2] = ("localSaved", item2);
						instance2.Info("begin download files, space info.", buffer2);
						CSharpScript.Launcher.Define.HotPatchLog hotPatchLog = new CSharpScript.Launcher.Define.HotPatchLog
						{
							s_step_id = "diffUpdate_download_files_space_info"
						};
						Dictionary<string, long> value = new Dictionary<string, long>
						{
							{ "NeedSpace", needSpace },
							{ "LocalSaved", item2 },
							{ "RealtimeNeed", item },
							{ "PatchExtra", item3 }
						};
						hotPatchLog.s_step_result = LauncherJson.Stringify(value);
						diffUpdate.ReportEvent?.Event(hotPatchLog);
						val2 = diffUpdate.DoesSavedDirHaveEnoughSpace(item).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadFiles_003Ed__37>(ref val2, ref this);
							return;
						}
						goto IL_03a4;
					}
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
					}
					result = true;
					goto end_IL_000e;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03a4;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0448;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04bb;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_053e;
				case 4:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05cc;
				case 5:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_064f;
					}
					IL_05cc:
					result2 = val2.GetResult();
					_003Csuccess_003E5__3 = result2;
					if (diffUpdate.UiEvent == null)
					{
						break;
					}
					val3 = diffUpdate.UiEvent.WaitFrame();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadFiles_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_064f;
					IL_053e:
					val.GetResult();
					goto IL_0545;
					IL_0448:
					val.GetResult();
					goto IL_044f;
					IL_03a4:
					if (val2.GetResult())
					{
						CSharpScript.Launcher.Define.HotPatchLog log3 = new CSharpScript.Launcher.Define.HotPatchLog
						{
							s_step_id = "diffUpdate_download_files_spaceEnough"
						};
						if (diffUpdate.ReportEvent != null)
						{
							diffUpdate.ReportEvent.Event(log3);
						}
						if (diffUpdate.UiEvent != null)
						{
							val3 = diffUpdate.UiEvent.ShowInfo(bWithProgress: true, null);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadFiles_003Ed__37>(ref val, ref this);
								return;
							}
							goto IL_0448;
						}
						goto IL_044f;
					}
					result = false;
					goto end_IL_000e;
					IL_0545:
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
					}
					result = _003Cret_003E5__4;
					goto end_IL_000e;
					IL_044f:
					if (bUseBgDownload)
					{
						val2 = diffUpdate.UseBgDownload(requireFiles).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadFiles_003Ed__37>(ref val2, ref this);
							return;
						}
						goto IL_04bb;
					}
					val2 = diffUpdate.ForegroundDownload(requireFiles).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadFiles_003Ed__37>(ref val2, ref this);
						return;
					}
					goto IL_05cc;
					IL_064f:
					val.GetResult();
					break;
					IL_04bb:
					result2 = val2.GetResult();
					_003Cret_003E5__4 = result2;
					if (diffUpdate.UiEvent != null)
					{
						val3 = diffUpdate.UiEvent.WaitFrame();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadFiles_003Ed__37>(ref val, ref this);
							return;
						}
						goto IL_053e;
					}
					goto IL_0545;
				}
				if (diffUpdate.ReportEvent != null)
				{
					diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
				}
				result = _003Csuccess_003E5__3;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CendLog_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CendLog_003E5__2 = null;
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
	private struct _003CDownloadManifests_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiffUpdate _003C_003E4__this;

		public List<RequestFileInfo> requests;

		private _003C_003Ec__DisplayClass28_0 _003C_003E8__1;

		private CSharpScript.Launcher.Define.HotPatchLog _003CendLog_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a1;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0263;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass28_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.requests = requests;
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("forceUpdate", diffUpdate.ForceUpdate);
				buffer[1] = ("updateType", Enum.GetName(typeof(EUpdateType), diffUpdate.UpdateType));
				instance.Info("download remote manifests", buffer);
				string s_step_id = "diffUpdate_downloadManifests";
				CSharpScript.Launcher.Define.HotPatchLog log = new CSharpScript.Launcher.Define.HotPatchLog
				{
					s_step_id = s_step_id
				};
				_003CendLog_003E5__2 = new CSharpScript.Launcher.Define.HotPatchLog();
				_003CendLog_003E5__2.s_step_id = s_step_id;
				if (diffUpdate.ReportEvent != null)
				{
					diffUpdate.ReportEvent.Start(log);
				}
				if (_003C_003E8__1.requests.Count > 0)
				{
					_003C_003E8__1.success = true;
					long needSize = 10485760L;
					val = diffUpdate.DoesSavedDirHaveEnoughSpace(needSize).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadManifests_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_01a1;
				}
				if (diffUpdate.ReportEvent != null)
				{
					diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
				}
				result = true;
				goto end_IL_000e;
				IL_01a1:
				if (val.GetResult())
				{
					CSharpScript.Launcher.Define.HotPatchLog log2 = new CSharpScript.Launcher.Define.HotPatchLog
					{
						s_step_id = "diffUpdate_downloadManifests_spaceEnough"
					};
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.Event(log2);
					}
					Func<object, Func<UniTask<IDoResult>>, UniTask<IDoResult>> postDoFailed = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass28_0._003C_003CDownloadManifests_003Eb__0_003Ed))] (object? result2, Func<UniTask<IDoResult>> doFunc) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0041: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass28_0._003C_003CDownloadManifests_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj.result = result2;
						obj.doFunc = doFunc;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass28_0._003C_003CDownloadManifests_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					};
					UniTask val3 = ProcedureUtil.whetherRepeatDoOnFailedAsync([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass28_0._003C_003CDownloadManifests_003Eb__1_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass28_0._003C_003CDownloadManifests_003Eb__1_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass28_0._003C_003CDownloadManifests_003Eb__1_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}, postDoFailed, diffUpdate.UpdateType != EUpdateType.NormalUpdate);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadManifests_003Ed__28>(ref val2, ref this);
						return;
					}
					goto IL_0263;
				}
				result = false;
				goto end_IL_000e;
				IL_0263:
				val2.GetResult();
				if (diffUpdate.ReportEvent != null)
				{
					diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
				}
				result = _003C_003E8__1.success;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CendLog_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CendLog_003E5__2 = null;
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
	private struct _003CDownloadMissFiles_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<RequireFileInfo> requireFiles;

		public bool bUseBgDownload;

		public DiffUpdate _003C_003E4__this;

		public bool bHasMiss;

		public long needSpace;

		private CSharpScript.Launcher.Define.HotPatchLog _003CendLog_003E5__2;

		private bool _003Cret_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_0430: Unknown result type (might be due to invalid IL or missing references)
			//IL_0435: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_04af: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_052d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0532: Unknown result type (might be due to invalid IL or missing references)
			//IL_053a: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_063e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0643: Unknown result type (might be due to invalid IL or missing references)
			//IL_064b: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0600: Unknown result type (might be due to invalid IL or missing references)
			//IL_0605: Unknown result type (might be due to invalid IL or missing references)
			//IL_0609: Unknown result type (might be due to invalid IL or missing references)
			//IL_060e: Unknown result type (might be due to invalid IL or missing references)
			//IL_057d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0582: Unknown result type (might be due to invalid IL or missing references)
			//IL_0586: Unknown result type (might be due to invalid IL or missing references)
			//IL_058b: Unknown result type (might be due to invalid IL or missing references)
			//IL_046c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0471: Unknown result type (might be due to invalid IL or missing references)
			//IL_0475: Unknown result type (might be due to invalid IL or missing references)
			//IL_047a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0512: Unknown result type (might be due to invalid IL or missing references)
			//IL_0514: Unknown result type (might be due to invalid IL or missing references)
			//IL_0623: Unknown result type (might be due to invalid IL or missing references)
			//IL_0625: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0400: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_048f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0491: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Unknown result type (might be due to invalid IL or missing references)
			//IL_0417: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_0373: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				UniTask val3;
				bool result2;
				switch (num)
				{
				default:
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("fileCount", requireFiles.Count);
					buffer[1] = ("bgDownload", bUseBgDownload);
					buffer[2] = ("forceUpdate", diffUpdate.ForceUpdate);
					buffer[3] = ("updateType", Enum.GetName(typeof(EUpdateType), diffUpdate.UpdateType));
					instance.Info("will download miss files.", buffer);
					string s_step_id = "diffUpdate_download_missing_files";
					CSharpScript.Launcher.Define.HotPatchLog log = new CSharpScript.Launcher.Define.HotPatchLog
					{
						s_step_id = s_step_id
					};
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.Start(log);
					}
					_003CendLog_003E5__2 = new CSharpScript.Launcher.Define.HotPatchLog();
					_003CendLog_003E5__2.s_step_id = s_step_id;
					if (diffUpdate.UpdateType != EUpdateType.PreDownload && diffUpdate.ResPackageInfos.Count > 1 && !diffUpdate.bReportNeedDownload)
					{
						CSharpScript.Launcher.Define.HotPatchLog hotPatchLog = new CSharpScript.Launcher.Define.HotPatchLog
						{
							s_step_id = "kuro_hotfix_update_need_download",
							i_need_update = ((requireFiles.Count > 0) ? 1 : 0)
						};
						if (diffUpdate.ReportEvent != null)
						{
							diffUpdate.ReportEvent.Event(hotPatchLog);
						}
						diffUpdate.bReportNeedDownload = diffUpdate.bReportNeedDownload || hotPatchLog.i_need_update > 0;
						LauncherLog.Instance.Info("kuro_hotfix_update_need_download", ("i_need_update", (object)hotPatchLog.i_need_update));
					}
					if (!bHasMiss)
					{
						if (diffUpdate.ReportEvent != null)
						{
							diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
						}
						result = true;
					}
					else
					{
						if (requireFiles.Count > 0)
						{
							(long need, long localSaved, long extra) tuple = diffUpdate.CalcRealtimeNeedSpace(requireFiles, bIncludePatchExtra: false);
							long item = tuple.need;
							long item2 = tuple.localSaved;
							LauncherLog instance2 = LauncherLog.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
							buffer2[0] = ("needSpace", needSpace);
							buffer2[1] = ("realtimeNeed", item);
							buffer2[2] = ("localSaved", item2);
							instance2.Info("will download miss files, space info.", buffer2);
							CSharpScript.Launcher.Define.HotPatchLog hotPatchLog2 = new CSharpScript.Launcher.Define.HotPatchLog
							{
								s_step_id = "diffUpdate_download_missing_files_space_info"
							};
							Dictionary<string, long> value = new Dictionary<string, long>
							{
								{ "NeedSpace", needSpace },
								{ "LocalSaved", item2 },
								{ "RealtimeNeed", item }
							};
							hotPatchLog2.s_step_result = LauncherJson.Stringify(value);
							diffUpdate.ReportEvent?.Event(hotPatchLog2);
							val2 = diffUpdate.DoesSavedDirHaveEnoughSpace(item).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadMissFiles_003Ed__40>(ref val2, ref this);
								return;
							}
							goto IL_03a8;
						}
						if (diffUpdate.ReportEvent != null)
						{
							diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
						}
						result = true;
					}
					goto end_IL_000e;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03a8;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_044c;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04c6;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0549;
				case 4:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05d7;
				case 5:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_065a;
					}
					IL_065a:
					val.GetResult();
					break;
					IL_0549:
					val.GetResult();
					goto IL_0550;
					IL_05d7:
					result2 = val2.GetResult();
					_003Cret_003E5__3 = result2;
					if (diffUpdate.UiEvent == null)
					{
						break;
					}
					val3 = diffUpdate.UiEvent.WaitFrame();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadMissFiles_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_065a;
					IL_03a8:
					if (val2.GetResult())
					{
						CSharpScript.Launcher.Define.HotPatchLog log2 = new CSharpScript.Launcher.Define.HotPatchLog
						{
							s_step_id = "diffUpdate_download_missing_files_spaceEnough"
						};
						if (diffUpdate.ReportEvent != null)
						{
							diffUpdate.ReportEvent.Event(log2);
						}
						if (diffUpdate.UiEvent != null)
						{
							val3 = diffUpdate.UiEvent.ShowInfo(bWithProgress: true, null);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadMissFiles_003Ed__40>(ref val, ref this);
								return;
							}
							goto IL_044c;
						}
						goto IL_0453;
					}
					result = false;
					goto end_IL_000e;
					IL_044c:
					val.GetResult();
					goto IL_0453;
					IL_0453:
					_003Cret_003E5__3 = true;
					if (bUseBgDownload)
					{
						val2 = diffUpdate.UseBgDownload(requireFiles).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadMissFiles_003Ed__40>(ref val2, ref this);
							return;
						}
						goto IL_04c6;
					}
					val2 = diffUpdate.ForegroundDownload(requireFiles).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadMissFiles_003Ed__40>(ref val2, ref this);
						return;
					}
					goto IL_05d7;
					IL_0550:
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
					}
					result = _003Cret_003E5__3;
					goto end_IL_000e;
					IL_04c6:
					result2 = val2.GetResult();
					_003Cret_003E5__3 = result2;
					if (diffUpdate.UiEvent != null)
					{
						val3 = diffUpdate.UiEvent.WaitFrame();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadMissFiles_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_0549;
					}
					goto IL_0550;
				}
				if (diffUpdate.ReportEvent != null)
				{
					diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
				}
				result = _003Cret_003E5__3;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CendLog_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CendLog_003E5__2 = null;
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
	private struct _003CDownloadRestrictByNetwork_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiffUpdate _003C_003E4__this;

		public Func<bool, UniTask<IDownloadResult>> downloadFunc;

		public Func<string, UniTask<bool>> showFailedDialog;

		private _003C_003Ec__DisplayClass53_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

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
			DiffUpdate diffUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass53_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.downloadFunc = downloadFunc;
					_003C_003E8__1.showFailedDialog = showFailedDialog;
					_003C_003E8__1.success = false;
					_003C_003E8__1.retry = false;
					Func<UniTask<IDoResult>> doSomething = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass53_0._003C_003CDownloadRestrictByNetwork_003Eb__0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass53_0._003C_003CDownloadRestrictByNetwork_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass53_0._003C_003CDownloadRestrictByNetwork_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					};
					Func<object, Func<UniTask<IDoResult>>, UniTask<IDoResult>> postDoFailed = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass53_0._003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed))] (object? result2, Func<UniTask<IDoResult>> doFunc) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0041: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass53_0._003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj.result = result2;
						obj.doFunc = doFunc;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass53_0._003C_003CDownloadRestrictByNetwork_003Eb__1_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					};
					UniTask val = ProcedureUtil.whetherRepeatDoOnFailedAsync(doSomething, postDoFailed, diffUpdate.UpdateType != EUpdateType.NormalUpdate);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadRestrictByNetwork_003Ed__53>(ref val2, ref this);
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
				result = _003C_003E8__1.success;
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
	private struct _003CExecutePatch_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool, List<RequireFileInfo>, long)> _003C_003Et__builder;

		public DiffUpdate _003C_003E4__this;

		private _003C_003Ec__DisplayClass38_0 _003C_003E8__1;

		private _003C_003Ec__DisplayClass38_1 _003C_003E8__2;

		private string _003CstepId_003E5__2;

		private bool _003Csuccess_003E5__3;

		private List<LocalFileInfo> _003Clist_003E5__4;

		private bool _003CreportStartupMerge_003E5__5;

		private List<ResPackageInfo> _003CpatchPackages_003E5__6;

		private long _003CcompletedMerge_003E5__7;

		private Awaiter<(bool, List<RequireFileInfo>, long)> _003C_003Eu__1;

		private List<ResPackageInfo>.Enumerator _003C_003E7__wrap7;

		private ResPackageInfo _003Citem_003E5__9;

		private Awaiter _003C_003Eu__2;

		private int _003CpackageFiles_003E5__10;

		private Awaiter<(bool, EKuroPatchResult, List<LocalFileInfo>)> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_066b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0670: Unknown result type (might be due to invalid IL or missing references)
			//IL_0678: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0495: Unknown result type (might be due to invalid IL or missing references)
			//IL_049a: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0457: Unknown result type (might be due to invalid IL or missing references)
			//IL_045c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0460: Unknown result type (might be due to invalid IL or missing references)
			//IL_0465: Unknown result type (might be due to invalid IL or missing references)
			//IL_047a: Unknown result type (might be due to invalid IL or missing references)
			//IL_047c: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_062d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0632: Unknown result type (might be due to invalid IL or missing references)
			//IL_0636: Unknown result type (might be due to invalid IL or missing references)
			//IL_063b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0650: Unknown result type (might be due to invalid IL or missing references)
			//IL_0652: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			(bool, List<RequireFileInfo>, long) result;
			try
			{
				Awaiter<(bool, List<RequireFileInfo>, long)> val2;
				bool flag = default;
				Awaiter val;
				UniTask val4;
				switch (num)
				{
				default:
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass38_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					if (!BaseConfigController.Instance.IsPatchRecoveryEnabled())
					{
						val2 = diffUpdate.ExecutePatchLegacy().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<RequireFileInfo>, long)>, _003CExecutePatch_003Ed__38>(ref val2, ref this);
							return;
						}
						goto IL_00a7;
					}
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("forceUpdate", diffUpdate.ForceUpdate);
					buffer[1] = ("updateType", Enum.GetName(typeof(EUpdateType), diffUpdate.UpdateType));
					instance.Info("begin to execute patch res.", buffer);
					_003CstepId_003E5__2 = "diffUpdate_bin_patch";
					CSharpScript.Launcher.Define.HotPatchLog log = new CSharpScript.Launcher.Define.HotPatchLog
					{
						s_step_id = _003CstepId_003E5__2
					};
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.Start(log);
					}
					_003Csuccess_003E5__3 = true;
					_003C_003E8__1.totalSize = 0L;
					_003Clist_003E5__4 = new List<LocalFileInfo>();
					flag = false;
					_003C_003E7__wrap7 = diffUpdate.EnumeratePacksWithActiveTierChild().GetEnumerator();
					goto case 1;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a7;
				case 1:
				{
					try
					{
						if (num != 1)
						{
							goto IL_027b;
						}
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0248;
						IL_0248:
						val.GetResult();
						goto IL_024f;
						IL_027b:
						while (_003C_003E7__wrap7.MoveNext())
						{
							_003Citem_003E5__9 = _003C_003E7__wrap7.Current;
							if (!_003Citem_003E5__9.NeedProcessUpdate(diffUpdate.ForceUpdate) || !_003Citem_003E5__9.NeedPatch())
							{
								continue;
							}
							goto IL_01d9;
						}
						goto end_IL_0196;
						IL_024f:
						flag = true;
						goto IL_0252;
						IL_0252:
						_003C_003E8__1.totalSize += _003Citem_003E5__9.PatchTotalSize();
						_003Citem_003E5__9 = null;
						goto IL_027b;
						IL_01d9:
						if (!flag)
						{
							if (diffUpdate.UiEvent != null)
							{
								val4 = diffUpdate.UiEvent.ShowInfo(bWithProgress: true, null);
								val = val4.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecutePatch_003Ed__38>(ref val, ref this);
									return;
								}
								goto IL_0248;
							}
							goto IL_024f;
						}
						goto IL_0252;
						end_IL_0196:;
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap7/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap7 = default;
					_003CreportStartupMerge_003E5__5 = _003C_003E8__1.totalSize > 0 && diffUpdate.UpdateType == EUpdateType.NormalUpdate;
					if (_003CreportStartupMerge_003E5__5)
					{
						HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.PatchMergeStart);
					}
					_003CpatchPackages_003E5__6 = new List<ResPackageInfo>();
					_003C_003E8__1.totalFiles = 0;
					List<ResPackageInfo>.Enumerator enumerator = diffUpdate.EnumeratePacksWithActiveTierChild().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ResPackageInfo current2 = enumerator.Current;
							if (current2.NeedProcessUpdate(diffUpdate.ForceUpdate) && current2.NeedPatch())
							{
								_003CpatchPackages_003E5__6.Add(current2);
								_003C_003E8__1.totalFiles += current2.PatchTargetCount;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E8__1.completedFiles = 0;
					_003CcompletedMerge_003E5__7 = 0L;
					_003C_003E8__1.lastProgress = 0f;
					_003C_003E7__wrap7 = _003CpatchPackages_003E5__6.GetEnumerator();
					goto case 2;
				}
				case 2:
					try
					{
						if (num != 2)
						{
							goto IL_055d;
						}
						Awaiter<(bool, EKuroPatchResult, List<LocalFileInfo>)> val3 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04b1;
						IL_04b1:
						var (flag2, eKuroPatchResult, collection) = val3.GetResult();
						if (flag2)
						{
							_003Clist_003E5__4.AddRange(collection);
							_003CcompletedMerge_003E5__7 += _003C_003E8__2.packageSize;
							_003C_003E8__2.CS_0024_003C_003E8__locals1.completedFiles = _003C_003E8__2.fileOffset + _003CpackageFiles_003E5__10;
							_003C_003E8__2 = null;
							goto IL_055d;
						}
						LauncherLog.Instance.Error("[PatchTask] Patch 后处理失败，不重试合成", ("result", (object)eKuroPatchResult));
						result = (false, new List<RequireFileInfo>(), 0L);
						goto end_IL_000e;
						IL_055d:
						if (_003C_003E7__wrap7.MoveNext())
						{
							ResPackageInfo current = _003C_003E7__wrap7.Current;
							_003C_003E8__2 = new _003C_003Ec__DisplayClass38_1();
							_003C_003E8__2.CS_0024_003C_003E8__locals1 = _003C_003E8__1;
							_003C_003E8__2.packageSize = current.PatchTotalSize();
							_003CpackageFiles_003E5__10 = current.PatchTargetCount;
							_003C_003E8__2.fileOffset = _003C_003E8__2.CS_0024_003C_003E8__locals1.completedFiles;
							_003C_003E8__2.mergeOffset = _003CcompletedMerge_003E5__7;
							val3 = current.ExecutePatch((long val5) =>
							{
								_003C_003E8__2.CS_0024_003C_003E8__locals1._003CExecutePatch_003Eg__UpdatePatchProgress_007C0(((_003C_003E8__2.CS_0024_003C_003E8__locals1.totalSize > 0) ? (0.8f * Math.Min(1f, (float)(_003C_003E8__2.mergeOffset + Math.Min(val5, _003C_003E8__2.packageSize)) / (float)_003C_003E8__2.CS_0024_003C_003E8__locals1.totalSize)) : 0.8f) + ((_003C_003E8__2.CS_0024_003C_003E8__locals1.totalFiles > 0) ? (0.19f * (float)_003C_003E8__2.CS_0024_003C_003E8__locals1.completedFiles / (float)_003C_003E8__2.CS_0024_003C_003E8__locals1.totalFiles) : 0.19f));
							}, (int num4, int total) =>
							{
								_003C_003E8__2.CS_0024_003C_003E8__locals1.completedFiles = Math.Min(_003C_003E8__2.CS_0024_003C_003E8__locals1.totalFiles, _003C_003E8__2.fileOffset + num4);
								_003C_003E8__2.CS_0024_003C_003E8__locals1._003CExecutePatch_003Eg__UpdatePatchProgress_007C0(((_003C_003E8__2.CS_0024_003C_003E8__locals1.totalSize > 0) ? (0.8f * (float)(_003C_003E8__2.mergeOffset + _003C_003E8__2.packageSize) / (float)_003C_003E8__2.CS_0024_003C_003E8__locals1.totalSize) : 0.8f) + ((_003C_003E8__2.CS_0024_003C_003E8__locals1.totalFiles > 0) ? (0.19f * (float)_003C_003E8__2.CS_0024_003C_003E8__locals1.completedFiles / (float)_003C_003E8__2.CS_0024_003C_003E8__locals1.totalFiles) : 0.19f));
							}).GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, EKuroPatchResult, List<LocalFileInfo>)>, _003CExecutePatch_003Ed__38>(ref val3, ref this);
								return;
							}
							goto IL_04b1;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap7/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap7 = default;
					if (_003CpatchPackages_003E5__6.Count > 0)
					{
						diffUpdate.UiEvent?.UpdateProgress(true, 1f, "BinPatchProgress", "100");
						if (diffUpdate.UiEvent != null && diffUpdate.UiEvent.IsCompatible())
						{
							diffUpdate.UiEvent.UpdatePatchProgress(0L, 10000L, 10000L, 0L);
						}
					}
					if (_003CreportStartupMerge_003E5__5 & _003Csuccess_003E5__3)
					{
						HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.PatchMergeEnd);
					}
					if (diffUpdate.UiEvent == null)
					{
						break;
					}
					val4 = diffUpdate.UiEvent.WaitFrame();
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecutePatch_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0687;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0687;
					}
					IL_00a7:
					result = val2.GetResult();
					goto end_IL_000e;
					IL_0687:
					val.GetResult();
					break;
				}
				if (_003Clist_003E5__4.Count > 0)
				{
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("forceUpdate", diffUpdate.ForceUpdate);
					buffer2[1] = ("updateType", Enum.GetName(typeof(EUpdateType), diffUpdate.UpdateType));
					instance2.Info("has miss files after patch.", buffer2);
				}
				List<RequireFileInfo> list = new List<RequireFileInfo>();
				long num2 = 0L;
				long num3 = 0L;
				List<LocalFileInfo>.Enumerator enumerator2 = _003Clist_003E5__4.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						LocalFileInfo current3 = enumerator2.Current;
						num3 += current3.GetLocalSize();
						num2 += current3.ExpectSize;
						list.Add(current3.GetRequireInfo());
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				long item = num2 - num3 + 10485760;
				CSharpScript.Launcher.Define.HotPatchLog log2 = new CSharpScript.Launcher.Define.HotPatchLog
				{
					s_step_id = _003CstepId_003E5__2
				};
				if (diffUpdate.ReportEvent != null)
				{
					diffUpdate.ReportEvent.End(log2);
				}
				result = (_003Csuccess_003E5__3, list, item);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CstepId_003E5__2 = null;
				_003Clist_003E5__4 = null;
				_003CpatchPackages_003E5__6 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CstepId_003E5__2 = null;
			_003Clist_003E5__4 = null;
			_003CpatchPackages_003E5__6 = null;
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
	private struct _003CExecutePatchLegacy_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool, List<RequireFileInfo>, long)> _003C_003Et__builder;

		public DiffUpdate _003C_003E4__this;

		private _003C_003Ec__DisplayClass39_0 _003C_003E8__1;

		private string _003CstepId_003E5__2;

		private bool _003CreportStartupMerge_003E5__3;

		private Func<object?, Func<UniTask<IDoResult>>, UniTask<IDoResult>> _003CpatchFailedAsync_003E5__4;

		private List<ResPackageInfo>.Enumerator _003C_003E7__wrap4;

		private ResPackageInfo _003Citem_003E5__6;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0478: Unknown result type (might be due to invalid IL or missing references)
			//IL_047d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0485: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_036d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_043a: Unknown result type (might be due to invalid IL or missing references)
			//IL_043f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0443: Unknown result type (might be due to invalid IL or missing references)
			//IL_0448: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_045d: Unknown result type (might be due to invalid IL or missing references)
			//IL_045f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			(bool, List<RequireFileInfo>, long) result;
			try
			{
				bool flag = default;
				Awaiter val;
				UniTask val2;
				switch (num)
				{
				default:
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass39_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("forceUpdate", diffUpdate.ForceUpdate);
					buffer[1] = ("updateType", Enum.GetName(typeof(EUpdateType), diffUpdate.UpdateType));
					instance.Info("begin to execute old patch res func.", buffer);
					_003CstepId_003E5__2 = "diffUpdate_bin_patch";
					CSharpScript.Launcher.Define.HotPatchLog log = new CSharpScript.Launcher.Define.HotPatchLog
					{
						s_step_id = _003CstepId_003E5__2
					};
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.Start(log);
					}
					_003C_003E8__1.success = true;
					_003C_003E8__1.totalSize = 0L;
					_003C_003E8__1.list = new List<LocalFileInfo>();
					flag = false;
					_003C_003E7__wrap4 = diffUpdate.EnumeratePacksWithActiveTierChild().GetEnumerator();
					goto case 0;
				}
				case 0:
					try
					{
						if (num != 0)
						{
							goto IL_020c;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01d9;
						IL_01d9:
						val.GetResult();
						goto IL_01e0;
						IL_020c:
						while (_003C_003E7__wrap4.MoveNext())
						{
							_003Citem_003E5__6 = _003C_003E7__wrap4.Current;
							if (!_003Citem_003E5__6.NeedProcessUpdate(diffUpdate.ForceUpdate) || !_003Citem_003E5__6.NeedPatch())
							{
								continue;
							}
							goto IL_016a;
						}
						goto end_IL_0128;
						IL_01e0:
						flag = true;
						goto IL_01e3;
						IL_01e3:
						_003C_003E8__1.totalSize += _003Citem_003E5__6.PatchTotalSize();
						_003Citem_003E5__6 = null;
						goto IL_020c;
						IL_016a:
						if (!flag)
						{
							if (diffUpdate.UiEvent != null)
							{
								val2 = diffUpdate.UiEvent.ShowInfo(bWithProgress: true, null);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecutePatchLegacy_003Ed__39>(ref val, ref this);
									return;
								}
								goto IL_01d9;
							}
							goto IL_01e0;
						}
						goto IL_01e3;
						end_IL_0128:;
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap4/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap4 = default;
					_003CreportStartupMerge_003E5__3 = _003C_003E8__1.totalSize > 0 && diffUpdate.UpdateType == EUpdateType.NormalUpdate;
					if (_003CreportStartupMerge_003E5__3)
					{
						HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.PatchMergeStart);
					}
					_003C_003E8__1.bNew = true;
					_003C_003E8__1.lastSize = 0L;
					_003C_003E8__1.curSize = 0L;
					_003C_003E8__1.cb = (long cur) =>
					{
						//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
						if ((cur < _003C_003E8__1.curSize) & _003C_003E8__1.bNew)
						{
							_003C_003E8__1.lastSize += _003C_003E8__1.curSize;
						}
						_003C_003E8__1.curSize = cur;
						float num4 = (float)((double)(_003C_003E8__1.lastSize + _003C_003E8__1.curSize) / (double)_003C_003E8__1.totalSize);
						LauncherLog.Instance.Debug("patch 进度", ("progress", (object)num4));
						string text = (num4 * 100f).ToString("F0") ?? "";
						if (_003C_003E8__1._003C_003E4__this.UiEvent != null)
						{
							_003C_003E8__1._003C_003E4__this.UiEvent.UpdateProgress(true, num4, "BinPatchProgress", text);
						}
						if (_003C_003E8__1._003C_003E4__this.UiEvent != null && _003C_003E8__1._003C_003E4__this.UiEvent.IsCompatible())
						{
							_003C_003E8__1._003C_003E4__this.UiEvent.UpdatePatchProgress(0L, _003C_003E8__1.lastSize + _003C_003E8__1.curSize, _003C_003E8__1.totalSize, 0L);
						}
					};
					_003CpatchFailedAsync_003E5__4 = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass39_0._003C_003CExecutePatchLegacy_003Eb__1_003Ed))] (object? result2, Func<UniTask<IDoResult>> doFunc) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0041: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass39_0._003C_003CExecutePatchLegacy_003Eb__1_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj.result = result2;
						obj.doFunc = doFunc;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass39_0._003C_003CExecutePatchLegacy_003Eb__1_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					};
					_003C_003E7__wrap4 = diffUpdate.EnumeratePacksWithActiveTierChild().GetEnumerator();
					goto case 1;
				case 1:
					try
					{
						if (num != 1)
						{
							goto IL_03ce;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03c7;
						IL_03c7:
						val.GetResult();
						goto IL_03ce;
						IL_03ce:
						while (_003C_003E7__wrap4.MoveNext())
						{
							_003C_003Ec__DisplayClass39_1 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass39_1();
							CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = _003C_003E8__1;
							CS_0024_003C_003E8__locals6.item = _003C_003E7__wrap4.Current;
							if (!CS_0024_003C_003E8__locals6.item.NeedProcessUpdate(diffUpdate.ForceUpdate) || !CS_0024_003C_003E8__locals6.item.NeedPatch())
							{
								continue;
							}
							CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.bNew = true;
							val2 = ProcedureUtil.whetherRepeatDoOnFailedAsync([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass39_1._003C_003CExecutePatchLegacy_003Eb__2_003Ed))] () =>
							{
								//IL_0002: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Unknown result type (might be due to invalid IL or missing references)
								//IL_0031: Unknown result type (might be due to invalid IL or missing references)
								_003C_003Ec__DisplayClass39_1._003C_003CExecutePatchLegacy_003Eb__2_003Ed obj = default;
								obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
								obj._003C_003E4__this = CS_0024_003C_003E8__locals6;
								obj._003C_003E1__state = -1;
								obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass39_1._003C_003CExecutePatchLegacy_003Eb__2_003Ed>(ref obj);
								return obj._003C_003Et__builder.Task;
							}, _003CpatchFailedAsync_003E5__4, diffUpdate.UpdateType != EUpdateType.NormalUpdate);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecutePatchLegacy_003Ed__39>(ref val, ref this);
								return;
							}
							goto IL_03c7;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap4/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap4 = default;
					if (_003CreportStartupMerge_003E5__3 & _003C_003E8__1.success)
					{
						HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.PatchMergeEnd);
					}
					if (diffUpdate.UiEvent == null)
					{
						break;
					}
					val2 = diffUpdate.UiEvent.WaitFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecutePatchLegacy_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_0494;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0494;
					}
					IL_0494:
					val.GetResult();
					break;
				}
				if (_003C_003E8__1.list.Count > 0)
				{
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("forceUpdate", diffUpdate.ForceUpdate);
					buffer2[1] = ("updateType", Enum.GetName(typeof(EUpdateType), diffUpdate.UpdateType));
					instance2.Info("has miss files after patch.", buffer2);
				}
				List<RequireFileInfo> list = new List<RequireFileInfo>();
				long num2 = 0L;
				long num3 = 0L;
				List<LocalFileInfo>.Enumerator enumerator = _003C_003E8__1.list.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						LocalFileInfo current = enumerator.Current;
						num3 += current.GetLocalSize();
						num2 += current.ExpectSize;
						list.Add(current.GetRequireInfo());
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				long item = num2 - num3 + 10485760;
				CSharpScript.Launcher.Define.HotPatchLog log2 = new CSharpScript.Launcher.Define.HotPatchLog
				{
					s_step_id = _003CstepId_003E5__2
				};
				if (diffUpdate.ReportEvent != null)
				{
					diffUpdate.ReportEvent.End(log2);
				}
				result = (_003C_003E8__1.success, list, item);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CstepId_003E5__2 = null;
				_003CpatchFailedAsync_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CstepId_003E5__2 = null;
			_003CpatchFailedAsync_003E5__4 = null;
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
	private struct _003CForegroundDownload_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiffUpdate _003C_003E4__this;

		public List<RequireFileInfo> requireFiles;

		private _003C_003Ec__DisplayClass51_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass51_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.totalSize = 0L;
					_003C_003E8__1.requests = new List<RequestFileInfo>();
					List<RequireFileInfo>.Enumerator enumerator = requireFiles.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RequireFileInfo current = enumerator.Current;
							RequestFileInfo requestFileInfo = new RequestFileInfo
							{
								FileName = current.LocalPath,
								SavePath = current.LocalPath,
								HashString = current.Hash,
								Size = current.Size,
								Url = current.RemoteRoute,
								bUseDownloadCache = true
							};
							_003C_003E8__1.requests.Add(requestFileInfo);
							string text = requestFileInfo.SavePath.Substring(0, requestFileInfo.SavePath.LastIndexOf('/'));
							if (!UBlueprintPathsLibrary.DirectoryExists(text))
							{
								UKuroLauncherLibrary.MakeDirectory(text);
							}
							_003C_003E8__1.totalSize += current.Size;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E8__1.lastSavedSize = 0L;
					_003C_003E8__1.startDownloadTime = 0L;
					_003C_003E8__1.lastUpdateTime = 0L;
					_003C_003E8__1.downloadSpeed = 0L;
					_003C_003E8__1.speedUpdateInterval = -1L;
					_003C_003E8__1.totalDownloadSize = 0L;
					_003C_003E8__1.sizeMap = new Dictionary<string, long>();
					_003C_003E8__1.cb = (string fileName, string showName, long thisTimeReceive, long receiveSize, long savedSize) =>
					{
						//IL_0133: Unknown result type (might be due to invalid IL or missing references)
						_003C_003E8__1.sizeMap[fileName] = savedSize;
						long num2 = 0L;
						foreach (KeyValuePair<string, long> item in _003C_003E8__1.sizeMap)
						{
							num2 += item.Value;
						}
						_003C_003E8__1.totalDownloadSize += thisTimeReceive;
						long num3 = DateTime.Now.Ticks / 10000;
						long num4 = num3 - _003C_003E8__1.lastUpdateTime;
						_003C_003E8__1.speedUpdateInterval -= num4;
						if (_003C_003E8__1.speedUpdateInterval < 0 && num3 != _003C_003E8__1.startDownloadTime)
						{
							_003C_003E8__1.speedUpdateInterval = 500L;
							_003C_003E8__1.downloadSpeed = _003C_003E8__1.totalDownloadSize * 1000 / (num3 - _003C_003E8__1.startDownloadTime);
							_003C_003E8__1.totalDownloadSize = 0L;
							_003C_003E8__1.startDownloadTime = num3;
						}
						_003C_003E8__1.lastUpdateTime = num3;
						if (_003C_003E8__1._003C_003E4__this.UiEvent != null)
						{
							long num5 = _003C_003E8__1.lastSavedSize + num2;
							float rate = (float)(num5 * 100 / _003C_003E8__1.totalSize) / 100f;
							_003C_003E8__1._003C_003E4__this.UiEvent.UpdatePatchDownProgress(bNeedWait: false, rate, showName, LauncherTextLib.DownloadSpeedFormat(_003C_003E8__1.downloadSpeed), LauncherTextLib.SpaceSizeFormat(num5), LauncherTextLib.SpaceSizeFormat(_003C_003E8__1.totalSize));
							if (_003C_003E8__1._003C_003E4__this.UiEvent.IsCompatible())
							{
								_003C_003E8__1._003C_003E4__this.UiEvent.UpdatePatchProgress(thisTimeReceive, num2, _003C_003E8__1.totalSize, _003C_003E8__1.downloadSpeed);
							}
							if (_003C_003E8__1._003C_003E4__this.UiEvent.TryShowNoticeWindowOnce != null)
							{
								string arg = "调用位置: DiffUpdate.ForegroundDownload";
								_003C_003E8__1._003C_003E4__this.UiEvent.TryShowNoticeWindowOnce(_003C_003E8__1.totalSize, arg);
							}
						}
					};
					DateTime now = DateTime.Now;
					_003C_003E8__1.startDownloadTime = now.Ticks / 10000;
					_003C_003E8__1.lastUpdateTime = _003C_003E8__1.startDownloadTime;
					_003C_003E8__1.success = true;
					Func<object, Func<UniTask<IDoResult>>, UniTask<IDoResult>> postDoFailed = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass51_0._003C_003CForegroundDownload_003Eb__1_003Ed))] (object? result2, Func<UniTask<IDoResult>> doFunc) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0041: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass51_0._003C_003CForegroundDownload_003Eb__1_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj.result = result2;
						obj.doFunc = doFunc;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass51_0._003C_003CForegroundDownload_003Eb__1_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					};
					_003C_003E8__1.log = new CSharpScript.Launcher.Define.HotPatchLog();
					_003C_003E8__1.log.s_step_id = "download_files_failed";
					UniTask val = ProcedureUtil.whetherRepeatDoOnFailedAsync([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass51_0._003C_003CForegroundDownload_003Eb__2_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass51_0._003C_003CForegroundDownload_003Eb__2_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass51_0._003C_003CForegroundDownload_003Eb__2_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}, postDoFailed, diffUpdate.UpdateType != EUpdateType.NormalUpdate);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CForegroundDownload_003Ed__51>(ref val2, ref this);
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
				result = _003C_003E8__1.success;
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
	private struct _003CHasContentOnRemote_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<RequestFileInfo>> _003C_003Et__builder;

		public DiffUpdate _003C_003E4__this;

		private string _003CstepId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			List<RequestFileInfo> result;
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
						goto IL_01aa;
					}
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("forceUpdate", diffUpdate.ForceUpdate);
					buffer[1] = ("updateType", Enum.GetName(typeof(EUpdateType), diffUpdate.UpdateType));
					instance.Info("check has content on remote", buffer);
					_003CstepId_003E5__2 = "diffUpdate_checkContentOnRemote";
					if (diffUpdate.ReportEvent != null)
					{
						CSharpScript.Launcher.Define.HotPatchLog log = new CSharpScript.Launcher.Define.HotPatchLog
						{
							s_step_id = _003CstepId_003E5__2
						};
						diffUpdate.ReportEvent.Start(log);
					}
					if (diffUpdate.UiEvent == null)
					{
						goto IL_0138;
					}
					val2 = diffUpdate.UiEvent.ShowInfo(bWithProgress: false, "CheckResourceVersion", bUseTag: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHasContentOnRemote_003Ed__27>(ref val, ref this);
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
				goto IL_0138;
				IL_0138:
				if (diffUpdate.UiEvent != null)
				{
					val2 = diffUpdate.UiEvent.WaitFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHasContentOnRemote_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_01aa;
				}
				goto IL_01b1;
				IL_01b1:
				List<RequestFileInfo> list = new List<RequestFileInfo>();
				List<ResPackageInfo>.Enumerator enumerator = diffUpdate.EnumeratePacksWithTierChildren().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ResPackageInfo current = enumerator.Current;
						if (string.IsNullOrEmpty(current.ResourceVersionInfo.GetManifestFileName()))
						{
							continue;
						}
						string manifestHash = current.GetManifestHash();
						string manifestSavePath = current.GetManifestSavePath();
						string remoteManifestRoute = current.GetRemoteManifestRoute();
						RequestFileInfo requestFileInfo = diffUpdate.CreateManifestRequestOrNot(manifestSavePath, manifestHash, remoteManifestRoute);
						if (requestFileInfo != null)
						{
							list.Add(requestFileInfo);
						}
						if (current.MustRevertVersion())
						{
							string revertManifestHash = current.GetRevertManifestHash();
							string revertManifestPath = current.GetRevertManifestPath();
							string remoteRevertManifestRoute = current.GetRemoteRevertManifestRoute();
							RequestFileInfo requestFileInfo2 = diffUpdate.CreateManifestRequestOrNot(revertManifestPath, revertManifestHash, remoteRevertManifestRoute);
							if (requestFileInfo2 != null)
							{
								list.Add(requestFileInfo2);
							}
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (diffUpdate.ReportEvent != null)
				{
					CSharpScript.Launcher.Define.HotPatchLog log2 = new CSharpScript.Launcher.Define.HotPatchLog
					{
						s_step_id = _003CstepId_003E5__2
					};
					diffUpdate.ReportEvent.End(log2);
				}
				result = list;
				goto end_IL_000e;
				IL_01aa:
				val.GetResult();
				goto IL_01b1;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstepId_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstepId_003E5__2 = null;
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
	private struct _003CMoveSameFiles_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiffUpdate _003C_003E4__this;

		private _003C_003Ec__DisplayClass41_0 _003C_003E8__1;

		private _003C_003Ec__DisplayClass41_1 _003C_003E8__2;

		private CSharpScript.Launcher.Define.HotPatchLog _003CendLog_003E5__2;

		private Func<object?, Func<IDoResult>, UniTask<IDoResult>> _003CmoveFailedAsync_003E5__3;

		private List<ResPackageInfo>.Enumerator _003C_003E7__wrap3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass41_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("forceUpdate", diffUpdate.ForceUpdate);
					buffer[1] = ("updateType", Enum.GetName(typeof(EUpdateType), diffUpdate.UpdateType));
					instance.Info("will move or copy files after patch.", buffer);
					string s_step_id = "diffUpdate_move_files";
					CSharpScript.Launcher.Define.HotPatchLog log = new CSharpScript.Launcher.Define.HotPatchLog
					{
						s_step_id = s_step_id
					};
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.Start(log);
					}
					_003CendLog_003E5__2 = new CSharpScript.Launcher.Define.HotPatchLog();
					_003CendLog_003E5__2.s_step_id = s_step_id;
					_003C_003E8__1.success = true;
					_003CmoveFailedAsync_003E5__3 = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass41_0._003C_003CMoveSameFiles_003Eb__0_003Ed))] (object? obj2, Func<IDoResult> doFunc) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass41_0._003C_003CMoveSameFiles_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj.doFunc = doFunc;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass41_0._003C_003CMoveSameFiles_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					};
					_003C_003E7__wrap3 = diffUpdate.EnumeratePacksWithActiveTierChild().GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_0236;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f5;
					IL_01f5:
					val.GetResult();
					if (_003C_003E8__2.CS_0024_003C_003E8__locals1.success)
					{
						_003C_003E8__2 = null;
						goto IL_0236;
					}
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
					}
					result = false;
					goto end_IL_000e;
					IL_0236:
					while (_003C_003E7__wrap3.MoveNext())
					{
						_003C_003E8__2 = new _003C_003Ec__DisplayClass41_1();
						_003C_003E8__2.CS_0024_003C_003E8__locals1 = _003C_003E8__1;
						_003C_003E8__2.item = _003C_003E7__wrap3.Current;
						if (!_003C_003E8__2.item.NeedProcessUpdate(diffUpdate.ForceUpdate))
						{
							continue;
						}
						UniTask val2 = ProcedureUtil.whetherRepeatDoOnFailed(() =>
						{
							_003C_003E8__2.CS_0024_003C_003E8__locals1.success = _003C_003E8__2.item.MoveFiles();
							return new IDoResult
							{
								Success = _003C_003E8__2.CS_0024_003C_003E8__locals1.success
							};
						}, _003CmoveFailedAsync_003E5__3, diffUpdate.UpdateType != EUpdateType.NormalUpdate);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveSameFiles_003Ed__41>(ref val, ref this);
							return;
						}
						goto IL_01f5;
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
				if (diffUpdate.ReportEvent != null)
				{
					diffUpdate.ReportEvent.End(_003CendLog_003E5__2);
				}
				result = _003C_003E8__1.success;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CendLog_003E5__2 = null;
				_003CmoveFailedAsync_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CendLog_003E5__2 = null;
			_003CmoveFailedAsync_003E5__3 = null;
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
	private struct _003CPromptNetwork_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public long updateSize;

		public DiffUpdate _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				bool flag;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_015d;
					}
					if (UKuroLauncherLibrary.GetNetworkConnectionType() != 3 || updateSize <= 10485760)
					{
						goto IL_016f;
					}
					flag = false;
					if (diffUpdate.UiEvent == null)
					{
						goto IL_00d6;
					}
					val2 = diffUpdate.UiEvent.ShowDialog(true, "HotFixTipsTitle", "HotFixNewPatch", "HotFixCancel", "HotFixUseNetworkDownload", null, LauncherTextLib.SpaceSizeFormat(updateSize)).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPromptNetwork_003Ed__50>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				flag = val2.GetResult();
				goto IL_00d6;
				IL_015d:
				val.GetResult();
				goto IL_0164;
				IL_016f:
				result = true;
				goto end_IL_000e;
				IL_00d6:
				if (!flag)
				{
					if (diffUpdate.UpdateType == EUpdateType.NormalUpdate)
					{
						AppUtil.QuitGame("用户取消下载");
					}
					if (diffUpdate.UiEvent != null)
					{
						UniTask val3 = diffUpdate.UiEvent.WaitFrame();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPromptNetwork_003Ed__50>(ref val, ref this);
							return;
						}
						goto IL_015d;
					}
					goto IL_0164;
				}
				diffUpdate.IsAllowCellDownload = true;
				goto IL_016f;
				IL_0164:
				result = false;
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
	private struct _003CResolveManifests_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiffUpdate _003C_003E4__this;

		private string _003CstepId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			bool result;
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
						goto IL_01a7;
					}
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("forceUpdate", diffUpdate.ForceUpdate);
					buffer[1] = ("updateType", Enum.GetName(typeof(EUpdateType), diffUpdate.UpdateType));
					instance.Info("get remote manifests content", buffer);
					_003CstepId_003E5__2 = "diffUpdate_resolveManifests";
					CSharpScript.Launcher.Define.HotPatchLog log = new CSharpScript.Launcher.Define.HotPatchLog
					{
						s_step_id = _003CstepId_003E5__2
					};
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.Start(log);
					}
					if (diffUpdate.UiEvent == null)
					{
						goto IL_0135;
					}
					val2 = diffUpdate.UiEvent.ShowInfo(bWithProgress: false, "ResolveIndexFile");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResolveManifests_003Ed__30>(ref val, ref this);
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
				goto IL_0135;
				IL_0135:
				if (diffUpdate.UiEvent != null)
				{
					val2 = diffUpdate.UiEvent.WaitFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResolveManifests_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_01a7;
				}
				goto IL_01ae;
				IL_01ae:
				List<ResPackageInfo>.Enumerator enumerator = diffUpdate.EnumeratePacksWithTierChildren().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ResPackageInfo current = enumerator.Current;
						if (!current.NeedProcessUpdate(diffUpdate.ForceUpdate) || string.IsNullOrEmpty(current.ResourceVersionInfo.GetManifestFileName()))
						{
							continue;
						}
						string text;
						string revertCombinedText;
						string text3;
						if (current.IsAggregatedManifest())
						{
							if (current.GetManifestHash() == null || current.GetManifestHash().Length == 0)
							{
								continue;
							}
							LauncherLog.Instance.Info("解析聚合清单", ("manifest", (object)current.GetManifestSavePath()));
							bool flag;
							(flag, text) = diffUpdate.LoadManifest(current.GetManifestSavePath());
							if (!flag || text == null || text.Length <= 0)
							{
								result = false;
							}
							else
							{
								revertCombinedText = null;
								if (!current.MustRevertVersion())
								{
									goto IL_02af;
								}
								var (flag2, text2) = diffUpdate.LoadManifest(current.GetRevertManifestPath());
								if (flag2)
								{
									revertCombinedText = text2;
									goto IL_02af;
								}
								result = false;
							}
						}
						else
						{
							bool flag3 = false;
							text3 = "";
							if (string.IsNullOrEmpty(current.GetManifestHash()))
							{
								goto IL_030d;
							}
							string manifestSavePath = current.GetManifestSavePath();
							(flag3, text3) = diffUpdate.LoadManifest(manifestSavePath);
							if (flag3)
							{
								goto IL_030d;
							}
							result = false;
						}
						goto end_IL_000e;
						IL_0351:
						string text4;
						if (text3 != null && text3.Length > 0)
						{
							PatchManifestJson patchManifest = LauncherJson.Parse<PatchManifestJson>(text3);
							PatchManifestJson revertManifest = ((text4 != null && text4.Length > 0) ? LauncherJson.Parse<PatchManifestJson>(text4) : null);
							current.SetManifest(patchManifest, revertManifest);
							current.CollectAllFiles();
						}
						continue;
						IL_030d:
						text4 = null;
						bool flag4 = false;
						if (!current.MustRevertVersion())
						{
							goto IL_0351;
						}
						(flag4, text4) = diffUpdate.LoadManifest(current.GetRevertManifestPath());
						if (flag4)
						{
							if (text4 == null || text4.Length <= 0)
							{
								continue;
							}
							goto IL_0351;
						}
						result = false;
						goto end_IL_000e;
						IL_02af:
						ResPackageInfo.BuildAggregatedItems(text, revertCombinedText);
						current.ResourceVersionInfo.UpdateVersionRecord();
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (BaseConfigController.Instance.IsPatchRecoveryEnabled())
				{
					try
					{
						PatchTaskRecord.ClearUnrecordedDirectories();
						LauncherLog.Instance.Info("[PatchTask] 已清理无任务记录的 Patch 暂存目录", default(ReadOnlySpan<(string, object)>));
					}
					catch (Exception item)
					{
						LauncherLog.Instance.Error("[PatchTask] 清理无任务记录的 Patch 暂存目录失败，继续资源更新", ("exception", (object)item));
					}
				}
				CSharpScript.Launcher.Define.HotPatchLog log2 = new CSharpScript.Launcher.Define.HotPatchLog
				{
					s_step_id = _003CstepId_003E5__2
				};
				if (diffUpdate.ReportEvent != null)
				{
					diffUpdate.ReportEvent.End(log2);
				}
				result = true;
				goto end_IL_000e;
				IL_01a7:
				val.GetResult();
				goto IL_01ae;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstepId_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstepId_003E5__2 = null;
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
	private struct _003CUseBgDownload_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiffUpdate _003C_003E4__this;

		public List<RequireFileInfo> requireFiles;

		private _003C_003Ec__DisplayClass52_0 _003C_003E8__1;

		private string _003CevaluateStep_003E5__2;

		private string _003CbgStep_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a01: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a09: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_08d1: Expected Obj, but got Unknown
			//IL_09be: Unknown result type (might be due to invalid IL or missing references)
			//IL_09c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_09c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_09e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiffUpdate diffUpdate = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0a18;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass52_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.myOwner = new object();
					diffUpdate.BgDownloadOwner = _003C_003E8__1.myOwner;
					diffUpdate.Downloader = null;
					diffUpdate.CanceledByNetworkChange = false;
					diffUpdate.UserAnsweredDialog = false;
					diffUpdate.LastNetworkType = ENetworkType.None;
					diffUpdate.DialogCb = (bool v) =>
					{
						LauncherLog.Instance.Info("原始等待(promise1)被调用！", default(ReadOnlySpan<(string, object)>));
					};
					diffUpdate.OnChangeNetworkType = (byte networkType) =>
					{
						//IL_010c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0130: Unknown result type (might be due to invalid IL or missing references)
						LauncherLog.Instance.Info("监听到切换网络", ("state", (object)Enum.GetName(typeof(ENetworkType), networkType)));
						if (!_003C_003E8__1._003C_003E4__this.IsAllowCellDownload && _003C_003E8__1._003C_003E4__this.LastNetworkType != ENetworkType.Cell && networkType == 3 && !_003C_003E8__1._003C_003E4__this.CanceledByNetworkChange)
						{
							LauncherLog.Instance.Info("因网络切换为蜂窝数据，自动取消了下载，并弹窗提示玩家！", default(ReadOnlySpan<(string, object)>));
							_003C_003E8__1._003C_003E4__this.CanceledByNetworkChange = true;
							_003C_003E8__1._003C_003E4__this.UserAnsweredDialog = false;
							if (_003C_003E8__1._003C_003E4__this.BgDownloader != null)
							{
								_003C_003E8__1._003C_003E4__this.BgDownloader.Cancel();
							}
							if (_003C_003E8__1._003C_003E4__this.Downloader != null)
							{
								_003C_003E8__1._003C_003E4__this.Downloader.CancelDownload();
							}
							if (_003C_003E8__1._003C_003E4__this.UiEvent != null)
							{
								UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(_003C_003E8__1._003C_003E4__this.UiEvent.ShowDialog(true, "HotFixTipsTitle", "HotFixNetworkChange", "HotFixQuit", "HotFixUseNetworkDownload", null), (Action<bool>)((bool ret) =>
								{
									LauncherLog.Instance.Info("用户确认了网络切为蜂窝数据确认框", ("result", (object)ret));
									_003C_003E8__1._003C_003E4__this.UserAnsweredDialog = true;
									_003C_003E8__1._003C_003E4__this.IsAllowCellDownload = _003C_003E8__1._003C_003E4__this.IsAllowCellDownload | ret;
									if (_003C_003E8__1._003C_003E4__this.DialogCb != null)
									{
										_003C_003E8__1._003C_003E4__this.DialogCb(ret);
									}
								})));
							}
						}
					};
					diffUpdate.NetworkListener.NetworkChangeDelegate.Add(diffUpdate.OnChangeNetworkType);
					_003CevaluateStep_003E5__2 = "hotpatch_mobile_procedure_evaluate";
					CSharpScript.Launcher.Define.HotPatchLog log = new CSharpScript.Launcher.Define.HotPatchLog
					{
						s_step_id = _003CevaluateStep_003E5__2
					};
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.Start(log);
					}
					_003C_003E8__1.requestList = new List<RequestFileInfo>();
					_003C_003E8__1.totalFileSize = 0L;
					List<RequireFileInfo>.Enumerator enumerator = requireFiles.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RequireFileInfo current = enumerator.Current;
							RequestFileInfo requestFileInfo = new RequestFileInfo
							{
								FileName = current.LocalPath,
								SavePath = current.LocalPath,
								Url = current.RemoteRoute,
								Size = current.Size,
								HashString = current.Hash,
								bUseDownloadCache = true
							};
							_003C_003E8__1.totalFileSize += current.Size;
							_003C_003E8__1.requestList.Add(requestFileInfo);
							string text = requestFileInfo.SavePath.Substring(0, requestFileInfo.SavePath.LastIndexOf('/'));
							if (!UBlueprintPathsLibrary.DirectoryExists(text))
							{
								UKuroLauncherLibrary.MakeDirectory(text);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E8__1.lastTotalDownSize = 0L;
					_003C_003E8__1.totalReceive = 0L;
					_003C_003E8__1.sizeMap = new Dictionary<string, long>();
					_003C_003E8__1.startDownloadTime = DateTime.Now.Ticks / 10000;
					_003C_003E8__1.lastUpdateTime = 0L;
					_003C_003E8__1.downloadSpeed = 0L;
					_003C_003E8__1.speedUpdateInterval = -1L;
					_003C_003E8__1.totalDownloadSize = 0L;
					_003C_003E8__1.startTime = DateTime.Now.Ticks / 10000;
					_003C_003E8__1.progressStep = 0;
					_003C_003E8__1.slog = new CSharpScript.Launcher.Define.HotPatchLog();
					_003C_003E8__1.slog.s_step_id = "download_progress_quarter";
					_003C_003E8__1.slog.i_download_type = (int)ResourceDiffUpdaterManager.Instance.ResUpdateState;
					_003C_003E8__1.evaluateCb = (string fileName, string showName, long thisTimeReceive, long receiveSize, long savedSize) =>
					{
						//IL_014b: Unknown result type (might be due to invalid IL or missing references)
						_003C_003E8__1.sizeMap[fileName] = savedSize;
						_003C_003E8__1.totalReceive = 0L;
						using (Dictionary<string, long>.Enumerator enumerator5 = _003C_003E8__1.sizeMap.GetEnumerator())
						{
							while (enumerator5.MoveNext())
							{
								_003C_003E8__1.totalReceive += enumerator5.Current.Value;
							}
						}
						_003C_003E8__1.lastTotalDownSize = _003C_003E8__1.totalReceive;
						_003C_003E8__1.totalDownloadSize += thisTimeReceive;
						long num6 = DateTime.Now.Ticks / 10000;
						long num7 = num6 - _003C_003E8__1.lastUpdateTime;
						_003C_003E8__1.speedUpdateInterval -= num7;
						if (_003C_003E8__1.speedUpdateInterval < 0 && num6 != _003C_003E8__1.startDownloadTime)
						{
							_003C_003E8__1.speedUpdateInterval = 500L;
							_003C_003E8__1.downloadSpeed = _003C_003E8__1.totalDownloadSize * 1000 / (num6 - _003C_003E8__1.startDownloadTime);
							_003C_003E8__1.totalDownloadSize = 0L;
							_003C_003E8__1.startDownloadTime = num6;
						}
						_003C_003E8__1.lastUpdateTime = num6;
						float num8 = (float)(_003C_003E8__1.totalReceive * 100 / _003C_003E8__1.totalFileSize) / 100f;
						if (_003C_003E8__1._003C_003E4__this.UiEvent != null)
						{
							try
							{
								_003C_003E8__1._003C_003E4__this.UiEvent.UpdatePatchDownProgress(bNeedWait: false, num8, showName, LauncherTextLib.DownloadSpeedFormat(_003C_003E8__1.downloadSpeed), LauncherTextLib.SpaceSizeFormat(_003C_003E8__1.totalReceive), LauncherTextLib.SpaceSizeFormat(_003C_003E8__1.totalFileSize));
							}
							catch (Exception item)
							{
								LauncherLog.Instance.Error("ui显示评估进度出现异常", ("exception", (object)item));
							}
							bool flag = false;
							if (num8 >= 1f && _003C_003E8__1.progressStep < 4)
							{
								flag = true;
								_003C_003E8__1.progressStep = 4;
								_003C_003E8__1.slog.i_type = 100;
							}
							else if ((double)num8 >= 0.75 && _003C_003E8__1.progressStep < 3)
							{
								flag = true;
								_003C_003E8__1.progressStep = 3;
								_003C_003E8__1.slog.i_type = 75;
							}
							else if ((double)num8 >= 0.5 && _003C_003E8__1.progressStep < 2)
							{
								flag = true;
								_003C_003E8__1.progressStep = 2;
								_003C_003E8__1.slog.i_type = 50;
							}
							else if ((double)num8 >= 0.25 && _003C_003E8__1.progressStep < 1)
							{
								flag = true;
								_003C_003E8__1.progressStep = 1;
								_003C_003E8__1.slog.i_type = 25;
							}
							if (flag)
							{
								_003C_003E8__1.slog.i_download_time = (int)((num6 - _003C_003E8__1.startTime) / 1000);
								_003C_003E8__1.slog.i_avg_speed = (int)((!(_003C_003E8__1.slog.i_download_time <= 0)) ? (_003C_003E8__1.totalReceive / (1024 * _003C_003E8__1.slog.i_download_time)).Value : 0);
								_003C_003E8__1.slog.i_resource_size = (int)(_003C_003E8__1.totalReceive / 1048576);
								_003C_003E8__1._003C_003E4__this.ReportEvent?.Event(_003C_003E8__1.slog);
							}
						}
					};
					_003C_003E8__1.bIsCompleteEvaluate = false;
					_003C_003E8__1.allDownloadSuccess = false;
					_003C_003E8__1.startIndex = 0;
					_003C_003E8__1.evaluateSkipped = false;
					Func<bool, UniTask<IDownloadResult>> downloadFunc = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass52_0._003C_003CUseBgDownload_003Eb__3_003Ed))] (bool retry) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass52_0._003C_003CUseBgDownload_003Eb__3_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDownloadResult>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass52_0._003C_003CUseBgDownload_003Eb__3_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					};
					Func<string, UniTask<bool>> showFailedDialog = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass52_0._003C_003CUseBgDownload_003Eb__4_003Ed))] (string text2) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass52_0._003C_003CUseBgDownload_003Eb__4_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj.text = text2;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass52_0._003C_003CUseBgDownload_003Eb__4_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					};
					diffUpdate.DialogCb = (bool v) =>
					{
						LauncherLog.Instance.Info("原始等待(promise2)被调用！", default(ReadOnlySpan<(string, object)>));
					};
					val = diffUpdate.DownloadRestrictByNetwork(downloadFunc, showFailedDialog).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUseBgDownload_003Ed__52>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				diffUpdate.Downloader = null;
				if (!result)
				{
					diffUpdate.NetworkListener.NetworkChangeDelegate.Remove(diffUpdate.OnChangeNetworkType);
					result2 = false;
				}
				else
				{
					CSharpScript.Launcher.Define.HotPatchLog log2 = new CSharpScript.Launcher.Define.HotPatchLog
					{
						s_step_id = _003CevaluateStep_003E5__2
					};
					if (diffUpdate.ReportEvent != null)
					{
						diffUpdate.ReportEvent.End(log2);
					}
					if (!_003C_003E8__1.allDownloadSuccess)
					{
						_003CbgStep_003E5__3 = "hotpatch_mobile_procedure_bg_download";
						CSharpScript.Launcher.Define.HotPatchLog log3 = new CSharpScript.Launcher.Define.HotPatchLog
						{
							s_step_id = _003CbgStep_003E5__3
						};
						if (diffUpdate.ReportEvent != null)
						{
							diffUpdate.ReportEvent.Start(log3);
						}
						_003C_003E8__1.prefixList = new TArray<string>();
						List<string>.Enumerator enumerator2 = UrlPrefixSelector.Instance.GetAllPrefixList(!_003C_003E8__1.evaluateSkipped).GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								string current2 = enumerator2.Current;
								_003C_003E8__1.prefixList.Add(current2);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						_003C_003E8__1.pendingRequests = new List<RequestFileInfo>();
						int num2 = 0;
						_003C_003E8__1.lastTotalDownSize = 0L;
						List<RequestFileInfo>.Enumerator enumerator3 = _003C_003E8__1.requestList.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								RequestFileInfo current3 = enumerator3.Current;
								num2++;
								if (num2 < _003C_003E8__1.startIndex)
								{
									_003C_003E8__1.lastTotalDownSize += current3.Size.Value;
								}
								else if (num2 == _003C_003E8__1.startIndex && _003C_003E8__1.totalReceive - _003C_003E8__1.lastTotalDownSize == current3.Size)
								{
									_003C_003E8__1.lastTotalDownSize += current3.Size.Value;
								}
								else
								{
									_003C_003E8__1.pendingRequests.Add(current3);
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
						if (diffUpdate.UpdateType == EUpdateType.NormalUpdate)
						{
							List<(RequestFileInfo, int)> list = new List<(RequestFileInfo, int)>();
							List<RequestFileInfo> list2 = new List<RequestFileInfo>();
							for (int num3 = 0; num3 < _003C_003E8__1.pendingRequests.Count; num3++)
							{
								RequestFileInfo requestFileInfo2 = _003C_003E8__1.pendingRequests[num3];
								if (_003CUseBgDownload_003Eg__IsPriorityPakFile_007C52_11(requestFileInfo2.SavePath))
								{
									list.Add((requestFileInfo2, num3));
								}
								else
								{
									list2.Add(requestFileInfo2);
								}
							}
							list.Sort(((RequestFileInfo Request, int Index) a, (RequestFileInfo Request, int Index) b) =>
							{
								int num6 = b.Request.Size.GetValueOrDefault().CompareTo(a.Request.Size.GetValueOrDefault());
								return (num6 == 0) ? a.Index.CompareTo(b.Index) : num6;
							});
							_003C_003E8__1.pendingRequests.Clear();
							List<(RequestFileInfo, int)>.Enumerator enumerator4 = list.GetEnumerator();
							try
							{
								while (enumerator4.MoveNext())
								{
									(RequestFileInfo, int) current4 = enumerator4.Current;
									_003C_003E8__1.pendingRequests.Add(current4.Item1);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
								}
							}
							_003C_003E8__1.pendingRequests.AddRange(list2);
						}
						_003C_003E8__1.rDownloadInfoList = new TArray<FKuroRequestDownloadInfo>();
						enumerator3 = _003C_003E8__1.pendingRequests.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								RequestFileInfo current5 = enumerator3.Current;
								FKuroRequestDownloadInfo val2 = new FKuroRequestDownloadInfo();
								val2.FileName = current5.FileName;
								val2.HashString = current5.HashString;
								val2.SavePath = current5.SavePath;
								val2.Size = current5.Size.Value;
								val2.Url = current5.Url;
								_003C_003E8__1.rDownloadInfoList.Add(val2);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							}
						}
						diffUpdate.BgDownloader = null;
						_003C_003E8__1.bgCb = (int requestIndex, long savedSize) =>
						{
							//IL_0105: Unknown result type (might be due to invalid IL or missing references)
							if (requestIndex >= 0 && requestIndex < _003C_003E8__1.pendingRequests.Count)
							{
								RequestFileInfo requestFileInfo3 = _003C_003E8__1.pendingRequests[requestIndex];
								string fileName = requestFileInfo3.FileName;
								if (fileName != null)
								{
									fileName = (KuroApplication.IsBuildShipping() ? requestFileInfo3.HashString : fileName);
									long num6 = DateTime.Now.Ticks / 10000;
									long num7 = num6 - _003C_003E8__1.lastUpdateTime;
									_003C_003E8__1.speedUpdateInterval -= num7;
									if (_003C_003E8__1.speedUpdateInterval < 0)
									{
										_003C_003E8__1.speedUpdateInterval = 500L;
										_003C_003E8__1.downloadSpeed = _003C_003E8__1._003C_003E4__this.BgDownloader.GetBpsSpeed();
									}
									_003C_003E8__1.lastUpdateTime = num6;
									_003C_003E8__1.totalReceive = _003C_003E8__1.lastTotalDownSize + savedSize;
									float num8 = (float)(_003C_003E8__1.totalReceive * 100 / _003C_003E8__1.totalFileSize) / 100f;
									if (_003C_003E8__1._003C_003E4__this.UiEvent != null)
									{
										try
										{
											_003C_003E8__1._003C_003E4__this.UiEvent.UpdatePatchDownProgress(bNeedWait: false, num8, fileName, LauncherTextLib.DownloadSpeedFormat(_003C_003E8__1.downloadSpeed), LauncherTextLib.SpaceSizeFormat(_003C_003E8__1.totalReceive), LauncherTextLib.SpaceSizeFormat(_003C_003E8__1.totalFileSize));
										}
										catch (Exception item)
										{
											LauncherLog.Instance.Error("ui显示下载进度出现异常", ("exception", (object)item));
										}
										bool flag = false;
										if (num8 >= 1f && _003C_003E8__1.progressStep < 4)
										{
											flag = true;
											_003C_003E8__1.progressStep = 4;
											_003C_003E8__1.slog.i_type = 100;
										}
										else if ((double)num8 >= 0.75 && _003C_003E8__1.progressStep < 3)
										{
											flag = true;
											_003C_003E8__1.progressStep = 3;
											_003C_003E8__1.slog.i_type = 75;
										}
										else if ((double)num8 >= 0.5 && _003C_003E8__1.progressStep < 2)
										{
											flag = true;
											_003C_003E8__1.progressStep = 2;
											_003C_003E8__1.slog.i_type = 50;
										}
										else if ((double)num8 >= 0.25 && _003C_003E8__1.progressStep < 1)
										{
											flag = true;
											_003C_003E8__1.progressStep = 1;
											_003C_003E8__1.slog.i_type = 25;
										}
										if (flag)
										{
											_003C_003E8__1.slog.i_download_time = (int)((num6 - _003C_003E8__1.startTime) / 1000);
											_003C_003E8__1.slog.i_avg_speed = (int)((!(_003C_003E8__1.slog.i_download_time <= 0)) ? (_003C_003E8__1.totalReceive / (1024 * _003C_003E8__1.slog.i_download_time)).Value : 0);
											_003C_003E8__1.slog.i_resource_size = (int)(_003C_003E8__1.totalReceive / 1048576);
											_003C_003E8__1._003C_003E4__this.ReportEvent?.Event(_003C_003E8__1.slog);
										}
									}
									if (_003C_003E8__1._003C_003E4__this.UiEvent?.TryShowNoticeWindowOnce != null)
									{
										string arg = "调用位置: DiffUpdate.UseBgDownload";
										_003C_003E8__1._003C_003E4__this.UiEvent.TryShowNoticeWindowOnce(_003C_003E8__1.totalFileSize, arg);
									}
								}
							}
						};
						Func<bool, UniTask<IDownloadResult>> downloadFunc2 = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass52_0._003C_003CUseBgDownload_003Eb__7_003Ed))] (bool retry) =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0039: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec__DisplayClass52_0._003C_003CUseBgDownload_003Eb__7_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDownloadResult>.Create();
							obj._003C_003E4__this = _003C_003E8__1;
							obj.retry = retry;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass52_0._003C_003CUseBgDownload_003Eb__7_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						};
						Func<string, UniTask<bool>> showFailedDialog2 = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass52_0._003C_003CUseBgDownload_003Eb__8_003Ed))] (string text2) =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0039: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec__DisplayClass52_0._003C_003CUseBgDownload_003Eb__8_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
							obj._003C_003E4__this = _003C_003E8__1;
							obj.text = text2;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass52_0._003C_003CUseBgDownload_003Eb__8_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						};
						diffUpdate.DialogCb = (bool v) =>
						{
							LauncherLog.Instance.Info("原始等待(promise3)被调用！", default(ReadOnlySpan<(string, object)>));
						};
						val = diffUpdate.DownloadRestrictByNetwork(downloadFunc2, showFailedDialog2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUseBgDownload_003Ed__52>(ref val, ref this);
							return;
						}
						goto IL_0a18;
					}
					if (_003C_003E8__1.progressStep < 4)
					{
						long num4 = DateTime.Now.Ticks / 10000;
						_003C_003E8__1.progressStep = 4;
						_003C_003E8__1.slog.i_type = 100;
						_003C_003E8__1.slog.i_download_time = (int)((num4 - _003C_003E8__1.startTime) / 1000);
						_003C_003E8__1.slog.i_avg_speed = (int)((!(_003C_003E8__1.slog.i_download_time <= 0)) ? (_003C_003E8__1.totalFileSize / (1024 * _003C_003E8__1.slog.i_download_time)).Value : 0);
						_003C_003E8__1.slog.i_resource_size = (int)(_003C_003E8__1.totalFileSize / 1048576);
						diffUpdate.ReportEvent?.Event(_003C_003E8__1.slog);
					}
					diffUpdate.NetworkListener.NetworkChangeDelegate.Remove(diffUpdate.OnChangeNetworkType);
					result2 = true;
				}
				goto end_IL_000e;
				IL_0a18:
				bool result3 = val.GetResult();
				if (result3 && _003C_003E8__1.progressStep < 4)
				{
					long num5 = DateTime.Now.Ticks / 10000;
					_003C_003E8__1.progressStep = 4;
					_003C_003E8__1.slog.i_type = 100;
					_003C_003E8__1.slog.i_download_time = (int)((num5 - _003C_003E8__1.startTime) / 1000);
					_003C_003E8__1.slog.i_avg_speed = (int)((!(_003C_003E8__1.slog.i_download_time <= 0)) ? (_003C_003E8__1.totalFileSize / (1024 * _003C_003E8__1.slog.i_download_time)).Value : 0);
					_003C_003E8__1.slog.i_resource_size = (int)(_003C_003E8__1.totalFileSize / 1048576);
					diffUpdate.ReportEvent?.Event(_003C_003E8__1.slog);
				}
				diffUpdate.NetworkListener.NetworkChangeDelegate.Remove(diffUpdate.OnChangeNetworkType);
				CSharpScript.Launcher.Define.HotPatchLog log4 = new CSharpScript.Launcher.Define.HotPatchLog
				{
					s_step_id = _003CbgStep_003E5__3
				};
				if (diffUpdate.ReportEvent != null)
				{
					diffUpdate.ReportEvent.End(log4);
				}
				result2 = result3;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CevaluateStep_003E5__2 = null;
				_003CbgStep_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CevaluateStep_003E5__2 = null;
			_003CbgStep_003E5__3 = null;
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

	private bool CanceledByNetworkChange;

	private bool UserAnsweredDialog;

	private ENetworkType LastNetworkType = ENetworkType.None;

	private bool IsAllowCellDownload;

	private UKuroBgPrefixDownload? BgDownloader;

	private UKuroNetworkChange? NetworkListenerInternal;

	private Action<bool>? DialogCb;

	private Action<byte> OnChangeNetworkType;

	private bool IsStopped;

	private object? BgDownloadOwner;

	private List<LocalFileInfo> ExtraFileSpace = new List<LocalFileInfo>();

	private List<RequireFileInfo> ExtraRequireFileInfo = new List<RequireFileInfo>();

	private List<Action<long, long, bool>> SpaceNotEnoughHandlers = new List<Action<long, long, bool>>();

	private readonly List<ResPackageInfo> ResPackageInfos;

	private UrlPrefixDownload Downloader;

	private readonly IDiffUpdateUiEvent? UiEvent;

	private readonly IDiffUpdateReportEvent? ReportEvent;

	private readonly bool ForceUpdate;

	public bool HadDiskChange;

	private bool bReportNeedDownload;

	private readonly EUpdateType UpdateType;

	protected UKuroNetworkChange NetworkListener
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected Obj, but got Unknown
			if (NetworkListenerInternal == null)
			{
				NetworkListenerInternal = new UKuroNetworkChange();
			}
			return NetworkListenerInternal;
		}
	}

	public DiffUpdate(List<ResPackageInfo> resPackageInfos, UrlPrefixDownload downloader, IDiffUpdateUiEvent? uiEvent, IDiffUpdateReportEvent? reportEvent, bool forceUpdate = false, EUpdateType updateType = EUpdateType.NormalUpdate)
	{
		ResPackageInfos = resPackageInfos;
		Downloader = downloader;
		UiEvent = uiEvent;
		ReportEvent = reportEvent;
		ForceUpdate = forceUpdate;
		UpdateType = updateType;
	}

	private RequestFileInfo? CreateManifestRequestOrNot(string filePath, string hash, string remoteRoute)
	{
		if (hash == null || hash.Length == 0)
		{
			return null;
		}
		if (UKuroLauncherLibrary.CheckFileSha1(filePath, hash))
		{
			LauncherLog.Instance.Info("已下载过清单文件", ("manifest", (object)filePath));
			return null;
		}
		if (UBlueprintPathsLibrary.FileExists(filePath))
		{
			UKuroLauncherLibrary.DeleteFile(filePath);
		}
		return new RequestFileInfo
		{
			HashString = hash,
			Size = 0L,
			bUseDownloadCache = false,
			Url = (remoteRoute ?? ""),
			SavePath = filePath
		};
	}

	private List<ResPackageInfo> EnumeratePacksWithTierChildren()
	{
		HashSet<ResPackageInfo> hashSet = new HashSet<ResPackageInfo>(ResPackageInfos);
		foreach (ResPackageInfo resPackageInfo in ResPackageInfos)
		{
			foreach (ResPackageInfo allTierPackageInfo in resPackageInfo.GetAllTierPackageInfos())
			{
				hashSet.Add(allTierPackageInfo);
			}
		}
		return new List<ResPackageInfo>(hashSet);
	}

	private List<ResPackageInfo> EnumeratePacksWithActiveTierChild(ETier? tier = null)
	{
		return ResPackageInfo.EnumerateWithTierChild(ResPackageInfos, tier ?? RemoteInfo.Instance.ActiveTier);
	}

	[AsyncStateMachine(typeof(_003CHasContentOnRemote_003Ed__27))]
	public UniTask<List<RequestFileInfo>> HasContentOnRemote()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHasContentOnRemote_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<RequestFileInfo>>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHasContentOnRemote_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDownloadManifests_003Ed__28))]
	public UniTask<bool> DownloadManifests(List<RequestFileInfo> requests)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadManifests_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.requests = requests;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadManifests_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private (bool, string) LoadManifest(string filePath)
	{
		string text = null;
		if (!UKuroStaticLibrary.LoadFileToString(ref text, filePath))
		{
			LauncherLog.Instance.Warn("index文件不存在", ("file", (object)filePath));
			return (false, "");
		}
		string text2 = null;
		if (!UKuroLauncherLibrary.Decrypt(text, ref text2))
		{
			LauncherLog.Instance.Warn("index文件内容无法解析", ("file", (object)filePath));
			return (false, "");
		}
		string item = text2.Trim();
		return (true, item);
	}

	[AsyncStateMachine(typeof(_003CResolveManifests_003Ed__30))]
	public UniTask<bool> ResolveManifests()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CResolveManifests_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResolveManifests_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ForEachExpectedTargetFile(Action<string, string, long, string> visitor)
	{
		foreach (ResPackageInfo resPackageInfo in ResPackageInfos)
		{
			if (resPackageInfo.NeedProcessUpdate(ForceUpdate))
			{
				resPackageInfo.EnumerateExpectedTargetFiles(visitor);
			}
		}
	}

	public void ForEachShaderPak(Action<ChangedShaderPak> visitor)
	{
		foreach (ResPackageInfo item in EnumeratePacksWithActiveTierChild())
		{
			if (!item.NeedProcessUpdate(ForceUpdate))
			{
				continue;
			}
			foreach (ChangedShaderPak shaderPak in item.GetShaderPaks())
			{
				visitor(shaderPak);
			}
		}
	}

	public void ForEachExpectedExtraTargetFile(Action<string, string, long, string> visitor)
	{
		if (ExtraRequireFileInfo == null || ExtraRequireFileInfo.Count <= 0)
		{
			return;
		}
		foreach (RequireFileInfo item in ExtraRequireFileInfo)
		{
			string text = item.LocalPath.Replace("\\", "/");
			int num = text.LastIndexOf('/');
			string arg = text.Substring(num + 1);
			visitor(arg, item.Hash, item.Size, item.LocalPath);
		}
	}

	[AsyncStateMachine(typeof(_003CAnalyzeRequireFiles_003Ed__34))]
	public UniTask<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> AnalyzeRequireFiles(EUpdateMode updateMode = EUpdateMode.All, bool firstTimeUpdate = false, bool bIsLauncher = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CAnalyzeRequireFiles_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)>.Create();
		obj._003C_003E4__this = this;
		obj.updateMode = updateMode;
		obj.firstTimeUpdate = firstTimeUpdate;
		obj.bIsLauncher = bIsLauncher;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAnalyzeRequireFiles_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private (long totalNeed, long savedSize, long extra) CalcTotalNeedAndSaved(List<LocalFileInfo> fileSpace, ETier? tier = null)
	{
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		long num4 = 0L;
		long num5 = 0L;
		foreach (ResPackageInfo item in EnumeratePacksWithActiveTierChild(tier))
		{
			if (item.NeedProcessUpdate(ForceUpdate))
			{
				PackageSpaceModel spaceModel = item.SpaceModel;
				num += spaceModel.DownloadSize;
				num2 += spaceModel.SavedSize;
				long num6 = num4 + spaceModel.PatchPeak;
				if (num5 < num6)
				{
					num5 = num6;
				}
				num4 += spaceModel.PatchNetDelta;
				num3 += spaceModel.CopySize;
			}
		}
		long num7 = num4 + num3;
		long num8 = ((num5 > num7) ? num5 : num7);
		if (num8 < 0)
		{
			num8 = 0L;
		}
		long num9 = num + num8;
		long num10 = num2;
		foreach (LocalFileInfo item2 in fileSpace)
		{
			num9 += item2.ExpectSize;
			num10 += item2.GetLocalSize();
		}
		return (totalNeed: num9, savedSize: num10, extra: num8);
	}

	private (long need, long localSaved, long extra) CalcRealtimeNeedSpace(List<RequireFileInfo> requireFiles, bool bIncludePatchExtra)
	{
		long num = 2097152L;
		long num2 = 10485760L;
		long num3 = 0L;
		long num4 = 0L;
		foreach (RequireFileInfo requireFile in requireFiles)
		{
			long localSize = new DestFileInfo(requireFile.LocalPath, requireFile.LocalPath, requireFile.Size, requireFile.RemoteRoute, requireFile.Hash).GetLocalSize();
			num4 += localSize;
			long num5 = requireFile.Size - localSize;
			if (num5 > 0)
			{
				num3 += num5;
			}
		}
		long num6 = 0L;
		if (bIncludePatchExtra)
		{
			long item = CalcTotalNeedAndSaved(new List<LocalFileInfo>()).extra;
			num6 = Math.Max(0L, item);
			num3 += num6;
		}
		num3 += num2;
		return (need: (num3 >= num) ? num3 : num, localSaved: num4, extra: num6);
	}

	[AsyncStateMachine(typeof(_003CDownloadFiles_003Ed__37))]
	public UniTask<bool> DownloadFiles(List<RequireFileInfo> requireFiles, long needSpace, bool bUseBgDownload = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadFiles_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.requireFiles = requireFiles;
		obj.needSpace = needSpace;
		obj.bUseBgDownload = bUseBgDownload;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadFiles_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecutePatch_003Ed__38))]
	public UniTask<(bool, List<RequireFileInfo>, long)> ExecutePatch()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecutePatch_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(bool, List<RequireFileInfo>, long)>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecutePatch_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecutePatchLegacy_003Ed__39))]
	private UniTask<(bool, List<RequireFileInfo>, long)> ExecutePatchLegacy()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecutePatchLegacy_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(bool, List<RequireFileInfo>, long)>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecutePatchLegacy_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDownloadMissFiles_003Ed__40))]
	public UniTask<bool> DownloadMissFiles(List<RequireFileInfo> requireFiles, long needSpace, bool bHasMiss, bool bUseBgDownload = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadMissFiles_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.requireFiles = requireFiles;
		obj.needSpace = needSpace;
		obj.bHasMiss = bHasMiss;
		obj.bUseBgDownload = bUseBgDownload;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadMissFiles_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMoveSameFiles_003Ed__41))]
	public UniTask<bool> MoveSameFiles()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveSameFiles_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveSameFiles_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool ProcessRecord()
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("forceUpdate", ForceUpdate);
		buffer[1] = ("updateType", Enum.GetName(typeof(EUpdateType), UpdateType));
		instance.Info("res updated and update record.", buffer);
		string s_step_id = "diffUpdate_update_record";
		CSharpScript.Launcher.Define.HotPatchLog hotPatchLog = new CSharpScript.Launcher.Define.HotPatchLog();
		hotPatchLog.s_step_id = s_step_id;
		if (ReportEvent != null)
		{
			ReportEvent.Start(hotPatchLog);
		}
		foreach (ResPackageInfo item in EnumeratePacksWithActiveTierChild())
		{
			if (item.NeedProcessUpdate(ForceUpdate))
			{
				item.UpdateRecord();
				if (item.HadDeletion)
				{
					HadDiskChange = true;
				}
			}
		}
		if (BaseConfigController.Instance.IsPatchRecoveryEnabled())
		{
			foreach (ResPackageInfo item2 in EnumeratePacksWithActiveTierChild())
			{
				if (item2.NeedProcessUpdate(ForceUpdate))
				{
					item2.CompletePatchTasks();
				}
			}
		}
		CSharpScript.Launcher.Define.HotPatchLog hotPatchLog2 = new CSharpScript.Launcher.Define.HotPatchLog();
		hotPatchLog2.s_step_id = s_step_id;
		if (ReportEvent != null)
		{
			ReportEvent.End(hotPatchLog2);
		}
		return true;
	}

	public bool NeedReboot()
	{
		foreach (ResPackageInfo item in EnumeratePacksWithActiveTierChild())
		{
			if (item.NeedProcessUpdate(ForceUpdate) && item.NeedRebootModuleOrApp())
			{
				return true;
			}
		}
		return false;
	}

	public bool HasMountedRestartRequiredPak18(TArray<string> mountedPaks)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> hashSet = new HashSet<string>();
		Enumerator<string> enumerator = mountedPaks.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (current.Contains("pakchunk18"))
				{
					hashSet.Add(current);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (hashSet.Count == 0)
		{
			return false;
		}
		foreach (ResPackageInfo item2 in EnumeratePacksWithActiveTierChild())
		{
			if (!item2.NeedProcessUpdate(ForceUpdate))
			{
				continue;
			}
			foreach (var item3 in item2.GetMountInfos().Item2)
			{
				string item = item3.Item1;
				if (item.Contains("pakchunk18") && !hashSet.Contains(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsHotFixOrNot()
	{
		foreach (ResPackageInfo item in EnumeratePacksWithActiveTierChild())
		{
			if (item.NeedProcessUpdate(ForceUpdate) && item.IsHotFixOrNot())
			{
				return true;
			}
		}
		return false;
	}

	public void MountFiles()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("forceUpdate", ForceUpdate);
		buffer[1] = ("updateType", Enum.GetName(typeof(EUpdateType), UpdateType));
		instance.Info("will mount the res files.", buffer);
		if (UiEvent != null)
		{
			UiEvent.ShowInfo(bWithProgress: false, "MountPak");
		}
		foreach (ResPackageInfo item in EnumeratePacksWithActiveTierChild())
		{
			if (!item.NeedProcessUpdate(ForceUpdate))
			{
				continue;
			}
			var (list, list2) = item.GetMountInfos();
			foreach (string item2 in list)
			{
				UKuroPakMountStatic.UnmountPak(item2);
			}
			foreach (var (text, text2, num) in list2)
			{
				UKuroPakMountStatic.MountPak(text, num);
				if (!CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame() && CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsPlatform())
				{
					UKuroPakMountStatic.AddSha1Check(text, text2);
				}
			}
		}
		if (!CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame() && CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsPlatform())
		{
			UKuroPakMountStatic.StartSha1Check();
		}
	}

	public (long, long, long, long, long) CalcNeedSizeInfo(ETier tier = ETier.None)
	{
		List<RequireFileInfo> list = new List<RequireFileInfo>();
		foreach (ResPackageInfo item5 in EnumeratePacksWithActiveTierChild(tier))
		{
			if (item5.NeedProcessUpdate(ForceUpdate))
			{
				List<RequireFileInfo> item = item5.AnalyzeRequireFiles().requireFiles;
				list.AddRange(item);
			}
		}
		(long totalNeed, long savedSize, long extra) tuple = CalcTotalNeedAndSaved(ExtraFileSpace, tier);
		long item2 = tuple.totalNeed;
		long item3 = tuple.savedSize;
		long num = 0L;
		foreach (RequireFileInfo item6 in list)
		{
			num += item6.Size;
		}
		foreach (RequireFileInfo item7 in ExtraRequireFileInfo)
		{
			num += item7.Size;
		}
		string resSaveDir = ResPackageInfo.GetResSaveDir();
		long item4 = ResPackageInfo.GetTotalAndFreeSpace(resSaveDir).Item2;
		long num2 = Math.Max(0L, item2 - item3) + 10485760;
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("path", resSaveDir);
		buffer[1] = ("needSize", num2);
		buffer[2] = ("freeSize", item4);
		buffer[3] = ("savedSize", item3);
		buffer[4] = ("totalNeed", item2);
		buffer[5] = ("totalReqFileSize", num);
		instance.Info("calc need size info.", buffer);
		return (num2, item4, item3, item2, num);
	}

	public void Stop()
	{
		IsStopped = true;
		if (Downloader != null)
		{
			Downloader.CancelDownload();
		}
		if (BgDownloader != null)
		{
			BgDownloader.Cancel();
		}
	}

	public void Resume()
	{
		IsStopped = false;
	}

	[AsyncStateMachine(typeof(_003CPromptNetwork_003Ed__50))]
	public UniTask<bool> PromptNetwork(long updateSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPromptNetwork_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.updateSize = updateSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPromptNetwork_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CForegroundDownload_003Ed__51))]
	private UniTask<bool> ForegroundDownload(List<RequireFileInfo> requireFiles)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CForegroundDownload_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.requireFiles = requireFiles;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CForegroundDownload_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUseBgDownload_003Ed__52))]
	private UniTask<bool> UseBgDownload(List<RequireFileInfo> requireFiles)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUseBgDownload_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.requireFiles = requireFiles;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUseBgDownload_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDownloadRestrictByNetwork_003Ed__53))]
	private UniTask<bool> DownloadRestrictByNetwork(Func<bool, UniTask<IDownloadResult>> downloadFunc, Func<string, UniTask<bool>> showFailedDialog)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadRestrictByNetwork_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.downloadFunc = downloadFunc;
		obj.showFailedDialog = showFailedDialog;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadRestrictByNetwork_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CBackgroundDownload_003Ed__54))]
	private UniTask<(int, int)> BackgroundDownload(UKuroBgPrefixDownload bgDownloader, TArray<string> prefixList, TArray<FKuroRequestDownloadInfo> requestInfos, Action<int, long> cb, bool retry = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CBackgroundDownload_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(int, int)>.Create();
		obj._003C_003E4__this = this;
		obj.bgDownloader = bgDownloader;
		obj.prefixList = prefixList;
		obj.requestInfos = requestInfos;
		obj.cb = cb;
		obj.retry = retry;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBackgroundDownload_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckUsedPatch_003Ed__55))]
	protected UniTask<bool> CheckUsedPatch(long needSize, long patchDownloadSize, long allDownloadSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckUsedPatch_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.needSize = needSize;
		obj.patchDownloadSize = patchDownloadSize;
		obj.allDownloadSize = allDownloadSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckUsedPatch_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDoesSavedDirHaveEnoughSpace_003Ed__56))]
	protected UniTask<bool> DoesSavedDirHaveEnoughSpace(long needSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDoesSavedDirHaveEnoughSpace_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.needSize = needSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoesSavedDirHaveEnoughSpace_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RegisterExtraRequireFiles(List<LocalFileInfo> extraFileSpace, List<RequireFileInfo> extraRequireFileInfo)
	{
		ExtraFileSpace = extraFileSpace;
		ExtraRequireFileInfo = extraRequireFileInfo;
	}

	public int RemoveExtraRequireFiles(Func<string, bool> shouldRemove)
	{
		int count = ExtraRequireFileInfo.Count;
		ExtraRequireFileInfo.RemoveAll((RequireFileInfo it) => shouldRemove(it.LocalPath));
		ExtraFileSpace.RemoveAll((LocalFileInfo it) => shouldRemove(it.FilePath));
		return count - ExtraRequireFileInfo.Count;
	}

	public void AppendResPackageInfo(List<ResPackageInfo> resPackageInfos)
	{
		foreach (ResPackageInfo resPackageInfo in resPackageInfos)
		{
			if (!ResPackageInfos.Contains(resPackageInfo))
			{
				ResPackageInfos.Add(resPackageInfo);
			}
		}
	}

	public void AddSpaceNotEnoughHandler(Action<long, long, bool> handler)
	{
		SpaceNotEnoughHandlers.Add(handler);
	}

	public void InvokeSpaceNotEnoughHandlers(long needSize, long freeSize, bool isRetry)
	{
		foreach (Action<long, long, bool> spaceNotEnoughHandler in SpaceNotEnoughHandlers)
		{
			spaceNotEnoughHandler(needSize, freeSize, isRetry);
		}
	}

	[CompilerGenerated]
	internal static bool _003CUseBgDownload_003Eg__IsPriorityPakFile_007C52_11(string path)
	{
		string fileName = Path.GetFileName(path.Replace('\\', '/'));
		if (Regex.IsMatch(fileName, "^pakchunk(?:0|1|19)(?=[-_.])", RegexOptions.IgnoreCase))
		{
			if (!fileName.EndsWith(".pak", StringComparison.OrdinalIgnoreCase) && !fileName.EndsWith(".sig", StringComparison.OrdinalIgnoreCase) && !fileName.EndsWith(".utoc", StringComparison.OrdinalIgnoreCase))
			{
				return fileName.EndsWith(".ucas", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}
}
