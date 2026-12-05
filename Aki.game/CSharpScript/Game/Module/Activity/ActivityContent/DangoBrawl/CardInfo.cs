namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public struct CardInfo
{
	public int CardId;

	public int TotalRefreshCount;

	public int RefreshCount;

	public readonly int RemainRefreshCount => TotalRefreshCount - RefreshCount;
}
