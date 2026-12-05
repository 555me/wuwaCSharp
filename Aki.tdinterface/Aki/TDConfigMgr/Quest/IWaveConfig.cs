using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IWaveConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IWaveConfig? FbInstance;

	protected IWaveConfig_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private IWaveConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWaveConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWaveConfig_SetValue());
	}

	public static IWaveConfig Create(Aki.TDConfigMgr.Quest.Fb.IWaveConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWaveConfig
		{
			FbInstance = instance
		};
	}

	public static IWaveConfig CreateFromSetValue(IWaveConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWaveConfig
		{
			PocoInterface = value
		};
	}

	public IWaveConfig_SetValue ToSetValue()
	{
		return new IWaveConfig_SetValue
		{
			Id = Id
		};
	}
}
