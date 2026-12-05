using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetAreaState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int AreaId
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

	public int State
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetAreaState GetRootAsISetAreaState(ByteBuffer _bb)
	{
		return GetRootAsISetAreaState(_bb, default);
	}

	public static ISetAreaState GetRootAsISetAreaState(ByteBuffer _bb, ISetAreaState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetAreaState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetAreaState> CreateISetAreaState(FlatBufferBuilder builder, int AreaId = 0, int State = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddState(builder, State);
		AddAreaId(builder, AreaId);
		return EndISetAreaState(builder);
	}

	public static void StartISetAreaState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddAreaId(FlatBufferBuilder builder, int areaId)
	{
		builder.AddInt(0, areaId, 0);
	}

	public static void AddState(FlatBufferBuilder builder, int state)
	{
		builder.AddInt(1, state, 0);
	}

	public static Offset<ISetAreaState> EndISetAreaState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetAreaState>(builder.EndTable());
	}

	public ISetAreaStateT UnPack()
	{
		ISetAreaStateT setAreaStateT = new ISetAreaStateT();
		UnPackTo(setAreaStateT);
		return setAreaStateT;
	}

	public void UnPackTo(ISetAreaStateT _o)
	{
		_o.AreaId = AreaId;
		_o.State = State;
	}

	public static Offset<ISetAreaState> Pack(FlatBufferBuilder builder, ISetAreaStateT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetAreaState(builder, _o.AreaId, _o.State);
	}
}
