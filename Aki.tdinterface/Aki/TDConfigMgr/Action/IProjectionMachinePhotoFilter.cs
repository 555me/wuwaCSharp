using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IProjectionMachinePhotoFilter
{
	protected Aki.TDConfigMgr.Action.Fb.IProjectionMachinePhotoFilter? FbInstance;

	protected IProjectionMachinePhotoFilter_SetValue? PocoInterface;

	public virtual float DefaultParam1
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DefaultParam1;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.DefaultParam1;
		}
		set
		{
			GetOrCreatePoco().DefaultParam1 = value;
		}
	}

	public virtual float DefaultParam2
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DefaultParam2;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.DefaultParam2;
		}
		set
		{
			GetOrCreatePoco().DefaultParam2 = value;
		}
	}

	public virtual float TargetParam1
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetParam1;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TargetParam1;
		}
		set
		{
			GetOrCreatePoco().TargetParam1 = value;
		}
	}

	public virtual float TargetParam2
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetParam2;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TargetParam2;
		}
		set
		{
			GetOrCreatePoco().TargetParam2 = value;
		}
	}

	private IProjectionMachinePhotoFilter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IProjectionMachinePhotoFilter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IProjectionMachinePhotoFilter_SetValue());
	}

	public static IProjectionMachinePhotoFilter Create(Aki.TDConfigMgr.Action.Fb.IProjectionMachinePhotoFilter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IProjectionMachinePhotoFilter
		{
			FbInstance = instance
		};
	}

	public static IProjectionMachinePhotoFilter CreateFromSetValue(IProjectionMachinePhotoFilter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IProjectionMachinePhotoFilter
		{
			PocoInterface = value
		};
	}

	public IProjectionMachinePhotoFilter_SetValue ToSetValue()
	{
		return new IProjectionMachinePhotoFilter_SetValue
		{
			DefaultParam1 = DefaultParam1,
			DefaultParam2 = DefaultParam2,
			TargetParam1 = TargetParam1,
			TargetParam2 = TargetParam2
		};
	}
}
