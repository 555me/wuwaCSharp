namespace CSharpScript.Game.Flow;

public interface IShowTalk
{
	bool? ResetCamera { get; set; }

	ITalkItem[] TalkItems { get; set; }
}
