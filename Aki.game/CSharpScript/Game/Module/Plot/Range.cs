using System.Collections.Generic;

namespace CSharpScript.Game.Module.Plot;

internal class Range(Vector center, double radiusSquare, HashSet<int> ignoreList)
{
	public Vector Center = center;

	public double RadiusSquare = radiusSquare;

	public HashSet<int> IgnoreList = ignoreList;
}
