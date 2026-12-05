using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveDanmakuPool
{
	protected Aki.TDConfigMgr.Action.Fb.ILiveDanmakuPool? FbInstance;

	protected ILiveDanmakuPool_SetValue? PocoInterface;

	public virtual int DanmakuPoolId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DanmakuPoolId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DanmakuPoolId;
		}
		set
		{
			GetOrCreatePoco().DanmakuPoolId = value;
		}
	}

	public virtual float Weight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Weight;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Weight;
		}
		set
		{
			GetOrCreatePoco().Weight = value;
		}
	}

	public virtual float DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	public virtual ELiveDanmakuLoopType LoopType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LoopType;
			}
			if (PocoInterface == null)
			{
				return ELiveDanmakuLoopType.OrderOnce;
			}
			return PocoInterface.LoopType;
		}
		set
		{
			GetOrCreatePoco().LoopType = value;
		}
	}

	private ILiveDanmakuPool_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveDanmakuPool 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveDanmakuPool_SetValue());
	}

	public static ILiveDanmakuPool Create(Aki.TDConfigMgr.Action.Fb.ILiveDanmakuPool? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveDanmakuPool
		{
			FbInstance = instance
		};
	}

	public static ILiveDanmakuPool CreateFromSetValue(ILiveDanmakuPool_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveDanmakuPool
		{
			PocoInterface = value
		};
	}

	public ILiveDanmakuPool_SetValue ToSetValue()
	{
		return new ILiveDanmakuPool_SetValue
		{
			DanmakuPoolId = DanmakuPoolId,
			Weight = Weight,
			DelayTime = DelayTime,
			LoopType = LoopType
		};
	}
}
