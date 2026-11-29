namespace CSharpScript.Game.Module.RoleDev;

public interface IDisplayableItem
{
	string DisplayName { get; set; }

	string DisplayIcon { get; set; }

	int? DisplayCount { get; set; }

	bool IsUnlocked { get; set; }

	bool IsEquipped { get; set; }

	int? QualityLevel { get; set; }

	bool? IsFinished { get; set; }

	EClickActionType ClickAction { get; set; }

	int? ClickParam { get; set; }
}
