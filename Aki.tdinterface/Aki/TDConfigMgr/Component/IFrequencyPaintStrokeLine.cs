using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFrequencyPaintStrokeLine : IFrequencyPaintLineBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IFrequencyPaintStrokeLine? FbInstance;

	protected new IFrequencyPaintStrokeLine_SetValue? PocoInterface;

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

	private IFrequencyPaintStrokeLine_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFrequencyPaintStrokeLine 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFrequencyPaintStrokeLine_SetValue());
	}

	public static IFrequencyPaintStrokeLine Create(Aki.TDConfigMgr.Component.Fb.IFrequencyPaintStrokeLine? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFrequencyPaintStrokeLine
		{
			FbInstance = instance
		};
	}

	public static IFrequencyPaintStrokeLine CreateFromSetValue(IFrequencyPaintStrokeLine_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFrequencyPaintStrokeLine
		{
			PocoInterface = value
		};
	}

	public new IFrequencyPaintStrokeLine_SetValue ToSetValue()
	{
		return new IFrequencyPaintStrokeLine_SetValue
		{
			Type = Type
		};
	}
}
