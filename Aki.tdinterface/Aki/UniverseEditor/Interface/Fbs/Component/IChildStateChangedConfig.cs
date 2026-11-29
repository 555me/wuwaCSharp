using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IChildStateChangedConfig : IFlatbufferObject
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

	public IDelayChangeState? DelayChangeState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDelayChangeState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChildStateChangedConfig GetRootAsIChildStateChangedConfig(ByteBuffer _bb)
	{
		return GetRootAsIChildStateChangedConfig(_bb, default);
	}

	public static IChildStateChangedConfig GetRootAsIChildStateChangedConfig(ByteBuffer _bb, IChildStateChangedConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChildStateChangedConfig __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IChildStateChangedConfig> CreateIChildStateChangedConfig(FlatBufferBuilder builder, StringOffset StateOffset = default(StringOffset), Offset<IDelayChangeState> DelayChangeStateOffset = default(Offset<IDelayChangeState>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDelayChangeState(builder, DelayChangeStateOffset);
		AddState(builder, StateOffset);
		return EndIChildStateChangedConfig(builder);
	}

	public static void StartIChildStateChangedConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateOffset.Value, 0);
	}

	public static void AddDelayChangeState(FlatBufferBuilder builder, Offset<IDelayChangeState> delayChangeStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, delayChangeStateOffset.Value, 0);
	}

	public static Offset<IChildStateChangedConfig> EndIChildStateChangedConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChildStateChangedConfig>(builder.EndTable());
	}

	public IChildStateChangedConfigT UnPack()
	{
		IChildStateChangedConfigT childStateChangedConfigT = new IChildStateChangedConfigT();
		UnPackTo(childStateChangedConfigT);
		return childStateChangedConfigT;
	}

	public void UnPackTo(IChildStateChangedConfigT _o)
	{
		_o.State = State;
		_o.DelayChangeState = (DelayChangeState.HasValue ? DelayChangeState.Value.UnPack() : null);
	}

	public static Offset<IChildStateChangedConfig> Pack(FlatBufferBuilder builder, IChildStateChangedConfigT _o)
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		Offset<IDelayChangeState> delayChangeStateOffset = ((_o.DelayChangeState == null) ? default(Offset<IDelayChangeState>) : IDelayChangeState.Pack(builder, _o.DelayChangeState));
		return CreateIChildStateChangedConfig(builder, stateOffset, delayChangeStateOffset);
	}
}
