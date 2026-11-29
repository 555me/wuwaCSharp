using System;
using Aki.Config;

public class TutorialSaveData : ITutorialSaveData
{
	private bool? IsExcludedFromWikiInternal;

	public int TimeStamp { get; set; }

	public int TutorialId { get; set; }

	public bool HasRedDot { get; set; }

	public bool IsExcludedFromWiki
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			Nullable tutorialData = TutorialData;
			GuideTutorial valueOrDefault;
			if (tutorialData.HasValue)
			{
				valueOrDefault = tutorialData.GetValueOrDefault();
				if (valueOrDefault.TutorialType == 6)
				{
					return true;
				}
			}
			if (!IsExcludedFromWikiInternal.HasValue)
			{
				tutorialData = GuideConfig.Instance.GetGuideTutorial(TutorialId);
				bool? flag;
				if (!tutorialData.HasValue)
				{
					flag = null;
				}
				else
				{
					valueOrDefault = tutorialData.GetValueOrDefault();
					flag = valueOrDefault.ExcludeFromWiki;
				}
				bool? flag2 = flag;
				if (flag2.HasValue)
				{
					IsExcludedFromWikiInternal = flag2.Value;
				}
			}
			return IsExcludedFromWikiInternal == true;
		}
		set
		{
			IsExcludedFromWikiInternal = value;
		}
	}

	public Nullable TutorialData => GuideConfig.Instance.GetGuideTutorial(TutorialId);

	public string GetTutorialTitle()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		GuideTutorial value = TutorialData.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.GroupName, (string)null) ?? "";
	}
}
