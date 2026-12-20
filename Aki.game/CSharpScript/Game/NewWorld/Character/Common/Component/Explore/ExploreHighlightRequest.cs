namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

internal struct ExploreHighlightRequest
{
	public long RequestId;

	public ExploreHighlightRequestSourceContext SourceContext;

	public EExploreHighlightTargetType TargetType;

	public int TargetConfigId;

	public int HighlightTagId;

	public long DurationMilliseconds;

	public double ExpireTimeMilliseconds;

	public bool NeedRevertSkill;

	public bool CompleteAfterSkillUse;

	public bool ShowEquipTips;

	public bool SkillStateApplied;

	public EExploreHighlightRequestState State;

	public readonly bool IsPermanent => DurationMilliseconds < 0;

	public readonly int GetExploreToolId()
	{
		if (TargetType != EExploreHighlightTargetType.Item)
		{
			return TargetConfigId;
		}
		return 3001;
	}
}
