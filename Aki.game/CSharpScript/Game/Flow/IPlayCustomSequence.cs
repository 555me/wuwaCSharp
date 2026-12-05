namespace CSharpScript.Game.Flow;

public interface IPlayCustomSequence
{
	int CustomSeqId { get; set; }

	int[] WhoIds { get; set; }

	bool? ResetCamera { get; set; }
}
