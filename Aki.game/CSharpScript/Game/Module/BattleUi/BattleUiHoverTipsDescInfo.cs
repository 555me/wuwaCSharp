namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiHoverTipsDescInfo : IBattleUiHoverTipsDescInfo
{
	public string DescKey { get; set; }

	public bool? DescUseChangeColor { get; set; }

	public string? StateTitleKey { get; set; }

	public bool? IsUnlock { get; set; }

	public bool? IsShowState { get; set; }
}
