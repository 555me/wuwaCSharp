namespace CSharpScript.Game.Flow;

public interface IPlaySequenceData
{
	string Path { get; set; }

	bool? ResetCamera { get; set; }
}
