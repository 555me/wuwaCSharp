using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IWordArtEffectiveTargetType
{
	protected Aki.TDConfigMgr.Quest.Fb.IWordArtEffectiveTargetType? FbInstance;

	protected IWordArtEffectiveTargetType_SetValue? PocoInterface;

	public virtual EWordArtEffectiveTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWordArtEffectiveTargetType.Number;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IWordArtEffectiveTargetType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWordArtEffectiveTargetType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWordArtEffectiveTargetType_SetValue());
	}

	public static IWordArtEffectiveTargetType Create(Aki.TDConfigMgr.Quest.Fb.IWordArtEffectiveTargetType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWordArtEffectiveTargetType
		{
			FbInstance = instance
		};
	}

	public static IWordArtEffectiveTargetType CreateFromSetValue(IWordArtEffectiveTargetType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWordArtEffectiveTargetType
		{
			PocoInterface = value
		};
	}

	public IWordArtEffectiveTargetType_SetValue ToSetValue()
	{
		return new IWordArtEffectiveTargetType_SetValue
		{
			Type = Type
		};
	}
}
