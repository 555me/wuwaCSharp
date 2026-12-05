using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeActorState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string State
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IChangeActorState GetRootAsIChangeActorState(ByteBuffer _bb)
	{
		return GetRootAsIChangeActorState(_bb, default);
	}

	public static IChangeActorState GetRootAsIChangeActorState(ByteBuffer _bb, IChangeActorState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeActorState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IChangeActorState> CreateIChangeActorState(FlatBufferBuilder builder, StringOffset StateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddState(builder, StateOffset);
		return EndIChangeActorState(builder);
	}

	public static void StartIChangeActorState(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateOffset.Value, 0);
	}

	public static Offset<IChangeActorState> EndIChangeActorState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeActorState>(builder.EndTable());
	}

	public IChangeActorStateT UnPack()
	{
		IChangeActorStateT changeActorStateT = new IChangeActorStateT();
		UnPackTo(changeActorStateT);
		return changeActorStateT;
	}

	public void UnPackTo(IChangeActorStateT _o)
	{
		_o.State = State;
	}

	public static Offset<IChangeActorState> Pack(FlatBufferBuilder builder, IChangeActorStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateIChangeActorState(builder, stateOffset);
	}
}
