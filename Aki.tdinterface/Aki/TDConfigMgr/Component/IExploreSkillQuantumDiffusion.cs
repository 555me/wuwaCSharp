using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillQuantumDiffusion : IExploreSkillInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IExploreSkillQuantumDiffusion? FbInstance;

	protected new IExploreSkillQuantumDiffusion_SetValue? PocoInterface;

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

	public virtual bool? NeedFollowShooter
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NeedFollowShooter;
			}
			return PocoInterface?.NeedFollowShooter;
		}
		set
		{
			GetOrCreatePoco().NeedFollowShooter = value;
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

	private IExploreSkillQuantumDiffusion_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExploreSkillQuantumDiffusion 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExploreSkillQuantumDiffusion_SetValue());
	}

	public static IExploreSkillQuantumDiffusion Create(Aki.TDConfigMgr.Component.Fb.IExploreSkillQuantumDiffusion? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExploreSkillQuantumDiffusion
		{
			FbInstance = instance
		};
	}

	public static IExploreSkillQuantumDiffusion CreateFromSetValue(IExploreSkillQuantumDiffusion_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExploreSkillQuantumDiffusion
		{
			PocoInterface = value
		};
	}

	public new IExploreSkillQuantumDiffusion_SetValue ToSetValue()
	{
		return new IExploreSkillQuantumDiffusion_SetValue
		{
			Type = Type,
			NeedFollowShooter = NeedFollowShooter,
			Actions = Actions
		};
	}
}
