using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetPieceState : ISetJigsawFoundationType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetPieceState? FbInstance;

	protected new ISetPieceState_SetValue? PocoInterface;

	private List<IJigsawPiece> _PieceStateCache;

	private bool _PieceStateInited;

	public override ESetJigsawFoundationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetJigsawFoundationType.SetPieceState;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual List<IJigsawPiece> PieceState
	{
		get
		{
			if (_PieceStateInited)
			{
				return _PieceStateCache;
			}
			_PieceStateInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IJigsawPiece> pieceState = FbInstance.PieceState;
				if (pieceState != null)
				{
					_PieceStateCache = new List<IJigsawPiece>(pieceState.Count);
					for (int i = 0; i < pieceState.Count; i++)
					{
						_PieceStateCache.Add(IJigsawPiece.Create(pieceState[i]));
					}
				}
			}
			else
			{
				_PieceStateCache = PocoInterface?.PieceState;
			}
			return _PieceStateCache;
		}
		set
		{
			GetOrCreatePoco().PieceState = value;
			_PieceStateInited = false;
		}
	}

	private ISetPieceState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetPieceState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetPieceState_SetValue());
	}

	public static ISetPieceState Create(Aki.TDConfigMgr.Action.Fb.ISetPieceState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetPieceState
		{
			FbInstance = instance
		};
	}

	public static ISetPieceState CreateFromSetValue(ISetPieceState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetPieceState
		{
			PocoInterface = value
		};
	}

	public new ISetPieceState_SetValue ToSetValue()
	{
		return new ISetPieceState_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			PieceState = PieceState
		};
	}
}
