using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class LiveSetDanmaku : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.LiveSetDanmaku? FbInstance;

	protected LiveSetDanmaku_SetValue? PocoInterface;

	public virtual ILiveDanmakuOperation Operation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Operation;
			}
			return PocoInterface?.Operation;
		}
		set
		{
			GetOrCreatePoco().Operation = value;
		}
	}

	private LiveSetDanmaku_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("LiveSetDanmaku 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new LiveSetDanmaku_SetValue());
	}

	public static LiveSetDanmaku Create(Aki.TDConfigMgr.Action.Fb.LiveSetDanmaku? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new LiveSetDanmaku
		{
			FbInstance = instance
		};
	}

	public static LiveSetDanmaku CreateFromSetValue(LiveSetDanmaku_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new LiveSetDanmaku
		{
			PocoInterface = value
		};
	}

	public LiveSetDanmaku_SetValue ToSetValue()
	{
		return new LiveSetDanmaku_SetValue
		{
			Operation = Operation
		};
	}
}
