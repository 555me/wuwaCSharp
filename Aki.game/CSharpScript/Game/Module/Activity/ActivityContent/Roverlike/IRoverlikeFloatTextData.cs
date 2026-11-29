namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public interface IRoverlikeFloatTextData
{
	ERoverlikeFloatTextType Type { get; set; }

	string TextKey { get; set; }

	string[] TextParam { get; set; }
}
