using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDarkTideSetMapMarkState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MapMarkId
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

	public EDarkTideMapMarkStateType StateType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDarkTideMapMarkStateType.Hide;
			}
			return (EDarkTideMapMarkStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideSetMapMarkState GetRootAsIDarkTideSetMapMarkState(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideSetMapMarkState(_bb, default);
	}

	public static IDarkTideSetMapMarkState GetRootAsIDarkTideSetMapMarkState(ByteBuffer _bb, IDarkTideSetMapMarkState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideSetMapMarkState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideSetMapMarkState> CreateIDarkTideSetMapMarkState(FlatBufferBuilder builder, int MapMarkId = 0, EDarkTideMapMarkStateType StateType = EDarkTideMapMarkStateType.Hide)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMapMarkId(builder, MapMarkId);
		AddStateType(builder, StateType);
		return EndIDarkTideSetMapMarkState(builder);
	}

	public static void StartIDarkTideSetMapMarkState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMapMarkId(FlatBufferBuilder builder, int mapMarkId)
	{
		builder.AddInt(0, mapMarkId, 0);
	}

	public static void AddStateType(FlatBufferBuilder builder, EDarkTideMapMarkStateType stateType)
	{
		builder.AddByte(1, (byte)stateType, (byte)0);
	}

	public static Offset<IDarkTideSetMapMarkState> EndIDarkTideSetMapMarkState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideSetMapMarkState>(builder.EndTable());
	}

	public IDarkTideSetMapMarkStateT UnPack()
	{
		IDarkTideSetMapMarkStateT darkTideSetMapMarkStateT = new IDarkTideSetMapMarkStateT();
		UnPackTo(darkTideSetMapMarkStateT);
		return darkTideSetMapMarkStateT;
	}

	public void UnPackTo(IDarkTideSetMapMarkStateT _o)
	{
		_o.MapMarkId = MapMarkId;
		_o.StateType = StateType;
	}

	public static Offset<IDarkTideSetMapMarkState> Pack(FlatBufferBuilder builder, IDarkTideSetMapMarkStateT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideSetMapMarkState(builder, _o.MapMarkId, _o.StateType);
	}
}
