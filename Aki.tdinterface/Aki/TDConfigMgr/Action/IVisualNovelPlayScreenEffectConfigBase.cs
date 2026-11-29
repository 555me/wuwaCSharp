using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPlayScreenEffectConfigBase
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelPlayScreenEffectConfigBase? FbInstance;

	protected IVisualNovelPlayScreenEffectConfigBase_SetValue? PocoInterface;

	public virtual EVisualNovelScreenEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelScreenEffectType.OneShot;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IVisualNovelPlayScreenEffectConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPlayScreenEffectConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPlayScreenEffectConfigBase_SetValue());
	}

	public static IVisualNovelPlayScreenEffectConfigBase Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPlayScreenEffectConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPlayScreenEffectConfigBase
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPlayScreenEffectConfigBase CreateFromSetValue(IVisualNovelPlayScreenEffectConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPlayScreenEffectConfigBase
		{
			PocoInterface = value
		};
	}

	public IVisualNovelPlayScreenEffectConfigBase_SetValue ToSetValue()
	{
		return new IVisualNovelPlayScreenEffectConfigBase_SetValue
		{
			Type = Type
		};
	}
}
