using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IModifyMediaConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IModifyMediaConfig? FbInstance;

	protected IModifyMediaConfig_SetValue? PocoInterface;

	public virtual EModifyActorMediaType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EModifyActorMediaType.ChangeMediaPlayDA;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IModifyMediaConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IModifyMediaConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IModifyMediaConfig_SetValue());
	}

	public static IModifyMediaConfig Create(Aki.TDConfigMgr.Action.Fb.IModifyMediaConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IModifyMediaConfig
		{
			FbInstance = instance
		};
	}

	public static IModifyMediaConfig CreateFromSetValue(IModifyMediaConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IModifyMediaConfig
		{
			PocoInterface = value
		};
	}

	public IModifyMediaConfig_SetValue ToSetValue()
	{
		return new IModifyMediaConfig_SetValue
		{
			Type = Type
		};
	}
}
