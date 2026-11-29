using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityPrefabConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PrefabsLength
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

	public static IEntityPrefabConfig GetRootAsIEntityPrefabConfig(ByteBuffer _bb)
	{
		return GetRootAsIEntityPrefabConfig(_bb, default);
	}

	public static IEntityPrefabConfig GetRootAsIEntityPrefabConfig(ByteBuffer _bb, IEntityPrefabConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityPrefabConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityPrefab? Prefabs(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityPrefab).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityPrefabConfig> CreateIEntityPrefabConfig(FlatBufferBuilder builder, VectorOffset PrefabsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddPrefabs(builder, PrefabsOffset);
		return EndIEntityPrefabConfig(builder);
	}

	public static void StartIEntityPrefabConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddPrefabs(FlatBufferBuilder builder, VectorOffset prefabsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, prefabsOffset.Value, 0);
	}

	public static VectorOffset CreatePrefabsVector(FlatBufferBuilder builder, Offset<IEntityPrefab>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePrefabsVectorBlock(FlatBufferBuilder builder, Offset<IEntityPrefab>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityPrefab>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePrefabsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityPrefab>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityPrefab>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePrefabsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityPrefab>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPrefabsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEntityPrefabConfig> EndIEntityPrefabConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityPrefabConfig>(builder.EndTable());
	}

	public IEntityPrefabConfigT UnPack()
	{
		IEntityPrefabConfigT entityPrefabConfigT = new IEntityPrefabConfigT();
		UnPackTo(entityPrefabConfigT);
		return entityPrefabConfigT;
	}

	public void UnPackTo(IEntityPrefabConfigT _o)
	{
		_o.Prefabs = new List<IEntityPrefabT>();
		for (int i = 0; i < PrefabsLength; i++)
		{
			_o.Prefabs.Add(Prefabs(i).HasValue ? Prefabs(i).Value.UnPack() : null);
		}
	}

	public static Offset<IEntityPrefabConfig> Pack(FlatBufferBuilder builder, IEntityPrefabConfigT _o)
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
		VectorOffset prefabsOffset = default;
		if (_o.Prefabs != null)
		{
			Offset<IEntityPrefab>[] array = new Offset<IEntityPrefab>[_o.Prefabs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityPrefab.Pack(builder, _o.Prefabs[i]);
			}
			prefabsOffset = CreatePrefabsVector(builder, array);
		}
		return CreateIEntityPrefabConfig(builder, prefabsOffset);
	}
}
