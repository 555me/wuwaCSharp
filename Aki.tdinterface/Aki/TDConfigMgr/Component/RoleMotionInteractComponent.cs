using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class RoleMotionInteractComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.RoleMotionInteractComponent? FbInstance;

	protected new RoleMotionInteractComponent_SetValue? PocoInterface;

	private IPetalGrabRoleMotionInteract _MotionInteractConfigCache;

	private bool _MotionInteractConfigInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual IPetalGrabRoleMotionInteract MotionInteractConfig
	{
		get
		{
			if (_MotionInteractConfigInited)
			{
				return _MotionInteractConfigCache;
			}
			_MotionInteractConfigInited = true;
			if (FbInstance != null)
			{
				_MotionInteractConfigCache = IPetalGrabRoleMotionInteract.Create(FbInstance.MotionInteractConfig);
			}
			else
			{
				_MotionInteractConfigCache = PocoInterface?.MotionInteractConfig;
			}
			return _MotionInteractConfigCache;
		}
		set
		{
			GetOrCreatePoco().MotionInteractConfig = value;
			_MotionInteractConfigInited = false;
		}
	}

	private RoleMotionInteractComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RoleMotionInteractComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RoleMotionInteractComponent_SetValue());
	}

	public static RoleMotionInteractComponent Create(Aki.TDConfigMgr.Component.Fb.RoleMotionInteractComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RoleMotionInteractComponent
		{
			FbInstance = instance
		};
	}

	public static RoleMotionInteractComponent CreateFromSetValue(RoleMotionInteractComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RoleMotionInteractComponent
		{
			PocoInterface = value
		};
	}

	public new RoleMotionInteractComponent_SetValue ToSetValue()
	{
		return new RoleMotionInteractComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			MotionInteractConfig = MotionInteractConfig
		};
	}
}
