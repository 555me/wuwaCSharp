using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorInitialState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IActorInitialMontage? InitialMontage
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IActorInitialMontage).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IActorLookAtData_Union InitialLookAtType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return IActorLookAtData_Union.NONE;
			}
			return (IActorLookAtData_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IActorInitialEffect? InitialEffects
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IActorInitialEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int InitialFaceExpressionId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IActorInitialState GetRootAsIActorInitialState(ByteBuffer _bb)
	{
		return GetRootAsIActorInitialState(_bb, default);
	}

	public static IActorInitialState GetRootAsIActorInitialState(ByteBuffer _bb, IActorInitialState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorInitialState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InitialLookAt<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorLookAtData InitialLookAtAsIActorLookAtData()
	{
		return this.InitialLookAt<IActorLookAtData>().Value;
	}

	public IActorLookAtLockable InitialLookAtAsIActorLookAtLockable()
	{
		return this.InitialLookAt<IActorLookAtLockable>().Value;
	}

	public IActorLookAtTalkerData InitialLookAtAsIActorLookAtTalkerData()
	{
		return this.InitialLookAt<IActorLookAtTalkerData>().Value;
	}

	public IActorLookAtEmptyData InitialLookAtAsIActorLookAtEmptyData()
	{
		return this.InitialLookAt<IActorLookAtEmptyData>().Value;
	}

	public IActorLookAtEntityData InitialLookAtAsIActorLookAtEntityData()
	{
		return this.InitialLookAt<IActorLookAtEntityData>().Value;
	}

	public IActorLookAtPositionData InitialLookAtAsIActorLookAtPositionData()
	{
		return this.InitialLookAt<IActorLookAtPositionData>().Value;
	}

	public IActorLookAtPlayerData InitialLookAtAsIActorLookAtPlayerData()
	{
		return this.InitialLookAt<IActorLookAtPlayerData>().Value;
	}

	public IActorLookAtOtherActor InitialLookAtAsIActorLookAtOtherActor()
	{
		return this.InitialLookAt<IActorLookAtOtherActor>().Value;
	}

	public IActorLookAtUnLock InitialLookAtAsIActorLookAtUnLock()
	{
		return this.InitialLookAt<IActorLookAtUnLock>().Value;
	}
}
