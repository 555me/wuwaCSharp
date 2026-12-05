using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcSpawnCountOverride
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSpawnCountOverride? FbInstance;

	protected IPasserbyNpcSpawnCountOverride_SetValue? PocoInterface;

	public virtual int? PcSpawnCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PcSpawnCount;
			}
			return PocoInterface?.PcSpawnCount;
		}
		set
		{
			GetOrCreatePoco().PcSpawnCount = value;
		}
	}

	public virtual int? MobileSpawnCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MobileSpawnCount;
			}
			return PocoInterface?.MobileSpawnCount;
		}
		set
		{
			GetOrCreatePoco().MobileSpawnCount = value;
		}
	}

	private IPasserbyNpcSpawnCountOverride_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcSpawnCountOverride 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcSpawnCountOverride_SetValue());
	}

	public static IPasserbyNpcSpawnCountOverride Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSpawnCountOverride? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcSpawnCountOverride
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcSpawnCountOverride CreateFromSetValue(IPasserbyNpcSpawnCountOverride_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcSpawnCountOverride
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcSpawnCountOverride_SetValue ToSetValue()
	{
		return new IPasserbyNpcSpawnCountOverride_SetValue
		{
			PcSpawnCount = PcSpawnCount,
			MobileSpawnCount = MobileSpawnCount
		};
	}
}
