public class RouletteData
{
	public int Id;

	public bool ShowIndex;

	public int GridIndex;

	public ERouletteGridType GridType;

	public bool ShowNum;

	public int DataNum;

	public int DataIndex;

	public string? Name;

	public EGridBehavior State = EGridBehavior.Normal;

	public bool ShowRedDot = true;

	public EGridUseType UseType;

	public bool ShouldShowSkillChangeCircleIcon;

	public RouletteData DeepCopy()
	{
		return new RouletteData
		{
			DataIndex = DataIndex,
			GridIndex = GridIndex,
			GridType = GridType,
			Id = Id,
			Name = Name,
			State = State,
			ShowIndex = ShowIndex,
			ShowRedDot = ShowRedDot,
			UseType = UseType,
			ShouldShowSkillChangeCircleIcon = ShouldShowSkillChangeCircleIcon
		};
	}
}
