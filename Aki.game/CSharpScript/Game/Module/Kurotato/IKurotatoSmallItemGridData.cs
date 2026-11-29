namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoSmallItemGridData
{
	EKurotatoCardType Type { get; set; }

	int Id { get; set; }

	int IncId { get; set; }

	int Count { get; set; }

	bool? PlayComposeFx { get; set; }

	bool? ShowArrow { get; set; }

	bool? IsReceived { get; set; }

	bool? IsShowCount { get; set; }
}
