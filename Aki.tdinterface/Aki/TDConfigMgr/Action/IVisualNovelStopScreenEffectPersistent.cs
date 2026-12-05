using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelStopScreenEffectPersistent : IVisualNovelStopScreenEffectConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelStopScreenEffectPersistent? FbInstance;

	protected new IVisualNovelStopScreenEffectPersistent_SetValue? PocoInterface;

	public override EVisualNovelStopScreenEffectType Type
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

	private IVisualNovelStopScreenEffectPersistent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelStopScreenEffectPersistent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelStopScreenEffectPersistent_SetValue());
	}

	public static IVisualNovelStopScreenEffectPersistent Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelStopScreenEffectPersistent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelStopScreenEffectPersistent
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelStopScreenEffectPersistent CreateFromSetValue(IVisualNovelStopScreenEffectPersistent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelStopScreenEffectPersistent
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelStopScreenEffectPersistent_SetValue ToSetValue()
	{
		return new IVisualNovelStopScreenEffectPersistent_SetValue
		{
			Type = Type,
			PersistentEffectPath = PersistentEffectPath
		};
	}
}
