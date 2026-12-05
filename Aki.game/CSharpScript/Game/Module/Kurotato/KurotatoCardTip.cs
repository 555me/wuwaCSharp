namespace CSharpScript.Game.Module.Kurotato;

public class KurotatoCardTip : IKurotatoCardTip
{
	public EKurotatoCardType CardType { get; set; }

	public int SelectId { get; set; }

	public bool? IsConfigId { get; set; }
}
