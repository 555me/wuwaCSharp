using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPutInTheSpecifiedPiece : IJigsawCompleteCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPutInTheSpecifiedPiece Instance;

	private List<IJigsawPieceMatch> _MatchListCache;

	private bool _MatchListInited;

	public override EJigsawCompleteCondition Type => (EJigsawCompleteCondition)Instance.Type;

	public virtual List<IJigsawPieceMatch> MatchList
	{
		get
		{
			if (_MatchListInited)
			{
				return _MatchListCache;
			}
			_MatchListInited = true;
			int matchListLength = Instance.MatchListLength;
			_MatchListCache = new List<IJigsawPieceMatch>(matchListLength);
			for (int i = 0; i < matchListLength; i++)
			{
				_MatchListCache.Add(IJigsawPieceMatch.Create(Instance.MatchList(i)));
			}
			return _MatchListCache;
		}
	}

	public static IPutInTheSpecifiedPiece Create(Aki.UniverseEditor.Interface.Fbs.Component.IPutInTheSpecifiedPiece? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPutInTheSpecifiedPiece
		{
			Instance = instance.Value
		};
	}
}
