using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICustomPrimitiveDataConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProceduralMaterialType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProceduralMaterialType.CustomPrimitiveData;
			}
			return (EProceduralMaterialType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PrimitiveConfigsLength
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

	public bool IsChildEffective
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ICustomPrimitiveDataConfig GetRootAsICustomPrimitiveDataConfig(ByteBuffer _bb)
	{
		return GetRootAsICustomPrimitiveDataConfig(_bb, default);
	}

	public static ICustomPrimitiveDataConfig GetRootAsICustomPrimitiveDataConfig(ByteBuffer _bb, ICustomPrimitiveDataConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomPrimitiveDataConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICustomPrimitiveMapping? PrimitiveConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ICustomPrimitiveMapping).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ICustomPrimitiveDataConfig> CreateICustomPrimitiveDataConfig(FlatBufferBuilder builder, EProceduralMaterialType Type = EProceduralMaterialType.CustomPrimitiveData, VectorOffset PrimitiveConfigsOffset = default(VectorOffset), bool IsChildEffective = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPrimitiveConfigs(builder, PrimitiveConfigsOffset);
		AddNullMask(builder, NullMask);
		AddIsChildEffective(builder, IsChildEffective);
		AddType(builder, Type);
		return EndICustomPrimitiveDataConfig(builder);
	}

	public static void StartICustomPrimitiveDataConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EProceduralMaterialType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPrimitiveConfigs(FlatBufferBuilder builder, VectorOffset primitiveConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, primitiveConfigsOffset.Value, 0);
	}

	public static VectorOffset CreatePrimitiveConfigsVector(FlatBufferBuilder builder, Offset<ICustomPrimitiveMapping>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePrimitiveConfigsVectorBlock(FlatBufferBuilder builder, Offset<ICustomPrimitiveMapping>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICustomPrimitiveMapping>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePrimitiveConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICustomPrimitiveMapping>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICustomPrimitiveMapping>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePrimitiveConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICustomPrimitiveMapping>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPrimitiveConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsChildEffective(FlatBufferBuilder builder, bool isChildEffective)
	{
		builder.AddBool(2, isChildEffective, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ICustomPrimitiveDataConfig> EndICustomPrimitiveDataConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomPrimitiveDataConfig>(builder.EndTable());
	}

	public ICustomPrimitiveDataConfigT UnPack()
	{
		ICustomPrimitiveDataConfigT customPrimitiveDataConfigT = new ICustomPrimitiveDataConfigT();
		UnPackTo(customPrimitiveDataConfigT);
		return customPrimitiveDataConfigT;
	}

	public void UnPackTo(ICustomPrimitiveDataConfigT _o)
	{
		_o.Type = Type;
		_o.PrimitiveConfigs = new List<ICustomPrimitiveMappingT>();
		for (int i = 0; i < PrimitiveConfigsLength; i++)
		{
			_o.PrimitiveConfigs.Add(PrimitiveConfigs(i).HasValue ? PrimitiveConfigs(i).Value.UnPack() : null);
		}
		_o.IsChildEffective = IsChildEffective;
		_o.NullMask = NullMask;
	}

	public static Offset<ICustomPrimitiveDataConfig> Pack(FlatBufferBuilder builder, ICustomPrimitiveDataConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset primitiveConfigsOffset = default;
		if (_o.PrimitiveConfigs != null)
		{
			Offset<ICustomPrimitiveMapping>[] array = new Offset<ICustomPrimitiveMapping>[_o.PrimitiveConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICustomPrimitiveMapping.Pack(builder, _o.PrimitiveConfigs[i]);
			}
			primitiveConfigsOffset = CreatePrimitiveConfigsVector(builder, array);
		}
		return CreateICustomPrimitiveDataConfig(builder, _o.Type, primitiveConfigsOffset, _o.IsChildEffective, _o.NullMask);
	}
}
