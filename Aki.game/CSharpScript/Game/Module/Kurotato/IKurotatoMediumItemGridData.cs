namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoMediumItemGridData
{
	EKurotatoCardType Type { get; set; }

	int Id { get; set; }

	int IncId { get; set; }

	int Count { get; set; }

	int? PreWaveDealtDamage { get; set; }
}
