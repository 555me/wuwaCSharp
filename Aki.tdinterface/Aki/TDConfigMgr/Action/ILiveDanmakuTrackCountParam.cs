using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveDanmakuTrackCountParam : ILiveParamConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveDanmakuTrackCountParam? FbInstance;

	protected new ILiveDanmakuTrackCountParam_SetValue? PocoInterface;

	public override ELiveParamType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveParamType.Heat;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TrackCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrackCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TrackCount;
		}
		set
		{
			GetOrCreatePoco().TrackCount = value;
		}
	}

	private ILiveDanmakuTrackCountParam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveDanmakuTrackCountParam 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveDanmakuTrackCountParam_SetValue());
	}

	public static ILiveDanmakuTrackCountParam Create(Aki.TDConfigMgr.Action.Fb.ILiveDanmakuTrackCountParam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveDanmakuTrackCountParam
		{
			FbInstance = instance
		};
	}

	public static ILiveDanmakuTrackCountParam CreateFromSetValue(ILiveDanmakuTrackCountParam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveDanmakuTrackCountParam
		{
			PocoInterface = value
		};
	}

	public new ILiveDanmakuTrackCountParam_SetValue ToSetValue()
	{
		return new ILiveDanmakuTrackCountParam_SetValue
		{
			Type = Type,
			TrackCount = TrackCount
		};
	}
}
