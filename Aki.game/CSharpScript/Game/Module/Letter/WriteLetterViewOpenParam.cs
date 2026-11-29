namespace CSharpScript.Game.Module.Letter;

public class WriteLetterViewOpenParam : IWriteLetterViewOpenParam
{
	public required string FlowListName { get; set; }

	public required int FlowId { get; set; }

	public required int StateId { get; set; }

	public required ELetterStyle LetterStyle { get; set; }

	public string? GameplayId { get; set; }

	public int? LetterId { get; set; }
}
