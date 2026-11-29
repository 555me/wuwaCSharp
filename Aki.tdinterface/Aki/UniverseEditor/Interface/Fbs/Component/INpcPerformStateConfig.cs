using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcPerformStateConfig : IFlatbufferObject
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

	public string MaterialDa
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

	public int BuffEffectIdsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcPerformStateConfig GetRootAsINpcPerformStateConfig(ByteBuffer _bb)
	{
		return GetRootAsINpcPerformStateConfig(_bb, default);
	}

	public static INpcPerformStateConfig GetRootAsINpcPerformStateConfig(ByteBuffer _bb, INpcPerformStateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcPerformStateConfig __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetMaterialDaBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMaterialDaArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public int BuffEffectIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBuffEffectIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetBuffEffectIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<INpcPerformStateConfig> CreateINpcPerformStateConfig(FlatBufferBuilder builder, StringOffset StateOffset = default(StringOffset), StringOffset MaterialDaOffset = default(StringOffset), VectorOffset BuffEffectIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddBuffEffectIds(builder, BuffEffectIdsOffset);
		AddMaterialDa(builder, MaterialDaOffset);
		AddState(builder, StateOffset);
		AddNullMask(builder, NullMask);
		return EndINpcPerformStateConfig(builder);
	}

	public static void StartINpcPerformStateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateOffset.Value, 0);
	}

	public static void AddMaterialDa(FlatBufferBuilder builder, StringOffset materialDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, materialDaOffset.Value, 0);
	}

	public static void AddBuffEffectIds(FlatBufferBuilder builder, VectorOffset buffEffectIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, buffEffectIdsOffset.Value, 0);
	}

	public static VectorOffset CreateBuffEffectIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffEffectIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffEffectIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffEffectIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBuffEffectIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<INpcPerformStateConfig> EndINpcPerformStateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcPerformStateConfig>(builder.EndTable());
	}

	public INpcPerformStateConfigT UnPack()
	{
		INpcPerformStateConfigT npcPerformStateConfigT = new INpcPerformStateConfigT();
		UnPackTo(npcPerformStateConfigT);
		return npcPerformStateConfigT;
	}

	public void UnPackTo(INpcPerformStateConfigT _o)
	{
		_o.State = State;
		_o.MaterialDa = MaterialDa;
		_o.BuffEffectIds = new List<int>();
		for (int i = 0; i < BuffEffectIdsLength; i++)
		{
			_o.BuffEffectIds.Add(BuffEffectIds(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<INpcPerformStateConfig> Pack(FlatBufferBuilder builder, INpcPerformStateConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		StringOffset materialDaOffset = ((_o.MaterialDa == null) ? default(StringOffset) : builder.CreateString(_o.MaterialDa));
		VectorOffset buffEffectIdsOffset = default;
		if (_o.BuffEffectIds != null)
		{
			int[] data = _o.BuffEffectIds.ToArray();
			buffEffectIdsOffset = CreateBuffEffectIdsVector(builder, data);
		}
		return CreateINpcPerformStateConfig(builder, stateOffset, materialDaOffset, buffEffectIdsOffset, _o.NullMask);
	}
}
