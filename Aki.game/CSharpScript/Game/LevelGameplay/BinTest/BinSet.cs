using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.BinTest;

public class BinSet
{
	public int BinNum;

	public double MinX;

	public double MaxX;

	public double MaxY;

	public double DeltaY;

	public double ReciprocalDeltaY;

	public List<Bin> Bins = new List<Bin>();

	public double MinY;
}
