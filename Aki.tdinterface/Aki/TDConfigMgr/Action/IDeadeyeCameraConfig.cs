using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDeadeyeCameraConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IDeadeyeCameraConfig? FbInstance;

	protected IDeadeyeCameraConfig_SetValue? PocoInterface;

	public virtual int LookAtPointId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LookAtPointId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LookAtPointId;
		}
		set
		{
			GetOrCreatePoco().LookAtPointId = value;
		}
	}

	public virtual int? SubLensTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SubLensTag;
			}
			return PocoInterface?.SubLensTag;
		}
		set
		{
			GetOrCreatePoco().SubLensTag = value;
		}
	}

	public virtual float TransitionTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TransitionTime;
		}
		set
		{
			GetOrCreatePoco().TransitionTime = value;
		}
	}

	private IDeadeyeCameraConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDeadeyeCameraConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDeadeyeCameraConfig_SetValue());
	}

	public static IDeadeyeCameraConfig Create(Aki.TDConfigMgr.Action.Fb.IDeadeyeCameraConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDeadeyeCameraConfig
		{
			FbInstance = instance
		};
	}

	public static IDeadeyeCameraConfig CreateFromSetValue(IDeadeyeCameraConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDeadeyeCameraConfig
		{
			PocoInterface = value
		};
	}

	public IDeadeyeCameraConfig_SetValue ToSetValue()
	{
		return new IDeadeyeCameraConfig_SetValue
		{
			LookAtPointId = LookAtPointId,
			SubLensTag = SubLensTag,
			TransitionTime = TransitionTime
		};
	}
}
