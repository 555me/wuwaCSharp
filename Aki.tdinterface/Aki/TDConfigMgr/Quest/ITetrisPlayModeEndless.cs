using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITetrisPlayModeEndless : ITetrisPlayModeBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITetrisPlayModeEndless? FbInstance;

	protected new ITetrisPlayModeEndless_SetValue? PocoInterface;

	public override ETetrisPlayMode Type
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

	public virtual int? SpeedLevel
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpeedLevel;
			}
			return PocoInterface?.SpeedLevel;
		}
		set
		{
			GetOrCreatePoco().SpeedLevel = value;
		}
	}

	private ITetrisPlayModeEndless_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITetrisPlayModeEndless_SetValue());
	}

	public static ITetrisPlayModeEndless Create(Aki.TDConfigMgr.Quest.Fb.ITetrisPlayModeEndless? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITetrisPlayModeEndless
		{
			FbInstance = instance
		};
	}

	public static ITetrisPlayModeEndless CreateFromSetValue(ITetrisPlayModeEndless_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITetrisPlayModeEndless
		{
			PocoInterface = value
		};
	}

	public new ITetrisPlayModeEndless_SetValue ToSetValue()
	{
		return new ITetrisPlayModeEndless_SetValue
		{
			Type = Type,
			SpeedLevel = SpeedLevel
		};
	}
}
