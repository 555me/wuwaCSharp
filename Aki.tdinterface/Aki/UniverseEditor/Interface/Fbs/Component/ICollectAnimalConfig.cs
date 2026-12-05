using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICollectAnimalConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialAnimalType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialAnimalType.CollectAnimal;
			}
			return (ESpecialAnimalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PartsMapLength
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

	public static ICollectAnimalConfig GetRootAsICollectAnimalConfig(ByteBuffer _bb)
	{
		return GetRootAsICollectAnimalConfig(_bb, default);
	}

	public static ICollectAnimalConfig GetRootAsICollectAnimalConfig(ByteBuffer _bb, ICollectAnimalConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICollectAnimalConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICollectAnimalPartsConfig? PartsMap(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ICollectAnimalPartsConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ICollectAnimalConfig> CreateICollectAnimalConfig(FlatBufferBuilder builder, ESpecialAnimalType Type = ESpecialAnimalType.CollectAnimal, VectorOffset PartsMapOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPartsMap(builder, PartsMapOffset);
		AddType(builder, Type);
		return EndICollectAnimalConfig(builder);
	}

	public static void StartICollectAnimalConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialAnimalType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPartsMap(FlatBufferBuilder builder, VectorOffset partsMapOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, partsMapOffset.Value, 0);
	}

	public static VectorOffset CreatePartsMapVector(FlatBufferBuilder builder, Offset<ICollectAnimalPartsConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePartsMapVectorBlock(FlatBufferBuilder builder, Offset<ICollectAnimalPartsConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICollectAnimalPartsConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePartsMapVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICollectAnimalPartsConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICollectAnimalPartsConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePartsMapVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICollectAnimalPartsConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPartsMapVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICollectAnimalConfig> EndICollectAnimalConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICollectAnimalConfig>(builder.EndTable());
	}

	public ICollectAnimalConfigT UnPack()
	{
		ICollectAnimalConfigT collectAnimalConfigT = new ICollectAnimalConfigT();
		UnPackTo(collectAnimalConfigT);
		return collectAnimalConfigT;
	}

	public void UnPackTo(ICollectAnimalConfigT _o)
	{
		_o.Type = Type;
		_o.PartsMap = new List<ICollectAnimalPartsConfigT>();
		for (int i = 0; i < PartsMapLength; i++)
		{
			_o.PartsMap.Add(PartsMap(i).HasValue ? PartsMap(i).Value.UnPack() : null);
		}
	}

	public static Offset<ICollectAnimalConfig> Pack(FlatBufferBuilder builder, ICollectAnimalConfigT _o)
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
		VectorOffset partsMapOffset = default;
		if (_o.PartsMap != null)
		{
			Offset<ICollectAnimalPartsConfig>[] array = new Offset<ICollectAnimalPartsConfig>[_o.PartsMap.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICollectAnimalPartsConfig.Pack(builder, _o.PartsMap[i]);
			}
			partsMapOffset = CreatePartsMapVector(builder, array);
		}
		return CreateICollectAnimalConfig(builder, _o.Type, partsMapOffset);
	}
}
