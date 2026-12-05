namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public readonly struct ScoreComment(int count, string? color1, string? color2, string? icon)
{
	public readonly int Count = count;

	public readonly string? Color1 = color1;

	public readonly string? Color2 = color2;

	public readonly string? Icon = icon;
}
