using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorLookAt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActorIndex
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TActorLookAtData TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TActorLookAtData.NONE;
			}
			return (TActorLookAtData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float LookAtSpeedRate
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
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

	public static IActorLookAt GetRootAsIActorLookAt(ByteBuffer _bb)
	{
		return GetRootAsIActorLookAt(_bb, default);
	}

	public static IActorLookAt GetRootAsIActorLookAt(ByteBuffer _bb, IActorLookAt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorLookAt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorLookAtEmptyData TargetAsIActorLookAtEmptyData()
	{
		return this.Target<IActorLookAtEmptyData>().Value;
	}

	public IActorLookAtEntityData TargetAsIActorLookAtEntityData()
	{
		return this.Target<IActorLookAtEntityData>().Value;
	}

	public IActorLookAtOtherActor TargetAsIActorLookAtOtherActor()
	{
		return this.Target<IActorLookAtOtherActor>().Value;
	}

	public IActorLookAtPlayerData TargetAsIActorLookAtPlayerData()
	{
		return this.Target<IActorLookAtPlayerData>().Value;
	}

	public IActorLookAtPositionData TargetAsIActorLookAtPositionData()
	{
		return this.Target<IActorLookAtPositionData>().Value;
	}

	public IActorLookAtTalkerData TargetAsIActorLookAtTalkerData()
	{
		return this.Target<IActorLookAtTalkerData>().Value;
	}

	public IActorLookAtUnLock TargetAsIActorLookAtUnLock()
	{
		return this.Target<IActorLookAtUnLock>().Value;
	}
}
