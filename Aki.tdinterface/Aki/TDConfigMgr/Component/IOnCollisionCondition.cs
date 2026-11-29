using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IOnCollisionCondition : IBulletCreateCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IOnCollisionCondition? FbInstance;

	protected new IOnCollisionCondition_SetValue? PocoInterface;

	private ITriggerCountConfig _TriggerCountCache;

	private bool _TriggerCountInited;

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

	public virtual ITriggerCountConfig? TriggerCount
	{
		get
		{
			if (_TriggerCountInited)
			{
				return _TriggerCountCache;
			}
			_TriggerCountInited = true;
			if (FbInstance != null)
			{
				_TriggerCountCache = ITriggerCountConfig.Create(FbInstance.TriggerCount);
			}
			else
			{
				_TriggerCountCache = PocoInterface?.TriggerCount;
			}
			return _TriggerCountCache;
		}
		set
		{
			GetOrCreatePoco().TriggerCount = value;
			_TriggerCountInited = false;
		}
	}

	private IOnCollisionCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOnCollisionCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOnCollisionCondition_SetValue());
	}

	public static IOnCollisionCondition Create(Aki.TDConfigMgr.Component.Fb.IOnCollisionCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOnCollisionCondition
		{
			FbInstance = instance
		};
	}

	public static IOnCollisionCondition CreateFromSetValue(IOnCollisionCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOnCollisionCondition
		{
			PocoInterface = value
		};
	}

	public new IOnCollisionCondition_SetValue ToSetValue()
	{
		return new IOnCollisionCondition_SetValue
		{
			Type = Type,
			BulletId = BulletId,
			TriggerCount = TriggerCount
		};
	}
}
