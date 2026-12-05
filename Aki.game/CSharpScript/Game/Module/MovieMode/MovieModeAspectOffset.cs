namespace CSharpScript.Game.Module.MovieMode;

public class MovieModeAspectOffset : IMovieModeAspectOffset
{
	public required bool IsFadeIn { get; set; }

	public required bool IsWidthBlend { get; set; }

	public required float Offset { get; set; }

	public required float Progress { get; set; }
}
