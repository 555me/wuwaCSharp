using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportToLatestResetPointType
{
	protected Aki.TDConfigMgr.Action.Fb.ITeleportToLatestResetPointType? FbInstance;

	protected ITeleportToLatestResetPointType_SetValue? PocoInterface;

	public virtual ETeleportToLatestResetPointType Type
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

	private ITeleportToLatestResetPointType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportToLatestResetPointType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportToLatestResetPointType_SetValue());
	}

	public static ITeleportToLatestResetPointType Create(Aki.TDConfigMgr.Action.Fb.ITeleportToLatestResetPointType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportToLatestResetPointType
		{
			FbInstance = instance
		};
	}

	public static ITeleportToLatestResetPointType CreateFromSetValue(ITeleportToLatestResetPointType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportToLatestResetPointType
		{
			PocoInterface = value
		};
	}

	public ITeleportToLatestResetPointType_SetValue ToSetValue()
	{
		return new ITeleportToLatestResetPointType_SetValue
		{
			Type = Type
		};
	}
}
