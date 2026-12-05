namespace CSharpScript.Game.Module.Kurotato;

public class KurotatoMediumItemGridData : IKurotatoMediumItemGridData
{
	public EKurotatoCardType Type { get; set; }

	public int Id { get; set; }

	public int IncId { get; set; }

	public int Count { get; set; }

	public int? PreWaveDealtDamage { get; set; }
}
