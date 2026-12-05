namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoShopSelectCardData
{
	int Id { get; set; }

	int SelectionId { get; set; }

	EKurotatoCardType CardType { get; set; }

	int OriginalCost { get; set; }

	int Cost { get; set; }

	bool IsLock { get; set; }

	bool HasBuy { get; set; }

	bool IsRecommend { get; set; }
}
