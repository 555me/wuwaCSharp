using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPerformancePortraitEffect : IVisualNovelPerformanceBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformancePortraitEffect? FbInstance;

	protected new IVisualNovelPerformancePortraitEffect_SetValue? PocoInterface;

	public override EVisualNovelPerformanceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelPerformanceType.Enter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override float? StartTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartTime;
			}
			return PocoInterface?.StartTime;
		}
		set
		{
			GetOrCreatePoco().StartTime = value;
		}
	}

	public virtual int WhoId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WhoId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.WhoId;
		}
		set
		{
			GetOrCreatePoco().WhoId = value;
		}
	}

	public virtual EVisualNovelPortraitEffectType EffectType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectType;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelPortraitEffectType.Jump;
			}
			return PocoInterface.EffectType;
		}
		set
		{
			GetOrCreatePoco().EffectType = value;
		}
	}

	public virtual EVisualNovelAmplitude? Amplitude
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Amplitude;
			}
			return PocoInterface?.Amplitude;
		}
		set
		{
			GetOrCreatePoco().Amplitude = value;
		}
	}

	private IVisualNovelPerformancePortraitEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPerformancePortraitEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPerformancePortraitEffect_SetValue());
	}

	public static IVisualNovelPerformancePortraitEffect Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformancePortraitEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPerformancePortraitEffect
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPerformancePortraitEffect CreateFromSetValue(IVisualNovelPerformancePortraitEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPerformancePortraitEffect
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelPerformancePortraitEffect_SetValue ToSetValue()
	{
		return new IVisualNovelPerformancePortraitEffect_SetValue
		{
			Type = Type,
			StartTime = StartTime,
			WhoId = WhoId,
			EffectType = EffectType,
			Amplitude = Amplitude
		};
	}
}
