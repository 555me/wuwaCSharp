using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IParkourPointLayerConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IParkourPointLayerConfig? FbInstance;

	protected IParkourPointLayerConfig_SetValue? PocoInterface;

	public virtual int Width
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Width;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Width;
		}
		set
		{
			GetOrCreatePoco().Width = value;
		}
	}

	public virtual int Length
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Length;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Length;
		}
		set
		{
			GetOrCreatePoco().Length = value;
		}
	}

	private IParkourPointLayerConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IParkourPointLayerConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IParkourPointLayerConfig_SetValue());
	}

	public static IParkourPointLayerConfig Create(Aki.TDConfigMgr.Component.Fb.IParkourPointLayerConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IParkourPointLayerConfig
		{
			FbInstance = instance
		};
	}

	public static IParkourPointLayerConfig CreateFromSetValue(IParkourPointLayerConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IParkourPointLayerConfig
		{
			PocoInterface = value
		};
	}

	public IParkourPointLayerConfig_SetValue ToSetValue()
	{
		return new IParkourPointLayerConfig_SetValue
		{
			Width = Width,
			Length = Length
		};
	}
}
