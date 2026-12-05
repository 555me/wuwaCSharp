using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeNpcPerformState : IFlatbufferObject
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

	public string State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeNpcPerformState GetRootAsIChangeNpcPerformState(ByteBuffer _bb)
	{
		return GetRootAsIChangeNpcPerformState(_bb, default);
	}

	public static IChangeNpcPerformState GetRootAsIChangeNpcPerformState(ByteBuffer _bb, IChangeNpcPerformState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeNpcPerformState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IChangeNpcPerformState> CreateIChangeNpcPerformState(FlatBufferBuilder builder, int EntityId = 0, StringOffset StateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddState(builder, StateOffset);
		AddEntityId(builder, EntityId);
		return EndIChangeNpcPerformState(builder);
	}

	public static void StartIChangeNpcPerformState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateOffset.Value, 0);
	}

	public static Offset<IChangeNpcPerformState> EndIChangeNpcPerformState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeNpcPerformState>(builder.EndTable());
	}

	public IChangeNpcPerformStateT UnPack()
	{
		IChangeNpcPerformStateT changeNpcPerformStateT = new IChangeNpcPerformStateT();
		UnPackTo(changeNpcPerformStateT);
		return changeNpcPerformStateT;
	}

	public void UnPackTo(IChangeNpcPerformStateT _o)
	{
		_o.EntityId = EntityId;
		_o.State = State;
	}

	public static Offset<IChangeNpcPerformState> Pack(FlatBufferBuilder builder, IChangeNpcPerformStateT _o)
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
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateIChangeNpcPerformState(builder, _o.EntityId, stateOffset);
	}
}
