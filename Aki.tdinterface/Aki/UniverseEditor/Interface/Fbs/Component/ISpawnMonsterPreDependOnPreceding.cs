using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpawnMonsterPreDependOnPreceding : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpawnMonsterPreCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpawnMonsterPreCondition.DependOnPreceding;
			}
			return (ESpawnMonsterPreCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int IdsLength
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

	public static ISpawnMonsterPreDependOnPreceding GetRootAsISpawnMonsterPreDependOnPreceding(ByteBuffer _bb)
	{
		return GetRootAsISpawnMonsterPreDependOnPreceding(_bb, default);
	}

	public static ISpawnMonsterPreDependOnPreceding GetRootAsISpawnMonsterPreDependOnPreceding(ByteBuffer _bb, ISpawnMonsterPreDependOnPreceding obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnMonsterPreDependOnPreceding __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Ids(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<ISpawnMonsterPreDependOnPreceding> CreateISpawnMonsterPreDependOnPreceding(FlatBufferBuilder builder, ESpawnMonsterPreCondition Type = ESpawnMonsterPreCondition.DependOnPreceding, VectorOffset IdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIds(builder, IdsOffset);
		AddType(builder, Type);
		return EndISpawnMonsterPreDependOnPreceding(builder);
	}

	public static void StartISpawnMonsterPreDependOnPreceding(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESpawnMonsterPreCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIds(FlatBufferBuilder builder, VectorOffset idsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, idsOffset.Value, 0);
	}

	public static VectorOffset CreateIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISpawnMonsterPreDependOnPreceding> EndISpawnMonsterPreDependOnPreceding(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpawnMonsterPreDependOnPreceding>(builder.EndTable());
	}

	public ISpawnMonsterPreDependOnPrecedingT UnPack()
	{
		ISpawnMonsterPreDependOnPrecedingT spawnMonsterPreDependOnPrecedingT = new ISpawnMonsterPreDependOnPrecedingT();
		UnPackTo(spawnMonsterPreDependOnPrecedingT);
		return spawnMonsterPreDependOnPrecedingT;
	}

	public void UnPackTo(ISpawnMonsterPreDependOnPrecedingT _o)
	{
		_o.Type = Type;
		_o.Ids = new List<int>();
		for (int i = 0; i < IdsLength; i++)
		{
			_o.Ids.Add(Ids(i));
		}
	}

	public static Offset<ISpawnMonsterPreDependOnPreceding> Pack(FlatBufferBuilder builder, ISpawnMonsterPreDependOnPrecedingT _o)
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
		VectorOffset idsOffset = default;
		if (_o.Ids != null)
		{
			int[] data = _o.Ids.ToArray();
			idsOffset = CreateIdsVector(builder, data);
		}
		return CreateISpawnMonsterPreDependOnPreceding(builder, _o.Type, idsOffset);
	}
}
