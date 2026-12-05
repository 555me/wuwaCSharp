using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelTransitionLocation : IVisualNovelTransitionConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelTransitionLocation? FbInstance;

	protected new IVisualNovelTransitionLocation_SetValue? PocoInterface;

	public override EVisualNovelTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelTransitionType.Location;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int LocationId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LocationId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LocationId;
		}
		set
		{
			GetOrCreatePoco().LocationId = value;
		}
	}

	public virtual int? TransitionBackgroundId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionBackgroundId;
			}
			return PocoInterface?.TransitionBackgroundId;
		}
		set
		{
			GetOrCreatePoco().TransitionBackgroundId = value;
		}
	}

	private IVisualNovelTransitionLocation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelTransitionLocation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelTransitionLocation_SetValue());
	}

	public static IVisualNovelTransitionLocation Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelTransitionLocation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelTransitionLocation
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelTransitionLocation CreateFromSetValue(IVisualNovelTransitionLocation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelTransitionLocation
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelTransitionLocation_SetValue ToSetValue()
	{
		return new IVisualNovelTransitionLocation_SetValue
		{
			Type = Type,
			LocationId = LocationId,
			TransitionBackgroundId = TransitionBackgroundId
		};
	}
}
