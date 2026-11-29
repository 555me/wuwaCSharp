using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubScreen : IScreenType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISubScreen? FbInstance;

	protected new ISubScreen_SetValue? PocoInterface;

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

	public virtual string SubScreenKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SubScreenKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SubScreenKey;
		}
		set
		{
			GetOrCreatePoco().SubScreenKey = value;
		}
	}

	private ISubScreen_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubScreen 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubScreen_SetValue());
	}

	public static ISubScreen Create(Aki.TDConfigMgr.Action.Fb.ISubScreen? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubScreen
		{
			FbInstance = instance
		};
	}

	public static ISubScreen CreateFromSetValue(ISubScreen_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubScreen
		{
			PocoInterface = value
		};
	}

	public new ISubScreen_SetValue ToSetValue()
	{
		return new ISubScreen_SetValue
		{
			Type = Type,
			SubScreenKey = SubScreenKey
		};
	}
}
