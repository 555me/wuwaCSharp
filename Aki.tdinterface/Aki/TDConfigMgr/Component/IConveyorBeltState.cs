using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IConveyorBeltState
{
	protected Aki.TDConfigMgr.Component.Fb.IConveyorBeltState? FbInstance;

	protected IConveyorBeltState_SetValue? PocoInterface;

	private IFixSpeed _MoveTypeCache;

	private bool _MoveTypeInited;

	public virtual string EntityState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EntityState;
		}
		set
		{
			GetOrCreatePoco().EntityState = value;
		}
	}

	public virtual IConveyorBeltField FieldType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FieldType;
			}
			return PocoInterface?.FieldType;
		}
		set
		{
			GetOrCreatePoco().FieldType = value;
		}
	}

	public virtual IFixSpeed MoveType
	{
		get
		{
			if (_MoveTypeInited)
			{
				return _MoveTypeCache;
			}
			_MoveTypeInited = true;
			if (FbInstance != null)
			{
				_MoveTypeCache = IFixSpeed.Create(FbInstance.MoveType);
			}
			else
			{
				_MoveTypeCache = PocoInterface?.MoveType;
			}
			return _MoveTypeCache;
		}
		set
		{
			GetOrCreatePoco().MoveType = value;
			_MoveTypeInited = false;
		}
	}

	private IConveyorBeltState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IConveyorBeltState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IConveyorBeltState_SetValue());
	}

	public static IConveyorBeltState Create(Aki.TDConfigMgr.Component.Fb.IConveyorBeltState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IConveyorBeltState
		{
			FbInstance = instance
		};
	}

	public static IConveyorBeltState CreateFromSetValue(IConveyorBeltState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IConveyorBeltState
		{
			PocoInterface = value
		};
	}

	public IConveyorBeltState_SetValue ToSetValue()
	{
		return new IConveyorBeltState_SetValue
		{
			EntityState = EntityState,
			FieldType = FieldType,
			MoveType = MoveType
		};
	}
}
