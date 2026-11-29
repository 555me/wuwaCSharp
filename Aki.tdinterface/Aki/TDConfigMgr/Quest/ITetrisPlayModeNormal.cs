using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITetrisPlayModeNormal : ITetrisPlayModeBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITetrisPlayModeNormal? FbInstance;

	protected new ITetrisPlayModeNormal_SetValue? PocoInterface;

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

	public virtual int Time
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Time;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Time;
		}
		set
		{
			GetOrCreatePoco().Time = value;
		}
	}

	private ITetrisPlayModeNormal_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITetrisPlayModeNormal 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITetrisPlayModeNormal_SetValue());
	}

	public static ITetrisPlayModeNormal Create(Aki.TDConfigMgr.Quest.Fb.ITetrisPlayModeNormal? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITetrisPlayModeNormal
		{
			FbInstance = instance
		};
	}

	public static ITetrisPlayModeNormal CreateFromSetValue(ITetrisPlayModeNormal_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITetrisPlayModeNormal
		{
			PocoInterface = value
		};
	}

	public new ITetrisPlayModeNormal_SetValue ToSetValue()
	{
		return new ITetrisPlayModeNormal_SetValue
		{
			Type = Type,
			Time = Time
		};
	}
}
