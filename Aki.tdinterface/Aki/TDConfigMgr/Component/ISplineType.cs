using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISplineType
{
	protected Aki.TDConfigMgr.Component.Fb.ISplineType? FbInstance;

	protected ISplineType_SetValue? PocoInterface;

	public virtual ESplineType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineType.Common;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISplineType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISplineType_SetValue());
	}

	public static ISplineType Create(Aki.TDConfigMgr.Component.Fb.ISplineType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISplineType
		{
			FbInstance = instance
		};
	}

	public static ISplineType CreateFromSetValue(ISplineType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISplineType
		{
			PocoInterface = value
		};
	}

	public ISplineType_SetValue ToSetValue()
	{
		return new ISplineType_SetValue
		{
			Type = Type
		};
	}
}
