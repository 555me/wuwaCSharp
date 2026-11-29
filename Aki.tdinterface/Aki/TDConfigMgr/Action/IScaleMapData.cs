using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IScaleMapData
{
	protected Aki.TDConfigMgr.Action.Fb.IScaleMapData? FbInstance;

	protected IScaleMapData_SetValue? PocoInterface;

	public virtual string Key
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Key;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Key;
		}
		set
		{
			GetOrCreatePoco().Key = value;
		}
	}

	public virtual float Scale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Scale;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Scale;
		}
		set
		{
			GetOrCreatePoco().Scale = value;
		}
	}

	private IScaleMapData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IScaleMapData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IScaleMapData_SetValue());
	}

	public static IScaleMapData Create(Aki.TDConfigMgr.Action.Fb.IScaleMapData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IScaleMapData
		{
			FbInstance = instance
		};
	}

	public static IScaleMapData CreateFromSetValue(IScaleMapData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IScaleMapData
		{
			PocoInterface = value
		};
	}

	public IScaleMapData_SetValue ToSetValue()
	{
		return new IScaleMapData_SetValue
		{
			Key = Key,
			Scale = Scale
		};
	}
}
