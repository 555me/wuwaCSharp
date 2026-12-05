using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHideWorldEntityAndLevelPlay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHideType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHideType.WorldMonsterAndMonsterTreasure;
			}
			return (EHideType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ExcludeEntitiesLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IHideWorldEntityAndLevelPlay GetRootAsIHideWorldEntityAndLevelPlay(ByteBuffer _bb)
	{
		return GetRootAsIHideWorldEntityAndLevelPlay(_bb, default);
	}

	public static IHideWorldEntityAndLevelPlay GetRootAsIHideWorldEntityAndLevelPlay(ByteBuffer _bb, IHideWorldEntityAndLevelPlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideWorldEntityAndLevelPlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ExcludeEntities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExcludeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetExcludeEntitiesArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IHideWorldEntityAndLevelPlay> CreateIHideWorldEntityAndLevelPlay(FlatBufferBuilder builder, EHideType Type = EHideType.WorldMonsterAndMonsterTreasure, VectorOffset ExcludeEntitiesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddExcludeEntities(builder, ExcludeEntitiesOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIHideWorldEntityAndLevelPlay(builder);
	}

	public static void StartIHideWorldEntityAndLevelPlay(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EHideType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddExcludeEntities(FlatBufferBuilder builder, VectorOffset excludeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, excludeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateExcludeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExcludeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExcludeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IHideWorldEntityAndLevelPlay> EndIHideWorldEntityAndLevelPlay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHideWorldEntityAndLevelPlay>(builder.EndTable());
	}

	public IHideWorldEntityAndLevelPlayT UnPack()
	{
		IHideWorldEntityAndLevelPlayT hideWorldEntityAndLevelPlayT = new IHideWorldEntityAndLevelPlayT();
		UnPackTo(hideWorldEntityAndLevelPlayT);
		return hideWorldEntityAndLevelPlayT;
	}

	public void UnPackTo(IHideWorldEntityAndLevelPlayT _o)
	{
		_o.Type = Type;
		_o.ExcludeEntities = new List<int>();
		for (int i = 0; i < ExcludeEntitiesLength; i++)
		{
			_o.ExcludeEntities.Add(ExcludeEntities(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IHideWorldEntityAndLevelPlay> Pack(FlatBufferBuilder builder, IHideWorldEntityAndLevelPlayT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset excludeEntitiesOffset = default;
		if (_o.ExcludeEntities != null)
		{
			int[] data = _o.ExcludeEntities.ToArray();
			excludeEntitiesOffset = CreateExcludeEntitiesVector(builder, data);
		}
		return CreateIHideWorldEntityAndLevelPlay(builder, _o.Type, excludeEntitiesOffset, _o.NullMask);
	}
}
