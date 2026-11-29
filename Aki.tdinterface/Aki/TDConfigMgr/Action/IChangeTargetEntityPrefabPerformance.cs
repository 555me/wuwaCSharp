using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IChangeTargetEntityPrefabPerformance : ChangeEntityPrefabPerformance
{
	protected new Aki.TDConfigMgr.Action.Fb.IChangeTargetEntityPrefabPerformance? FbInstance;

	protected new IChangeTargetEntityPrefabPerformance_SetValue? PocoInterface;

	public override EChangeEntityPrefabPerformanceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EChangeEntityPrefabPerformanceType.Target;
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

	public virtual string PerformanceTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformanceTag;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.PerformanceTag;
		}
		set
		{
			GetOrCreatePoco().PerformanceTag = value;
		}
	}

	private IChangeTargetEntityPrefabPerformance_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChangeTargetEntityPrefabPerformance 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChangeTargetEntityPrefabPerformance_SetValue());
	}

	public static IChangeTargetEntityPrefabPerformance Create(Aki.TDConfigMgr.Action.Fb.IChangeTargetEntityPrefabPerformance? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChangeTargetEntityPrefabPerformance
		{
			FbInstance = instance
		};
	}

	public static IChangeTargetEntityPrefabPerformance CreateFromSetValue(IChangeTargetEntityPrefabPerformance_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChangeTargetEntityPrefabPerformance
		{
			PocoInterface = value
		};
	}

	public new IChangeTargetEntityPrefabPerformance_SetValue ToSetValue()
	{
		return new IChangeTargetEntityPrefabPerformance_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			PerformanceTag = PerformanceTag
		};
	}
}
