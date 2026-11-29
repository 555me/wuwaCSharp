using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IMechaTrackScoreStuntAction : IMechaTrackScoreDetectionType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IMechaTrackScoreStuntAction? FbInstance;

	protected new IMechaTrackScoreStuntAction_SetValue? PocoInterface;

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

	private IMechaTrackScoreStuntAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechaTrackScoreStuntAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechaTrackScoreStuntAction_SetValue());
	}

	public static IMechaTrackScoreStuntAction Create(Aki.TDConfigMgr.Quest.Fb.IMechaTrackScoreStuntAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechaTrackScoreStuntAction
		{
			FbInstance = instance
		};
	}

	public static IMechaTrackScoreStuntAction CreateFromSetValue(IMechaTrackScoreStuntAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechaTrackScoreStuntAction
		{
			PocoInterface = value
		};
	}

	public new IMechaTrackScoreStuntAction_SetValue ToSetValue()
	{
		return new IMechaTrackScoreStuntAction_SetValue
		{
			Type = Type
		};
	}
}
