using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IFishFollowState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFishState Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFishState.Idle;
			}
			return (EFishState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int FishCount
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TTargetType TargetType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TTargetType.NONE;
			}
			return (TTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool FollowOffsetInTargetSpace
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float MaxSpeed
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float StopDistance
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float FollowDistanceGraceTime
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float NiagaraFollowStrength
	{
		get
		{
			int num = __p.__offset(22);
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
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFishFollowState GetRootAsIFishFollowState(ByteBuffer _bb)
	{
		return GetRootAsIFishFollowState(_bb, default);
	}

	public static IFishFollowState GetRootAsIFishFollowState(ByteBuffer _bb, IFishFollowState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFishFollowState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITargetLevelEntity TargetAsITargetLevelEntity()
	{
		return this.Target<ITargetLevelEntity>().Value;
	}

	public ITargetPlay TargetAsITargetPlay()
	{
		return this.Target<ITargetPlay>().Value;
	}
}
