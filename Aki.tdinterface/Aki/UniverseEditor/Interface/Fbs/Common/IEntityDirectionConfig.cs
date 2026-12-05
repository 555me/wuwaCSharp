using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IEntityDirectionConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LevelId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EntityDirectionConfigLength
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

	public static IEntityDirectionConfig GetRootAsIEntityDirectionConfig(ByteBuffer _bb)
	{
		return GetRootAsIEntityDirectionConfig(_bb, default);
	}

	public static IEntityDirectionConfig GetRootAsIEntityDirectionConfig(ByteBuffer _bb, IEntityDirectionConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityDirectionConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityDirection? EntityDirectionConfig(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityDirection).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityDirectionConfig> CreateIEntityDirectionConfig(FlatBufferBuilder builder, int LevelId = 0, VectorOffset EntityDirectionConfigOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityDirectionConfig(builder, EntityDirectionConfigOffset);
		AddLevelId(builder, LevelId);
		return EndIEntityDirectionConfig(builder);
	}

	public static void StartIEntityDirectionConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(0, levelId, 0);
	}

	public static void AddEntityDirectionConfig(FlatBufferBuilder builder, VectorOffset entityDirectionConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entityDirectionConfigOffset.Value, 0);
	}

	public static VectorOffset CreateEntityDirectionConfigVector(FlatBufferBuilder builder, Offset<IEntityDirection>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityDirectionConfigVectorBlock(FlatBufferBuilder builder, Offset<IEntityDirection>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityDirection>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityDirectionConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityDirection>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityDirection>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityDirectionConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityDirection>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityDirectionConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEntityDirectionConfig> EndIEntityDirectionConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityDirectionConfig>(builder.EndTable());
	}

	public IEntityDirectionConfigT UnPack()
	{
		IEntityDirectionConfigT entityDirectionConfigT = new IEntityDirectionConfigT();
		UnPackTo(entityDirectionConfigT);
		return entityDirectionConfigT;
	}

	public void UnPackTo(IEntityDirectionConfigT _o)
	{
		_o.LevelId = LevelId;
		_o.EntityDirectionConfig = new List<IEntityDirectionT>();
		for (int i = 0; i < EntityDirectionConfigLength; i++)
		{
			_o.EntityDirectionConfig.Add(EntityDirectionConfig(i).HasValue ? EntityDirectionConfig(i).Value.UnPack() : null);
		}
	}

	public static Offset<IEntityDirectionConfig> Pack(FlatBufferBuilder builder, IEntityDirectionConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entityDirectionConfigOffset = default;
		if (_o.EntityDirectionConfig != null)
		{
			Offset<IEntityDirection>[] array = new Offset<IEntityDirection>[_o.EntityDirectionConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityDirection.Pack(builder, _o.EntityDirectionConfig[i]);
			}
			entityDirectionConfigOffset = CreateEntityDirectionConfigVector(builder, array);
		}
		return CreateIEntityDirectionConfig(builder, _o.LevelId, entityDirectionConfigOffset);
	}
}
