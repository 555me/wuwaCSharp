using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillMechascoutDrag : IExploreSkillInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IExploreSkillMechascoutDrag? FbInstance;

	protected new IExploreSkillMechascoutDrag_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _FinishedActionsCache;

	private bool _FinishedActionsInited;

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

	public virtual IMechascoutDragTypeBase DragType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DragType;
			}
			return PocoInterface?.DragType;
		}
		set
		{
			GetOrCreatePoco().DragType = value;
		}
	}

	public virtual List<int> TriggerPointList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerPointList;
			}
			return PocoInterface?.TriggerPointList;
		}
		set
		{
			GetOrCreatePoco().TriggerPointList = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? FinishedActions
	{
		get
		{
			if (_FinishedActionsInited)
			{
				return _FinishedActionsCache;
			}
			_FinishedActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> finishedActions = FbInstance.FinishedActions;
				if (finishedActions != null)
				{
					_FinishedActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(finishedActions.Count);
					for (int i = 0; i < finishedActions.Count; i++)
					{
						_FinishedActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(finishedActions[i]));
					}
				}
			}
			else
			{
				_FinishedActionsCache = PocoInterface?.FinishedActions;
			}
			return _FinishedActionsCache;
		}
		set
		{
			GetOrCreatePoco().FinishedActions = value;
			_FinishedActionsInited = false;
		}
	}

	private IExploreSkillMechascoutDrag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExploreSkillMechascoutDrag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExploreSkillMechascoutDrag_SetValue());
	}

	public static IExploreSkillMechascoutDrag Create(Aki.TDConfigMgr.Component.Fb.IExploreSkillMechascoutDrag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExploreSkillMechascoutDrag
		{
			FbInstance = instance
		};
	}

	public static IExploreSkillMechascoutDrag CreateFromSetValue(IExploreSkillMechascoutDrag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExploreSkillMechascoutDrag
		{
			PocoInterface = value
		};
	}

	public new IExploreSkillMechascoutDrag_SetValue ToSetValue()
	{
		return new IExploreSkillMechascoutDrag_SetValue
		{
			Type = Type,
			DragType = DragType,
			TriggerPointList = TriggerPointList,
			FinishedActions = FinishedActions
		};
	}
}
