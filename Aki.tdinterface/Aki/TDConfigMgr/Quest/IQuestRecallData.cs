using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestRecallData : IRecallData
{
	protected new Aki.TDConfigMgr.Quest.Fb.IQuestRecallData? FbInstance;

	protected new IQuestRecallData_SetValue? PocoInterface;

	private IQuestRecallConfig _RecallConfigCache;

	private bool _RecallConfigInited;

	public override ERecallDataType Type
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

	public override int Id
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

	public virtual IQuestRecallConfig RecallConfig
	{
		get
		{
			if (_RecallConfigInited)
			{
				return _RecallConfigCache;
			}
			_RecallConfigInited = true;
			if (FbInstance != null)
			{
				_RecallConfigCache = IQuestRecallConfig.Create(FbInstance.RecallConfig);
			}
			else
			{
				_RecallConfigCache = PocoInterface?.RecallConfig;
			}
			return _RecallConfigCache;
		}
		set
		{
			GetOrCreatePoco().RecallConfig = value;
			_RecallConfigInited = false;
		}
	}

	private IQuestRecallData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestRecallData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestRecallData_SetValue());
	}

	public static IQuestRecallData Create(Aki.TDConfigMgr.Quest.Fb.IQuestRecallData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestRecallData
		{
			FbInstance = instance
		};
	}

	public static IQuestRecallData CreateFromSetValue(IQuestRecallData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestRecallData
		{
			PocoInterface = value
		};
	}

	public new IQuestRecallData_SetValue ToSetValue()
	{
		return new IQuestRecallData_SetValue
		{
			Type = Type,
			Id = Id,
			RecallConfig = RecallConfig
		};
	}
}
