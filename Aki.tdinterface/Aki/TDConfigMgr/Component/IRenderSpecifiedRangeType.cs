using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRenderSpecifiedRangeType
{
	protected Aki.TDConfigMgr.Component.Fb.IRenderSpecifiedRangeType? FbInstance;

	protected IRenderSpecifiedRangeType_SetValue? PocoInterface;

	public virtual ERenderSpecifiedRangeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERenderSpecifiedRangeType.FlowerBridge;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRenderSpecifiedRangeType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRenderSpecifiedRangeType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRenderSpecifiedRangeType_SetValue());
	}

	public static IRenderSpecifiedRangeType Create(Aki.TDConfigMgr.Component.Fb.IRenderSpecifiedRangeType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRenderSpecifiedRangeType
		{
			FbInstance = instance
		};
	}

	public static IRenderSpecifiedRangeType CreateFromSetValue(IRenderSpecifiedRangeType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRenderSpecifiedRangeType
		{
			PocoInterface = value
		};
	}

	public IRenderSpecifiedRangeType_SetValue ToSetValue()
	{
		return new IRenderSpecifiedRangeType_SetValue
		{
			Type = Type
		};
	}
}
