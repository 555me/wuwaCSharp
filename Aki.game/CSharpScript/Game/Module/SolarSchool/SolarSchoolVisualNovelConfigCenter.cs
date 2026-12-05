using System;
using System.Text.Json;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.ActivityCondition;
using CSharpScript.Game.Module.Plot.Avg;
using CSharpScript.Game.Module.VisualNovel;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelConfigCenter : VisualNovelConfigCenter
{
	public override string GetCgResourcePath(string path, string maleVariant)
	{
		if (SolarSchoolGamePlayModel.Instance.GetPlayerGender() != EPlayerGender.Male || string.IsNullOrEmpty(maleVariant))
		{
			return path;
		}
		return maleVariant;
	}

	public override VisualNovelCharacterResource? GetCharacterResource(int speakerId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Nullable avgTalkerConfigByTalkerId = PlotAvgUtils.GetAvgTalkerConfigByTalkerId(speakerId);
		if (!avgTalkerConfigByTalkerId.HasValue)
		{
			return null;
		}
		AvgTalkerConfig value = avgTalkerConfigByTalkerId.Value;
		VisualNovelTransform? portraitTransform = ParseTransform(value.SolarSchoolPortraitTransform);
		value = avgTalkerConfigByTalkerId.Value;
		string solarSchoolSpineAtlas = value.SolarSchoolSpineAtlas;
		value = avgTalkerConfigByTalkerId.Value;
		string solarSchoolSpineSkeletonData = value.SolarSchoolSpineSkeletonData;
		value = avgTalkerConfigByTalkerId.Value;
		return new VisualNovelCharacterResource(solarSchoolSpineAtlas, solarSchoolSpineSkeletonData, value.SolarSchoolPortraitTexture, portraitTransform);
	}

	public override int GetDefaultCharacterAnimationId(int speakerId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable avgTalkerConfigByTalkerId = PlotAvgUtils.GetAvgTalkerConfigByTalkerId(speakerId);
		if (!avgTalkerConfigByTalkerId.HasValue)
		{
			return 0;
		}
		AvgTalkerConfig valueOrDefault = avgTalkerConfigByTalkerId.GetValueOrDefault();
		return valueOrDefault.SolarSchoolDefaultExpressionId;
	}

	public override VisualNovelTransform GetCharacterHeadIconTransform(int speakerId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable avgTalkerConfigByTalkerId = PlotAvgUtils.GetAvgTalkerConfigByTalkerId(speakerId);
		object obj;
		if (!avgTalkerConfigByTalkerId.HasValue)
		{
			obj = null;
		}
		else
		{
			AvgTalkerConfig valueOrDefault = avgTalkerConfigByTalkerId.GetValueOrDefault();
			obj = valueOrDefault.SolarSchoolHeadIconTransform;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return ParseTransform((string)obj) ?? new VisualNovelTransform(0f, 0f, 1f);
	}

	public override VisualNovelCharacterAnimation? GetCharacterAnimation(int animationId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigAvgSolarSchoolRoleAnimationById.GetConfig(animationId, true);
		if (!config.HasValue)
		{
			return null;
		}
		AvgSolarSchoolRoleAnimation value = config.Value;
		int avgTalkerId = value.AvgTalkerId;
		if (avgTalkerId == 850001 || avgTalkerId == 850002)
		{
			avgTalkerId = GetAvgTalkerId(750088);
		}
		int avgTalkerId2 = avgTalkerId;
		value = config.Value;
		string bodyAnimation = value.BodyAnimation;
		value = config.Value;
		string mouthAnimation = value.MouthAnimation;
		value = config.Value;
		string mouthOpenSmallAnimation = value.MouthOpenSmallAnimation;
		value = config.Value;
		string mouthOpenLargeAnimation = value.MouthOpenLargeAnimation;
		value = config.Value;
		string eyeAnimation = value.EyeAnimation;
		value = config.Value;
		return new VisualNovelCharacterAnimation(avgTalkerId2, bodyAnimation, mouthAnimation, mouthOpenSmallAnimation, mouthOpenLargeAnimation, eyeAnimation, value.BlinkAnimation);
	}

	public override bool IsOptionConditionMet(ITalkOptionSystemCondition condition)
	{
		ITalkOptionConditionSolarSchool system = condition.System;
		if (system == null)
		{
			return true;
		}
		return ActivityConditionCenter.Instance.CheckGroup(system.ConditionGroupId);
	}

	public override string GetOptionConditionText(ITalkOptionSystemCondition condition)
	{
		ITalkOptionConditionSolarSchool system = condition.System;
		if (system == null)
		{
			return string.Empty;
		}
		return SolarSchoolUtils.GetConditionHintText(system.ConditionGroupId);
	}

	private static VisualNovelTransform? ParseTransform(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		VisualNovelPortraitTransformConfig visualNovelPortraitTransformConfig = Json.Parse<VisualNovelPortraitTransformConfig>(value, (JsonSerializerOptions)null);
		return new VisualNovelTransform(visualNovelPortraitTransformConfig.PosX, visualNovelPortraitTransformConfig.PosY, visualNovelPortraitTransformConfig.Scale);
	}
}
