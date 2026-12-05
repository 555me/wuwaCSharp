using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class VoiceLanguageToggle : LanguageToggleBase, IResourceUpdateView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowNotEnoughSpaceConfirmation_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public long totalSize;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.VoiceDownloadShortOfSpace);
					Action value = () =>
					{
						tcs.TrySetResult(true);
					};
					Action value2 = () =>
					{
						tcs.TrySetResult(false);
					};
					string text = LauncherTextLib.SpaceSizeFormat(totalSize);
					confirmBoxDataNew.SetTextArgs(text);
					confirmBoxDataNew.FunctionMap[2] = value;
					confirmBoxDataNew.FunctionMap[1] = value2;
					ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowNotEnoughSpaceConfirmation_003Ed__1>(ref val, ref this);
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

	private string? LanguageCode;

	public LanguageUpdater? Updater;

	private string LastProgressText = "";

	private Action? DownloadStatusCallback;

	[AsyncStateMachine(typeof(_003CShowNotEnoughSpaceConfirmation_003Ed__1))]
	public UniTask<bool> ShowNotEnoughSpaceConfirmation(long totalSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowNotEnoughSpaceConfirmation_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.totalSize = totalSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowNotEnoughSpaceConfirmation_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdatePatchProgress(long receiveSize, long curProgress, long totalProgress, long downloadSpeed)
	{
		if (Updater == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("languageCode", LanguageCode ?? "");
			instance.Error((ELogModule)5, (ELogAuthor)65, "UpdatePatchProgress时，找不到对应的LanguageUpdater", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		if (curProgress == totalProgress)
		{
			Updater.CalculateDownloadStatus("VoiceLanguageToggle UpdatePatchProgress");
			DownloadStatusCallback?.Invoke();
		}
		if (Updater.IsDownloading)
		{
			UpdateProgressUi(curProgress, totalProgress, downloadSpeed);
		}
	}

	public void SetDownloadStatusCallback(Action callback)
	{
		DownloadStatusCallback = callback;
	}

	public void RefreshUi()
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Invalid comparison between Unknown and I4
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(2);
		if (Updater == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("languageCode", LanguageCode ?? "");
			instance.Error((ELogModule)5, (ELogAuthor)65, "RefreshUi时，找不到对应的LanguageUpdater", new ReadOnlySpan<(string, object)>(in reference));
			((UUIItem)text).SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(true);
		if (!Updater.IsDownloading)
		{
			string value = "";
			string text2 = LauncherTextLib.SpaceSizeFormat(Updater.TotalDiskSize);
			int targetConfig = MenuController.Instance.GetTargetConfig(EFunction.VOICELANGUAGE);
			bool flag = Index == targetConfig;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("index", Index);
			buffer[1] = ("targetIndex", targetConfig);
			buffer[2] = ("languageCode", LanguageCode ?? "");
			buffer[3] = ("updaterStatus", Updater.Status);
			buffer[4] = ("isInUse", flag);
			instance2.Info((ELogModule)247, (ELogAuthor)96, "[语音下载] VoiceLanguageToggle.RefreshUi", (ReadOnlySpan<(string, object)>)buffer);
			if (flag)
			{
				value = TextConfig.Instance.GetTextById("InUse");
			}
			else if ((int)Updater.Status == 1)
			{
				value = TextConfig.Instance.GetTextById("Pausing");
				string value2 = LauncherTextLib.SpaceSizeFormat(Updater.LocalDiskSize);
				string value3 = text2;
				ProgressBuilder.Clear();
				ProgressBuilder.Append(value2);
				ProgressBuilder.Append("/");
				ProgressBuilder.Append(value3);
				text2 = ProgressBuilder.ToString();
			}
			else if ((int)Updater.Status == 0)
			{
				value = TextConfig.Instance.GetTextById("NotDownloaded");
				text2 = "";
			}
			ProgressBuilder.Clear();
			ProgressBuilder.Append(value);
			ProgressBuilder.Append("\t");
			ProgressBuilder.Append(text2);
			text.SetText(ProgressBuilder.ToString(), true);
		}
		else if (LastProgressText == "")
		{
			UpdateProgressUi(Updater.LocalDiskSize, Updater.TotalDiskSize, 0L);
		}
		else
		{
			text.SetText(LastProgressText, true);
		}
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
	}

	protected override void OnStart()
	{
		base.OnStart();
		LanguageCode = GameSettingsManager.Instance.GetAudioCodeById(Index);
		if (string.IsNullOrEmpty(LanguageCode))
		{
			Log.Instance.Error((ELogModule)5, (ELogAuthor)65, "创建VoiceLanguageToggle时，找不到对应的语言配置", new ReadOnlySpan<(string, object)>(("Index", (object)Index)));
			return;
		}
		Updater = LanguageUpdateManager.Instance.GetUpdater(LanguageCode);
		if (Updater == null)
		{
			Log.Instance.Error((ELogModule)5, (ELogAuthor)65, "创建VoiceLanguageToggle时，找不到对应的LanguageUpdater", new ReadOnlySpan<(string, object)>(("languageCode", (object)LanguageCode)));
			return;
		}
		Updater.UpdateView.SetImplement((IResourceUpdateView)(object)this);
		RefreshUi();
	}

	public LanguageUpdater? GetUpdater()
	{
		string audioCodeById = GameSettingsManager.Instance.GetAudioCodeById(Index);
		return LanguageUpdateManager.Instance.GetUpdater(audioCodeById);
	}

	private void UpdateProgressUi(long nowVal, long allVal, long downloadSpeed)
	{
		string value = LauncherTextLib.SpaceSizeFormat(nowVal);
		string value2 = LauncherTextLib.SpaceSizeFormat(allVal);
		ProgressBuilder.Clear();
		ProgressBuilder.Append(value);
		ProgressBuilder.Append("/");
		ProgressBuilder.Append(value2);
		LastProgressText = ProgressBuilder.ToString();
		GetText(2).SetText(LastProgressText, true);
	}

	protected override void OnBeforeDestroy()
	{
		if (Updater == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("languageCode", LanguageCode ?? "");
			instance.Error((ELogModule)5, (ELogAuthor)65, "销毁VoiceLanguageToggle时，找不到对应的LanguageUpdater", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			Updater.UpdateView.SetImplement((IResourceUpdateView)null);
			Updater.UpdateView.SetImplement((IResourceUpdateView)(object)new LanguageDownloadTips(Updater, GetMainText()));
		}
	}
}
