public interface IRouletteAssemblyOpenParam
{
	ERouletteType? RouletteType { get; set; }

	int? SelectGridId { get; set; }

	int? SelectGridIndex { get; set; }

	ERouletteExploreId? EndSwitchSkillId { get; set; }

	bool? LocateEquippableSpecialItem { get; set; }

	bool FromEmptyItemConfirm { get; set; }
}
