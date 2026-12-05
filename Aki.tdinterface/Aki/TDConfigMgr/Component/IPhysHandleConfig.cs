using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPhysHandleConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IPhysHandleConfig? FbInstance;

	protected IPhysHandleConfig_SetValue? PocoInterface;

	public virtual int PhysHandleLinearDamping
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PhysHandleLinearDamping;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PhysHandleLinearDamping;
		}
		set
		{
			GetOrCreatePoco().PhysHandleLinearDamping = value;
		}
	}

	public virtual int PhysHandleAngularStiffness
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PhysHandleAngularStiffness;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PhysHandleAngularStiffness;
		}
		set
		{
			GetOrCreatePoco().PhysHandleAngularStiffness = value;
		}
	}

	public virtual int PhysHandleLinearStiffness
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PhysHandleLinearStiffness;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PhysHandleLinearStiffness;
		}
		set
		{
			GetOrCreatePoco().PhysHandleLinearStiffness = value;
		}
	}

	public virtual int PhysHandleAngularDamping
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PhysHandleAngularDamping;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PhysHandleAngularDamping;
		}
		set
		{
			GetOrCreatePoco().PhysHandleAngularDamping = value;
		}
	}

	private IPhysHandleConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhysHandleConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhysHandleConfig_SetValue());
	}

	public static IPhysHandleConfig Create(Aki.TDConfigMgr.Component.Fb.IPhysHandleConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhysHandleConfig
		{
			FbInstance = instance
		};
	}

	public static IPhysHandleConfig CreateFromSetValue(IPhysHandleConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhysHandleConfig
		{
			PocoInterface = value
		};
	}

	public IPhysHandleConfig_SetValue ToSetValue()
	{
		return new IPhysHandleConfig_SetValue
		{
			PhysHandleLinearDamping = PhysHandleLinearDamping,
			PhysHandleAngularStiffness = PhysHandleAngularStiffness,
			PhysHandleLinearStiffness = PhysHandleLinearStiffness,
			PhysHandleAngularDamping = PhysHandleAngularDamping
		};
	}
}
