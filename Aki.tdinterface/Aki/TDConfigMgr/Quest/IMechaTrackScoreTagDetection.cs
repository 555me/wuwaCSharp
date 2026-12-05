using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IMechaTrackScoreTagDetection : IMechaTrackScoreDetectionType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IMechaTrackScoreTagDetection? FbInstance;

	protected new IMechaTrackScoreTagDetection_SetValue? PocoInterface;

	public override EMechaTrackScoreDetectionType Type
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

	private IMechaTrackScoreTagDetection_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechaTrackScoreTagDetection 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechaTrackScoreTagDetection_SetValue());
	}

	public static IMechaTrackScoreTagDetection Create(Aki.TDConfigMgr.Quest.Fb.IMechaTrackScoreTagDetection? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechaTrackScoreTagDetection
		{
			FbInstance = instance
		};
	}

	public static IMechaTrackScoreTagDetection CreateFromSetValue(IMechaTrackScoreTagDetection_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechaTrackScoreTagDetection
		{
			PocoInterface = value
		};
	}

	public new IMechaTrackScoreTagDetection_SetValue ToSetValue()
	{
		return new IMechaTrackScoreTagDetection_SetValue
		{
			Type = Type
		};
	}
}
