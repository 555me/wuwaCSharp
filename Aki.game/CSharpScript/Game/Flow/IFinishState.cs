namespace CSharpScript.Game.Flow;

public interface IFinishState
{
	string Result { get; set; }

	string? Arg1 { get; set; }

	string? Arg2 { get; set; }
}
