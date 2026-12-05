using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILifePointColorBoardT
{
	public List<IColorPieceT> Config { get; set; }

	public List<EPieceColorType> Colors { get; set; }

	public EPieceColorType TargetColor { get; set; }

	public ILifePointColorBoardT()
	{
		Config = null;
		Colors = null;
		TargetColor = EPieceColorType.White;
	}
}
