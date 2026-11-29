using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ILevelPlayTrackRadius
{
	protected Aki.TDConfigMgr.Quest.Fb.ILevelPlayTrackRadius? FbInstance;

	protected ILevelPlayTrackRadius_SetValue? PocoInterface;

	public virtual int TrackRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrackRadius;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TrackRadius;
		}
		set
		{
			GetOrCreatePoco().TrackRadius = value;
		}
	}

	private ILevelPlayTrackRadius_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelPlayTrackRadius 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelPlayTrackRadius_SetValue());
	}

	public static ILevelPlayTrackRadius Create(Aki.TDConfigMgr.Quest.Fb.ILevelPlayTrackRadius? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelPlayTrackRadius
		{
			FbInstance = instance
		};
	}

	public static ILevelPlayTrackRadius CreateFromSetValue(ILevelPlayTrackRadius_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelPlayTrackRadius
		{
			PocoInterface = value
		};
	}

	public ILevelPlayTrackRadius_SetValue ToSetValue()
	{
		return new ILevelPlayTrackRadius_SetValue
		{
			TrackRadius = TrackRadius
		};
	}
}
