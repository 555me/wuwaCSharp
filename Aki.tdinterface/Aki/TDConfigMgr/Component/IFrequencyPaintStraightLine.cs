using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFrequencyPaintStraightLine : IFrequencyPaintLineBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IFrequencyPaintStraightLine? FbInstance;

	protected new IFrequencyPaintStraightLine_SetValue? PocoInterface;

	public override EFrequencyPaintLineType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFrequencyPaintLineType.Straight;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFrequencyPaintStraightLine_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFrequencyPaintStraightLine 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFrequencyPaintStraightLine_SetValue());
	}

	public static IFrequencyPaintStraightLine Create(Aki.TDConfigMgr.Component.Fb.IFrequencyPaintStraightLine? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFrequencyPaintStraightLine
		{
			FbInstance = instance
		};
	}

	public static IFrequencyPaintStraightLine CreateFromSetValue(IFrequencyPaintStraightLine_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFrequencyPaintStraightLine
		{
			PocoInterface = value
		};
	}

	public new IFrequencyPaintStraightLine_SetValue ToSetValue()
	{
		return new IFrequencyPaintStraightLine_SetValue
		{
			Type = Type
		};
	}
}
