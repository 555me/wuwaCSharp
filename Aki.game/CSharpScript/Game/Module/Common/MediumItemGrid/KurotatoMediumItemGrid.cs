using CSharpScript.Game.Module.Kurotato;

namespace CSharpScript.Game.Module.Common.MediumItemGrid;

public class KurotatoMediumItemGrid : MediumItemGridBase
{
	public int Id;

	public EKurotatoCardType CardType;

	public bool? IsNewVisible;

	public bool? IsDisable;

	public string? RightTopValue;

	public override EMediumItemGridType Type => EMediumItemGridType.Kurotato;
}
