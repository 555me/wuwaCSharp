namespace CSharpScript.Game.Module.Kurotato;

public class KurotatoCardItemData : IKurotatoCardItemData
{
	public int Id { get; set; }

	public int SelectionId { get; set; }

	public int Cost { get; set; }

	public EKurotatoCardType CardType { get; set; }

	public bool HasBuy { get; set; }

	public bool IsRecommend { get; set; }

	public bool HasLock { get; set; }

	public bool ShowLock { get; set; }
}
