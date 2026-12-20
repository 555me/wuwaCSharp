using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;

namespace CSharpScript.Game.Module.Plot;

public class PlotGlobalConfig
{
	public float EndWaitTimeLevelC;

	public float EndWaitTimeLevelD;

	public float EndWaitTimeInteraction;

	public float EndWaitTimeCenterText;

	public float TextAnimSpeedSeq;

	public float TextAnimSpeedLevelC;

	public float TextAnimSpeedLevelD;

	public float TextAnimSpeedInteraction;

	public float TextAnimSpeedCenterText;

	public float JumpWaitTime;

	public float GuardTime;

	public float AudioDelay;

	public float AudioTransitionDuration;

	public float CenterTextFontSizeSmall;

	public float CenterTextFontSizeMiddle;

	public float CenterTextFontSizeBig;

	public string TemplateCameraShakePath = "";

	public string PlotGoBattleMaterialPath = "";

	public string FaceShadowRangeLockPath = "";

	public Rotator PlotTemplateCameraExitRotation = new Rotator();

	public List<float> PlotTemplateLookAtDelay = new List<float> { 300f, 1000f };

	public string CallShowAudioEvent = "";

	public string CallHideAudioEvent = "";

	public float SequenceEndLeastTime;

	public float DoubleClickInterval;

	public float TipsDuration;

	public float SkipPressingTime;

	public float ClickBufferTime;

	public bool DisableFlow;

	public float WaitCalmTime = 4000f;

	public float DragDist = 100f;

	public float SkipTipsOpenTime = 3f;

	public float AudioEndWaitTimePrompt;

	public float DefaultDurationPrompt;

	public float ProtectOptionTime;

	public float AudioEndDelay;

	public float BubbleAudioEndDelay;

	public float TransitionPopupTime;

	public string EntitySequenceScreenEffectPath = "";

	public string EntitySequencePostEffectPath = "";

	public string EntitySequenceAudioEvent = "";

	public float EntitySequenceAccelerateRate;

	public float AutoSelectOptionCharPerSec;

	private bool IsInit;

	public void Init()
	{
		if (!IsInit)
		{
			EndWaitTimeLevelC = GetFloatValue("LevelC.EndWaitTime");
			EndWaitTimeLevelD = GetFloatValue("LevelD.EndWaitTime");
			EndWaitTimeInteraction = GetFloatValue("Interaction.EndWaitTime");
			EndWaitTimeCenterText = GetFloatValue("CenterText.EndWaitTime");
			TextAnimSpeedSeq = GetFloatValue("Seq.CharPerSec") / (float)TimeUtil.Instance.Minute;
			TextAnimSpeedLevelC = GetFloatValue("LevelC.CharPerSec") / (float)TimeUtil.Instance.Minute;
			TextAnimSpeedLevelD = GetFloatValue("LevelD.CharPerSec") / (float)TimeUtil.Instance.Minute;
			TextAnimSpeedInteraction = GetFloatValue("Interaction.CharPerSec") / (float)TimeUtil.Instance.Minute;
			TextAnimSpeedCenterText = GetFloatValue("CenterText.CharPerSec");
			JumpWaitTime = GetFloatValue("Talk.JumpWaitTime");
			GuardTime = GetFloatValue("Talk.GuardTime");
			AudioDelay = GetFloatValue("Talk.AudioDelay");
			AudioTransitionDuration = GetFloatValue("Talk.AudioTransitionDuration");
			CenterTextFontSizeSmall = GetFloatValue("CenterText.FontSizeSmall");
			CenterTextFontSizeMiddle = GetFloatValue("CenterText.FontSizeMiddle");
			CenterTextFontSizeBig = GetFloatValue("CenterText.FontSizeBig");
			TemplateCameraShakePath = GetGlobalConfigFromCsvText("PlotTemplate.CameraShake") ?? "";
			PlotGoBattleMaterialPath = GetGlobalConfigFromCsvText("Plot.GoBattleMaterialPath") ?? "";
			FaceShadowRangeLockPath = GetGlobalConfigFromCsvText("Plot.FaceShadowRangeLockPath") ?? "";
			InitPlotTemplateLookAtDelay();
			InitPlotTemplateCameraExitRotation();
			CallShowAudioEvent = GetGlobalConfigFromCsvText("PhoneCall.CallShowAudioEvent") ?? "";
			CallHideAudioEvent = GetGlobalConfigFromCsvText("PhoneCall.CallHideAudioEvent") ?? "";
			SequenceEndLeastTime = GetFloatValue("Sequence.SequenceEndLeastTime");
			TipsDuration = GetFloatValue("Plot.TipsDuration");
			SkipPressingTime = GetFloatValue("Plot.SkipPressingTime");
			DoubleClickInterval = GetFloatValue("Plot.DoubleClickInterval");
			ClickBufferTime = GetFloatValue("Plot.ClickBufferTime");
			DisableFlow = GetFloatValue("Plot.DisableFlow") >= 1f;
			WaitCalmTime = GetFloatValue("Plot.WaitCalmTime") * (float)TimeUtil.Instance.InverseMillisecond;
			DragDist = GetFloatValue("Plot.DragDist");
			AudioEndWaitTimePrompt = GetFloatValue("Plot.AudioEndWaitTimePrompt");
			DefaultDurationPrompt = GetFloatValue("Plot.DefaultDurationPrompt");
			ProtectOptionTime = GetFloatValue("Plot.ProtectOptionTime") * (float)TimeUtil.Instance.InverseMillisecond;
			AudioEndDelay = GetFloatValue("Plot.AudioEndDelay");
			BubbleAudioEndDelay = GetFloatValue("Plot.BubbleAudioEndDelay");
			TransitionPopupTime = GetFloatValue("Plot.TransitionPopupTime");
			EntitySequenceScreenEffectPath = GetGlobalConfigFromCsvText("Plot.EntitySequenceScreenEffectPath") ?? "";
			EntitySequencePostEffectPath = GetGlobalConfigFromCsvText("Plot.EntitySequencePostEffectPath") ?? "";
			EntitySequenceAudioEvent = GetGlobalConfigFromCsvText("Plot.EntitySequenceSkipAudio") ?? "play_ui_mainline_kuaijing";
			float floatValue = GetFloatValue("Plot.EntitySequenceSkipRate");
			EntitySequenceAccelerateRate = ((floatValue <= 0f) ? 30f : floatValue);
			AutoSelectOptionCharPerSec = GetFloatValue("Plot.AutoSelectOptionCharPerSec");
			IsInit = true;
		}
	}

	private void InitPlotTemplateLookAtDelay()
	{
		string globalConfigFromCsvText = GetGlobalConfigFromCsvText("PlotTemplate.LookAtDelay");
		if (!StringUtils.IsEmpty(globalConfigFromCsvText))
		{
			string[] array = globalConfigFromCsvText.Split(',');
			if (array.Length == 2)
			{
				int num = 2;
				List<float> list = new List<float>(num);
				CollectionsMarshal.SetCount(list, num);
				Span<float> span = CollectionsMarshal.AsSpan(list);
				int num2 = 0;
				span[num2] = float.Parse(array[0]) * 1000f;
				num2++;
				span[num2] = float.Parse(array[1]) * 1000f;
				PlotTemplateLookAtDelay = list;
			}
		}
	}

	private void InitPlotTemplateCameraExitRotation()
	{
		string globalConfigFromCsvText = GetGlobalConfigFromCsvText("PlotTemplate.CameraExitRotation");
		if (!StringUtils.IsEmpty(globalConfigFromCsvText))
		{
			string[] array = globalConfigFromCsvText.Split(',');
			if (array.Length == 3)
			{
				PlotTemplateCameraExitRotation = Rotator.Create(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
			}
		}
	}

	private string? GetGlobalConfigFromCsvText(string name)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigGlobalConfigFromCsvByName.GetConfig(name, true);
		if (config.HasValue)
		{
			GlobalConfigFromCsv value = config.Value;
			return value.Value;
		}
		Log.Instance.Error((ELogModule)115, (ELogAuthor)17, "已经使用的全局配置字段不能乱删！！！", new ReadOnlySpan<(string, object)>(("被删掉的全局配置字段", (object)name)));
		return null;
	}

	private float GetFloatValue(string key)
	{
		string globalConfigFromCsvText = GetGlobalConfigFromCsvText(key);
		if (globalConfigFromCsvText != null)
		{
			return float.Parse(globalConfigFromCsvText);
		}
		return 0f;
	}

	public PlotGlobalConfig()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
	}
}
