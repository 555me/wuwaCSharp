using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveScConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ILiveScConfig? FbInstance;

	protected ILiveScConfig_SetValue? PocoInterface;

	public virtual int ScId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ScId;
		}
		set
		{
			GetOrCreatePoco().ScId = value;
		}
	}

	public virtual float DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	private ILiveScConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveScConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveScConfig_SetValue());
	}

	public static ILiveScConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveScConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveScConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveScConfig CreateFromSetValue(ILiveScConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveScConfig
		{
			PocoInterface = value
		};
	}

	public ILiveScConfig_SetValue ToSetValue()
	{
		return new ILiveScConfig_SetValue
		{
			ScId = ScId,
			DelayTime = DelayTime
		};
	}
}
