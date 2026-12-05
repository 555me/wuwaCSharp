using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrackAreaText
{
	protected Aki.TDConfigMgr.Quest.Fb.ITrackAreaText? FbInstance;

	protected ITrackAreaText_SetValue? PocoInterface;

	public virtual bool Show
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Show;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Show;
		}
		set
		{
			GetOrCreatePoco().Show = value;
		}
	}

	public virtual string Tid
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Tid;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Tid;
		}
		set
		{
			GetOrCreatePoco().Tid = value;
		}
	}

	public virtual string? EdTid
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTid;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTid = value;
		}
	}

	private ITrackAreaText_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrackAreaText 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrackAreaText_SetValue());
	}

	public static ITrackAreaText Create(Aki.TDConfigMgr.Quest.Fb.ITrackAreaText? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrackAreaText
		{
			FbInstance = instance
		};
	}

	public static ITrackAreaText CreateFromSetValue(ITrackAreaText_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrackAreaText
		{
			PocoInterface = value
		};
	}

	public ITrackAreaText_SetValue ToSetValue()
	{
		return new ITrackAreaText_SetValue
		{
			Show = Show,
			Tid = Tid,
			EdTid = EdTid
		};
	}
}
