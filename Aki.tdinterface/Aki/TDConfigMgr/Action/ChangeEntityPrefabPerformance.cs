using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeEntityPrefabPerformance : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeEntityPrefabPerformance? FbInstance;

	protected ChangeEntityPrefabPerformance_SetValue? PocoInterface;

	public virtual EChangeEntityPrefabPerformanceType Type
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

	private ChangeEntityPrefabPerformance_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeEntityPrefabPerformance 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeEntityPrefabPerformance_SetValue());
	}

	public static ChangeEntityPrefabPerformance Create(Aki.TDConfigMgr.Action.Fb.ChangeEntityPrefabPerformance? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeEntityPrefabPerformance
		{
			FbInstance = instance
		};
	}

	public static ChangeEntityPrefabPerformance CreateFromSetValue(ChangeEntityPrefabPerformance_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeEntityPrefabPerformance
		{
			PocoInterface = value
		};
	}

	public ChangeEntityPrefabPerformance_SetValue ToSetValue()
	{
		return new ChangeEntityPrefabPerformance_SetValue
		{
			Type = Type
		};
	}
}
