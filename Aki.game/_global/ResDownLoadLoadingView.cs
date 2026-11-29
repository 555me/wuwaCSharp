using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using UnrealEngine;

public class ResDownLoadLoadingView : UiViewBase
{
	private enum EComponentDefine
	{
		BarTexture,
		ProgressText,
		SpeedText
	}

	private TimerHandle? TimerHandle;

	private long MaxSize;

	public ResDownLoadLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EVideoDownloadStatus>(EEventName.ResDownLoadStateRefresh, ResDownLoadStateRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ResDownLoadStateRefresh, (Delegate)new Action<EVideoDownloadStatus>(ResDownLoadStateRefresh));
	}

	protected override void OnStart()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		ResourceManagerController.Instance.ChangeHttpTickFrequency();
		RefreshView();
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			RefreshView();
		}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
	}

	private void DownloadFinish()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "DownLoadText_Downing");
		float num = (float)MaxSize / (float)MaxSize;
		string text = HotFixManager.ByteConverter(0L) + "/s ";
		string text2 = "(" + HotFixManager.ByteConverter(MaxSize) + "/" + HotFixManager.ByteConverter(MaxSize) + ") ";
		GetTexture(0).SetFillAmount(num);
		string text3 = (num * 100f).ToString("F2").TrimEnd('0').TrimEnd('.') + "%";
		GetText(2).SetText(text + text2 + text3, true);
	}

	private void RefreshView()
	{
		(long, long, long, long) downLoadProgress = VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)5).GetDownLoadProgress();
		MaxSize = downLoadProgress.Item3;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "DownLoadText_Downing");
		float num = (float)downLoadProgress.Item2 / (float)downLoadProgress.Item3;
		string text = HotFixManager.ByteConverter(downLoadProgress.Item4) + "/s ";
		string text2 = "(" + HotFixManager.ByteConverter(downLoadProgress.Item2) + "/" + HotFixManager.ByteConverter(downLoadProgress.Item3) + ") ";
		GetTexture(0).SetFillAmount(num);
		string text3 = (num * 100f).ToString("F2").TrimEnd('0').TrimEnd('.') + "%";
		GetText(2).SetText(text + text2 + text3, true);
	}

	private void ResDownLoadStateRefresh(EVideoDownloadStatus state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 3)
		{
			DownloadFinish();
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ResDownLoadDoneConfirm);
			confirmBoxDataNew.IsEscViewTriggerCallBack = true;
			confirmBoxDataNew.FunctionMap.Add(0, () =>
			{
				CloseMe();
				QuestResourceModel.Instance.UserClicked();
			});
			confirmBoxDataNew.FunctionMap.Add(1, () =>
			{
				CloseMe();
				QuestResourceModel.Instance.UserClicked();
			});
			ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
		ResourceManagerController.Instance.RestoreHttpTickFrequency();
	}
}
