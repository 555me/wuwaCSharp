namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockItemLaserEmitterT
{
	public ERollBlockItemType Type { get; set; }

	public ERollBlockLayType Direction { get; set; }

	public int Length { get; set; }

	public int Height { get; set; }

	public byte NullMask { get; set; }

	public IRollBlockItemLaserEmitterT()
	{
		Type = ERollBlockItemType.BreakableObstacle;
		Direction = ERollBlockLayType.Left;
		Length = 0;
		Height = 0;
		NullMask = 0;
	}
}
