using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMonsterMoveSplineConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IMonsterMoveSplineConfig? FbInstance;

	protected IMonsterMoveSplineConfig_SetValue? PocoInterface;

	public virtual int TargetEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetEntityId;
		}
		set
		{
			GetOrCreatePoco().TargetEntityId = value;
		}
	}

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual bool? IsStrict
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsStrict;
			}
			return PocoInterface?.IsStrict;
		}
		set
		{
			GetOrCreatePoco().IsStrict = value;
		}
	}

	private IMonsterMoveSplineConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterMoveSplineConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterMoveSplineConfig_SetValue());
	}

	public static IMonsterMoveSplineConfig Create(Aki.TDConfigMgr.Action.Fb.IMonsterMoveSplineConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterMoveSplineConfig
		{
			FbInstance = instance
		};
	}

	public static IMonsterMoveSplineConfig CreateFromSetValue(IMonsterMoveSplineConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterMoveSplineConfig
		{
			PocoInterface = value
		};
	}

	public IMonsterMoveSplineConfig_SetValue ToSetValue()
	{
		return new IMonsterMoveSplineConfig_SetValue
		{
			TargetEntityId = TargetEntityId,
			SplineEntityId = SplineEntityId,
			IsStrict = IsStrict
		};
	}
}
