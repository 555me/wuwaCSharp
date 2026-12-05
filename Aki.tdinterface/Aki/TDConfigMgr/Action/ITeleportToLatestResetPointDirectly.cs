using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportToLatestResetPointDirectly : ITeleportToLatestResetPointType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleportToLatestResetPointDirectly? FbInstance;

	protected new ITeleportToLatestResetPointDirectly_SetValue? PocoInterface;

	public override ETeleportToLatestResetPointType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportToLatestResetPointType.Directly;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITeleportToLatestResetPointDirectly_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportToLatestResetPointDirectly 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportToLatestResetPointDirectly_SetValue());
	}

	public static ITeleportToLatestResetPointDirectly Create(Aki.TDConfigMgr.Action.Fb.ITeleportToLatestResetPointDirectly? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportToLatestResetPointDirectly
		{
			FbInstance = instance
		};
	}

	public static ITeleportToLatestResetPointDirectly CreateFromSetValue(ITeleportToLatestResetPointDirectly_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportToLatestResetPointDirectly
		{
			PocoInterface = value
		};
	}

	public new ITeleportToLatestResetPointDirectly_SetValue ToSetValue()
	{
		return new ITeleportToLatestResetPointDirectly_SetValue
		{
			Type = Type
		};
	}
}
