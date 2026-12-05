using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILookAtBubbleEntityConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ILookAtBubbleEntityConfig? FbInstance;

	protected ILookAtBubbleEntityConfig_SetValue? PocoInterface;

	private IEntityLookAtPerform _EntityLookAtPerformCache;

	private bool _EntityLookAtPerformInited;

	public virtual int BubbleEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BubbleEntity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BubbleEntity;
		}
		set
		{
			GetOrCreatePoco().BubbleEntity = value;
		}
	}

	public virtual List<int> RangeEntities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RangeEntities;
			}
			return PocoInterface?.RangeEntities;
		}
		set
		{
			GetOrCreatePoco().RangeEntities = value;
		}
	}

	public virtual IEntityLookAtPerform? EntityLookAtPerform
	{
		get
		{
			if (_EntityLookAtPerformInited)
			{
				return _EntityLookAtPerformCache;
			}
			_EntityLookAtPerformInited = true;
			if (FbInstance != null)
			{
				_EntityLookAtPerformCache = IEntityLookAtPerform.Create(FbInstance.EntityLookAtPerform);
			}
			else
			{
				_EntityLookAtPerformCache = PocoInterface?.EntityLookAtPerform;
			}
			return _EntityLookAtPerformCache;
		}
		set
		{
			GetOrCreatePoco().EntityLookAtPerform = value;
			_EntityLookAtPerformInited = false;
		}
	}

	private ILookAtBubbleEntityConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILookAtBubbleEntityConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILookAtBubbleEntityConfig_SetValue());
	}

	public static ILookAtBubbleEntityConfig Create(Aki.TDConfigMgr.Action.Fb.ILookAtBubbleEntityConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILookAtBubbleEntityConfig
		{
			FbInstance = instance
		};
	}

	public static ILookAtBubbleEntityConfig CreateFromSetValue(ILookAtBubbleEntityConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILookAtBubbleEntityConfig
		{
			PocoInterface = value
		};
	}

	public ILookAtBubbleEntityConfig_SetValue ToSetValue()
	{
		return new ILookAtBubbleEntityConfig_SetValue
		{
			BubbleEntity = BubbleEntity,
			RangeEntities = RangeEntities,
			EntityLookAtPerform = EntityLookAtPerform
		};
	}
}
