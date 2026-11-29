using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveStopInteractDanmakuConfig : ILiveDanmakuOperation
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveStopInteractDanmakuConfig? FbInstance;

	protected new ILiveStopInteractDanmakuConfig_SetValue? PocoInterface;

	public override ELiveDanmakuOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveDanmakuOperationType.Load;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ELiveDanmakuClearType ClearType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ClearType;
			}
			if (PocoInterface == null)
			{
				return ELiveDanmakuClearType.FinishCurrent;
			}
			return PocoInterface.ClearType;
		}
		set
		{
			GetOrCreatePoco().ClearType = value;
		}
	}

	private ILiveStopInteractDanmakuConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveStopInteractDanmakuConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveStopInteractDanmakuConfig_SetValue());
	}

	public static ILiveStopInteractDanmakuConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveStopInteractDanmakuConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveStopInteractDanmakuConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveStopInteractDanmakuConfig CreateFromSetValue(ILiveStopInteractDanmakuConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveStopInteractDanmakuConfig
		{
			PocoInterface = value
		};
	}

	public new ILiveStopInteractDanmakuConfig_SetValue ToSetValue()
	{
		return new ILiveStopInteractDanmakuConfig_SetValue
		{
			Type = Type,
			ClearType = ClearType
		};
	}
}
