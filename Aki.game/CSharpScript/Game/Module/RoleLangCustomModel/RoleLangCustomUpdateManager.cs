using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Module;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Updater;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.RoleLangCustomModel;

public class RoleLangCustomUpdateManager
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public string name;

		public UniTaskCompletionSource<ResourceDiffUpdater?> creating;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public List<string> packageNames;

		public UniTaskCompletionSource<ResourceDiffUpdater?> listCreating;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartDownload_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public RoleLangCustomUpdateManager _003C_003E4__this;

		public IRoleLangCustomLangPackageInfo info;

		private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

		private bool _003CpausedDuringCreating_003E5__2;

		private ResourceDiffUpdater _003Cupdater_003E5__3;

		private Awaiter<ResourceDiffUpdater?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Invalid comparison between Unknown and I4
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0373: Unknown result type (might be due to invalid IL or missing references)
			//IL_0378: Unknown result type (might be due to invalid IL or missing references)
			//IL_0380: Unknown result type (might be due to invalid IL or missing references)
			//IL_0335: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_033e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0304: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Invalid comparison between Unknown and I4
			int num = _003C_003E1__state;
			RoleLangCustomUpdateManager roleLangCustomUpdateManager = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0100;
				}
				if (num == 1)
				{
					goto IL_032b;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass10_0();
				_003C_003E8__1.name = roleLangCustomUpdateManager.GetPackageName(info);
				if (!roleLangCustomUpdateManager.CreatingPauseMap.Contains(_003C_003E8__1.name))
				{
					_003CpausedDuringCreating_003E5__2 = false;
					if (!roleLangCustomUpdateManager.UpdaterMap.TryGetValue(_003C_003E8__1.name, out _003Cupdater_003E5__3))
					{
						if (!roleLangCustomUpdateManager.CreatingMap.TryGetValue(_003C_003E8__1.name, out _003C_003E8__1.creating))
						{
							_003C_003E8__1.creating = new UniTaskCompletionSource<ResourceDiffUpdater>();
							roleLangCustomUpdateManager.CreatingMap[_003C_003E8__1.name] = _003C_003E8__1.creating;
							UniTaskExtensions.Forget(PumpCreating());
						}
						goto IL_0100;
					}
					goto IL_02d0;
				}
				roleLangCustomUpdateManager.CreatingPauseMap.Remove(_003C_003E8__1.name);
				result = false;
				goto end_IL_000e;
				IL_032b:
				try
				{
					Awaiter val2;
					if (num != 1)
					{
						UniTask val = _003Cupdater_003E5__3.UpdateResourceProcedure();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartDownload_003Ed__10>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
					}
					val2.GetResult();
				}
				catch
				{
				}
				finally
				{
					if (num < 0)
					{
						roleLangCustomUpdateManager.RunningSet.Remove(_003C_003E8__1.name);
					}
				}
				result = (int)_003Cupdater_003E5__3.UpdateStatus == 4;
				goto end_IL_000e;
				IL_0100:
				try
				{
					Awaiter<ResourceDiffUpdater> val3;
					if (num != 0)
					{
						val3 = _003C_003E8__1.creating.Task.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ResourceDiffUpdater>, _003CStartDownload_003Ed__10>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					ResourceDiffUpdater result2 = val3.GetResult();
					_003Cupdater_003E5__3 = result2;
				}
				finally
				{
					if (num < 0)
					{
						roleLangCustomUpdateManager.CreatingMap.Remove(_003C_003E8__1.name);
						if (_003Cupdater_003E5__3 != null && roleLangCustomUpdateManager.CreatingPauseMap.Contains(_003C_003E8__1.name))
						{
							_003Cupdater_003E5__3.Stop();
							roleLangCustomUpdateManager.CreatingPauseMap.Remove(_003C_003E8__1.name);
							_003CpausedDuringCreating_003E5__2 = true;
						}
					}
				}
				if (_003Cupdater_003E5__3 != null)
				{
					if (!roleLangCustomUpdateManager.UpdaterMap.ContainsKey(_003C_003E8__1.name))
					{
						roleLangCustomUpdateManager.UpdaterMap[_003C_003E8__1.name] = _003Cupdater_003E5__3;
						_003Cupdater_003E5__3.AddOnDownloadFinish((Action<EResDownloadStatus>)roleLangCustomUpdateManager.CheckAllDownloadComplete);
					}
					goto IL_02d0;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("roleId", info.RoleId);
				buffer[1] = ("langType", info.LangIndex);
				buffer[2] = ("name", _003C_003E8__1.name);
				instance.Error((ELogModule)63, (ELogAuthor)78, "StartDownload CreateRoleVoiceUpdater 返回空", (ReadOnlySpan<(string, object)>)buffer);
				result = false;
				goto end_IL_000e;
				IL_02d0:
				if (_003CpausedDuringCreating_003E5__2)
				{
					result = false;
				}
				else if (roleLangCustomUpdateManager.RunningSet.Contains(_003C_003E8__1.name))
				{
					result = false;
				}
				else
				{
					if ((int)_003Cupdater_003E5__3.UpdateStatus != 1)
					{
						roleLangCustomUpdateManager.RunningSet.Add(_003C_003E8__1.name);
						goto IL_032b;
					}
					result = false;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cupdater_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cupdater_003E5__3 = null;
			_003C_003Et__builder.SetResult(result);
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003CStartDownload_003Eg__PumpCreating_007C0_003Ed))]
			UniTask PumpCreating()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass10_0._003C_003CStartDownload_003Eg__PumpCreating_007C0_003Ed obj2 = default;
				obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj2._003C_003E4__this = this;
				obj2._003C_003E1__state = -1;
				obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003CStartDownload_003Eg__PumpCreating_007C0_003Ed>(ref obj2);
				return obj2._003C_003Et__builder.Task;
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
	private struct _003CStartDownloadList_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public RoleLangCustomUpdateManager _003C_003E4__this;

		public List<IRoleLangCustomLangPackageInfo> infoList;

		private _003C_003Ec__DisplayClass23_0 _003C_003E8__1;

		private bool _003CpausedDuringCreating_003E5__2;

		private Awaiter<ResourceDiffUpdater?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Invalid comparison between Unknown and I4
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Invalid comparison between Unknown and I4
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleLangCustomUpdateManager roleLangCustomUpdateManager = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_00a2;
				}
				if (num == 1)
				{
					goto IL_01bb;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass23_0();
				_003C_003E8__1.packageNames = roleLangCustomUpdateManager.GetListPackageNames(infoList);
				if (_003C_003E8__1.packageNames.Count != 0)
				{
					_003CpausedDuringCreating_003E5__2 = false;
					if (roleLangCustomUpdateManager.ListUpdater == null)
					{
						if (roleLangCustomUpdateManager.ListCreating == null)
						{
							_003C_003E8__1.listCreating = new UniTaskCompletionSource<ResourceDiffUpdater>();
							roleLangCustomUpdateManager.ListCreating = _003C_003E8__1.listCreating;
							UniTaskExtensions.Forget(PumpListCreating());
						}
						goto IL_00a2;
					}
					goto IL_0196;
				}
				result = false;
				goto end_IL_000e;
				IL_0196:
				if (_003CpausedDuringCreating_003E5__2)
				{
					result = false;
				}
				else
				{
					if ((int)roleLangCustomUpdateManager.ListUpdater.UpdateStatus != 1)
					{
						goto IL_01bb;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00a2:
				try
				{
					Awaiter<ResourceDiffUpdater> val;
					if (num != 0)
					{
						val = roleLangCustomUpdateManager.ListCreating.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ResourceDiffUpdater>, _003CStartDownloadList_003Ed__23>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					ResourceDiffUpdater result2 = val.GetResult();
					roleLangCustomUpdateManager.ListUpdater = result2;
				}
				finally
				{
					if (num < 0)
					{
						roleLangCustomUpdateManager.ListCreating = null;
						if (roleLangCustomUpdateManager.ListUpdater != null && roleLangCustomUpdateManager.ListCreatingPaused)
						{
							roleLangCustomUpdateManager.ListUpdater.Stop();
							roleLangCustomUpdateManager.ListCreatingPaused = false;
							_003CpausedDuringCreating_003E5__2 = true;
						}
					}
				}
				if (roleLangCustomUpdateManager.ListUpdater != null)
				{
					goto IL_0196;
				}
				Log.Instance.Error((ELogModule)63, (ELogAuthor)78, "StartDownloadList CreateRoleVoiceUpdater 返回空", new ReadOnlySpan<(string, object)>(("packageNames", (object)string.Join(",", _003C_003E8__1.packageNames))));
				result = false;
				goto end_IL_000e;
				IL_01bb:
				try
				{
					Awaiter val3;
					if (num != 1)
					{
						UniTask val2 = roleLangCustomUpdateManager.ListUpdater.UpdateResourceProcedure();
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartDownloadList_003Ed__23>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
					}
					val3.GetResult();
				}
				catch
				{
				}
				result = (int)roleLangCustomUpdateManager.ListUpdater.UpdateStatus == 4;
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
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass23_0._003C_003CStartDownloadList_003Eg__PumpListCreating_007C0_003Ed))]
			UniTask PumpListCreating()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass23_0._003C_003CStartDownloadList_003Eg__PumpListCreating_007C0_003Ed obj2 = default;
				obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj2._003C_003E4__this = this;
				obj2._003C_003E1__state = -1;
				obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass23_0._003C_003CStartDownloadList_003Eg__PumpListCreating_007C0_003Ed>(ref obj2);
				return obj2._003C_003Et__builder.Task;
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

	private const string PACKAGE_NAME = "{0}_{1}";

	private const int COOLDOWNTIME = 1000;

	private readonly Dictionary<string, ResourceDiffUpdater> UpdaterMap = new Dictionary<string, ResourceDiffUpdater>();

	private readonly Dictionary<string, UniTaskCompletionSource<ResourceDiffUpdater?>> CreatingMap = new Dictionary<string, UniTaskCompletionSource<ResourceDiffUpdater>>();

	private readonly HashSet<string> CreatingPauseMap = new HashSet<string>();

	private readonly HashSet<string> RunningSet = new HashSet<string>();

	protected double NoSpaceTime;

	private ResourceDiffUpdater? ListUpdater;

	private UniTaskCompletionSource<ResourceDiffUpdater?>? ListCreating;

	private bool ListCreatingPaused;

	public void Init()
	{
	}

	public void Clear()
	{
		UpdaterMap.Clear();
		CreatingMap.Clear();
		CreatingPauseMap.Clear();
		RunningSet.Clear();
	}

	public string GetPackageName(IRoleLangCustomLangPackageInfo info)
	{
		string roleLangStateGroup = RoleConfig.Instance.GetRoleLangStateGroup(info.RoleId);
		if (StringUtils.IsBlank(roleLangStateGroup))
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)78, "GetPackageName StateGroup 为空", new ReadOnlySpan<(string, object)>(("roleId", (object)info.RoleId)));
			return "";
		}
		string audioCode = LanguageSystem.Instance.GetLanguageDefineByType(info.LangIndex).AudioCode;
		return StringUtils.Format("{0}_{1}", new string[2] { roleLangStateGroup, audioCode });
	}

	[AsyncStateMachine(typeof(_003CStartDownload_003Ed__10))]
	public UniTask<bool> StartDownload(IRoleLangCustomLangPackageInfo info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartDownload_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartDownload_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void CheckAllDownloadComplete(EResDownloadStatus state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Invalid comparison between Unknown and I4
		if ((int)state == 6)
		{
			double now = Time.Instance.Now;
			if (!(now - NoSpaceTime < 1000.0))
			{
				NoSpaceTime = now;
				ScrollingTipsController.Instance.ShowTipsByTextId("VoiceDIY_Tips_OutOfMemory");
			}
		}
		else
		{
			if ((int)state != 4)
			{
				return;
			}
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, ResourceDiffUpdater> item in UpdaterMap)
			{
				if ((int)item.Value.UpdateStatus == 4)
				{
					list.Add(item.Key);
				}
			}
			foreach (string item2 in list)
			{
				UpdaterMap.Remove(item2);
			}
			foreach (ResourceDiffUpdater value in UpdaterMap.Values)
			{
				if ((int)value.UpdateStatus == 1)
				{
					return;
				}
			}
			ScrollingTipsController.Instance.ShowTipsByTextId("Notice_VoiceDIY_Download_Success");
		}
	}

	public bool IsDownloading(IRoleLangCustomLangPackageInfo info)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		string packageName = GetPackageName(info);
		if (CreatingMap.ContainsKey(packageName))
		{
			return !CreatingPauseMap.Contains(packageName);
		}
		if (!UpdaterMap.TryGetValue(packageName, out ResourceDiffUpdater value))
		{
			return false;
		}
		return (int)value.UpdateStatus == 1;
	}

	public void PauseDownload(IRoleLangCustomLangPackageInfo info)
	{
		string packageName = GetPackageName(info);
		ResourceDiffUpdater value;
		if (CreatingMap.ContainsKey(packageName))
		{
			CreatingPauseMap.Add(packageName);
		}
		else if (!UpdaterMap.TryGetValue(packageName, out value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("roleId", info.RoleId);
			buffer[1] = ("langType", info.LangIndex);
			buffer[2] = ("name", packageName);
			instance.Error((ELogModule)63, (ELogAuthor)78, "PauseDownload 未找到 Updater", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			value.Stop();
		}
	}

	public List<int> GetDownloadProgress(IRoleLangCustomLangPackageInfo info)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		string packageName = GetPackageName(info);
		if (UpdaterMap.TryGetValue(packageName, out ResourceDiffUpdater value) && (int)value.UpdateStatus == 1 && value.ViewInfo != null)
		{
			return new List<int>
			{
				(int)value.ViewInfo.SavedSize,
				(int)value.ViewInfo.TotalSize
			};
		}
		ResPackageInfo roleVoiceInfo = ResPackageInfo.GetRoleVoiceInfo(packageName);
		if (roleVoiceInfo == null)
		{
			return new List<int> { 0, 1 };
		}
		var (num, num2) = roleVoiceInfo.CalculateSavedSizeAndTotalSize();
		return new List<int>
		{
			(int)num,
			(int)num2
		};
	}

	public long GetDownloadingSavedSizeTotal()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		long num = 0L;
		foreach (ResourceDiffUpdater value in UpdaterMap.Values)
		{
			if ((int)value.UpdateStatus == 1)
			{
				ResourceUpdateViewAgent viewInfo = value.ViewInfo;
				if (viewInfo != null)
				{
					num += viewInfo.SavedSize;
				}
			}
		}
		return num;
	}

	public ELanguageDownloadStatus GetDownloadStatus(IRoleLangCustomLangPackageInfo info)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		if (ResourceDiffUpdaterManager.Instance.VoiceModule.IsVoiceDownloadEnable())
		{
			string packageName = GetPackageName(info);
			ResPackageInfo roleVoiceInfo = ResPackageInfo.GetRoleVoiceInfo(packageName);
			if (roleVoiceInfo != null && roleVoiceInfo.IsCompleteDownload())
			{
				return (ELanguageDownloadStatus)2;
			}
			if (!CreatingMap.ContainsKey(packageName))
			{
				if (UpdaterMap.TryGetValue(packageName, out ResourceDiffUpdater value))
				{
					EResDownloadStatus updateStatus = value.UpdateStatus;
					if (updateStatus - 1 > 1)
					{
						if ((int)updateStatus == 4)
						{
							return (ELanguageDownloadStatus)2;
						}
						return (ELanguageDownloadStatus)0;
					}
					return (ELanguageDownloadStatus)1;
				}
				return (ELanguageDownloadStatus)0;
			}
			return (ELanguageDownloadStatus)1;
		}
		return (ELanguageDownloadStatus)2;
	}

	public void DeletePackage(List<IRoleLangCustomLangPackageInfo> infoList)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		List<string> list = new List<string>();
		foreach (IRoleLangCustomLangPackageInfo info in infoList)
		{
			string packageName = GetPackageName(info);
			if (UpdaterMap.TryGetValue(packageName, out ResourceDiffUpdater value))
			{
				if ((int)value.UpdateStatus == 1)
				{
					value.Stop();
				}
				UpdaterMap.Remove(packageName);
			}
			list.Add(packageName);
		}
		((BaseResourceModule)ResourceDiffUpdaterManager.Instance.VoiceModule).Delete((IReadOnlyList<string>)list);
	}

	public bool IsListDownloading()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if (ListCreating != null)
		{
			return !ListCreatingPaused;
		}
		ResourceDiffUpdater? listUpdater = ListUpdater;
		if (listUpdater == null)
		{
			return false;
		}
		return (int)listUpdater.UpdateStatus == 1;
	}

	private List<string> GetListPackageNames(List<IRoleLangCustomLangPackageInfo> infoList)
	{
		List<string> list = new List<string>();
		foreach (IRoleLangCustomLangPackageInfo info in infoList)
		{
			string packageName = GetPackageName(info);
			if (!StringUtils.IsBlank(packageName))
			{
				list.Add(packageName);
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CStartDownloadList_003Ed__23))]
	public UniTask<bool> StartDownloadList(List<IRoleLangCustomLangPackageInfo> infoList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartDownloadList_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.infoList = infoList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartDownloadList_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PauseDownloadList()
	{
		if (ListCreating != null)
		{
			ListCreatingPaused = true;
		}
		else if (ListUpdater == null)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)78, "PauseDownloadList 未找到 ListUpdater", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ListUpdater.Stop();
		}
	}

	public void DeletePackageList(List<IRoleLangCustomLangPackageInfo> infoList)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		List<string> listPackageNames = GetListPackageNames(infoList);
		if (ListUpdater != null)
		{
			if ((int)ListUpdater.UpdateStatus == 1)
			{
				ListUpdater.Stop();
			}
			ListUpdater = null;
		}
		ListCreatingPaused = false;
		if (listPackageNames.Count != 0)
		{
			((BaseResourceModule)ResourceDiffUpdaterManager.Instance.VoiceModule).Delete((IReadOnlyList<string>)listPackageNames);
		}
	}
}
