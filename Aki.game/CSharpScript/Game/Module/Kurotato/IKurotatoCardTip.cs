namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoCardTip
{
	EKurotatoCardType CardType { get; set; }

	int SelectId { get; set; }

	bool? IsConfigId { get; set; }
}
