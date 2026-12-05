using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IJigsawConfig_SetValue
{
	public int Row;

	public int Column;

	public int Size;

	public EJigsawShape? Shape;

	public List<IJigsawPiece> Pieces;
}
