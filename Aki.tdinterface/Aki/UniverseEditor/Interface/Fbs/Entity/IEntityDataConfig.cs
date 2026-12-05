using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityDataConfig : IFlatbufferObject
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

	public static IEntityDataConfig GetRootAsIEntityDataConfig(ByteBuffer _bb)
	{
		return GetRootAsIEntityDataConfig(_bb, default);
	}

	public static IEntityDataConfig GetRootAsIEntityDataConfig(ByteBuffer _bb, IEntityDataConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityDataConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityTemplate? EntityDatas(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityTemplate).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityDataConfig> CreateIEntityDataConfig(FlatBufferBuilder builder, VectorOffset EntityDatasOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddEntityDatas(builder, EntityDatasOffset);
		return EndIEntityDataConfig(builder);
	}

	public static void StartIEntityDataConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddEntityDatas(FlatBufferBuilder builder, VectorOffset entityDatasOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entityDatasOffset.Value, 0);
	}

	public static VectorOffset CreateEntityDatasVector(FlatBufferBuilder builder, Offset<IEntityTemplate>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityDatasVectorBlock(FlatBufferBuilder builder, Offset<IEntityTemplate>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityTemplate>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityDatasVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityTemplate>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityTemplate>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityDatasVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityTemplate>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityDatasVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEntityDataConfig> EndIEntityDataConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityDataConfig>(builder.EndTable());
	}

	public IEntityDataConfigT UnPack()
	{
		IEntityDataConfigT entityDataConfigT = new IEntityDataConfigT();
		UnPackTo(entityDataConfigT);
		return entityDataConfigT;
	}

	public void UnPackTo(IEntityDataConfigT _o)
	{
		_o.EntityDatas = new List<IEntityTemplateT>();
		for (int i = 0; i < EntityDatasLength; i++)
		{
			_o.EntityDatas.Add(EntityDatas(i).HasValue ? EntityDatas(i).Value.UnPack() : null);
		}
	}

	public static Offset<IEntityDataConfig> Pack(FlatBufferBuilder builder, IEntityDataConfigT _o)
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
			Offset<IEntityTemplate>[] array = new Offset<IEntityTemplate>[_o.EntityDatas.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityTemplate.Pack(builder, _o.EntityDatas[i]);
			}
			entityDatasOffset = CreateEntityDatasVector(builder, array);
		}
		return CreateIEntityDataConfig(builder, entityDatasOffset);
	}
}
