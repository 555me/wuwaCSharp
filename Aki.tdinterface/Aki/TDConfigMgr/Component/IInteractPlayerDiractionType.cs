using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractPlayerDiractionType
{
	protected Aki.TDConfigMgr.Component.Fb.IInteractPlayerDiractionType? FbInstance;

	protected IInteractPlayerDiractionType_SetValue? PocoInterface;

	public virtual EInteractPlayerDiractionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractPlayerDiractionType.Npc;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInteractPlayerDiractionType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractPlayerDiractionType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractPlayerDiractionType_SetValue());
	}

	public static IInteractPlayerDiractionType Create(Aki.TDConfigMgr.Component.Fb.IInteractPlayerDiractionType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractPlayerDiractionType
		{
			FbInstance = instance
		};
	}

	public static IInteractPlayerDiractionType CreateFromSetValue(IInteractPlayerDiractionType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractPlayerDiractionType
		{
			PocoInterface = value
		};
	}

	public IInteractPlayerDiractionType_SetValue ToSetValue()
	{
		return new IInteractPlayerDiractionType_SetValue
		{
			Type = Type
		};
	}
}
