using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITetrisPlayModeBase
{
	protected Aki.TDConfigMgr.Quest.Fb.ITetrisPlayModeBase? FbInstance;

	protected ITetrisPlayModeBase_SetValue? PocoInterface;

	public virtual ETetrisPlayMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETetrisPlayMode.Normal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITetrisPlayModeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITetrisPlayModeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITetrisPlayModeBase_SetValue());
	}

	public static ITetrisPlayModeBase Create(Aki.TDConfigMgr.Quest.Fb.ITetrisPlayModeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITetrisPlayModeBase
		{
			FbInstance = instance
		};
	}

	public static ITetrisPlayModeBase CreateFromSetValue(ITetrisPlayModeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITetrisPlayModeBase
		{
			PocoInterface = value
		};
	}

	public ITetrisPlayModeBase_SetValue ToSetValue()
	{
		return new ITetrisPlayModeBase_SetValue
		{
			Type = Type
		};
	}
}
