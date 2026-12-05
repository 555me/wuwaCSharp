using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundUiPrefabTypeConverter))]
public class IFadeBackgroundUiPrefabType
{
	protected Aki.TDConfigMgr.Action.Fb.IFadeBackgroundUiPrefabType? FbInstance;

	protected IFadeBackgroundUiPrefabType_SetValue? PocoInterface;

	public virtual EFadeBackgroundUiPrefabType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFadeBackgroundUiPrefabType.BlackScreenWhiteText;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFadeBackgroundUiPrefabType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundUiPrefabType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundUiPrefabType_SetValue());
	}

	public static IFadeBackgroundUiPrefabType Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundUiPrefabType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundUiPrefabType
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundUiPrefabType CreateFromSetValue(IFadeBackgroundUiPrefabType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundUiPrefabType
		{
			PocoInterface = value
		};
	}

	public IFadeBackgroundUiPrefabType_SetValue ToSetValue()
	{
		return new IFadeBackgroundUiPrefabType_SetValue
		{
			Type = Type
		};
	}
}
