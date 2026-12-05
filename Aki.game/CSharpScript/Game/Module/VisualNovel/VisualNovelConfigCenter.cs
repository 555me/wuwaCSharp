using System;
using System.Text.Json;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Plot.Avg;

namespace CSharpScript.Game.Module.VisualNovel;

public class VisualNovelConfigCenter
{
	public virtual string GetCgResourcePath(string path, string maleVariant)
	{
		return path;
	}

	public string GetCgPrefabPath(int cgId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigAvgCgById.GetConfig(cgId, true);
		if (config.HasValue)
		{
			AvgCg value = config.Value;
			if (!string.IsNullOrEmpty(value.Data))
			{
				value = config.Value;
				VisualNovelCgConfig visualNovelCgConfig = Json.Parse<VisualNovelCgConfig>(value.Data, (JsonSerializerOptions)null);
				if (!(visualNovelCgConfig.Type == "Prefab"))
				{
					return string.Empty;
				}
				return GetCgResourcePath(visualNovelCgConfig.PrefabPath, visualNovelCgConfig.PrefabPathMaleVariant);
			}
		}
		return string.Empty;
	}

	public virtual int GetAvgTalkerId(int speakerId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable avgTalkerConfigByTalkerId = PlotAvgUtils.GetAvgTalkerConfigByTalkerId(speakerId);
		if (!avgTalkerConfigByTalkerId.HasValue)
		{
			return 0;
		}
		AvgTalkerConfig valueOrDefault = avgTalkerConfigByTalkerId.GetValueOrDefault();
		return valueOrDefault.Id;
	}

	public virtual VisualNovelCharacterResource? GetCharacterResource(int speakerId)
	{
		return null;
	}

	public virtual int GetDefaultCharacterAnimationId(int speakerId)
	{
		return 0;
	}

	public virtual VisualNovelTransform GetCharacterHeadIconTransform(int speakerId)
	{
		return new VisualNovelTransform(0f, 0f, 1f);
	}

	public virtual VisualNovelCharacterAnimation? GetCharacterAnimation(int animationId)
	{
		return null;
	}

	public virtual bool IsOptionConditionMet(ITalkOptionSystemCondition condition)
	{
		return true;
	}

	public virtual string GetOptionConditionText(ITalkOptionSystemCondition condition)
	{
		return string.Empty;
	}
}
