using CSharpScript.Game.Module.Kurotato;

public class KurotatoSmallItemGrid : SmallItemGridBase
{
	public int Id;

	public EKurotatoCardType CardType;

	public bool? IsReceivedVisible;

	public override ESmallItemGridType Type => ESmallItemGridType.Kurotato;
}
