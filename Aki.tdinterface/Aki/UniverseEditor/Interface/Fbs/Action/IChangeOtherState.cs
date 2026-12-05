using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeOtherState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public IPlayFlow? State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeOtherState GetRootAsIChangeOtherState(ByteBuffer _bb)
	{
		return GetRootAsIChangeOtherState(_bb, default);
	}

	public static IChangeOtherState GetRootAsIChangeOtherState(ByteBuffer _bb, IChangeOtherState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeOtherState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChangeOtherState> CreateIChangeOtherState(FlatBufferBuilder builder, int EntityId = 0, Offset<IPlayFlow> StateOffset = default(Offset<IPlayFlow>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddState(builder, StateOffset);
		AddEntityId(builder, EntityId);
		return EndIChangeOtherState(builder);
	}

	public static void StartIChangeOtherState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddState(FlatBufferBuilder builder, Offset<IPlayFlow> stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateOffset.Value, 0);
	}

	public static Offset<IChangeOtherState> EndIChangeOtherState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeOtherState>(builder.EndTable());
	}

	public IChangeOtherStateT UnPack()
	{
		IChangeOtherStateT changeOtherStateT = new IChangeOtherStateT();
		UnPackTo(changeOtherStateT);
		return changeOtherStateT;
	}

	public void UnPackTo(IChangeOtherStateT _o)
	{
		_o.EntityId = EntityId;
		_o.State = (State.HasValue ? State.Value.UnPack() : null);
	}

	public static Offset<IChangeOtherState> Pack(FlatBufferBuilder builder, IChangeOtherStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayFlow> stateOffset = ((_o.State == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.State));
		return CreateIChangeOtherState(builder, _o.EntityId, stateOffset);
	}
}
