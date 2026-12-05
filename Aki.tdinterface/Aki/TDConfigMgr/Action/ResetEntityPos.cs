using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ResetEntityPos : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ResetEntityPos? FbInstance;

	protected ResetEntityPos_SetValue? PocoInterface;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	private ResetEntityPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ResetEntityPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ResetEntityPos_SetValue());
	}

	public static ResetEntityPos Create(Aki.TDConfigMgr.Action.Fb.ResetEntityPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ResetEntityPos
		{
			FbInstance = instance
		};
	}

	public static ResetEntityPos CreateFromSetValue(ResetEntityPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ResetEntityPos
		{
			PocoInterface = value
		};
	}

	public ResetEntityPos_SetValue ToSetValue()
	{
		return new ResetEntityPos_SetValue
		{
			EntityId = EntityId
		};
	}
}
