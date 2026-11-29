namespace CSharpScript.Game.Module.WuwaGo;

public class WallFrame : IWallFrame
{
	public required int WallNormalX { get; set; }

	public required int WallNormalY { get; set; }

	public required int WallTangentX { get; set; }

	public required int WallTangentY { get; set; }

	public required int OwnerSign { get; set; }

	public required float OwnerOffsetX { get; set; }

	public required float OwnerOffsetY { get; set; }
}
