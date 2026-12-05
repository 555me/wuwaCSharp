using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExploreSkillGraffitiPuzzle : IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillGraffitiPuzzle Instance;

	private List<IGraffitiPointPair> _PointPairsCache;

	private bool _PointPairsInited;

	private List<int> _HighlightEntityIdsCache;

	private bool _HighlightEntityIdsInited;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public override EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public virtual List<IGraffitiPointPair> PointPairs
	{
		get
		{
			if (_PointPairsInited)
			{
				return _PointPairsCache;
			}
			_PointPairsInited = true;
			int pointPairsLength = Instance.PointPairsLength;
			_PointPairsCache = new List<IGraffitiPointPair>(pointPairsLength);
			for (int i = 0; i < pointPairsLength; i++)
			{
				_PointPairsCache.Add(IGraffitiPointPair.Create(Instance.PointPairs(i)));
			}
			return _PointPairsCache;
		}
	}

	public virtual float AlignDuration => Instance.AlignDuration;

	public virtual List<int> HighlightEntityIds
	{
		get
		{
			if (_HighlightEntityIdsInited)
			{
				return _HighlightEntityIdsCache;
			}
			_HighlightEntityIdsInited = true;
			int highlightEntityIdsLength = Instance.HighlightEntityIdsLength;
			_HighlightEntityIdsCache = new List<int>(highlightEntityIdsLength);
			for (int i = 0; i < highlightEntityIdsLength; i++)
			{
				_HighlightEntityIdsCache.Add(Instance.HighlightEntityIds(i));
			}
			return _HighlightEntityIdsCache;
		}
	}

	public virtual int HighlightTag => Instance.HighlightTag;

	public virtual List<ActionInfo> Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			int actionsLength = Instance.ActionsLength;
			_ActionsCache = new List<ActionInfo>(actionsLength);
			for (int i = 0; i < actionsLength; i++)
			{
				_ActionsCache.Add(ActionInfo.Create(Instance.Actions(i)));
			}
			return _ActionsCache;
		}
	}

	public static IExploreSkillGraffitiPuzzle Create(Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillGraffitiPuzzle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExploreSkillGraffitiPuzzle
		{
			Instance = instance.Value
		};
	}
}
