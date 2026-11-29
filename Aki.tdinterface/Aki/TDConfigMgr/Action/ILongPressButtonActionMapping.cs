using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILongPressButtonActionMapping
{
	protected Aki.TDConfigMgr.Action.Fb.ILongPressButtonActionMapping? FbInstance;

	protected ILongPressButtonActionMapping_SetValue? PocoInterface;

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

	public virtual string ActionName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActionName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ActionName;
		}
		set
		{
			GetOrCreatePoco().ActionName = value;
		}
	}

	private ILongPressButtonActionMapping_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILongPressButtonActionMapping 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILongPressButtonActionMapping_SetValue());
	}

	public static ILongPressButtonActionMapping Create(Aki.TDConfigMgr.Action.Fb.ILongPressButtonActionMapping? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILongPressButtonActionMapping
		{
			FbInstance = instance
		};
	}

	public static ILongPressButtonActionMapping CreateFromSetValue(ILongPressButtonActionMapping_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILongPressButtonActionMapping
		{
			PocoInterface = value
		};
	}

	public ILongPressButtonActionMapping_SetValue ToSetValue()
	{
		return new ILongPressButtonActionMapping_SetValue
		{
			Id = Id,
			ActionName = ActionName
		};
	}
}
