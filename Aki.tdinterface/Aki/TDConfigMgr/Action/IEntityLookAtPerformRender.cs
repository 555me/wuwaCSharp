using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEntityLookAtPerformRender
{
	protected Aki.TDConfigMgr.Action.Fb.IEntityLookAtPerformRender? FbInstance;

	protected IEntityLookAtPerformRender_SetValue? PocoInterface;

	private IMontageId _OverlapMontageIdCache;

	private bool _OverlapMontageIdInited;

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

	public virtual IMontageId? OverlapMontageId
	{
		get
		{
			if (_OverlapMontageIdInited)
			{
				return _OverlapMontageIdCache;
			}
			_OverlapMontageIdInited = true;
			if (FbInstance != null)
			{
				_OverlapMontageIdCache = IMontageId.Create(FbInstance.OverlapMontageId);
			}
			else
			{
				_OverlapMontageIdCache = PocoInterface?.OverlapMontageId;
			}
			return _OverlapMontageIdCache;
		}
		set
		{
			GetOrCreatePoco().OverlapMontageId = value;
			_OverlapMontageIdInited = false;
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

	private IEntityLookAtPerformRender_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityLookAtPerformRender 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityLookAtPerformRender_SetValue());
	}

	public static IEntityLookAtPerformRender Create(Aki.TDConfigMgr.Action.Fb.IEntityLookAtPerformRender? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityLookAtPerformRender
		{
			FbInstance = instance
		};
	}

	public static IEntityLookAtPerformRender CreateFromSetValue(IEntityLookAtPerformRender_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityLookAtPerformRender
		{
			PocoInterface = value
		};
	}

	public IEntityLookAtPerformRender_SetValue ToSetValue()
	{
		return new IEntityLookAtPerformRender_SetValue
		{
			EntityId = EntityId,
			FaceExpressionId = FaceExpressionId,
			OverlapMontageId = OverlapMontageId,
			OverlapMontageConfig = OverlapMontageConfig
		};
	}
}
