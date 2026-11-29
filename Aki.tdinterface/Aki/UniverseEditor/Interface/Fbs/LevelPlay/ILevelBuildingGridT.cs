using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelBuildingGridT
{
	public int Id { get; set; }

	public string Guid { get; set; }

	public IVectorInfoT Position { get; set; }

	public IVectorInfoT Rotation { get; set; }

	public IVector2T Size { get; set; }

	public List<IVector2T> BlockCoords { get; set; }

	public ILevelBuildingGridT()
	{
		Id = 0;
		Guid = null;
		Position = null;
		Rotation = null;
		Size = null;
		BlockCoords = null;
	}
}
