using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterSummonInteractPoint : IExploreSkillInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IMonsterSummonInteractPoint? FbInstance;

	protected new IMonsterSummonInteractPoint_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _ActionsCache;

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

	public virtual float Range
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Range;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Range;
		}
		set
		{
			GetOrCreatePoco().Range = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? Actions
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

	private IMonsterSummonInteractPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterSummonInteractPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterSummonInteractPoint_SetValue());
	}

	public static IMonsterSummonInteractPoint Create(Aki.TDConfigMgr.Component.Fb.IMonsterSummonInteractPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterSummonInteractPoint
		{
			FbInstance = instance
		};
	}

	public static IMonsterSummonInteractPoint CreateFromSetValue(IMonsterSummonInteractPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterSummonInteractPoint
		{
			PocoInterface = value
		};
	}

	public new IMonsterSummonInteractPoint_SetValue ToSetValue()
	{
		return new IMonsterSummonInteractPoint_SetValue
		{
			Type = Type,
			Range = Range,
			Actions = Actions
		};
	}
}
