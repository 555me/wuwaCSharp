using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IUiStyleBaseOfLevelD
{
	protected Aki.TDConfigMgr.Action.Fb.IUiStyleBaseOfLevelD? FbInstance;

	protected IUiStyleBaseOfLevelD_SetValue? PocoInterface;

	public virtual EUiStyleTypeOfLevelD Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EUiStyleTypeOfLevelD.GiantSubtitle;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IUiStyleBaseOfLevelD_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUiStyleBaseOfLevelD 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUiStyleBaseOfLevelD_SetValue());
	}

	public static IUiStyleBaseOfLevelD Create(Aki.TDConfigMgr.Action.Fb.IUiStyleBaseOfLevelD? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUiStyleBaseOfLevelD
		{
			FbInstance = instance
		};
	}

	public static IUiStyleBaseOfLevelD CreateFromSetValue(IUiStyleBaseOfLevelD_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUiStyleBaseOfLevelD
		{
			PocoInterface = value
		};
	}

	public IUiStyleBaseOfLevelD_SetValue ToSetValue()
	{
		return new IUiStyleBaseOfLevelD_SetValue
		{
			Type = Type
		};
	}
}
