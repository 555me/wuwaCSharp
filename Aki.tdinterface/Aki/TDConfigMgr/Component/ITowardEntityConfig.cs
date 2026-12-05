using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITowardEntityConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ITowardEntityConfig? FbInstance;

	protected ITowardEntityConfig_SetValue? PocoInterface;

	public virtual string ReferenceActorKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ReferenceActorKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ReferenceActorKey;
		}
		set
		{
			GetOrCreatePoco().ReferenceActorKey = value;
		}
	}

	public virtual int TargetEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetEntityId;
		}
		set
		{
			GetOrCreatePoco().TargetEntityId = value;
		}
	}

	private ITowardEntityConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITowardEntityConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITowardEntityConfig_SetValue());
	}

	public static ITowardEntityConfig Create(Aki.TDConfigMgr.Component.Fb.ITowardEntityConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITowardEntityConfig
		{
			FbInstance = instance
		};
	}

	public static ITowardEntityConfig CreateFromSetValue(ITowardEntityConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITowardEntityConfig
		{
			PocoInterface = value
		};
	}

	public ITowardEntityConfig_SetValue ToSetValue()
	{
		return new ITowardEntityConfig_SetValue
		{
			ReferenceActorKey = ReferenceActorKey,
			TargetEntityId = TargetEntityId
		};
	}
}
