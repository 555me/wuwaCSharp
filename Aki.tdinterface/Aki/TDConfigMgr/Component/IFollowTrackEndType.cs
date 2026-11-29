using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFollowTrackEndType
{
	protected Aki.TDConfigMgr.Component.Fb.IFollowTrackEndType? FbInstance;

	protected IFollowTrackEndType_SetValue? PocoInterface;

	public virtual EFollowTrackEndType Type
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

	private IFollowTrackEndType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFollowTrackEndType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFollowTrackEndType_SetValue());
	}

	public static IFollowTrackEndType Create(Aki.TDConfigMgr.Component.Fb.IFollowTrackEndType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFollowTrackEndType
		{
			FbInstance = instance
		};
	}

	public static IFollowTrackEndType CreateFromSetValue(IFollowTrackEndType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFollowTrackEndType
		{
			PocoInterface = value
		};
	}

	public IFollowTrackEndType_SetValue ToSetValue()
	{
		return new IFollowTrackEndType_SetValue
		{
			Type = Type
		};
	}
}
