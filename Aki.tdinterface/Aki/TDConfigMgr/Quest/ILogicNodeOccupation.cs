using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ILogicNodeOccupation
{
	protected Aki.TDConfigMgr.Quest.Fb.ILogicNodeOccupation? FbInstance;

	protected ILogicNodeOccupation_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _ExitActionsCache;

	private bool _ExitActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _ReenterActionsCache;

	private bool _ReenterActionsInited;

	public virtual List<string> Occupations
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Occupations;
			}
			return PocoInterface?.Occupations;
		}
		set
		{
			GetOrCreatePoco().Occupations = value;
		}
	}

	public virtual string TidDesc
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidDesc;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidDesc;
		}
		set
		{
			GetOrCreatePoco().TidDesc = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? ExitActions
	{
		get
		{
			if (_ExitActionsInited)
			{
				return _ExitActionsCache;
			}
			_ExitActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> exitActions = FbInstance.ExitActions;
				if (exitActions != null)
				{
					_ExitActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(exitActions.Count);
					for (int i = 0; i < exitActions.Count; i++)
					{
						_ExitActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(exitActions[i]));
					}
				}
			}
			else
			{
				_ExitActionsCache = PocoInterface?.ExitActions;
			}
			return _ExitActionsCache;
		}
		set
		{
			GetOrCreatePoco().ExitActions = value;
			_ExitActionsInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? ReenterActions
	{
		get
		{
			if (_ReenterActionsInited)
			{
				return _ReenterActionsCache;
			}
			_ReenterActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> reenterActions = FbInstance.ReenterActions;
				if (reenterActions != null)
				{
					_ReenterActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(reenterActions.Count);
					for (int i = 0; i < reenterActions.Count; i++)
					{
						_ReenterActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(reenterActions[i]));
					}
				}
			}
			else
			{
				_ReenterActionsCache = PocoInterface?.ReenterActions;
			}
			return _ReenterActionsCache;
		}
		set
		{
			GetOrCreatePoco().ReenterActions = value;
			_ReenterActionsInited = false;
		}
	}

	public virtual List<int>? BanInteractEntities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BanInteractEntities;
			}
			return PocoInterface?.BanInteractEntities;
		}
		set
		{
			GetOrCreatePoco().BanInteractEntities = value;
		}
	}

	public virtual bool? ReclaimOccupationWhenEnter
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ReclaimOccupationWhenEnter;
			}
			return PocoInterface?.ReclaimOccupationWhenEnter;
		}
		set
		{
			GetOrCreatePoco().ReclaimOccupationWhenEnter = value;
		}
	}

	public virtual string? EdTidDesc
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidDesc;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidDesc = value;
		}
	}

	private ILogicNodeOccupation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILogicNodeOccupation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILogicNodeOccupation_SetValue());
	}

	public static ILogicNodeOccupation Create(Aki.TDConfigMgr.Quest.Fb.ILogicNodeOccupation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILogicNodeOccupation
		{
			FbInstance = instance
		};
	}

	public static ILogicNodeOccupation CreateFromSetValue(ILogicNodeOccupation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILogicNodeOccupation
		{
			PocoInterface = value
		};
	}

	public ILogicNodeOccupation_SetValue ToSetValue()
	{
		return new ILogicNodeOccupation_SetValue
		{
			Occupations = Occupations,
			TidDesc = TidDesc,
			ExitActions = ExitActions,
			ReenterActions = ReenterActions,
			BanInteractEntities = BanInteractEntities,
			ReclaimOccupationWhenEnter = ReclaimOccupationWhenEnter,
			EdTidDesc = EdTidDesc
		};
	}
}
