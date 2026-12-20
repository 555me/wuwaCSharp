using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Updater;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Module;

public class VoiceResourceModule : BaseResourceModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPrepareManifests_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private string _003Cname_003E5__2;

		private DiffUpdate _003CdiffUpdater_003E5__3;

		private Awaiter<List<RequestFileInfo>> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_00d6;
				}
				List<ResPackageInfo> list = new List<ResPackageInfo>();
				if (ResPackageInfo.AggregatedManifestInfo != null)
				{
					list.Add(ResPackageInfo.AggregatedManifestInfo);
				}
				List<ResPackageInfo>.Enumerator enumerator = ResPackageInfo.GetAllLanguageInfos().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ResPackageInfo current = enumerator.Current;
						list.Add(current);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				bool flag;
				if (list.Count != 0)
				{
					UrlPrefixDownload downloader = new UrlPrefixDownload();
					ResourceUpdateViewAgent uiAgent = new ResourceUpdateViewAgent();
					ResourceDiffUpdateUiEvent resourceDiffUpdateUiEvent = new ResourceDiffUpdateUiEvent();
					resourceDiffUpdateUiEvent.InitEvent(uiAgent);
					_003Cname_003E5__2 = "VoiceLanguageManifestUpdater";
					UpdateReportEvent reportEvent = new UpdateReportEvent(_003Cname_003E5__2);
					_003CdiffUpdater_003E5__3 = new DiffUpdate(list, downloader, resourceDiffUpdateUiEvent, reportEvent, forceUpdate: true, EUpdateType.IndependentLang);
					flag = true;
					goto IL_00d6;
				}
				LauncherLog.Instance.Info("No voice/language package to analysis manifests.", default(ReadOnlySpan<(string, object)>));
				result = true;
				goto end_IL_0007;
				IL_00d6:
				try
				{
					Awaiter<List<RequestFileInfo>> val2;
					Awaiter<bool> val;
					List<RequestFileInfo> result2;
					switch (num)
					{
					default:
						val2 = _003CdiffUpdater_003E5__3.HasContentOnRemote().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<RequestFileInfo>>, _003CPrepareManifests_003Ed__1>(ref val2, ref this);
							return;
						}
						goto IL_0148;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0148;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01b3;
					case 2:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_01b3:
						if (!val.GetResult())
						{
							LauncherLog.Instance.Info("DownloadManifests failed", ("Updater", (object)_003Cname_003E5__2));
						}
						val = _003CdiffUpdater_003E5__3.ResolveManifests().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareManifests_003Ed__1>(ref val, ref this);
							return;
						}
						break;
						IL_0148:
						result2 = val2.GetResult();
						val = _003CdiffUpdater_003E5__3.DownloadManifests(result2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareManifests_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_01b3;
					}
					flag = val.GetResult();
					if (!flag)
					{
						LauncherLog.Instance.Info("ResolveManifests failed", ("Updater", (object)_003Cname_003E5__2));
					}
				}
				catch (Exception error)
				{
					flag = false;
					LauncherLog.Instance.ErrorWithStack("analysis language manifests exception.", error, ("Updater", (object)_003Cname_003E5__2));
				}
				result = flag;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cname_003E5__2 = null;
				_003CdiffUpdater_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cname_003E5__2 = null;
			_003CdiffUpdater_003E5__3 = null;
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

	private const long MB_SIZE = 1048576L;

	[AsyncStateMachine(typeof(_003CPrepareManifests_003Ed__1))]
	public override UniTask<bool> PrepareManifests()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareManifests_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareManifests_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override PackClassification ClassifyPacks(ResourceSelectionContext context, ETier tier = ETier.None, bool forceMax = false)
	{
		HashSet<string> hashSet = new HashSet<string>(LauncherLanguageLib.Instance.GetUsedAudioCodes());
		bool flag = !IsVoiceDownloadEnable();
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		long num = 0L;
		int num2 = 0;
		int num3 = 0;
		foreach (KeyValuePair<string, ResPackageInfo> roleVoiceInfo in ResPackageInfo.RoleVoiceInfos)
		{
			string key = roleVoiceInfo.Key;
			ResPackageInfo value = roleVoiceInfo.Value;
			string audioCodeFromPackKey = GetAudioCodeFromPackKey(key);
			bool flag2 = hashSet.Contains(audioCodeFromPackKey);
			bool flag3 = !string.IsNullOrEmpty(value.ResourceVersionInfo.RecordVersion);
			if (!flag && !flag2 && !flag3)
			{
				continue;
			}
			List<RequireFileInfo> item = value.AnalyzeRequireFiles(bForceDownload: false, tier).requireFiles;
			long num4 = 0L;
			foreach (RequireFileInfo item2 in item)
			{
				num4 += item2.Size;
			}
			if (flag2)
			{
				num2++;
			}
			else if (flag3)
			{
				num3++;
			}
			list.Add(value);
			num += num4;
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("tier", tier);
		buffer[1] = ("downloadAll", flag);
		buffer[2] = ("usedAudioCodes", ResourceUpdateUtils.FormatLogList(hashSet));
		buffer[3] = ("usedLanguage.count", num2);
		buffer[4] = ("existingOtherLanguage.count", num3);
		buffer[5] = ("count", list.Count);
		buffer[6] = ("totalSize", $"{num / 1048576} MB");
		instance.Info("RoleVoice package 分类完成", buffer);
		return new PackClassification
		{
			MinPacks = list,
			MaxPacks = list,
			MinSize = num,
			MaxSize = num
		};
	}

	public bool IsVoiceDownloadEnable()
	{
		if (VideoResUpdate.Instance.GetIsSeparateVideo() && !CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame())
		{
			return !CSharpScript.Launcher.Platform.Platform.Instance.IsMacPlatform();
		}
		return false;
	}

	public bool IsVoiceClearEnable()
	{
		return !CSharpScript.Launcher.Platform.Platform.Instance.IsMacPlatform();
	}

	public override long GetLocalSize(IReadOnlyList<string> pakNames)
	{
		long num = 0L;
		foreach (string pakName in pakNames)
		{
			ResPackageInfo roleVoiceInfo = ResPackageInfo.GetRoleVoiceInfo(pakName);
			if (roleVoiceInfo != null)
			{
				long item = roleVoiceInfo.AnalyzeRequireFiles().allFileSavedSize;
				num += item;
			}
			else
			{
				LauncherLog.Instance.Warn("RoleVoice package 获取角色语音大小时未找到资源包信息: " + pakName, default(ReadOnlySpan<(string, object)>));
			}
		}
		return num;
	}

	public override void Delete(IReadOnlyList<string> pakNames)
	{
		foreach (string pakName in pakNames)
		{
			ResPackageInfo roleVoiceInfo = ResPackageInfo.GetRoleVoiceInfo(pakName);
			if (roleVoiceInfo != null)
			{
				roleVoiceInfo.DeleteLocalFiles();
				roleVoiceInfo.ClearRecord();
			}
			else
			{
				LauncherLog.Instance.Warn("RoleVoice package 卸载角色语音时未找到资源包信息: " + pakName, default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	public long GetLocalSizeByAudioCode(string audioCode)
	{
		long num = 0L;
		ResPackageInfo languageInfo = ResPackageInfo.GetLanguageInfo(audioCode);
		if (languageInfo != null)
		{
			(List<RequireFileInfo>, long, long, long, long, long, long, long, int) tuple = languageInfo.AnalyzeRequireFiles();
			long num2 = tuple.Item2 + tuple.Item8;
			num += num2;
		}
		foreach (var item in GetRoleVoicesByAudioCode(audioCode))
		{
			(List<RequireFileInfo>, long, long, long, long, long, long, long, int) tuple2 = item.Item2.AnalyzeRequireFiles();
			long num3 = tuple2.Item2 + tuple2.Item8;
			num += num3;
		}
		return num;
	}

	public void DeleteByAudioCode(string audioCode)
	{
		if (!IsVoiceClearEnable())
		{
			return;
		}
		ResPackageInfo languageInfo = ResPackageInfo.GetLanguageInfo(audioCode);
		if (languageInfo != null)
		{
			languageInfo.DeleteLocalFiles();
			languageInfo.ClearRecord();
			LauncherLog.Instance.Info("RoleVoice package 已删除语言包: " + audioCode, default(ReadOnlySpan<(string, object)>));
		}
		foreach (var (text, resPackageInfo) in GetRoleVoicesByAudioCode(audioCode))
		{
			resPackageInfo.DeleteLocalFiles();
			resPackageInfo.ClearRecord();
			LauncherLog.Instance.Info("RoleVoice package 已删除角色语音包: " + text, default(ReadOnlySpan<(string, object)>));
		}
		LanguageUpdater updater = LanguageUpdateManager.Instance.GetUpdater(audioCode);
		if (updater != null)
		{
			updater.CalculateDownloadStatus("VoiceModule DeleteByAudioCode");
			updater.Status = ELanguageDownloadStatus.None;
		}
	}

	private string GetAudioCodeFromPackKey(string packKey)
	{
		return packKey.Split('_')[^1];
	}

	private List<(string, ResPackageInfo)> GetRoleVoicesByAudioCode(string audioCode)
	{
		List<(string, ResPackageInfo)> list = new List<(string, ResPackageInfo)>();
		foreach (KeyValuePair<string, ResPackageInfo> roleVoiceInfo in ResPackageInfo.RoleVoiceInfos)
		{
			if (GetAudioCodeFromPackKey(roleVoiceInfo.Key) == audioCode)
			{
				list.Add((roleVoiceInfo.Key, roleVoiceInfo.Value));
			}
		}
		return list;
	}
}
