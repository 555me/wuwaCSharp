namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoCardItemData
{
	int Id { get; set; }

	int SelectionId { get; set; }

	int Cost { get; set; }

	EKurotatoCardType CardType { get; set; }

	bool HasBuy { get; set; }

	bool IsRecommend { get; set; }

	bool HasLock { get; set; }

	bool ShowLock { get; set; }
}
