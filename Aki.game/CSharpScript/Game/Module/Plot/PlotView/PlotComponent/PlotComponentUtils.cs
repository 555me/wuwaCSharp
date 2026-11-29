using Aki.Config;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotComponentUtils
{
	public static float GetTalkWaitTime(ITalkItem talkItem)
	{
		float? num = talkItem.WaitTime;
		if (!num.HasValue)
		{
			num = PlotModel.Instance.PlotGlobalConfig.JumpWaitTime;
		}
		if ((double?)num < PlotModel.Instance.PlotTemplate.MinWaitingTime)
		{
			num = (float)PlotModel.Instance.PlotTemplate.MinWaitingTime;
		}
		return new float?((float)TimeUtil.Instance.SetTimeMillisecond(num.Value)).Value;
	}

	public static bool GetContentTextNeedRefresh(ITalkItem talkItem)
	{
		return PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelD;
	}

	public static float GetTextWriterAnimSpeed(bool bIsInteraction)
	{
		float num = 1f;
		if (bIsInteraction)
		{
			return PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedInteraction;
		}
		if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelC)
		{
			return PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedLevelC;
		}
		return PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedLevelD;
	}

	public static float GetTextScrollDelayCharNum()
	{
		return ConfigCommonParamById.GetIntConfig("PlotAutoScrollDelayCharNum").Value;
	}

	public static float GetTextWriterAnimDuration(ITalkItem talkItem, UUIText textComponent, float speed)
	{
		ICaptionParam captionParams = talkItem.CaptionParams;
		if (captionParams != null && !captionParams.StartTime.HasValue)
		{
			return captionParams.TotalTime.GetValueOrDefault();
		}
		return (float)textComponent.GetDisplayCharLength() / speed;
	}

	public static float GetAutoPlayEndWaitTime(bool bIsInteraction)
	{
		float num = 1f;
		if (bIsInteraction)
		{
			num = PlotModel.Instance.PlotGlobalConfig.EndWaitTimeInteraction;
		}
		else if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelC)
		{
			num = PlotModel.Instance.PlotGlobalConfig.EndWaitTimeLevelC;
		}
		if ((double)num < PlotModel.Instance.PlotTemplate.MinWaitingTime)
		{
			num = (float)PlotModel.Instance.PlotTemplate.MinWaitingTime;
		}
		return num * 1000f;
	}
}
