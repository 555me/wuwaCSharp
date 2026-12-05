using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPerformancePlayScreenEffect : IVisualNovelPerformanceBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformancePlayScreenEffect? FbInstance;

	protected new IVisualNovelPerformancePlayScreenEffect_SetValue? PocoInterface;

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

	public virtual IVisualNovelPlayScreenEffectConfigBase EffectConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectConfig;
			}
			return PocoInterface?.EffectConfig;
		}
		set
		{
			GetOrCreatePoco().EffectConfig = value;
		}
	}

	private IVisualNovelPerformancePlayScreenEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPerformancePlayScreenEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPerformancePlayScreenEffect_SetValue());
	}

	public static IVisualNovelPerformancePlayScreenEffect Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformancePlayScreenEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPerformancePlayScreenEffect
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPerformancePlayScreenEffect CreateFromSetValue(IVisualNovelPerformancePlayScreenEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPerformancePlayScreenEffect
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelPerformancePlayScreenEffect_SetValue ToSetValue()
	{
		return new IVisualNovelPerformancePlayScreenEffect_SetValue
		{
			Type = Type,
			StartTime = StartTime,
			EffectConfig = EffectConfig
		};
	}
}
