using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcMoveState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPatrolMoveState MoveState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPatrolMoveState.None;
			}
			return (EPatrolMoveState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECharPositionStateType CharPositionState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECharPositionStateType.Ground;
			}
			return (ECharPositionStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MoveSpeed
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool UseAbpMappingSpeed
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcMoveState GetRootAsIPasserbyNpcMoveState(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcMoveState(_bb, default);
	}

	public static IPasserbyNpcMoveState GetRootAsIPasserbyNpcMoveState(ByteBuffer _bb, IPasserbyNpcMoveState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcMoveState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcMoveState> CreateIPasserbyNpcMoveState(FlatBufferBuilder builder, EPatrolMoveState MoveState = EPatrolMoveState.None, ECharPositionStateType CharPositionState = ECharPositionStateType.Ground, int MoveSpeed = 0, bool UseAbpMappingSpeed = false, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMoveSpeed(builder, MoveSpeed);
		AddNullMask(builder, NullMask);
		AddUseAbpMappingSpeed(builder, UseAbpMappingSpeed);
		AddCharPositionState(builder, CharPositionState);
		AddMoveState(builder, MoveState);
		return EndIPasserbyNpcMoveState(builder);
	}

	public static void StartIPasserbyNpcMoveState(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddMoveState(FlatBufferBuilder builder, EPatrolMoveState moveState)
	{
		builder.AddByte(0, (byte)moveState, (byte)0);
	}

	public static void AddCharPositionState(FlatBufferBuilder builder, ECharPositionStateType charPositionState)
	{
		builder.AddByte(1, (byte)charPositionState, (byte)0);
	}

	public static void AddMoveSpeed(FlatBufferBuilder builder, int moveSpeed)
	{
		builder.AddInt(2, moveSpeed, 0);
	}

	public static void AddUseAbpMappingSpeed(FlatBufferBuilder builder, bool useAbpMappingSpeed)
	{
		builder.AddBool(3, useAbpMappingSpeed, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPasserbyNpcMoveState> EndIPasserbyNpcMoveState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcMoveState>(builder.EndTable());
	}

	public IPasserbyNpcMoveStateT UnPack()
	{
		IPasserbyNpcMoveStateT passerbyNpcMoveStateT = new IPasserbyNpcMoveStateT();
		UnPackTo(passerbyNpcMoveStateT);
		return passerbyNpcMoveStateT;
	}

	public void UnPackTo(IPasserbyNpcMoveStateT _o)
	{
		_o.MoveState = MoveState;
		_o.CharPositionState = CharPositionState;
		_o.MoveSpeed = MoveSpeed;
		_o.UseAbpMappingSpeed = UseAbpMappingSpeed;
		_o.NullMask = NullMask;
	}

	public static Offset<IPasserbyNpcMoveState> Pack(FlatBufferBuilder builder, IPasserbyNpcMoveStateT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPasserbyNpcMoveState(builder, _o.MoveState, _o.CharPositionState, _o.MoveSpeed, _o.UseAbpMappingSpeed, _o.NullMask);
	}
}
