using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ITeleportConfig? FbInstance;

	protected ITeleportConfig_SetValue? PocoInterface;

	public virtual ETeleportType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportType.FixedPos;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITeleportConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportConfig_SetValue());
	}

	public static ITeleportConfig Create(Aki.TDConfigMgr.Action.Fb.ITeleportConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportConfig
		{
			FbInstance = instance
		};
	}

	public static ITeleportConfig CreateFromSetValue(ITeleportConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportConfig
		{
			PocoInterface = value
		};
	}

	public ITeleportConfig_SetValue ToSetValue()
	{
		return new ITeleportConfig_SetValue
		{
			Type = Type
		};
	}
}
