using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IShowUiAll : IShowUi
{
	protected new Aki.TDConfigMgr.Quest.Fb.IShowUiAll? FbInstance;

	protected new IShowUiAll_SetValue? PocoInterface;

	public override EShowUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EShowUiType.All;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IShowUiAll_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowUiAll 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowUiAll_SetValue());
	}

	public static IShowUiAll Create(Aki.TDConfigMgr.Quest.Fb.IShowUiAll? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowUiAll
		{
			FbInstance = instance
		};
	}

	public static IShowUiAll CreateFromSetValue(IShowUiAll_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowUiAll
		{
			PocoInterface = value
		};
	}

	public new IShowUiAll_SetValue ToSetValue()
	{
		return new IShowUiAll_SetValue
		{
			Type = Type
		};
	}
}
