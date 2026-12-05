using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetTimeLockState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELockState LockState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELockState.Lock;
			}
			return (ELockState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetTimeLockState GetRootAsISetTimeLockState(ByteBuffer _bb)
	{
		return GetRootAsISetTimeLockState(_bb, default);
	}

	public static ISetTimeLockState GetRootAsISetTimeLockState(ByteBuffer _bb, ISetTimeLockState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetTimeLockState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetTimeLockState> CreateISetTimeLockState(FlatBufferBuilder builder, ELockState LockState = ELockState.Lock)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddLockState(builder, LockState);
		return EndISetTimeLockState(builder);
	}

	public static void StartISetTimeLockState(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddLockState(FlatBufferBuilder builder, ELockState lockState)
	{
		builder.AddByte(0, (byte)lockState, (byte)0);
	}

	public static Offset<ISetTimeLockState> EndISetTimeLockState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetTimeLockState>(builder.EndTable());
	}

	public ISetTimeLockStateT UnPack()
	{
		ISetTimeLockStateT setTimeLockStateT = new ISetTimeLockStateT();
		UnPackTo(setTimeLockStateT);
		return setTimeLockStateT;
	}

	public void UnPackTo(ISetTimeLockStateT _o)
	{
		_o.LockState = LockState;
	}

	public static Offset<ISetTimeLockState> Pack(FlatBufferBuilder builder, ISetTimeLockStateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetTimeLockState(builder, _o.LockState);
	}
}
