using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Combat;

public struct IBuffsConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BuffsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBuffsConfig GetRootAsIBuffsConfig(ByteBuffer _bb)
	{
		return GetRootAsIBuffsConfig(_bb, default);
	}

	public static IBuffsConfig GetRootAsIBuffsConfig(ByteBuffer _bb, IBuffsConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBuffsConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IBuffConfig? Buffs(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IBuffConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IBuffsConfig> CreateIBuffsConfig(FlatBufferBuilder builder, VectorOffset BuffsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddBuffs(builder, BuffsOffset);
		return EndIBuffsConfig(builder);
	}

	public static void StartIBuffsConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddBuffs(FlatBufferBuilder builder, VectorOffset buffsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, buffsOffset.Value, 0);
	}

	public static VectorOffset CreateBuffsVector(FlatBufferBuilder builder, Offset<IBuffConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffsVectorBlock(FlatBufferBuilder builder, Offset<IBuffConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IBuffConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IBuffConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IBuffConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IBuffConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBuffsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IBuffsConfig> EndIBuffsConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBuffsConfig>(builder.EndTable());
	}

	public IBuffsConfigT UnPack()
	{
		IBuffsConfigT buffsConfigT = new IBuffsConfigT();
		UnPackTo(buffsConfigT);
		return buffsConfigT;
	}

	public void UnPackTo(IBuffsConfigT _o)
	{
		_o.Buffs = new List<IBuffConfigT>();
		for (int i = 0; i < BuffsLength; i++)
		{
			_o.Buffs.Add(Buffs(i).HasValue ? Buffs(i).Value.UnPack() : null);
		}
	}

	public static Offset<IBuffsConfig> Pack(FlatBufferBuilder builder, IBuffsConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset buffsOffset = default;
		if (_o.Buffs != null)
		{
			Offset<IBuffConfig>[] array = new Offset<IBuffConfig>[_o.Buffs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IBuffConfig.Pack(builder, _o.Buffs[i]);
			}
			buffsOffset = CreateBuffsVector(builder, array);
		}
		return CreateIBuffsConfig(builder, buffsOffset);
	}
}
