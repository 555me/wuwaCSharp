using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcSpecialMarkIgnoreCameraHideNpc : INpcSpecialMarkBase
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcSpecialMarkIgnoreCameraHideNpc? FbInstance;

	protected new INpcSpecialMarkIgnoreCameraHideNpc_SetValue? PocoInterface;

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

	private INpcSpecialMarkIgnoreCameraHideNpc_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcSpecialMarkIgnoreCameraHideNpc 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcSpecialMarkIgnoreCameraHideNpc_SetValue());
	}

	public static INpcSpecialMarkIgnoreCameraHideNpc Create(Aki.TDConfigMgr.Component.Fb.INpcSpecialMarkIgnoreCameraHideNpc? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcSpecialMarkIgnoreCameraHideNpc
		{
			FbInstance = instance
		};
	}

	public static INpcSpecialMarkIgnoreCameraHideNpc CreateFromSetValue(INpcSpecialMarkIgnoreCameraHideNpc_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcSpecialMarkIgnoreCameraHideNpc
		{
			PocoInterface = value
		};
	}

	public new INpcSpecialMarkIgnoreCameraHideNpc_SetValue ToSetValue()
	{
		return new INpcSpecialMarkIgnoreCameraHideNpc_SetValue
		{
			Type = Type
		};
	}
}
