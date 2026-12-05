using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetRegionMpc : SetRegionConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetRegionMpc? FbInstance;

	protected new ISetRegionMpc_SetValue? PocoInterface;

	public override ERegionConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERegionConfigType.Mpc;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int RegionMpcId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RegionMpcId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RegionMpcId;
		}
		set
		{
			GetOrCreatePoco().RegionMpcId = value;
		}
	}

	private ISetRegionMpc_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetRegionMpc 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetRegionMpc_SetValue());
	}

	public static ISetRegionMpc Create(Aki.TDConfigMgr.Action.Fb.ISetRegionMpc? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetRegionMpc
		{
			FbInstance = instance
		};
	}

	public static ISetRegionMpc CreateFromSetValue(ISetRegionMpc_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetRegionMpc
		{
			PocoInterface = value
		};
	}

	public new ISetRegionMpc_SetValue ToSetValue()
	{
		return new ISetRegionMpc_SetValue
		{
			Type = Type,
			RegionMpcId = RegionMpcId
		};
	}
}
