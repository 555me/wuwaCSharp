using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IColorChangeStrategyOfRGB : IColorStrategyOfSplineEffectType
{
	protected new Aki.TDConfigMgr.Component.Fb.IColorChangeStrategyOfRGB? FbInstance;

	protected new IColorChangeStrategyOfRGB_SetValue? PocoInterface;

	public override EColorChangeStrategyOfSplineEffect Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EColorChangeStrategyOfSplineEffect.RGB;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string BlueState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlueState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.BlueState;
		}
		set
		{
			GetOrCreatePoco().BlueState = value;
		}
	}

	public virtual string YellowState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.YellowState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.YellowState;
		}
		set
		{
			GetOrCreatePoco().YellowState = value;
		}
	}

	public virtual string RedState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RedState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.RedState;
		}
		set
		{
			GetOrCreatePoco().RedState = value;
		}
	}

	private IColorChangeStrategyOfRGB_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IColorChangeStrategyOfRGB 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IColorChangeStrategyOfRGB_SetValue());
	}

	public static IColorChangeStrategyOfRGB Create(Aki.TDConfigMgr.Component.Fb.IColorChangeStrategyOfRGB? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IColorChangeStrategyOfRGB
		{
			FbInstance = instance
		};
	}

	public static IColorChangeStrategyOfRGB CreateFromSetValue(IColorChangeStrategyOfRGB_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IColorChangeStrategyOfRGB
		{
			PocoInterface = value
		};
	}

	public new IColorChangeStrategyOfRGB_SetValue ToSetValue()
	{
		return new IColorChangeStrategyOfRGB_SetValue
		{
			Type = Type,
			BlueState = BlueState,
			YellowState = YellowState,
			RedState = RedState
		};
	}
}
