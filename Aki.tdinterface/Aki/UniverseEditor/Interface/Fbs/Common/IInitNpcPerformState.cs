using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IInitNpcPerformState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Type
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

	public static IInitNpcPerformState GetRootAsIInitNpcPerformState(ByteBuffer _bb)
	{
		return GetRootAsIInitNpcPerformState(_bb, default);
	}

	public static IInitNpcPerformState GetRootAsIInitNpcPerformState(ByteBuffer _bb, IInitNpcPerformState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInitNpcPerformState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTypeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTypeArray()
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

	public static Offset<IInitNpcPerformState> CreateIInitNpcPerformState(FlatBufferBuilder builder, StringOffset TypeOffset = default(StringOffset), StringOffset StateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddState(builder, StateOffset);
		AddType(builder, TypeOffset);
		return EndIInitNpcPerformState(builder);
	}

	public static void StartIInitNpcPerformState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, StringOffset typeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, typeOffset.Value, 0);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateOffset.Value, 0);
	}

	public static Offset<IInitNpcPerformState> EndIInitNpcPerformState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInitNpcPerformState>(builder.EndTable());
	}

	public IInitNpcPerformStateT UnPack()
	{
		IInitNpcPerformStateT initNpcPerformStateT = new IInitNpcPerformStateT();
		UnPackTo(initNpcPerformStateT);
		return initNpcPerformStateT;
	}

	public void UnPackTo(IInitNpcPerformStateT _o)
	{
		_o.Type = Type;
		_o.State = State;
	}

	public static Offset<IInitNpcPerformState> Pack(FlatBufferBuilder builder, IInitNpcPerformStateT _o)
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
		StringOffset typeOffset = ((_o.Type == null) ? default(StringOffset) : builder.CreateString(_o.Type));
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateIInitNpcPerformState(builder, typeOffset, stateOffset);
	}
}
