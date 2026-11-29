using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollGrabStageAudioState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Group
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

	public static IDollGrabStageAudioState GetRootAsIDollGrabStageAudioState(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabStageAudioState(_bb, default);
	}

	public static IDollGrabStageAudioState GetRootAsIDollGrabStageAudioState(ByteBuffer _bb, IDollGrabStageAudioState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabStageAudioState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGroupBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetGroupArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IDollGrabStageAudioState> CreateIDollGrabStageAudioState(FlatBufferBuilder builder, StringOffset GroupOffset = default(StringOffset), StringOffset StateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddState(builder, StateOffset);
		AddGroup(builder, GroupOffset);
		return EndIDollGrabStageAudioState(builder);
	}

	public static void StartIDollGrabStageAudioState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddGroup(FlatBufferBuilder builder, StringOffset groupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, groupOffset.Value, 0);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateOffset.Value, 0);
	}

	public static Offset<IDollGrabStageAudioState> EndIDollGrabStageAudioState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollGrabStageAudioState>(builder.EndTable());
	}

	public IDollGrabStageAudioStateT UnPack()
	{
		IDollGrabStageAudioStateT dollGrabStageAudioStateT = new IDollGrabStageAudioStateT();
		UnPackTo(dollGrabStageAudioStateT);
		return dollGrabStageAudioStateT;
	}

	public void UnPackTo(IDollGrabStageAudioStateT _o)
	{
		_o.Group = Group;
		_o.State = State;
	}

	public static Offset<IDollGrabStageAudioState> Pack(FlatBufferBuilder builder, IDollGrabStageAudioStateT _o)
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
		StringOffset groupOffset = ((_o.Group == null) ? default(StringOffset) : builder.CreateString(_o.Group));
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateIDollGrabStageAudioState(builder, groupOffset, stateOffset);
	}
}
