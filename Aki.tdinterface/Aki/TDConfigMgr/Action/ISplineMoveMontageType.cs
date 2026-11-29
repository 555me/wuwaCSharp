using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISplineMoveMontageType
{
	protected Aki.TDConfigMgr.Action.Fb.ISplineMoveMontageType? FbInstance;

	protected ISplineMoveMontageType_SetValue? PocoInterface;

	public virtual ESplineMoveMontageType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineMoveMontageType.ThreeStageMontage;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISplineMoveMontageType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISplineMoveMontageType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISplineMoveMontageType_SetValue());
	}

	public static ISplineMoveMontageType Create(Aki.TDConfigMgr.Action.Fb.ISplineMoveMontageType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISplineMoveMontageType
		{
			FbInstance = instance
		};
	}

	public static ISplineMoveMontageType CreateFromSetValue(ISplineMoveMontageType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISplineMoveMontageType
		{
			PocoInterface = value
		};
	}

	public ISplineMoveMontageType_SetValue ToSetValue()
	{
		return new ISplineMoveMontageType_SetValue
		{
			Type = Type
		};
	}
}
