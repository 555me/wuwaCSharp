using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IShowUi
{
	protected Aki.TDConfigMgr.Quest.Fb.IShowUi? FbInstance;

	protected IShowUi_SetValue? PocoInterface;

	public virtual EShowUiType Type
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

	private IShowUi_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowUi 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowUi_SetValue());
	}

	public static IShowUi Create(Aki.TDConfigMgr.Quest.Fb.IShowUi? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowUi
		{
			FbInstance = instance
		};
	}

	public static IShowUi CreateFromSetValue(IShowUi_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowUi
		{
			PocoInterface = value
		};
	}

	public IShowUi_SetValue ToSetValue()
	{
		return new IShowUi_SetValue
		{
			Type = Type
		};
	}
}
