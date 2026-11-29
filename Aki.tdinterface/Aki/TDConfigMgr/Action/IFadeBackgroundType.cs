using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundTypeConverter))]
public class IFadeBackgroundType
{
	protected Aki.TDConfigMgr.Action.Fb.IFadeBackgroundType? FbInstance;

	protected IFadeBackgroundType_SetValue? PocoInterface;

	public virtual EFadeBackgroundType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFadeBackgroundType.Spine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFadeBackgroundType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundType_SetValue());
	}

	public static IFadeBackgroundType Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundType
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundType CreateFromSetValue(IFadeBackgroundType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundType
		{
			PocoInterface = value
		};
	}

	public IFadeBackgroundType_SetValue ToSetValue()
	{
		return new IFadeBackgroundType_SetValue
		{
			Type = Type
		};
	}
}
