namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public interface ICardDetailConditionOutData
{
	int CurrentProgress { get; set; }

	int MaxProgress { get; set; }

	string Icon { get; set; }

	string ConditionDesc { get; set; }

	string Title { get; set; }

	bool? TitleChangeColor { get; set; }
}
