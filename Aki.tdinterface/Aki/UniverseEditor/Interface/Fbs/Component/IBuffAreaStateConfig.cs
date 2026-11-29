using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBuffAreaStateConfig : IFlatbufferObject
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

	public int BuffIdsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBuffAreaStateConfig GetRootAsIBuffAreaStateConfig(ByteBuffer _bb)
	{
		return GetRootAsIBuffAreaStateConfig(_bb, default);
	}

	public static IBuffAreaStateConfig GetRootAsIBuffAreaStateConfig(ByteBuffer _bb, IBuffAreaStateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBuffAreaStateConfig __assign(int _i, ByteBuffer _bb)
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

	public long BuffIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBuffIdsBytes()
	{
		return __p.__vector_as_span<long>(6, 8);
	}

	public long[] GetBuffIdsArray()
	{
		return __p.__vector_as_array<long>(6);
	}

	public static Offset<IBuffAreaStateConfig> CreateIBuffAreaStateConfig(FlatBufferBuilder builder, StringOffset StateOffset = default(StringOffset), VectorOffset BuffIdsOffset = default(VectorOffset), Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCondition(builder, ConditionOffset);
		AddBuffIds(builder, BuffIdsOffset);
		AddState(builder, StateOffset);
		return EndIBuffAreaStateConfig(builder);
	}

	public static void StartIBuffAreaStateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateOffset.Value, 0);
	}

	public static void AddBuffIds(FlatBufferBuilder builder, VectorOffset buffIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, buffIdsOffset.Value, 0);
	}

	public static VectorOffset CreateBuffIdsVector(FlatBufferBuilder builder, long[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddLong(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdsVectorBlock(FlatBufferBuilder builder, long[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<long> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Count, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<long>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBuffIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(8, numElems, 8);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, conditionOffset.Value, 0);
	}

	public static Offset<IBuffAreaStateConfig> EndIBuffAreaStateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBuffAreaStateConfig>(builder.EndTable());
	}

	public IBuffAreaStateConfigT UnPack()
	{
		IBuffAreaStateConfigT buffAreaStateConfigT = new IBuffAreaStateConfigT();
		UnPackTo(buffAreaStateConfigT);
		return buffAreaStateConfigT;
	}

	public void UnPackTo(IBuffAreaStateConfigT _o)
	{
		_o.State = State;
		_o.BuffIds = new List<long>();
		for (int i = 0; i < BuffIdsLength; i++)
		{
			_o.BuffIds.Add(BuffIds(i));
		}
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
	}

	public static Offset<IBuffAreaStateConfig> Pack(FlatBufferBuilder builder, IBuffAreaStateConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		VectorOffset buffIdsOffset = default;
		if (_o.BuffIds != null)
		{
			long[] data = _o.BuffIds.ToArray();
			buffIdsOffset = CreateBuffIdsVector(builder, data);
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		return CreateIBuffAreaStateConfig(builder, stateOffset, buffIdsOffset, conditionOffset);
	}
}
