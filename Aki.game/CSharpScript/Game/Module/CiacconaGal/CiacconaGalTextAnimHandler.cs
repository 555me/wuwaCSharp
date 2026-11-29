using System;
using Aki.Config;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

internal class CiacconaGalTextAnimHandler : ICiacconaGalTextAnimHandler, IStaticVariableResetter
{
	private CiacconaGalStepData Data;

	private static int AudioEventHandle;

	private float Duration;

	private float StartTime;

	private ULGUIPlayTweenComponent AnimCompInternal;

	private ULGUIPlayTweenComponent AnimComp
	{
		get
		{
			if (AnimCompInternal == null || !((UnrealObject)AnimCompInternal).IsValid())
			{
				return null;
			}
			return AnimCompInternal;
		}
	}

	static CiacconaGalTextAnimHandler()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		AudioEventHandle = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		AudioEventHandle = 0;
	}

	public CiacconaGalTextAnimHandler(ULGUIPlayTweenComponent animCompInternal)
	{
		AnimCompInternal = animCompInternal;
	}

	public void SetData(CiacconaGalStepData data)
	{
		Data = data;
	}

	public void Play()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		StopAudio();
		Nullable config = ConfigPlotAudioById.GetConfig(Data.TalkTid, true);
		if (!config.HasValue)
		{
			PlayDefault();
			return;
		}
		string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(config.Value);
		string text = "play_vo_caccona_gal";
		AudioEventHandle = AudioSystem.Instance.PostEvent(text, (Nullable)null, (Nullable)new PostEventArgs
		{
			ExternalSourceName = "external_caccona_gal_voice",
			ExternalSourceMediaName = externalSourcesMediaName,
			CallbackMask = (ECallbackMask)8,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				if ((int)callbackType == 3)
				{
					float num = (Duration = ((UAkDurationCallbackInfo)callbackInfo).Duration);
					ULGUIPlayTween_Float val = (ULGUIPlayTween_Float)AnimComp.GetPlayTween();
					float avgTextAnimShortenTime = CiacconaGalUtils.GetAvgTextAnimShortenTime();
					((ULGUIPlayTween)val).duration = Math.Max(num / 1000f - avgTextAnimShortenTime, 1f);
					val.from = 0.9f;
					val.to = 0.05f;
					AnimComp.Play();
					StartTime = (float)Time.Instance.NowSeconds;
				}
			}
		});
	}

	private void PlayDefault()
	{
		Log.Instance.Error((ELogModule)268, (ELogAuthor)75, "剧情步骤没有语音配置，使用默认速率播放", new ReadOnlySpan<(string, object)>(("StepId", (object)Data.Id)));
		int textAnimDefaultDuration = Data.TextAnimDefaultDuration;
		Duration = textAnimDefaultDuration;
		AnimComp.GetPlayTween().duration = textAnimDefaultDuration;
		AnimComp.Play();
		StartTime = (float)TimeUtil.Instance.GetServerTime();
	}

	public void Stop()
	{
		StopAudio();
		ULGUIPlayTweenComponent animComp = AnimComp;
		if (animComp == null)
		{
			return;
		}
		ULGUIPlayTween playTween = animComp.GetPlayTween();
		if (playTween != null)
		{
			ULTweener tweener = playTween.GetTweener();
			if (tweener != null)
			{
				tweener.Kill(false);
			}
		}
	}

	public void Skip()
	{
		ULTweener tweener = AnimComp.GetPlayTween().GetTweener();
		if (tweener != null)
		{
			double num = Time.Instance.NowSeconds - (double)StartTime;
			double num2 = (double)Duration * TimeUtil.Instance.Millisecond - num;
			float avgSkippingTime = CiacconaGalUtils.GetAvgSkippingTime();
			float speed = tweener.GetSpeed();
			double num3 = Math.Max(num2 / (double)avgSkippingTime, 1.0);
			tweener.SetSpeed((float)((double)speed * num3));
		}
	}

	private void StopAudio()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (AudioEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(AudioEventHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 500
			});
			AudioEventHandle = 0;
		}
	}
}
