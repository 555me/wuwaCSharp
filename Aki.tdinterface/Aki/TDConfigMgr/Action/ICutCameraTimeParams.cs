using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICutCameraTimeParams
{
	protected Aki.TDConfigMgr.Action.Fb.ICutCameraTimeParams? FbInstance;

	protected ICutCameraTimeParams_SetValue? PocoInterface;

	public virtual float CutStayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CutStayTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.CutStayTime;
		}
		set
		{
			GetOrCreatePoco().CutStayTime = value;
		}
	}

	private ICutCameraTimeParams_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICutCameraTimeParams 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICutCameraTimeParams_SetValue());
	}

	public static ICutCameraTimeParams Create(Aki.TDConfigMgr.Action.Fb.ICutCameraTimeParams? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICutCameraTimeParams
		{
			FbInstance = instance
		};
	}

	public static ICutCameraTimeParams CreateFromSetValue(ICutCameraTimeParams_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICutCameraTimeParams
		{
			PocoInterface = value
		};
	}

	public ICutCameraTimeParams_SetValue ToSetValue()
	{
		return new ICutCameraTimeParams_SetValue
		{
			CutStayTime = CutStayTime
		};
	}
}
