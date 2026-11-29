namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeFloatTextData : IRoverlikeFloatTextData
{
	public ERoverlikeFloatTextType Type { get; set; }

	public string TextKey { get; set; } = string.Empty;

	public string[] TextParam { get; set; } = new string[0];
}
