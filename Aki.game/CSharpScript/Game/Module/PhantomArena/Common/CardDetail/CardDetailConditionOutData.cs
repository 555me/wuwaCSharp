namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailConditionOutData : ICardDetailConditionOutData
{
	public int CurrentProgress { get; set; }

	public int MaxProgress { get; set; }

	public string Icon { get; set; }

	public string ConditionDesc { get; set; }

	public string Title { get; set; }

	public bool? TitleChangeColor { get; set; }
}
