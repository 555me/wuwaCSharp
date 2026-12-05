using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMainScreen : IScreenType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMainScreen? FbInstance;

	protected new IMainScreen_SetValue? PocoInterface;

	public override EScreenType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EScreenType.Main;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMainScreen_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMainScreen 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMainScreen_SetValue());
	}

	public static IMainScreen Create(Aki.TDConfigMgr.Action.Fb.IMainScreen? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMainScreen
		{
			FbInstance = instance
		};
	}

	public static IMainScreen CreateFromSetValue(IMainScreen_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMainScreen
		{
			PocoInterface = value
		};
	}

	public new IMainScreen_SetValue ToSetValue()
	{
		return new IMainScreen_SetValue
		{
			Type = Type
		};
	}
}
