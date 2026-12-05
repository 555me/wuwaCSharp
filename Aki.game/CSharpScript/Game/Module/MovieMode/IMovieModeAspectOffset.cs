namespace CSharpScript.Game.Module.MovieMode;

public interface IMovieModeAspectOffset
{
	bool IsFadeIn { get; set; }

	bool IsWidthBlend { get; set; }

	float Offset { get; set; }

	float Progress { get; set; }
}
