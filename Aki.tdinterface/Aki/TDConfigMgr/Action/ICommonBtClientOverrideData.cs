using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonBtClientOverrideData
{
	protected Aki.TDConfigMgr.Action.Fb.ICommonBtClientOverrideData? FbInstance;

	protected ICommonBtClientOverrideData_SetValue? PocoInterface;

	public virtual int TaskId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TaskId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TaskId;
		}
		set
		{
			GetOrCreatePoco().TaskId = value;
		}
	}

	public virtual string Data
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Data;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Data;
		}
		set
		{
			GetOrCreatePoco().Data = value;
		}
	}

	private ICommonBtClientOverrideData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonBtClientOverrideData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonBtClientOverrideData_SetValue());
	}

	public static ICommonBtClientOverrideData Create(Aki.TDConfigMgr.Action.Fb.ICommonBtClientOverrideData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonBtClientOverrideData
		{
			FbInstance = instance
		};
	}

	public static ICommonBtClientOverrideData CreateFromSetValue(ICommonBtClientOverrideData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonBtClientOverrideData
		{
			PocoInterface = value
		};
	}

	public ICommonBtClientOverrideData_SetValue ToSetValue()
	{
		return new ICommonBtClientOverrideData_SetValue
		{
			TaskId = TaskId,
			Data = Data
		};
	}
}
