using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMontageConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IMontageConfig? FbInstance;

	protected IMontageConfig_SetValue? PocoInterface;

	public virtual EMontageConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMontageConfigType.Asset;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMontageConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMontageConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMontageConfig_SetValue());
	}

	public static IMontageConfig Create(Aki.TDConfigMgr.Action.Fb.IMontageConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMontageConfig
		{
			FbInstance = instance
		};
	}

	public static IMontageConfig CreateFromSetValue(IMontageConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMontageConfig
		{
			PocoInterface = value
		};
	}

	public IMontageConfig_SetValue ToSetValue()
	{
		return new IMontageConfig_SetValue
		{
			Type = Type
		};
	}
}
