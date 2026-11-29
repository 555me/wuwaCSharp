using System.Collections.Generic;

public struct RecommendItemDisplay
{
	public int Id;

	public EActivityRecommendType Type;

	public string Title;

	public RecommendTextLocalize? SubTitle;

	public ERecommendIconSource IconSource;

	public string? IconSpritePath;

	public string? IconTexturePath;

	public RecommendTagDisplay? Tag;

	public List<TItem> RewardList;

	public bool ShowJumpBtn;

	public bool ShowPreOpenBtn;

	public bool ShowLockedBtn;

	public bool ShowDownMask;

	public bool IsMainQuestFinished;

	public bool IsBigIcon;
}
