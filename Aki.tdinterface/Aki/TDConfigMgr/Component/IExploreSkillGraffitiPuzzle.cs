using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillGraffitiPuzzle : IExploreSkillInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IExploreSkillGraffitiPuzzle? FbInstance;

	protected new IExploreSkillGraffitiPuzzle_SetValue? PocoInterface;

	private List<IGraffitiPointPair> _PointPairsCache;

	private bool _PointPairsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public override EExploreSkillInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IGraffitiPointPair> PointPairs
	{
		get
		{
			if (_PointPairsInited)
			{
				return _PointPairsCache;
			}
			_PointPairsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IGraffitiPointPair> pointPairs = FbInstance.PointPairs;
				if (pointPairs != null)
				{
					_PointPairsCache = new List<IGraffitiPointPair>(pointPairs.Count);
					for (int i = 0; i < pointPairs.Count; i++)
					{
						_PointPairsCache.Add(IGraffitiPointPair.Create(pointPairs[i]));
					}
				}
			}
			else
			{
				_PointPairsCache = PocoInterface?.PointPairs;
			}
			return _PointPairsCache;
		}
		set
		{
			GetOrCreatePoco().PointPairs = value;
			_PointPairsInited = false;
		}
	}

	public virtual float AlignDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AlignDuration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.AlignDuration;
		}
		set
		{
			GetOrCreatePoco().AlignDuration = value;
		}
	}

	public virtual List<int> HighlightEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HighlightEntityIds;
			}
			return PocoInterface?.HighlightEntityIds;
		}
		set
		{
			GetOrCreatePoco().HighlightEntityIds = value;
		}
	}

	public virtual int HighlightTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HighlightTag;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.HighlightTag;
		}
		set
		{
			GetOrCreatePoco().HighlightTag = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> actions = FbInstance.Actions;
				if (actions != null)
				{
					_ActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(actions.Count);
					for (int i = 0; i < actions.Count; i++)
					{
						_ActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(actions[i]));
					}
				}
			}
			else
			{
				_ActionsCache = PocoInterface?.Actions;
			}
			return _ActionsCache;
		}
		set
		{
			GetOrCreatePoco().Actions = value;
			_ActionsInited = false;
		}
	}

	private IExploreSkillGraffitiPuzzle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExploreSkillGraffitiPuzzle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExploreSkillGraffitiPuzzle_SetValue());
	}

	public static IExploreSkillGraffitiPuzzle Create(Aki.TDConfigMgr.Component.Fb.IExploreSkillGraffitiPuzzle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExploreSkillGraffitiPuzzle
		{
			FbInstance = instance
		};
	}

	public static IExploreSkillGraffitiPuzzle CreateFromSetValue(IExploreSkillGraffitiPuzzle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExploreSkillGraffitiPuzzle
		{
			PocoInterface = value
		};
	}

	public new IExploreSkillGraffitiPuzzle_SetValue ToSetValue()
	{
		return new IExploreSkillGraffitiPuzzle_SetValue
		{
			Type = Type,
			PointPairs = PointPairs,
			AlignDuration = AlignDuration,
			HighlightEntityIds = HighlightEntityIds,
			HighlightTag = HighlightTag,
			Actions = Actions
		};
	}
}
