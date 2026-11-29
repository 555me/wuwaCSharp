using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFrequencyPaintEncloseLine : IFrequencyPaintLineBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IFrequencyPaintEncloseLine? FbInstance;

	protected new IFrequencyPaintEncloseLine_SetValue? PocoInterface;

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

	private IFrequencyPaintEncloseLine_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFrequencyPaintEncloseLine 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFrequencyPaintEncloseLine_SetValue());
	}

	public static IFrequencyPaintEncloseLine Create(Aki.TDConfigMgr.Component.Fb.IFrequencyPaintEncloseLine? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFrequencyPaintEncloseLine
		{
			FbInstance = instance
		};
	}

	public static IFrequencyPaintEncloseLine CreateFromSetValue(IFrequencyPaintEncloseLine_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFrequencyPaintEncloseLine
		{
			PocoInterface = value
		};
	}

	public new IFrequencyPaintEncloseLine_SetValue ToSetValue()
	{
		return new IFrequencyPaintEncloseLine_SetValue
		{
			Type = Type
		};
	}
}
