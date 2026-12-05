using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetRegionConfig : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetRegionConfig? FbInstance;

	protected SetRegionConfig_SetValue? PocoInterface;

	public virtual ERegionConfigType Type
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

	private SetRegionConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetRegionConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetRegionConfig_SetValue());
	}

	public static SetRegionConfig Create(Aki.TDConfigMgr.Action.Fb.SetRegionConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetRegionConfig
		{
			FbInstance = instance
		};
	}

	public static SetRegionConfig CreateFromSetValue(SetRegionConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetRegionConfig
		{
			PocoInterface = value
		};
	}

	public SetRegionConfig_SetValue ToSetValue()
	{
		return new SetRegionConfig_SetValue
		{
			Type = Type
		};
	}
}
