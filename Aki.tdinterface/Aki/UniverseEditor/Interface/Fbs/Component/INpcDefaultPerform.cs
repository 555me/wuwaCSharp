using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcDefaultPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BuffEffectIdsLength
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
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

	public static INpcDefaultPerform GetRootAsINpcDefaultPerform(ByteBuffer _bb)
	{
		return GetRootAsINpcDefaultPerform(_bb, default);
	}

	public static INpcDefaultPerform GetRootAsINpcDefaultPerform(ByteBuffer _bb, INpcDefaultPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcDefaultPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BuffEffectIds(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBuffEffectIdsBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetBuffEffectIdsArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public static Offset<INpcDefaultPerform> CreateINpcDefaultPerform(FlatBufferBuilder builder, VectorOffset BuffEffectIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBuffEffectIds(builder, BuffEffectIdsOffset);
		AddNullMask(builder, NullMask);
		return EndINpcDefaultPerform(builder);
	}

	public static void StartINpcDefaultPerform(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddBuffEffectIds(FlatBufferBuilder builder, VectorOffset buffEffectIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, buffEffectIdsOffset.Value, 0);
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
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<INpcDefaultPerform> EndINpcDefaultPerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcDefaultPerform>(builder.EndTable());
	}

	public INpcDefaultPerformT UnPack()
	{
		INpcDefaultPerformT npcDefaultPerformT = new INpcDefaultPerformT();
		UnPackTo(npcDefaultPerformT);
		return npcDefaultPerformT;
	}

	public void UnPackTo(INpcDefaultPerformT _o)
	{
		_o.BuffEffectIds = new List<int>();
		for (int i = 0; i < BuffEffectIdsLength; i++)
		{
			_o.BuffEffectIds.Add(BuffEffectIds(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<INpcDefaultPerform> Pack(FlatBufferBuilder builder, INpcDefaultPerformT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset buffEffectIdsOffset = default;
		if (_o.BuffEffectIds != null)
		{
			int[] data = _o.BuffEffectIds.ToArray();
			buffEffectIdsOffset = CreateBuffEffectIdsVector(builder, data);
		}
		return CreateINpcDefaultPerform(builder, buffEffectIdsOffset, _o.NullMask);
	}
}
