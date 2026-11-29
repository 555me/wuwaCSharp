using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayerEntity : ITargetEntityType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayerEntity? FbInstance;

	protected new IPlayerEntity_SetValue? PocoInterface;

	public override ETargetEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetEntityType.Target;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EPlayerTargetType? PlayerTargetType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayerTargetType;
			}
			return PocoInterface?.PlayerTargetType;
		}
		set
		{
			GetOrCreatePoco().PlayerTargetType = value;
		}
	}

	private IPlayerEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayerEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerEntity_SetValue());
	}

	public static IPlayerEntity Create(Aki.TDConfigMgr.Action.Fb.IPlayerEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerEntity
		{
			FbInstance = instance
		};
	}

	public static IPlayerEntity CreateFromSetValue(IPlayerEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerEntity
		{
			PocoInterface = value
		};
	}

	public new IPlayerEntity_SetValue ToSetValue()
	{
		return new IPlayerEntity_SetValue
		{
			Type = Type,
			PlayerTargetType = PlayerTargetType
		};
	}
}
