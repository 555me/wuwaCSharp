using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelStopScreenEffectConfigBase
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelStopScreenEffectConfigBase? FbInstance;

	protected IVisualNovelStopScreenEffectConfigBase_SetValue? PocoInterface;

	public virtual EVisualNovelStopScreenEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelStopScreenEffectType.Persistent;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IVisualNovelStopScreenEffectConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelStopScreenEffectConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelStopScreenEffectConfigBase_SetValue());
	}

	public static IVisualNovelStopScreenEffectConfigBase Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelStopScreenEffectConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelStopScreenEffectConfigBase
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelStopScreenEffectConfigBase CreateFromSetValue(IVisualNovelStopScreenEffectConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelStopScreenEffectConfigBase
		{
			PocoInterface = value
		};
	}

	public IVisualNovelStopScreenEffectConfigBase_SetValue ToSetValue()
	{
		return new IVisualNovelStopScreenEffectConfigBase_SetValue
		{
			Type = Type
		};
	}
}
