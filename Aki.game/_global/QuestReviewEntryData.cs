using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;

public class QuestReviewEntryData(QuestReviewEntry config)
{
	private bool ShouldShowInternal;

	private QuestReviewEntry Config = config;

	public int Id => Config.Id;

	public IReadOnlyList<int> Tabs => Config.QuestTabs();

	public int TargetTab => Config.TargetTab;

	public IReadOnlyList<int> RelatedQuestId => Config.RelatedQuest();

	public bool ShouldShow => ShouldShowInternal;

	public float TimerDurationMs => Config.TimerDuration * TimeUtil.Instance.InverseMillisecond;

	public bool IsFirstEntry
	{
		get
		{
			return LocalStorage.GetPlayer<bool?>(ELocalStoragePlayerKey.QuestReviewMainViewEntryAnim) ?? true;
		}
		set
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.QuestReviewMainViewEntryAnim, value);
		}
	}

	public void UpdateByServerData(QuestReviewEntryInfo data)
	{
		ShouldShowInternal = data.ShowCondition && !data.HideCondition;
	}
}
