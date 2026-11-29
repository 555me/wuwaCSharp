using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISyncVarToActorState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string VarName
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

	public string StateKey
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

	public static ISyncVarToActorState GetRootAsISyncVarToActorState(ByteBuffer _bb)
	{
		return GetRootAsISyncVarToActorState(_bb, default);
	}

	public static ISyncVarToActorState GetRootAsISyncVarToActorState(ByteBuffer _bb, ISyncVarToActorState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISyncVarToActorState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetVarNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetVarNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetStateKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStateKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISyncVarToActorState> CreateISyncVarToActorState(FlatBufferBuilder builder, StringOffset VarNameOffset = default(StringOffset), StringOffset StateKeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStateKey(builder, StateKeyOffset);
		AddVarName(builder, VarNameOffset);
		return EndISyncVarToActorState(builder);
	}

	public static void StartISyncVarToActorState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddVarName(FlatBufferBuilder builder, StringOffset varNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, varNameOffset.Value, 0);
	}

	public static void AddStateKey(FlatBufferBuilder builder, StringOffset stateKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateKeyOffset.Value, 0);
	}

	public static Offset<ISyncVarToActorState> EndISyncVarToActorState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISyncVarToActorState>(builder.EndTable());
	}

	public ISyncVarToActorStateT UnPack()
	{
		ISyncVarToActorStateT syncVarToActorStateT = new ISyncVarToActorStateT();
		UnPackTo(syncVarToActorStateT);
		return syncVarToActorStateT;
	}

	public void UnPackTo(ISyncVarToActorStateT _o)
	{
		_o.VarName = VarName;
		_o.StateKey = StateKey;
	}

	public static Offset<ISyncVarToActorState> Pack(FlatBufferBuilder builder, ISyncVarToActorStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset varNameOffset = ((_o.VarName == null) ? default(StringOffset) : builder.CreateString(_o.VarName));
		StringOffset stateKeyOffset = ((_o.StateKey == null) ? default(StringOffset) : builder.CreateString(_o.StateKey));
		return CreateISyncVarToActorState(builder, varNameOffset, stateKeyOffset);
	}
}
