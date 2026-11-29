namespace CSharpScript.Game.Module.PhantomArena;

public class CardInfoBase : CardFilterInfo
{
	public required int Attack;

	public required int Life;

	public required bool OutlookUnlocked;

	public required ECardFaceType CardFaceType;

	public string? CardFaceTexturePath;

	public CardSpineData? CardSpineData;

	public required ECardType CardType;
}
