using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class FollowTrackComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.FollowTrackComponent? FbInstance;

	protected new FollowTrackComponent_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual float Range
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Range;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Range;
		}
		set
		{
			GetOrCreatePoco().Range = value;
		}
	}

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual IFollowTrackEndType EndType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndType;
			}
			return PocoInterface?.EndType;
		}
		set
		{
			GetOrCreatePoco().EndType = value;
		}
	}

	private FollowTrackComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FollowTrackComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FollowTrackComponent_SetValue());
	}

	public static FollowTrackComponent Create(Aki.TDConfigMgr.Component.Fb.FollowTrackComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FollowTrackComponent
		{
			FbInstance = instance
		};
	}

	public static FollowTrackComponent CreateFromSetValue(FollowTrackComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FollowTrackComponent
		{
			PocoInterface = value
		};
	}

	public new FollowTrackComponent_SetValue ToSetValue()
	{
		return new FollowTrackComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Range = Range,
			SplineEntityId = SplineEntityId,
			EndType = EndType
		};
	}
}
