using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISunSpiritProcess
{
	protected Aki.TDConfigMgr.Quest.Fb.ISunSpiritProcess? FbInstance;

	protected ISunSpiritProcess_SetValue? PocoInterface;

	public virtual int LauncherId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LauncherId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LauncherId;
		}
		set
		{
			GetOrCreatePoco().LauncherId = value;
		}
	}

	public virtual bool? IsRecycle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsRecycle;
			}
			return PocoInterface?.IsRecycle;
		}
		set
		{
			GetOrCreatePoco().IsRecycle = value;
		}
	}

	private ISunSpiritProcess_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISunSpiritProcess 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISunSpiritProcess_SetValue());
	}

	public static ISunSpiritProcess Create(Aki.TDConfigMgr.Quest.Fb.ISunSpiritProcess? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISunSpiritProcess
		{
			FbInstance = instance
		};
	}

	public static ISunSpiritProcess CreateFromSetValue(ISunSpiritProcess_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISunSpiritProcess
		{
			PocoInterface = value
		};
	}

	public ISunSpiritProcess_SetValue ToSetValue()
	{
		return new ISunSpiritProcess_SetValue
		{
			LauncherId = LauncherId,
			IsRecycle = IsRecycle
		};
	}
}
