using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrackEffectType
{
	protected Aki.TDConfigMgr.Quest.Fb.ITrackEffectType? FbInstance;

	protected ITrackEffectType_SetValue? PocoInterface;

	public virtual ETrackEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrackEffectType.AutoChange;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITrackEffectType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrackEffectType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrackEffectType_SetValue());
	}

	public static ITrackEffectType Create(Aki.TDConfigMgr.Quest.Fb.ITrackEffectType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrackEffectType
		{
			FbInstance = instance
		};
	}

	public static ITrackEffectType CreateFromSetValue(ITrackEffectType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrackEffectType
		{
			PocoInterface = value
		};
	}

	public ITrackEffectType_SetValue ToSetValue()
	{
		return new ITrackEffectType_SetValue
		{
			Type = Type
		};
	}
}
