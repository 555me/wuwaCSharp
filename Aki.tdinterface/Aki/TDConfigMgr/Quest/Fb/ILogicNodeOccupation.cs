using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ILogicNodeOccupation
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ILogicNodeOccupation Instance;

	private List<string> _OccupationsCache;

	private bool _OccupationsInited;

	private List<ActionInfo>? _ExitActionsCache;

	private bool _ExitActionsInited;

	private List<ActionInfo>? _ReenterActionsCache;

	private bool _ReenterActionsInited;

	private List<int>? _BanInteractEntitiesCache;

	private bool _BanInteractEntitiesInited;

	public virtual List<string> Occupations
	{
		get
		{
			if (_OccupationsInited)
			{
				return _OccupationsCache;
			}
			_OccupationsInited = true;
			int occupationsLength = Instance.OccupationsLength;
			_OccupationsCache = new List<string>(occupationsLength);
			for (int i = 0; i < occupationsLength; i++)
			{
				_OccupationsCache.Add(Instance.Occupations(i));
			}
			return _OccupationsCache;
		}
	}

	public virtual string TidDesc => Instance.TidDesc;

	public virtual List<ActionInfo>? ExitActions
	{
		get
		{
			if (_ExitActionsInited)
			{
				return _ExitActionsCache;
			}
			_ExitActionsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int exitActionsLength = Instance.ExitActionsLength;
			_ExitActionsCache = new List<ActionInfo>(exitActionsLength);
			for (int i = 0; i < exitActionsLength; i++)
			{
				_ExitActionsCache.Add(ActionInfo.Create(Instance.ExitActions(i)));
			}
			return _ExitActionsCache;
		}
	}

	public virtual List<ActionInfo>? ReenterActions
	{
		get
		{
			if (_ReenterActionsInited)
			{
				return _ReenterActionsCache;
			}
			_ReenterActionsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int reenterActionsLength = Instance.ReenterActionsLength;
			_ReenterActionsCache = new List<ActionInfo>(reenterActionsLength);
			for (int i = 0; i < reenterActionsLength; i++)
			{
				_ReenterActionsCache.Add(ActionInfo.Create(Instance.ReenterActions(i)));
			}
			return _ReenterActionsCache;
		}
	}

	public virtual List<int>? BanInteractEntities
	{
		get
		{
			if (_BanInteractEntitiesInited)
			{
				return _BanInteractEntitiesCache;
			}
			_BanInteractEntitiesInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int banInteractEntitiesLength = Instance.BanInteractEntitiesLength;
			_BanInteractEntitiesCache = new List<int>(banInteractEntitiesLength);
			for (int i = 0; i < banInteractEntitiesLength; i++)
			{
				_BanInteractEntitiesCache.Add(Instance.BanInteractEntities(i));
			}
			return _BanInteractEntitiesCache;
		}
	}

	public virtual bool? ReclaimOccupationWhenEnter
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.ReclaimOccupationWhenEnter;
		}
	}

	public virtual string? EdTidDesc => null;

	public static ILogicNodeOccupation Create(Aki.UniverseEditor.Interface.Fbs.Quest.ILogicNodeOccupation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILogicNodeOccupation
		{
			Instance = instance.Value
		};
	}
}
