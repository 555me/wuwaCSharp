using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPlayScreenEffectPersistent : IVisualNovelPlayScreenEffectConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelPlayScreenEffectPersistent? FbInstance;

	protected new IVisualNovelPlayScreenEffectPersistent_SetValue? PocoInterface;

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

	public virtual string PersistentEffectPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PersistentEffectPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.PersistentEffectPath;
		}
		set
		{
			GetOrCreatePoco().PersistentEffectPath = value;
		}
	}

	private IVisualNovelPlayScreenEffectPersistent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPlayScreenEffectPersistent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPlayScreenEffectPersistent_SetValue());
	}

	public static IVisualNovelPlayScreenEffectPersistent Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPlayScreenEffectPersistent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPlayScreenEffectPersistent
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPlayScreenEffectPersistent CreateFromSetValue(IVisualNovelPlayScreenEffectPersistent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPlayScreenEffectPersistent
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelPlayScreenEffectPersistent_SetValue ToSetValue()
	{
		return new IVisualNovelPlayScreenEffectPersistent_SetValue
		{
			Type = Type,
			PersistentEffectPath = PersistentEffectPath
		};
	}
}
