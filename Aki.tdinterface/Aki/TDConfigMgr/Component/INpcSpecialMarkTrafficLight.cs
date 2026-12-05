using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcSpecialMarkTrafficLight : INpcSpecialMarkBase
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcSpecialMarkTrafficLight? FbInstance;

	protected new INpcSpecialMarkTrafficLight_SetValue? PocoInterface;

	public override ESpecialNpcMarkType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpecialNpcMarkType.TrafficLight;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INpcSpecialMarkTrafficLight_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcSpecialMarkTrafficLight 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcSpecialMarkTrafficLight_SetValue());
	}

	public static INpcSpecialMarkTrafficLight Create(Aki.TDConfigMgr.Component.Fb.INpcSpecialMarkTrafficLight? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcSpecialMarkTrafficLight
		{
			FbInstance = instance
		};
	}

	public static INpcSpecialMarkTrafficLight CreateFromSetValue(INpcSpecialMarkTrafficLight_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcSpecialMarkTrafficLight
		{
			PocoInterface = value
		};
	}

	public new INpcSpecialMarkTrafficLight_SetValue ToSetValue()
	{
		return new INpcSpecialMarkTrafficLight_SetValue
		{
			Type = Type
		};
	}
}
