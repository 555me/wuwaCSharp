using System;
using System.Collections.Generic;
using UnrealEngine;

internal class MontageTask
{
	public UAnimMontage? Montage;

	public float BlendInTime;

	public int MontagePathHash;

	public string MontageName = "";

	public bool MontageNeedPush2Server;

	public Action<float>? RemainCallback;

	private UAsyncTaskPlayMontageAndWait? UeMontageTask;

	private bool ReadyToPlay;

	private bool Playing;

	private bool InvalidInternal;

	public BaseMontageComponent? MontageComponent;

	public int Handle;

	public Action? PlayCallback;

	public Action<bool>? EndCallback;

	public bool Invalid => InvalidInternal;

	public MontageTask(BaseMontageComponent? montageComponent, int handle, Action? playCallback = null, Action<bool>? endCallback = null)
	{
		MontageComponent = montageComponent;
		Handle = handle;
		PlayCallback = playCallback;
		EndCallback = endCallback;
		ReadyToPlay = false;
	}

	public void InitWithPath(string montageName, float blendInTime = -1f)
	{
		BlendInTime = blendInTime;
		MontageName = montageName;
		UAnimMontage val = MontageComponent?.GetMontageByName(montageName);
		string text = MontageComponent?.GetMontagePathByName(montageName);
		if (MontageComponent == null || val == null || string.IsNullOrEmpty(text))
		{
			InvalidInternal = true;
		}
		else
		{
			InitInternal(val, montageName, text, blendInTime);
		}
	}

	public void InitWithMontage(UAnimMontage montage, float blendInTime = -1f)
	{
		BlendInTime = blendInTime;
		string text = ((montage != null) ? ((UnrealUObject)montage).GetName() : null);
		string text2 = MontageComponent?.GetMontagePathByName(text);
		if (MontageComponent == null || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text))
		{
			InvalidInternal = true;
		}
		else
		{
			InitInternal(montage, text, text2, blendInTime);
		}
	}

	private void InitInternal(UAnimMontage montage, string montageName, string path, float blendInTime)
	{
		if (montage == null)
		{
			InvalidInternal = true;
			return;
		}
		BlendInTime = blendInTime;
		MontageName = ((UnrealUObject)montage).GetName();
		MontagePathHash = UGASBPLibrary.FnvHash(path);
		MontageNeedPush2Server = MontageComponent?.IsMontageNeedPush2Server(montageName) ?? false;
		if (!InvalidInternal)
		{
			Montage = montage;
			if (ReadyToPlay)
			{
				Play();
			}
		}
	}

	public void Play(float startPosition = 0f, float remainedTrigger = -1f)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (InvalidInternal)
		{
			return;
		}
		PlayCallback?.Invoke();
		if (Montage != null && !Playing)
		{
			float blendTime = Montage.BlendIn.BlendTime;
			if (BlendInTime >= 0f)
			{
				Montage.BlendIn.BlendTime = BlendInTime;
			}
			float num = (BaseMontageComponent.RemainedTriggerOn ? remainedTrigger : (-1f));
			UeMontageTask = UAsyncTaskPlayMontageAndWait.ListenRemainForPlayMontage(MontageComponent.GetMainAnimInstance(), Montage, 1f, startPosition, FNameUtil.NONE, num);
			if (UeMontageTask.MontageLength <= 0f)
			{
				EndCallback?.Invoke(obj: true);
				MontageComponent.EndMontageTask(Handle);
				return;
			}
			if (BlendInTime >= 0f)
			{
				Montage.BlendIn.BlendTime = blendTime;
			}
			UeMontageTask.EndCallback.Add((Action<bool>)((bool isInterrupted) =>
			{
				EndCallback?.Invoke(isInterrupted);
				MontageComponent.EndMontageTask(Handle);
			}));
			UeMontageTask.RemainCallback.Add((Action<float>)((float remainTime) =>
			{
				RemainCallback?.Invoke(remainTime);
			}));
			MontageComponent.PushMontageInfo(new MontageInfo
			{
				MontageNames = new List<string>(),
				MontageTaskMessageId = MontageComponent.MontageTaskMessageId
			}, Montage);
			Playing = true;
		}
		ReadyToPlay = true;
	}

	public void EndTask()
	{
		UAsyncTaskPlayMontageAndWait? ueMontageTask = UeMontageTask;
		if (ueMontageTask != null)
		{
			ueMontageTask.EndTask();
		}
		UAsyncTaskPlayMontageAndWait? ueMontageTask2 = UeMontageTask;
		if (ueMontageTask2 != null)
		{
			((FMulticastScriptDelegate)ueMontageTask2.EndCallback).Clear();
		}
		UAsyncTaskPlayMontageAndWait? ueMontageTask3 = UeMontageTask;
		if (ueMontageTask3 != null)
		{
			((FMulticastScriptDelegate)ueMontageTask3.RemainCallback).Clear();
		}
		UeMontageTask = null;
		MontageComponent = null;
		PlayCallback = null;
		EndCallback = null;
		RemainCallback = null;
		InvalidInternal = true;
	}
}
