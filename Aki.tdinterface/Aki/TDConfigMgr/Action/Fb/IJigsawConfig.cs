using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IJigsawConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IJigsawConfig Instance;

	private List<IJigsawPiece> _PiecesCache;

	private bool _PiecesInited;

	public virtual int Row => Instance.Row;

	public virtual int Column => Instance.Column;

	public virtual int Size => Instance.Size;

	public virtual EJigsawShape? Shape
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EJigsawShape)Instance.Shape;
		}
	}

	public virtual List<IJigsawPiece> Pieces
	{
		get
		{
			if (_PiecesInited)
			{
				return _PiecesCache;
			}
			_PiecesInited = true;
			int piecesLength = Instance.PiecesLength;
			_PiecesCache = new List<IJigsawPiece>(piecesLength);
			for (int i = 0; i < piecesLength; i++)
			{
				_PiecesCache.Add(IJigsawPiece.Create(Instance.Pieces(i)));
			}
			return _PiecesCache;
		}
	}

	public static IJigsawConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IJigsawConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IJigsawConfig
		{
			Instance = instance.Value
		};
	}
}
