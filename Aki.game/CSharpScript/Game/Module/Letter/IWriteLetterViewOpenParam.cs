namespace CSharpScript.Game.Module.Letter;

public interface IWriteLetterViewOpenParam
{
	string FlowListName { get; set; }

	int FlowId { get; set; }

	int StateId { get; set; }

	ELetterStyle LetterStyle { get; set; }

	string? GameplayId { get; set; }

	int? LetterId { get; set; }
}
