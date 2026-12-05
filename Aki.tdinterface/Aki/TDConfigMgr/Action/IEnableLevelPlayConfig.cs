using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnableLevelPlayConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IEnableLevelPlayConfig? FbInstance;

	protected IEnableLevelPlayConfig_SetValue? PocoInterface;

	public virtual int LevelPlayId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LevelPlayId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LevelPlayId;
		}
		set
		{
			GetOrCreatePoco().LevelPlayId = value;
		}
	}

	public virtual bool Enable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Enable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Enable;
		}
		set
		{
			GetOrCreatePoco().Enable = value;
		}
	}

	private IEnableLevelPlayConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableLevelPlayConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableLevelPlayConfig_SetValue());
	}

	public static IEnableLevelPlayConfig Create(Aki.TDConfigMgr.Action.Fb.IEnableLevelPlayConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableLevelPlayConfig
		{
			FbInstance = instance
		};
	}

	public static IEnableLevelPlayConfig CreateFromSetValue(IEnableLevelPlayConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableLevelPlayConfig
		{
			PocoInterface = value
		};
	}

	public IEnableLevelPlayConfig_SetValue ToSetValue()
	{
		return new IEnableLevelPlayConfig_SetValue
		{
			LevelPlayId = LevelPlayId,
			Enable = Enable
		};
	}
}
