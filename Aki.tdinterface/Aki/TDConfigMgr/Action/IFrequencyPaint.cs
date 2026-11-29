using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFrequencyPaint : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IFrequencyPaint? FbInstance;

	protected new IFrequencyPaint_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFrequencyPaint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFrequencyPaint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFrequencyPaint_SetValue());
	}

	public static IFrequencyPaint Create(Aki.TDConfigMgr.Action.Fb.IFrequencyPaint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFrequencyPaint
		{
			FbInstance = instance
		};
	}

	public static IFrequencyPaint CreateFromSetValue(IFrequencyPaint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFrequencyPaint
		{
			PocoInterface = value
		};
	}

	public new IFrequencyPaint_SetValue ToSetValue()
	{
		return new IFrequencyPaint_SetValue
		{
			Type = Type
		};
	}
}
