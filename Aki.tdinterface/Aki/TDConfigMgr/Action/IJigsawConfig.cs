using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IJigsawConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IJigsawConfig? FbInstance;

	protected IJigsawConfig_SetValue? PocoInterface;

	private List<IJigsawPiece> _PiecesCache;

	private bool _PiecesInited;

	public virtual int Row
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Row;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Row;
		}
		set
		{
			GetOrCreatePoco().Row = value;
		}
	}

	public virtual int Column
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Column;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Column;
		}
		set
		{
			GetOrCreatePoco().Column = value;
		}
	}

	public virtual int Size
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Size;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Size;
		}
		set
		{
			GetOrCreatePoco().Size = value;
		}
	}

	public virtual EJigsawShape? Shape
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Shape;
			}
			return PocoInterface?.Shape;
		}
		set
		{
			GetOrCreatePoco().Shape = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IJigsawPiece> pieces = FbInstance.Pieces;
				if (pieces != null)
				{
					_PiecesCache = new List<IJigsawPiece>(pieces.Count);
					for (int i = 0; i < pieces.Count; i++)
					{
						_PiecesCache.Add(IJigsawPiece.Create(pieces[i]));
					}
				}
			}
			else
			{
				_PiecesCache = PocoInterface?.Pieces;
			}
			return _PiecesCache;
		}
		set
		{
			GetOrCreatePoco().Pieces = value;
			_PiecesInited = false;
		}
	}

	private IJigsawConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IJigsawConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IJigsawConfig_SetValue());
	}

	public static IJigsawConfig Create(Aki.TDConfigMgr.Action.Fb.IJigsawConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IJigsawConfig
		{
			FbInstance = instance
		};
	}

	public static IJigsawConfig CreateFromSetValue(IJigsawConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IJigsawConfig
		{
			PocoInterface = value
		};
	}

	public IJigsawConfig_SetValue ToSetValue()
	{
		return new IJigsawConfig_SetValue
		{
			Row = Row,
			Column = Column,
			Size = Size,
			Shape = Shape,
			Pieces = Pieces
		};
	}
}
