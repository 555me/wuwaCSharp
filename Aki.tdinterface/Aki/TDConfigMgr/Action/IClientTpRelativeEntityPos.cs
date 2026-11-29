using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientTpRelativeEntityPos : IClientTeleportConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientTpRelativeEntityPos? FbInstance;

	protected new IClientTpRelativeEntityPos_SetValue? PocoInterface;

	public override EClientTeleportType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientTeleportType.RelativeEntityPos;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int SourcePosEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SourcePosEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SourcePosEntityId;
		}
		set
		{
			GetOrCreatePoco().SourcePosEntityId = value;
		}
	}

	public virtual int TargetPosEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetPosEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetPosEntityId;
		}
		set
		{
			GetOrCreatePoco().TargetPosEntityId = value;
		}
	}

	private IClientTpRelativeEntityPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientTpRelativeEntityPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientTpRelativeEntityPos_SetValue());
	}

	public static IClientTpRelativeEntityPos Create(Aki.TDConfigMgr.Action.Fb.IClientTpRelativeEntityPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientTpRelativeEntityPos
		{
			FbInstance = instance
		};
	}

	public static IClientTpRelativeEntityPos CreateFromSetValue(IClientTpRelativeEntityPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientTpRelativeEntityPos
		{
			PocoInterface = value
		};
	}

	public new IClientTpRelativeEntityPos_SetValue ToSetValue()
	{
		return new IClientTpRelativeEntityPos_SetValue
		{
			Type = Type,
			SourcePosEntityId = SourcePosEntityId,
			TargetPosEntityId = TargetPosEntityId
		};
	}
}
