using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IResetPosByPosEntityConverter))]
public class IResetPosByPosEntity : IResetPosType
{
	protected new Aki.TDConfigMgr.Action.Fb.IResetPosByPosEntity? FbInstance;

	protected new IResetPosByPosEntity_SetValue? PocoInterface;

	public override EResetPosType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EResetPosType.PosEntity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Entity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Entity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Entity;
		}
		set
		{
			GetOrCreatePoco().Entity = value;
		}
	}

	private IResetPosByPosEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IResetPosByPosEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IResetPosByPosEntity_SetValue());
	}

	public static IResetPosByPosEntity Create(Aki.TDConfigMgr.Action.Fb.IResetPosByPosEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IResetPosByPosEntity
		{
			FbInstance = instance
		};
	}

	public static IResetPosByPosEntity CreateFromSetValue(IResetPosByPosEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IResetPosByPosEntity
		{
			PocoInterface = value
		};
	}

	public new IResetPosByPosEntity_SetValue ToSetValue()
	{
		return new IResetPosByPosEntity_SetValue
		{
			Type = Type,
			Entity = Entity
		};
	}
}
