using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFollowTrackToStart : IFollowTrackEndType
{
	protected new Aki.TDConfigMgr.Component.Fb.IFollowTrackToStart? FbInstance;

	protected new IFollowTrackToStart_SetValue? PocoInterface;

	public override EFollowTrackEndType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFollowTrackEndType.ToStart;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFollowTrackToStart_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFollowTrackToStart 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFollowTrackToStart_SetValue());
	}

	public static IFollowTrackToStart Create(Aki.TDConfigMgr.Component.Fb.IFollowTrackToStart? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFollowTrackToStart
		{
			FbInstance = instance
		};
	}

	public static IFollowTrackToStart CreateFromSetValue(IFollowTrackToStart_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFollowTrackToStart
		{
			PocoInterface = value
		};
	}

	public new IFollowTrackToStart_SetValue ToSetValue()
	{
		return new IFollowTrackToStart_SetValue
		{
			Type = Type
		};
	}
}
