using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2CustomFovRange
{
	protected Aki.TDConfigMgr.Quest.Fb.ITakePhoto2CustomFovRange? FbInstance;

	protected ITakePhoto2CustomFovRange_SetValue? PocoInterface;

	public virtual int MinFov
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinFov;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MinFov;
		}
		set
		{
			GetOrCreatePoco().MinFov = value;
		}
	}

	public virtual int MaxFov
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxFov;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxFov;
		}
		set
		{
			GetOrCreatePoco().MaxFov = value;
		}
	}

	private ITakePhoto2CustomFovRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2CustomFovRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2CustomFovRange_SetValue());
	}

	public static ITakePhoto2CustomFovRange Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2CustomFovRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2CustomFovRange
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2CustomFovRange CreateFromSetValue(ITakePhoto2CustomFovRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2CustomFovRange
		{
			PocoInterface = value
		};
	}

	public ITakePhoto2CustomFovRange_SetValue ToSetValue()
	{
		return new ITakePhoto2CustomFovRange_SetValue
		{
			MinFov = MinFov,
			MaxFov = MaxFov
		};
	}
}
