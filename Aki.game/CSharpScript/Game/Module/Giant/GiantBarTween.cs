using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Giant;

public class GiantBarTween
{
	public static readonly string MaskTag = "GiantSystemCollectView";

	private UUISprite? Accum;

	private UUISprite? Preview;

	private ULTweener? AccumTweener;

	private ULTweener? PreviewTweener;

	private Action? OnAccumDone;

	private FLTweenFloatSetterDynamic AccumDelegate;

	private FLTweenFloatSetterDynamic PreviewDelegate;

	private void AccumTweenCall(float value)
	{
		UUISprite? accum = Accum;
		if (accum != null)
		{
			accum.SetFillAmount(value);
		}
	}

	private void PreviewTweenCall(float value)
	{
		UUISprite? preview = Preview;
		if (preview != null)
		{
			preview.SetFillAmount(value);
		}
	}

	public GiantBarTween(UUISprite accum, UUISprite preview)
	{
		AccumDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(AccumTweenCall));
		PreviewDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(PreviewTweenCall));
		Accum = accum;
		Preview = preview;
	}

	public void PlayAccumTo(double target, double time, Action onDone)
	{
		KillAccum();
		OnAccumDone = onDone;
		UiLayer.Instance.SetShowMaskLayer(MaskTag, show: true);
		UUISprite? accum = Accum;
		float num = ((accum != null) ? accum.GetFillAmount() : 0f);
		if (Math.Abs((double)num - target) < 0.0001)
		{
			UUISprite? accum2 = Accum;
			if (accum2 != null)
			{
				accum2.SetFillAmount((float)target);
			}
			FinishAccum();
			return;
		}
		AccumTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, AccumDelegate, num, (float)target, (float)time, 0f, (LTweenEase)5);
		ULTweener? accumTweener = AccumTweener;
		if (accumTweener != null)
		{
			accumTweener.SetEase((LTweenEase)5);
		}
		ULTweener? accumTweener2 = AccumTweener;
		if (accumTweener2 != null)
		{
			accumTweener2.OnCompleteCallBack.Bind((Action)OnAccumComplete);
		}
	}

	private void OnAccumComplete()
	{
		KillAccum();
		FinishAccum();
	}

	private void FinishAccum()
	{
		UiLayer.Instance.SetShowMaskLayer(MaskTag, show: false);
		Action? onAccumDone = OnAccumDone;
		OnAccumDone = null;
		onAccumDone?.Invoke();
	}

	private void KillAccum()
	{
		ULTweener? accumTweener = AccumTweener;
		if (accumTweener != null)
		{
			accumTweener.Kill(false);
		}
		AccumTweener = null;
	}

	public void PlayPreview(UUISprite preview, double target, double time)
	{
		KillPreview();
		Preview = preview;
		float fillAmount = preview.GetFillAmount();
		if (Math.Abs((double)fillAmount - target) < 0.0001)
		{
			preview.SetFillAmount((float)target);
			return;
		}
		PreviewTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, PreviewDelegate, fillAmount, (float)target, (float)time, 0f, (LTweenEase)5);
		ULTweener? previewTweener = PreviewTweener;
		if (previewTweener != null)
		{
			previewTweener.SetEase((LTweenEase)5);
		}
		ULTweener? previewTweener2 = PreviewTweener;
		if (previewTweener2 != null)
		{
			previewTweener2.OnCompleteCallBack.Bind((Action)KillPreview);
		}
	}

	public void KillPreview()
	{
		ULTweener? previewTweener = PreviewTweener;
		if (previewTweener != null)
		{
			previewTweener.Kill(false);
		}
		PreviewTweener = null;
	}

	public void Destroy()
	{
		UiLayer.Instance.SetShowMaskLayer(MaskTag, show: false);
		KillAccum();
		KillPreview();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(AccumTweenCall));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(PreviewTweenCall));
		Accum = null;
		Preview = null;
		OnAccumDone = null;
	}
}
