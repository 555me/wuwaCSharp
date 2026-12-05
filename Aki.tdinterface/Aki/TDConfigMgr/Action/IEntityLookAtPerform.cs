using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEntityLookAtPerform
{
	protected Aki.TDConfigMgr.Action.Fb.IEntityLookAtPerform? FbInstance;

	protected IEntityLookAtPerform_SetValue? PocoInterface;

	private ILookAtPerformOverlapMontageConfig _OverlapMontageConfigCache;

	private bool _OverlapMontageConfigInited;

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

	public virtual int? FaceExpressionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FaceExpressionId;
			}
			return PocoInterface?.FaceExpressionId;
		}
		set
		{
			GetOrCreatePoco().FaceExpressionId = value;
		}
	}

	public virtual int? OverlapMontageId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OverlapMontageId;
			}
			return PocoInterface?.OverlapMontageId;
		}
		set
		{
			GetOrCreatePoco().OverlapMontageId = value;
		}
	}

	public virtual ILookAtPerformOverlapMontageConfig? OverlapMontageConfig
	{
		get
		{
			if (_OverlapMontageConfigInited)
			{
				return _OverlapMontageConfigCache;
			}
			_OverlapMontageConfigInited = true;
			if (FbInstance != null)
			{
				_OverlapMontageConfigCache = ILookAtPerformOverlapMontageConfig.Create(FbInstance.OverlapMontageConfig);
			}
			else
			{
				_OverlapMontageConfigCache = PocoInterface?.OverlapMontageConfig;
			}
			return _OverlapMontageConfigCache;
		}
		set
		{
			GetOrCreatePoco().OverlapMontageConfig = value;
			_OverlapMontageConfigInited = false;
		}
	}

	private IEntityLookAtPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityLookAtPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityLookAtPerform_SetValue());
	}

	public static IEntityLookAtPerform Create(Aki.TDConfigMgr.Action.Fb.IEntityLookAtPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityLookAtPerform
		{
			FbInstance = instance
		};
	}

	public static IEntityLookAtPerform CreateFromSetValue(IEntityLookAtPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityLookAtPerform
		{
			PocoInterface = value
		};
	}

	public IEntityLookAtPerform_SetValue ToSetValue()
	{
		return new IEntityLookAtPerform_SetValue
		{
			EntityId = EntityId,
			FaceExpressionId = FaceExpressionId,
			OverlapMontageId = OverlapMontageId,
			OverlapMontageConfig = OverlapMontageConfig
		};
	}
}
