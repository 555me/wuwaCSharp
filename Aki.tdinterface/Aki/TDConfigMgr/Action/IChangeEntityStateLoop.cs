using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IChangeEntityStateLoop : ChangeEntityState
{
	protected new Aki.TDConfigMgr.Action.Fb.IChangeEntityStateLoop? FbInstance;

	protected new IChangeEntityStateLoop_SetValue? PocoInterface;

	public override EChangeEntityState Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EChangeEntityState.Directly;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override int EntityId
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

	public virtual ELoopStateType Circulation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Circulation;
			}
			if (PocoInterface == null)
			{
				return ELoopStateType.Prev;
			}
			return PocoInterface.Circulation;
		}
		set
		{
			GetOrCreatePoco().Circulation = value;
		}
	}

	private IChangeEntityStateLoop_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChangeEntityStateLoop 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChangeEntityStateLoop_SetValue());
	}

	public static IChangeEntityStateLoop Create(Aki.TDConfigMgr.Action.Fb.IChangeEntityStateLoop? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChangeEntityStateLoop
		{
			FbInstance = instance
		};
	}

	public static IChangeEntityStateLoop CreateFromSetValue(IChangeEntityStateLoop_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChangeEntityStateLoop
		{
			PocoInterface = value
		};
	}

	public new IChangeEntityStateLoop_SetValue ToSetValue()
	{
		return new IChangeEntityStateLoop_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			Circulation = Circulation
		};
	}
}
