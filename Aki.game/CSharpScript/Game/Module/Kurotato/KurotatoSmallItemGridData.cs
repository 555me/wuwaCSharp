namespace CSharpScript.Game.Module.Kurotato;

public class KurotatoSmallItemGridData : IKurotatoSmallItemGridData
{
	public EKurotatoCardType Type { get; set; }

	public int Id { get; set; }

	public int IncId { get; set; }

	public int Count { get; set; }

	public bool? PlayComposeFx { get; set; }

	public bool? ShowArrow { get; set; }

	public bool? IsReceived { get; set; }

	public bool? IsShowCount { get; set; }
}
