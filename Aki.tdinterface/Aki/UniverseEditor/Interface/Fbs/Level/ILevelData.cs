using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Entity;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Level;

public struct ILevelData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityDatasLength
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

	public static ILevelData GetRootAsILevelData(ByteBuffer _bb)
	{
		return GetRootAsILevelData(_bb, default);
	}

	public static ILevelData GetRootAsILevelData(ByteBuffer _bb, ILevelData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityData? EntityDatas(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelData> CreateILevelData(FlatBufferBuilder builder, VectorOffset EntityDatasOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddEntityDatas(builder, EntityDatasOffset);
		return EndILevelData(builder);
	}

	public static void StartILevelData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddEntityDatas(FlatBufferBuilder builder, VectorOffset entityDatasOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entityDatasOffset.Value, 0);
	}

	public static VectorOffset CreateEntityDatasVector(FlatBufferBuilder builder, Offset<IEntityData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityDatasVectorBlock(FlatBufferBuilder builder, Offset<IEntityData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityDatasVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityDatasVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityDatasVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILevelData> EndILevelData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelData>(builder.EndTable());
	}

	public ILevelDataT UnPack()
	{
		ILevelDataT levelDataT = new ILevelDataT();
		UnPackTo(levelDataT);
		return levelDataT;
	}

	public void UnPackTo(ILevelDataT _o)
	{
		_o.EntityDatas = new List<IEntityDataT>();
		for (int i = 0; i < EntityDatasLength; i++)
		{
			_o.EntityDatas.Add(EntityDatas(i).HasValue ? EntityDatas(i).Value.UnPack() : null);
		}
	}

	public static Offset<ILevelData> Pack(FlatBufferBuilder builder, ILevelDataT _o)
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
		VectorOffset entityDatasOffset = default;
		if (_o.EntityDatas != null)
		{
			Offset<IEntityData>[] array = new Offset<IEntityData>[_o.EntityDatas.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityData.Pack(builder, _o.EntityDatas[i]);
			}
			entityDatasOffset = CreateEntityDatasVector(builder, array);
		}
		return CreateILevelData(builder, entityDatasOffset);
	}
}
