using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityMatchDynamic : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityMatchType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityMatchType.Player;
			}
			return (EEntityMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MatchEntityLength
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

	public static IEntityMatchDynamic GetRootAsIEntityMatchDynamic(ByteBuffer _bb)
	{
		return GetRootAsIEntityMatchDynamic(_bb, default);
	}

	public static IEntityMatchDynamic GetRootAsIEntityMatchDynamic(ByteBuffer _bb, IEntityMatchDynamic obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityMatchDynamic __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDynamicEntityMatch? MatchEntity(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IDynamicEntityMatch).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityMatchDynamic> CreateIEntityMatchDynamic(FlatBufferBuilder builder, EEntityMatchType Type = EEntityMatchType.Player, VectorOffset MatchEntityOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMatchEntity(builder, MatchEntityOffset);
		AddType(builder, Type);
		return EndIEntityMatchDynamic(builder);
	}

	public static void StartIEntityMatchDynamic(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEntityMatchType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMatchEntity(FlatBufferBuilder builder, VectorOffset matchEntityOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, matchEntityOffset.Value, 0);
	}

	public static VectorOffset CreateMatchEntityVector(FlatBufferBuilder builder, Offset<IDynamicEntityMatch>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchEntityVectorBlock(FlatBufferBuilder builder, Offset<IDynamicEntityMatch>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDynamicEntityMatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchEntityVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDynamicEntityMatch>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDynamicEntityMatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchEntityVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDynamicEntityMatch>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchEntityVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEntityMatchDynamic> EndIEntityMatchDynamic(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityMatchDynamic>(builder.EndTable());
	}

	public IEntityMatchDynamicT UnPack()
	{
		IEntityMatchDynamicT entityMatchDynamicT = new IEntityMatchDynamicT();
		UnPackTo(entityMatchDynamicT);
		return entityMatchDynamicT;
	}

	public void UnPackTo(IEntityMatchDynamicT _o)
	{
		_o.Type = Type;
		_o.MatchEntity = new List<IDynamicEntityMatchT>();
		for (int i = 0; i < MatchEntityLength; i++)
		{
			_o.MatchEntity.Add(MatchEntity(i).HasValue ? MatchEntity(i).Value.UnPack() : null);
		}
	}

	public static Offset<IEntityMatchDynamic> Pack(FlatBufferBuilder builder, IEntityMatchDynamicT _o)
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
		VectorOffset matchEntityOffset = default;
		if (_o.MatchEntity != null)
		{
			Offset<IDynamicEntityMatch>[] array = new Offset<IDynamicEntityMatch>[_o.MatchEntity.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDynamicEntityMatch.Pack(builder, _o.MatchEntity[i]);
			}
			matchEntityOffset = CreateMatchEntityVector(builder, array);
		}
		return CreateIEntityMatchDynamic(builder, _o.Type, matchEntityOffset);
	}
}
