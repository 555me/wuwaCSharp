using System;
using Aki.Config;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.Avg;

public class PlotAvgUtils
{
	public static EPlotAvgCharacterSpineDirection GetSpineDirectionByPosition(EAvgRolePosition position)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)position > 2)
		{
			if (position - 3 <= 1)
			{
				return EPlotAvgCharacterSpineDirection.Left;
			}
			return EPlotAvgCharacterSpineDirection.Left;
		}
		return EPlotAvgCharacterSpineDirection.Right;
	}

	public static Nullable GetAvgTalkerConfigByTalkerId(int talkerId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (talkerId == 750088)
		{
			switch ((LoginDefine.ELoginSex)WorldLevelModel.Instance.Sex)
			{
			case LoginDefine.ELoginSex.Girl:
				return ConfigAvgTalkerConfigById.GetConfig(850002, true);
			case LoginDefine.ELoginSex.Boy:
				return ConfigAvgTalkerConfigById.GetConfig(850001, true);
			}
		}
		Nullable config = ConfigSpeakerById.GetConfig(talkerId, true);
		if (!config.HasValue)
		{
			return null;
		}
		Speaker value = config.Value;
		int avgTalkerConfig = value.AvgTalkerConfig;
		if (avgTalkerConfig == 0)
		{
			return null;
		}
		return ConfigAvgTalkerConfigById.GetConfig(avgTalkerConfig, true);
	}

	public static int GetAvgTalkerIdBySpeakerId(int speakerId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSpeakerById.GetConfig(speakerId, true);
		if (!config.HasValue)
		{
			return 0;
		}
		Speaker value = config.Value;
		return value.AvgTalkerConfig;
	}
}
