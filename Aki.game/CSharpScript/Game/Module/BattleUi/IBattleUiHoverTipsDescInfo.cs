namespace CSharpScript.Game.Module.BattleUi;

public interface IBattleUiHoverTipsDescInfo
{
	string DescKey { get; set; }

	bool? DescUseChangeColor { get; set; }

	string? StateTitleKey { get; set; }

	bool? IsUnlock { get; set; }

	bool? IsShowState { get; set; }
}
