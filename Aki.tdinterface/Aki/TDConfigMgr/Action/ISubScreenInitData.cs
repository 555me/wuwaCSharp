using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubScreenInitData
{
	protected Aki.TDConfigMgr.Action.Fb.ISubScreenInitData? FbInstance;

	protected ISubScreenInitData_SetValue? PocoInterface;

	public virtual ESubScreenInitDataType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESubScreenInitDataType.Preset;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string SubScreenKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SubScreenKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SubScreenKey;
		}
		set
		{
			GetOrCreatePoco().SubScreenKey = value;
		}
	}

	private ISubScreenInitData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubScreenInitData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubScreenInitData_SetValue());
	}

	public static ISubScreenInitData Create(Aki.TDConfigMgr.Action.Fb.ISubScreenInitData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubScreenInitData
		{
			FbInstance = instance
		};
	}

	public static ISubScreenInitData CreateFromSetValue(ISubScreenInitData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubScreenInitData
		{
			PocoInterface = value
		};
	}

	public ISubScreenInitData_SetValue ToSetValue()
	{
		return new ISubScreenInitData_SetValue
		{
			Type = Type,
			SubScreenKey = SubScreenKey
		};
	}
}
