using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class INumberWordArtEffectiveTargetType : IWordArtEffectiveTargetType
{
	protected new Aki.TDConfigMgr.Quest.Fb.INumberWordArtEffectiveTargetType? FbInstance;

	protected new INumberWordArtEffectiveTargetType_SetValue? PocoInterface;

	public override EWordArtEffectiveTargetType Type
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

	public virtual bool? ShowUiMotion
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowUiMotion;
			}
			return PocoInterface?.ShowUiMotion;
		}
		set
		{
			GetOrCreatePoco().ShowUiMotion = value;
		}
	}

	private INumberWordArtEffectiveTargetType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INumberWordArtEffectiveTargetType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INumberWordArtEffectiveTargetType_SetValue());
	}

	public static INumberWordArtEffectiveTargetType Create(Aki.TDConfigMgr.Quest.Fb.INumberWordArtEffectiveTargetType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INumberWordArtEffectiveTargetType
		{
			FbInstance = instance
		};
	}

	public static INumberWordArtEffectiveTargetType CreateFromSetValue(INumberWordArtEffectiveTargetType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INumberWordArtEffectiveTargetType
		{
			PocoInterface = value
		};
	}

	public new INumberWordArtEffectiveTargetType_SetValue ToSetValue()
	{
		return new INumberWordArtEffectiveTargetType_SetValue
		{
			Type = Type,
			ShowUiMotion = ShowUiMotion
		};
	}
}
