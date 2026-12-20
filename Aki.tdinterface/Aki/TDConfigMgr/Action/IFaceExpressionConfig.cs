using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFaceExpressionConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IFaceExpressionConfig? FbInstance;

	protected IFaceExpressionConfig_SetValue? PocoInterface;

	public virtual EFaceExpressionConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFaceExpressionConfigType.Morph;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFaceExpressionConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IFaceExpressionConfig_SetValue());
	}

	public static IFaceExpressionConfig Create(Aki.TDConfigMgr.Action.Fb.IFaceExpressionConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFaceExpressionConfig
		{
			FbInstance = instance
		};
	}

	public static IFaceExpressionConfig CreateFromSetValue(IFaceExpressionConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFaceExpressionConfig
		{
			PocoInterface = value
		};
	}

	public IFaceExpressionConfig_SetValue ToSetValue()
	{
		return new IFaceExpressionConfig_SetValue
		{
			Type = Type
		};
	}
}
