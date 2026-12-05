using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IMechaTrackScoreDetectionType
{
	protected Aki.TDConfigMgr.Quest.Fb.IMechaTrackScoreDetectionType? FbInstance;

	protected IMechaTrackScoreDetectionType_SetValue? PocoInterface;

	public virtual EMechaTrackScoreDetectionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMechaTrackScoreDetectionType.StuntAction;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMechaTrackScoreDetectionType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechaTrackScoreDetectionType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechaTrackScoreDetectionType_SetValue());
	}

	public static IMechaTrackScoreDetectionType Create(Aki.TDConfigMgr.Quest.Fb.IMechaTrackScoreDetectionType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechaTrackScoreDetectionType
		{
			FbInstance = instance
		};
	}

	public static IMechaTrackScoreDetectionType CreateFromSetValue(IMechaTrackScoreDetectionType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechaTrackScoreDetectionType
		{
			PocoInterface = value
		};
	}

	public IMechaTrackScoreDetectionType_SetValue ToSetValue()
	{
		return new IMechaTrackScoreDetectionType_SetValue
		{
			Type = Type
		};
	}
}
