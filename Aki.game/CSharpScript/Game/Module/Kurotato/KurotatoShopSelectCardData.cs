namespace CSharpScript.Game.Module.Kurotato;

public class KurotatoShopSelectCardData : IKurotatoShopSelectCardData
{
	public int Id { get; set; }

	public int SelectionId { get; set; }

	public EKurotatoCardType CardType { get; set; }

	public int OriginalCost { get; set; }

	public int Cost { get; set; }

	public bool IsLock { get; set; }

	public bool HasBuy { get; set; }

	public bool IsRecommend { get; set; }
}
