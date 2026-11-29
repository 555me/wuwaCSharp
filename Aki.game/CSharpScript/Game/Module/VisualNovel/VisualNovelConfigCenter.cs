using System;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Avg;

namespace CSharpScript.Game.Module.VisualNovel;

public class VisualNovelConfigCenter
{
	public virtual string GetCgResourcePath(string path, string maleVariant)
	{
		return path;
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
