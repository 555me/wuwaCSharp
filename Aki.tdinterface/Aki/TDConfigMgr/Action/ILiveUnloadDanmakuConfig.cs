using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveUnloadDanmakuConfig : ILiveDanmakuOperation
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveUnloadDanmakuConfig? FbInstance;

	protected new ILiveUnloadDanmakuConfig_SetValue? PocoInterface;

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

	private ILiveUnloadDanmakuConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveUnloadDanmakuConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveUnloadDanmakuConfig_SetValue());
	}

	public static ILiveUnloadDanmakuConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveUnloadDanmakuConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveUnloadDanmakuConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveUnloadDanmakuConfig CreateFromSetValue(ILiveUnloadDanmakuConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveUnloadDanmakuConfig
		{
			PocoInterface = value
		};
	}

	public new ILiveUnloadDanmakuConfig_SetValue ToSetValue()
	{
		return new ILiveUnloadDanmakuConfig_SetValue
		{
			Type = Type,
			ClearType = ClearType
		};
	}
}
