using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFrequencyPaintPhoto : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IFrequencyPaintPhoto? FbInstance;

	protected new IFrequencyPaintPhoto_SetValue? PocoInterface;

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

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual string SplineEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEffect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SplineEffect;
		}
		set
		{
			GetOrCreatePoco().SplineEffect = value;
		}
	}

	public virtual int RelativeScreenDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativeScreenDistance;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RelativeScreenDistance;
		}
		set
		{
			GetOrCreatePoco().RelativeScreenDistance = value;
		}
	}

	private IFrequencyPaintPhoto_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IFrequencyPaintPhoto_SetValue());
	}

	public static IFrequencyPaintPhoto Create(Aki.TDConfigMgr.Action.Fb.IFrequencyPaintPhoto? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFrequencyPaintPhoto
		{
			FbInstance = instance
		};
	}

	public static IFrequencyPaintPhoto CreateFromSetValue(IFrequencyPaintPhoto_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFrequencyPaintPhoto
		{
			PocoInterface = value
		};
	}

	public new IFrequencyPaintPhoto_SetValue ToSetValue()
	{
		return new IFrequencyPaintPhoto_SetValue
		{
			Type = Type,
			SplineEntityId = SplineEntityId,
			SplineEffect = SplineEffect,
			RelativeScreenDistance = RelativeScreenDistance
		};
	}
}
