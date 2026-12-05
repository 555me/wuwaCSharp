namespace CSharpScript.Game.Module.WuwaGo;

public interface IWallFrame
{
	int WallNormalX { get; set; }

	int WallNormalY { get; set; }

	int WallTangentX { get; set; }

	int WallTangentY { get; set; }

	int OwnerSign { get; set; }

	float OwnerOffsetX { get; set; }

	float OwnerOffsetY { get; set; }
}
