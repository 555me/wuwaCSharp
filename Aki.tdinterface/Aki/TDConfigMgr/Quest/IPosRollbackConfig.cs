using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IPosRollbackConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IPosRollbackConfig? FbInstance;

	protected IPosRollbackConfig_SetValue? PocoInterface;

	public virtual int? RangeEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RangeEntityId;
			}
			return PocoInterface?.RangeEntityId;
		}
		set
		{
			GetOrCreatePoco().RangeEntityId = value;
		}
	}

	public virtual int PositionEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PositionEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PositionEntityId;
		}
		set
		{
			GetOrCreatePoco().PositionEntityId = value;
		}
	}

	public virtual bool? GravityFlip
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GravityFlip;
			}
			return PocoInterface?.GravityFlip;
		}
		set
		{
			GetOrCreatePoco().GravityFlip = value;
		}
	}

	private IPosRollbackConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPosRollbackConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPosRollbackConfig_SetValue());
	}

	public static IPosRollbackConfig Create(Aki.TDConfigMgr.Quest.Fb.IPosRollbackConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPosRollbackConfig
		{
			FbInstance = instance
		};
	}

	public static IPosRollbackConfig CreateFromSetValue(IPosRollbackConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPosRollbackConfig
		{
			PocoInterface = value
		};
	}

	public IPosRollbackConfig_SetValue ToSetValue()
	{
		return new IPosRollbackConfig_SetValue
		{
			RangeEntityId = RangeEntityId,
			PositionEntityId = PositionEntityId,
			GravityFlip = GravityFlip
		};
	}
}
