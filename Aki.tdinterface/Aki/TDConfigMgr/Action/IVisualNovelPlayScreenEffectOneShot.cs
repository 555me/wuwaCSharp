using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPlayScreenEffectOneShot : IVisualNovelPlayScreenEffectConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelPlayScreenEffectOneShot? FbInstance;

	protected new IVisualNovelPlayScreenEffectOneShot_SetValue? PocoInterface;

	public override EVisualNovelScreenEffectType Type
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

	public virtual string OneShotEffectPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OneShotEffectPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.OneShotEffectPath;
		}
		set
		{
			GetOrCreatePoco().OneShotEffectPath = value;
		}
	}

	private IVisualNovelPlayScreenEffectOneShot_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPlayScreenEffectOneShot 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPlayScreenEffectOneShot_SetValue());
	}

	public static IVisualNovelPlayScreenEffectOneShot Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPlayScreenEffectOneShot? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPlayScreenEffectOneShot
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPlayScreenEffectOneShot CreateFromSetValue(IVisualNovelPlayScreenEffectOneShot_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPlayScreenEffectOneShot
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelPlayScreenEffectOneShot_SetValue ToSetValue()
	{
		return new IVisualNovelPlayScreenEffectOneShot_SetValue
		{
			Type = Type,
			OneShotEffectPath = OneShotEffectPath
		};
	}
}
