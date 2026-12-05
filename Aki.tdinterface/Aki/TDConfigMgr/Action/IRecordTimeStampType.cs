using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRecordTimeStampType : IDungeonEventType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRecordTimeStampType? FbInstance;

	protected new IRecordTimeStampType_SetValue? PocoInterface;

	public override EDungeonEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDungeonEventType.RecordTimeStamp;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ETimeStampType TimeStampType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimeStampType;
			}
			if (PocoInterface == null)
			{
				return ETimeStampType.DungeonBegin;
			}
			return PocoInterface.TimeStampType;
		}
		set
		{
			GetOrCreatePoco().TimeStampType = value;
		}
	}

	private IRecordTimeStampType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRecordTimeStampType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRecordTimeStampType_SetValue());
	}

	public static IRecordTimeStampType Create(Aki.TDConfigMgr.Action.Fb.IRecordTimeStampType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRecordTimeStampType
		{
			FbInstance = instance
		};
	}

	public static IRecordTimeStampType CreateFromSetValue(IRecordTimeStampType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRecordTimeStampType
		{
			PocoInterface = value
		};
	}

	public new IRecordTimeStampType_SetValue ToSetValue()
	{
		return new IRecordTimeStampType_SetValue
		{
			Type = Type,
			TimeStampType = TimeStampType
		};
	}
}
