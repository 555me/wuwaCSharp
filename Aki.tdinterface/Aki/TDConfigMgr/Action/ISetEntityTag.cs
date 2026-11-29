using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetEntityTag
{
	protected Aki.TDConfigMgr.Action.Fb.ISetEntityTag? FbInstance;

	protected ISetEntityTag_SetValue? PocoInterface;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual string GameplayTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GameplayTag;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.GameplayTag;
		}
		set
		{
			GetOrCreatePoco().GameplayTag = value;
		}
	}

	public virtual ESetEntityTagType SetType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SetType;
			}
			if (PocoInterface == null)
			{
				return ESetEntityTagType.Add;
			}
			return PocoInterface.SetType;
		}
		set
		{
			GetOrCreatePoco().SetType = value;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			return PocoInterface?.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	public virtual bool? BeforeHide
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BeforeHide;
			}
			return PocoInterface?.BeforeHide;
		}
		set
		{
			GetOrCreatePoco().BeforeHide = value;
		}
	}

	private ISetEntityTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetEntityTag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetEntityTag_SetValue());
	}

	public static ISetEntityTag Create(Aki.TDConfigMgr.Action.Fb.ISetEntityTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetEntityTag
		{
			FbInstance = instance
		};
	}

	public static ISetEntityTag CreateFromSetValue(ISetEntityTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetEntityTag
		{
			PocoInterface = value
		};
	}

	public ISetEntityTag_SetValue ToSetValue()
	{
		return new ISetEntityTag_SetValue
		{
			EntityId = EntityId,
			GameplayTag = GameplayTag,
			SetType = SetType,
			DelayTime = DelayTime,
			BeforeHide = BeforeHide
		};
	}
}
