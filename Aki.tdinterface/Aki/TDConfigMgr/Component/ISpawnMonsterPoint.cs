using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISpawnMonsterPoint : IPointChooseType
{
	protected new Aki.TDConfigMgr.Component.Fb.ISpawnMonsterPoint? FbInstance;

	protected new ISpawnMonsterPoint_SetValue? PocoInterface;

	private ISearchSpawnMonsterPoint _RangeConstraintCache;

	private bool _RangeConstraintInited;

	public override EPointChooseType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPointChooseType.SpawnMonsterPoint;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ISearchSpawnMonsterPoint RangeConstraint
	{
		get
		{
			if (_RangeConstraintInited)
			{
				return _RangeConstraintCache;
			}
			_RangeConstraintInited = true;
			if (FbInstance != null)
			{
				_RangeConstraintCache = ISearchSpawnMonsterPoint.Create(FbInstance.RangeConstraint);
			}
			else
			{
				_RangeConstraintCache = PocoInterface?.RangeConstraint;
			}
			return _RangeConstraintCache;
		}
		set
		{
			GetOrCreatePoco().RangeConstraint = value;
			_RangeConstraintInited = false;
		}
	}

	private ISpawnMonsterPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpawnMonsterPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpawnMonsterPoint_SetValue());
	}

	public static ISpawnMonsterPoint Create(Aki.TDConfigMgr.Component.Fb.ISpawnMonsterPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpawnMonsterPoint
		{
			FbInstance = instance
		};
	}

	public static ISpawnMonsterPoint CreateFromSetValue(ISpawnMonsterPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpawnMonsterPoint
		{
			PocoInterface = value
		};
	}

	public new ISpawnMonsterPoint_SetValue ToSetValue()
	{
		return new ISpawnMonsterPoint_SetValue
		{
			Type = Type,
			RangeConstraint = RangeConstraint
		};
	}
}
