using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFixTeleControllerResetPos : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.IFixTeleControllerResetPos? FbInstance;

	protected IFixTeleControllerResetPos_SetValue? PocoInterface;

	public virtual int PositionEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PositionEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PositionEntityId;
		}
		set
		{
			GetOrCreatePoco().PositionEntityId = value;
		}
	}

	private IFixTeleControllerResetPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFixTeleControllerResetPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFixTeleControllerResetPos_SetValue());
	}

	public static IFixTeleControllerResetPos Create(Aki.TDConfigMgr.Action.Fb.IFixTeleControllerResetPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFixTeleControllerResetPos
		{
			FbInstance = instance
		};
	}

	public static IFixTeleControllerResetPos CreateFromSetValue(IFixTeleControllerResetPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFixTeleControllerResetPos
		{
			PocoInterface = value
		};
	}

	public IFixTeleControllerResetPos_SetValue ToSetValue()
	{
		return new IFixTeleControllerResetPos_SetValue
		{
			PositionEntityId = PositionEntityId
		};
	}
}
