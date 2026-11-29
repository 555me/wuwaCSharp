using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPhotographPlayerPerform
{
	protected Aki.TDConfigMgr.Action.Fb.IPhotographPlayerPerform? FbInstance;

	protected IPhotographPlayerPerform_SetValue? PocoInterface;

	public virtual int? MontageId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MontageId;
			}
			return PocoInterface?.MontageId;
		}
		set
		{
			GetOrCreatePoco().MontageId = value;
		}
	}

	public virtual int? FaceId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FaceId;
			}
			return PocoInterface?.FaceId;
		}
		set
		{
			GetOrCreatePoco().FaceId = value;
		}
	}

	private IPhotographPlayerPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhotographPlayerPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhotographPlayerPerform_SetValue());
	}

	public static IPhotographPlayerPerform Create(Aki.TDConfigMgr.Action.Fb.IPhotographPlayerPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhotographPlayerPerform
		{
			FbInstance = instance
		};
	}

	public static IPhotographPlayerPerform CreateFromSetValue(IPhotographPlayerPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhotographPlayerPerform
		{
			PocoInterface = value
		};
	}

	public IPhotographPlayerPerform_SetValue ToSetValue()
	{
		return new IPhotographPlayerPerform_SetValue
		{
			MontageId = MontageId,
			FaceId = FaceId
		};
	}
}
