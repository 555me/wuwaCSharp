using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPerformanceStopScreenEffect : IVisualNovelPerformanceBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceStopScreenEffect? FbInstance;

	protected new IVisualNovelPerformanceStopScreenEffect_SetValue? PocoInterface;

	private IVisualNovelStopScreenEffectPersistent _EffectConfigCache;

	private bool _EffectConfigInited;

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

	public virtual IVisualNovelStopScreenEffectPersistent EffectConfig
	{
		get
		{
			if (_EffectConfigInited)
			{
				return _EffectConfigCache;
			}
			_EffectConfigInited = true;
			if (FbInstance != null)
			{
				_EffectConfigCache = IVisualNovelStopScreenEffectPersistent.Create(FbInstance.EffectConfig);
			}
			else
			{
				_EffectConfigCache = PocoInterface?.EffectConfig;
			}
			return _EffectConfigCache;
		}
		set
		{
			GetOrCreatePoco().EffectConfig = value;
			_EffectConfigInited = false;
		}
	}

	private IVisualNovelPerformanceStopScreenEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPerformanceStopScreenEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPerformanceStopScreenEffect_SetValue());
	}

	public static IVisualNovelPerformanceStopScreenEffect Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPerformanceStopScreenEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceStopScreenEffect
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPerformanceStopScreenEffect CreateFromSetValue(IVisualNovelPerformanceStopScreenEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPerformanceStopScreenEffect
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelPerformanceStopScreenEffect_SetValue ToSetValue()
	{
		return new IVisualNovelPerformanceStopScreenEffect_SetValue
		{
			Type = Type,
			StartTime = StartTime,
			EffectConfig = EffectConfig
		};
	}
}
