using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IChangeSelfEntityPrefabPerformance : ChangeEntityPrefabPerformance
{
	protected new Aki.TDConfigMgr.Action.Fb.IChangeSelfEntityPrefabPerformance? FbInstance;

	protected new IChangeSelfEntityPrefabPerformance_SetValue? PocoInterface;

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

	private IChangeSelfEntityPrefabPerformance_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChangeSelfEntityPrefabPerformance 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChangeSelfEntityPrefabPerformance_SetValue());
	}

	public static IChangeSelfEntityPrefabPerformance Create(Aki.TDConfigMgr.Action.Fb.IChangeSelfEntityPrefabPerformance? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChangeSelfEntityPrefabPerformance
		{
			FbInstance = instance
		};
	}

	public static IChangeSelfEntityPrefabPerformance CreateFromSetValue(IChangeSelfEntityPrefabPerformance_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChangeSelfEntityPrefabPerformance
		{
			PocoInterface = value
		};
	}

	public new IChangeSelfEntityPrefabPerformance_SetValue ToSetValue()
	{
		return new IChangeSelfEntityPrefabPerformance_SetValue
		{
			Type = Type,
			PerformanceTag = PerformanceTag
		};
	}
}
