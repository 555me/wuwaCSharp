using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetPieceState : ISetJigsawFoundationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetPieceState Instance;

	private List<IJigsawPiece> _PieceStateCache;

	private bool _PieceStateInited;

	public override ESetJigsawFoundationType Type => (ESetJigsawFoundationType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual List<IJigsawPiece> PieceState
	{
		get
		{
			if (_PieceStateInited)
			{
				return _PieceStateCache;
			}
			_PieceStateInited = true;
			int pieceStateLength = Instance.PieceStateLength;
			_PieceStateCache = new List<IJigsawPiece>(pieceStateLength);
			for (int i = 0; i < pieceStateLength; i++)
			{
				_PieceStateCache.Add(IJigsawPiece.Create(Instance.PieceState(i)));
			}
			return _PieceStateCache;
		}
	}

	public static ISetPieceState Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetPieceState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetPieceState
		{
			Instance = instance.Value
		};
	}
}
