using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISheriffChangeCriminalState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CriminalId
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

	public ESheriffCriminalState CriminalState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ESheriffCriminalState.None;
			}
			return (ESheriffCriminalState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISheriffChangeCriminalState GetRootAsISheriffChangeCriminalState(ByteBuffer _bb)
	{
		return GetRootAsISheriffChangeCriminalState(_bb, default);
	}

	public static ISheriffChangeCriminalState GetRootAsISheriffChangeCriminalState(ByteBuffer _bb, ISheriffChangeCriminalState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISheriffChangeCriminalState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISheriffChangeCriminalState> CreateISheriffChangeCriminalState(FlatBufferBuilder builder, int CriminalId = 0, ESheriffCriminalState CriminalState = ESheriffCriminalState.None)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCriminalId(builder, CriminalId);
		AddCriminalState(builder, CriminalState);
		return EndISheriffChangeCriminalState(builder);
	}

	public static void StartISheriffChangeCriminalState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCriminalId(FlatBufferBuilder builder, int criminalId)
	{
		builder.AddInt(0, criminalId, 0);
	}

	public static void AddCriminalState(FlatBufferBuilder builder, ESheriffCriminalState criminalState)
	{
		builder.AddByte(1, (byte)criminalState, (byte)0);
	}

	public static Offset<ISheriffChangeCriminalState> EndISheriffChangeCriminalState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISheriffChangeCriminalState>(builder.EndTable());
	}

	public ISheriffChangeCriminalStateT UnPack()
	{
		ISheriffChangeCriminalStateT sheriffChangeCriminalStateT = new ISheriffChangeCriminalStateT();
		UnPackTo(sheriffChangeCriminalStateT);
		return sheriffChangeCriminalStateT;
	}

	public void UnPackTo(ISheriffChangeCriminalStateT _o)
	{
		_o.CriminalId = CriminalId;
		_o.CriminalState = CriminalState;
	}

	public static Offset<ISheriffChangeCriminalState> Pack(FlatBufferBuilder builder, ISheriffChangeCriminalStateT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISheriffChangeCriminalState(builder, _o.CriminalId, _o.CriminalState);
	}
}
