using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowTemplateMode
{
	protected Aki.TDConfigMgr.Action.Fb.IFlowTemplateMode? FbInstance;

	protected IFlowTemplateMode_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual int CameraId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CameraId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CameraId;
		}
		set
		{
			GetOrCreatePoco().CameraId = value;
		}
	}

	private IFlowTemplateMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowTemplateMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowTemplateMode_SetValue());
	}

	public static IFlowTemplateMode Create(Aki.TDConfigMgr.Action.Fb.IFlowTemplateMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowTemplateMode
		{
			FbInstance = instance
		};
	}

	public static IFlowTemplateMode CreateFromSetValue(IFlowTemplateMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowTemplateMode
		{
			PocoInterface = value
		};
	}

	public IFlowTemplateMode_SetValue ToSetValue()
	{
		return new IFlowTemplateMode_SetValue
		{
			Id = Id,
			CameraId = CameraId
		};
	}
}
