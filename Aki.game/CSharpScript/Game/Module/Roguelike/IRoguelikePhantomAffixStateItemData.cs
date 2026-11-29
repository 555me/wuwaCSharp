namespace CSharpScript.Game.Module.Roguelike;

public interface IRoguelikePhantomAffixStateItemData
{
	AffixEntry AffixEntry { get; set; }

	bool IsUnlock { get; set; }
}
