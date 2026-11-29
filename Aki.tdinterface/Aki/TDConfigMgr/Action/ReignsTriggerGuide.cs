using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ReignsTriggerGuide : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ReignsTriggerGuide? FbInstance;

	protected ReignsTriggerGuide_SetValue? PocoInterface;

	public virtual int GuideId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GuideId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.GuideId;
		}
		set
		{
			GetOrCreatePoco().GuideId = value;
		}
	}

	private ReignsTriggerGuide_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ReignsTriggerGuide 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ReignsTriggerGuide_SetValue());
	}

	public static ReignsTriggerGuide Create(Aki.TDConfigMgr.Action.Fb.ReignsTriggerGuide? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ReignsTriggerGuide
		{
			FbInstance = instance
		};
	}

	public static ReignsTriggerGuide CreateFromSetValue(ReignsTriggerGuide_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ReignsTriggerGuide
		{
			PocoInterface = value
		};
	}

	public ReignsTriggerGuide_SetValue ToSetValue()
	{
		return new ReignsTriggerGuide_SetValue
		{
			GuideId = GuideId
		};
	}
}
