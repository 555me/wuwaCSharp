using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundUiPrefabBlackScreenWhiteTextConverter))]
public class IFadeBackgroundUiPrefabBlackScreenWhiteText : IFadeBackgroundUiPrefabType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFadeBackgroundUiPrefabBlackScreenWhiteText? FbInstance;

	protected new IFadeBackgroundUiPrefabBlackScreenWhiteText_SetValue? PocoInterface;

	public override EFadeBackgroundUiPrefabType Type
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

	public virtual EBlackScreenWhiteTextStartAnimName StartAnimName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartAnimName;
			}
			if (PocoInterface == null)
			{
				return EBlackScreenWhiteTextStartAnimName.Start01;
			}
			return PocoInterface.StartAnimName;
		}
		set
		{
			GetOrCreatePoco().StartAnimName = value;
		}
	}

	public virtual string? Text
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Text;
			}
			return PocoInterface?.Text;
		}
		set
		{
			GetOrCreatePoco().Text = value;
		}
	}

	public virtual string? AudioEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AudioEvent;
			}
			return PocoInterface?.AudioEvent;
		}
		set
		{
			GetOrCreatePoco().AudioEvent = value;
		}
	}

	private IFadeBackgroundUiPrefabBlackScreenWhiteText_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundUiPrefabBlackScreenWhiteText 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundUiPrefabBlackScreenWhiteText_SetValue());
	}

	public static IFadeBackgroundUiPrefabBlackScreenWhiteText Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundUiPrefabBlackScreenWhiteText? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundUiPrefabBlackScreenWhiteText
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundUiPrefabBlackScreenWhiteText CreateFromSetValue(IFadeBackgroundUiPrefabBlackScreenWhiteText_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundUiPrefabBlackScreenWhiteText
		{
			PocoInterface = value
		};
	}

	public new IFadeBackgroundUiPrefabBlackScreenWhiteText_SetValue ToSetValue()
	{
		return new IFadeBackgroundUiPrefabBlackScreenWhiteText_SetValue
		{
			Type = Type,
			StartAnimName = StartAnimName,
			Text = Text,
			AudioEvent = AudioEvent
		};
	}
}
