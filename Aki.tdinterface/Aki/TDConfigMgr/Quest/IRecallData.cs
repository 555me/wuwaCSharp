using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRecallData
{
	protected Aki.TDConfigMgr.Quest.Fb.IRecallData? FbInstance;

	protected IRecallData_SetValue? PocoInterface;

	public virtual ERecallDataType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERecallDataType.LevelPlay;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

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

	private IRecallData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRecallData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRecallData_SetValue());
	}

	public static IRecallData Create(Aki.TDConfigMgr.Quest.Fb.IRecallData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRecallData
		{
			FbInstance = instance
		};
	}

	public static IRecallData CreateFromSetValue(IRecallData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRecallData
		{
			PocoInterface = value
		};
	}

	public IRecallData_SetValue ToSetValue()
	{
		return new IRecallData_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
