using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IOnOpenGravityCollisionCondition : IBulletCreateCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IOnOpenGravityCollisionCondition? FbInstance;

	protected new IOnOpenGravityCollisionCondition_SetValue? PocoInterface;

	public override EBulletCreateCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBulletCreateCondition.OnHit;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override long BulletId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BulletId;
			}
			if (PocoInterface == null)
			{
				return 0L;
			}
			return PocoInterface.BulletId;
		}
		set
		{
			GetOrCreatePoco().BulletId = value;
		}
	}

	private IOnOpenGravityCollisionCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOnOpenGravityCollisionCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOnOpenGravityCollisionCondition_SetValue());
	}

	public static IOnOpenGravityCollisionCondition Create(Aki.TDConfigMgr.Component.Fb.IOnOpenGravityCollisionCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOnOpenGravityCollisionCondition
		{
			FbInstance = instance
		};
	}

	public static IOnOpenGravityCollisionCondition CreateFromSetValue(IOnOpenGravityCollisionCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOnOpenGravityCollisionCondition
		{
			PocoInterface = value
		};
	}

	public new IOnOpenGravityCollisionCondition_SetValue ToSetValue()
	{
		return new IOnOpenGravityCollisionCondition_SetValue
		{
			Type = Type,
			BulletId = BulletId
		};
	}
}
