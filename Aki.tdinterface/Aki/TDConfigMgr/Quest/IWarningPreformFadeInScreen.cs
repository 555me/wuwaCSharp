using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IWarningPreformFadeInScreen : IWarningPreformType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IWarningPreformFadeInScreen? FbInstance;

	protected new IWarningPreformFadeInScreen_SetValue? PocoInterface;

	public override EWarningPreformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWarningPreformType.FadeInScreen;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IWarningPreformFadeInScreen_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWarningPreformFadeInScreen 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWarningPreformFadeInScreen_SetValue());
	}

	public static IWarningPreformFadeInScreen Create(Aki.TDConfigMgr.Quest.Fb.IWarningPreformFadeInScreen? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWarningPreformFadeInScreen
		{
			FbInstance = instance
		};
	}

	public static IWarningPreformFadeInScreen CreateFromSetValue(IWarningPreformFadeInScreen_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWarningPreformFadeInScreen
		{
			PocoInterface = value
		};
	}

	public new IWarningPreformFadeInScreen_SetValue ToSetValue()
	{
		return new IWarningPreformFadeInScreen_SetValue
		{
			Type = Type
		};
	}
}
