public class RouletteAssemblyOpenParam : IRouletteAssemblyOpenParam
{
	public ERouletteType? RouletteType { get; set; }

	public int? SelectGridId { get; set; }

	public int? SelectGridIndex { get; set; }

	public ERouletteExploreId? EndSwitchSkillId { get; set; }

	public bool? LocateEquippableSpecialItem { get; set; }

	public bool FromEmptyItemConfirm { get; set; }
}
