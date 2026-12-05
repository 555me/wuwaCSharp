using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHideSpecifyLevelPlayGroup : IFlatbufferObject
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

	public int LevelPlaysLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHideSpecifyLevelPlayGroup GetRootAsIHideSpecifyLevelPlayGroup(ByteBuffer _bb)
	{
		return GetRootAsIHideSpecifyLevelPlayGroup(_bb, default);
	}

	public static IHideSpecifyLevelPlayGroup GetRootAsIHideSpecifyLevelPlayGroup(ByteBuffer _bb, IHideSpecifyLevelPlayGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideSpecifyLevelPlayGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LevelPlays(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelPlaysBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetLevelPlaysArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IHideSpecifyLevelPlayGroup> CreateIHideSpecifyLevelPlayGroup(FlatBufferBuilder builder, EHideType Type = EHideType.WorldMonsterAndMonsterTreasure, VectorOffset LevelPlaysOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLevelPlays(builder, LevelPlaysOffset);
		AddType(builder, Type);
		return EndIHideSpecifyLevelPlayGroup(builder);
	}

	public static void StartIHideSpecifyLevelPlayGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EHideType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelPlays(FlatBufferBuilder builder, VectorOffset levelPlaysOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, levelPlaysOffset.Value, 0);
	}

	public static VectorOffset CreateLevelPlaysVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlaysVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlaysVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlaysVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelPlaysVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IHideSpecifyLevelPlayGroup> EndIHideSpecifyLevelPlayGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHideSpecifyLevelPlayGroup>(builder.EndTable());
	}

	public IHideSpecifyLevelPlayGroupT UnPack()
	{
		IHideSpecifyLevelPlayGroupT hideSpecifyLevelPlayGroupT = new IHideSpecifyLevelPlayGroupT();
		UnPackTo(hideSpecifyLevelPlayGroupT);
		return hideSpecifyLevelPlayGroupT;
	}

	public void UnPackTo(IHideSpecifyLevelPlayGroupT _o)
	{
		_o.Type = Type;
		_o.LevelPlays = new List<int>();
		for (int i = 0; i < LevelPlaysLength; i++)
		{
			_o.LevelPlays.Add(LevelPlays(i));
		}
	}

	public static Offset<IHideSpecifyLevelPlayGroup> Pack(FlatBufferBuilder builder, IHideSpecifyLevelPlayGroupT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset levelPlaysOffset = default;
		if (_o.LevelPlays != null)
		{
			int[] data = _o.LevelPlays.ToArray();
			levelPlaysOffset = CreateLevelPlaysVector(builder, data);
		}
		return CreateIHideSpecifyLevelPlayGroup(builder, _o.Type, levelPlaysOffset);
	}
}
