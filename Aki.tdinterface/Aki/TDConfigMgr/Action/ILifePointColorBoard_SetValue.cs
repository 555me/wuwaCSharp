using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ILifePointColorBoard_SetValue
{
	public List<IColorPiece> Config;

	public List<EPieceColorType> Colors;

	public EPieceColorType TargetColor;
}
