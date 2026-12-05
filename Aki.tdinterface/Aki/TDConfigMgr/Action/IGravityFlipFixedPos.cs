using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGravityFlipFixedPos : ITeleportConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IGravityFlipFixedPos? FbInstance;

	protected new IGravityFlipFixedPos_SetValue? PocoInterface;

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

	public virtual int GravityAndPosEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GravityAndPosEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.GravityAndPosEntityId;
		}
		set
		{
			GetOrCreatePoco().GravityAndPosEntityId = value;
		}
	}

	private IGravityFlipFixedPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGravityFlipFixedPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGravityFlipFixedPos_SetValue());
	}

	public static IGravityFlipFixedPos Create(Aki.TDConfigMgr.Action.Fb.IGravityFlipFixedPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGravityFlipFixedPos
		{
			FbInstance = instance
		};
	}

	public static IGravityFlipFixedPos CreateFromSetValue(IGravityFlipFixedPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGravityFlipFixedPos
		{
			PocoInterface = value
		};
	}

	public new IGravityFlipFixedPos_SetValue ToSetValue()
	{
		return new IGravityFlipFixedPos_SetValue
		{
			Type = Type,
			GravityAndPosEntityId = GravityAndPosEntityId
		};
	}
}
