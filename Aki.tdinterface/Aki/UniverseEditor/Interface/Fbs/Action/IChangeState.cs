using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int StateId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeState GetRootAsIChangeState(ByteBuffer _bb)
	{
		return GetRootAsIChangeState(_bb, default);
	}

	public static IChangeState GetRootAsIChangeState(ByteBuffer _bb, IChangeState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChangeState> CreateIChangeState(FlatBufferBuilder builder, int StateId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddStateId(builder, StateId);
		return EndIChangeState(builder);
	}

	public static void StartIChangeState(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddStateId(FlatBufferBuilder builder, int stateId)
	{
		builder.AddInt(0, stateId, 0);
	}

	public static Offset<IChangeState> EndIChangeState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeState>(builder.EndTable());
	}

	public IChangeStateT UnPack()
	{
		IChangeStateT changeStateT = new IChangeStateT();
		UnPackTo(changeStateT);
		return changeStateT;
	}

	public void UnPackTo(IChangeStateT _o)
	{
		_o.StateId = StateId;
	}

	public static Offset<IChangeState> Pack(FlatBufferBuilder builder, IChangeStateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIChangeState(builder, _o.StateId);
	}
}
