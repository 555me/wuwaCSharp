using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ILevelPlayRecallData : IRecallData
{
	protected new Aki.TDConfigMgr.Quest.Fb.ILevelPlayRecallData? FbInstance;

	protected new ILevelPlayRecallData_SetValue? PocoInterface;

	private ILevelPlayRecallConfig _RecallConfigCache;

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

	public virtual ILevelPlayRecallConfig RecallConfig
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
				_RecallConfigCache = ILevelPlayRecallConfig.Create(FbInstance.RecallConfig);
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

	private ILevelPlayRecallData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelPlayRecallData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelPlayRecallData_SetValue());
	}

	public static ILevelPlayRecallData Create(Aki.TDConfigMgr.Quest.Fb.ILevelPlayRecallData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelPlayRecallData
		{
			FbInstance = instance
		};
	}

	public static ILevelPlayRecallData CreateFromSetValue(ILevelPlayRecallData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelPlayRecallData
		{
			PocoInterface = value
		};
	}

	public new ILevelPlayRecallData_SetValue ToSetValue()
	{
		return new ILevelPlayRecallData_SetValue
		{
			Type = Type,
			Id = Id,
			RecallConfig = RecallConfig
		};
	}
}
