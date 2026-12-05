using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVillageInfrBuildOption
{
	protected Aki.TDConfigMgr.Action.Fb.IVillageInfrBuildOption? FbInstance;

	protected IVillageInfrBuildOption_SetValue? PocoInterface;

	public virtual EVillageInfrBuildType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVillageInfrBuildType.Village;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IVillageInfrBuildOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVillageInfrBuildOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVillageInfrBuildOption_SetValue());
	}

	public static IVillageInfrBuildOption Create(Aki.TDConfigMgr.Action.Fb.IVillageInfrBuildOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVillageInfrBuildOption
		{
			FbInstance = instance
		};
	}

	public static IVillageInfrBuildOption CreateFromSetValue(IVillageInfrBuildOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVillageInfrBuildOption
		{
			PocoInterface = value
		};
	}

	public IVillageInfrBuildOption_SetValue ToSetValue()
	{
		return new IVillageInfrBuildOption_SetValue
		{
			Type = Type
		};
	}
}
