using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPreloadSubLevels : SwitchSubLevels
{
	protected new Aki.TDConfigMgr.Action.Fb.IPreloadSubLevels? FbInstance;

	protected new IPreloadSubLevels_SetValue? PocoInterface;

	public override ESwitchSubLevelsType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESwitchSubLevelsType.Directly;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<string> PreloadLevels
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PreloadLevels;
			}
			return PocoInterface?.PreloadLevels;
		}
		set
		{
			GetOrCreatePoco().PreloadLevels = value;
		}
	}

	private IPreloadSubLevels_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPreloadSubLevels 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPreloadSubLevels_SetValue());
	}

	public static IPreloadSubLevels Create(Aki.TDConfigMgr.Action.Fb.IPreloadSubLevels? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPreloadSubLevels
		{
			FbInstance = instance
		};
	}

	public static IPreloadSubLevels CreateFromSetValue(IPreloadSubLevels_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPreloadSubLevels
		{
			PocoInterface = value
		};
	}

	public new IPreloadSubLevels_SetValue ToSetValue()
	{
		return new IPreloadSubLevels_SetValue
		{
			Type = Type,
			PreloadLevels = PreloadLevels
		};
	}
}
