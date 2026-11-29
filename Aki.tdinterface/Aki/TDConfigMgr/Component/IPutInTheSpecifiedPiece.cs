using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPutInTheSpecifiedPiece : IJigsawCompleteCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IPutInTheSpecifiedPiece? FbInstance;

	protected new IPutInTheSpecifiedPiece_SetValue? PocoInterface;

	private List<IJigsawPieceMatch> _MatchListCache;

	private bool _MatchListInited;

	public override EJigsawCompleteCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EJigsawCompleteCondition.ActivateAllCorrectPiece;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IJigsawPieceMatch> MatchList
	{
		get
		{
			if (_MatchListInited)
			{
				return _MatchListCache;
			}
			_MatchListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IJigsawPieceMatch> matchList = FbInstance.MatchList;
				if (matchList != null)
				{
					_MatchListCache = new List<IJigsawPieceMatch>(matchList.Count);
					for (int i = 0; i < matchList.Count; i++)
					{
						_MatchListCache.Add(IJigsawPieceMatch.Create(matchList[i]));
					}
				}
			}
			else
			{
				_MatchListCache = PocoInterface?.MatchList;
			}
			return _MatchListCache;
		}
		set
		{
			GetOrCreatePoco().MatchList = value;
			_MatchListInited = false;
		}
	}

	private IPutInTheSpecifiedPiece_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPutInTheSpecifiedPiece 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPutInTheSpecifiedPiece_SetValue());
	}

	public static IPutInTheSpecifiedPiece Create(Aki.TDConfigMgr.Component.Fb.IPutInTheSpecifiedPiece? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPutInTheSpecifiedPiece
		{
			FbInstance = instance
		};
	}

	public static IPutInTheSpecifiedPiece CreateFromSetValue(IPutInTheSpecifiedPiece_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPutInTheSpecifiedPiece
		{
			PocoInterface = value
		};
	}

	public new IPutInTheSpecifiedPiece_SetValue ToSetValue()
	{
		return new IPutInTheSpecifiedPiece_SetValue
		{
			Type = Type,
			MatchList = MatchList
		};
	}
}
