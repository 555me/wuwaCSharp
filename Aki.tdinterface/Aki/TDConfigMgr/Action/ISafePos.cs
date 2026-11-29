using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISafePos : ITeleportConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ISafePos? FbInstance;

	protected new ISafePos_SetValue? PocoInterface;

	public override ETeleportType Type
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

	public virtual int? FinalSafePosEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FinalSafePosEntityId;
			}
			return PocoInterface?.FinalSafePosEntityId;
		}
		set
		{
			GetOrCreatePoco().FinalSafePosEntityId = value;
		}
	}

	private ISafePos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISafePos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISafePos_SetValue());
	}

	public static ISafePos Create(Aki.TDConfigMgr.Action.Fb.ISafePos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISafePos
		{
			FbInstance = instance
		};
	}

	public static ISafePos CreateFromSetValue(ISafePos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISafePos
		{
			PocoInterface = value
		};
	}

	public new ISafePos_SetValue ToSetValue()
	{
		return new ISafePos_SetValue
		{
			Type = Type,
			FinalSafePosEntityId = FinalSafePosEntityId
		};
	}
}
