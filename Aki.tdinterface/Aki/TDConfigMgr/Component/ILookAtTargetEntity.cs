using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILookAtTargetEntity : ILookAtTargetBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ILookAtTargetEntity? FbInstance;

	protected new ILookAtTargetEntity_SetValue? PocoInterface;

	public override ELookAtTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELookAtTargetType.Entity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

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

	private ILookAtTargetEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILookAtTargetEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILookAtTargetEntity_SetValue());
	}

	public static ILookAtTargetEntity Create(Aki.TDConfigMgr.Component.Fb.ILookAtTargetEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILookAtTargetEntity
		{
			FbInstance = instance
		};
	}

	public static ILookAtTargetEntity CreateFromSetValue(ILookAtTargetEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILookAtTargetEntity
		{
			PocoInterface = value
		};
	}

	public new ILookAtTargetEntity_SetValue ToSetValue()
	{
		return new ILookAtTargetEntity_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
