using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPlayerAttribute : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetType.Player;
			}
			return (ETargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPlayerCheckType Option
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPlayerCheckType.AnyRole;
			}
			return (EPlayerCheckType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AttributeTypesTypeLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AttributeTypesLength
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IPlayerAttribute GetRootAsIPlayerAttribute(ByteBuffer _bb)
	{
		return GetRootAsIPlayerAttribute(_bb, default);
	}

	public static IPlayerAttribute GetRootAsIPlayerAttribute(ByteBuffer _bb, IPlayerAttribute obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerAttribute __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TPlayerAttribute AttributeTypesType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TPlayerAttribute.NONE;
		}
		return (TPlayerAttribute)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TPlayerAttribute> GetAttributeTypesTypeBytes()
	{
		return __p.__vector_as_span<TPlayerAttribute>(8, 1);
	}

	public TPlayerAttribute[] GetAttributeTypesTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TPlayerAttribute[] array = new TPlayerAttribute[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TPlayerAttribute)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? AttributeTypes<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IPlayerAttribute> CreateIPlayerAttribute(FlatBufferBuilder builder, ETargetType Type = ETargetType.Player, EPlayerCheckType Option = EPlayerCheckType.AnyRole, VectorOffset AttributeTypes_typeOffset = default(VectorOffset), VectorOffset AttributeTypesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddAttributeTypes(builder, AttributeTypesOffset);
		AddAttributeTypesType(builder, AttributeTypes_typeOffset);
		AddOption(builder, Option);
		AddType(builder, Type);
		return EndIPlayerAttribute(builder);
	}

	public static void StartIPlayerAttribute(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, EPlayerCheckType option)
	{
		builder.AddByte(1, (byte)option, (byte)0);
	}

	public static void AddAttributeTypesType(FlatBufferBuilder builder, VectorOffset attributeTypesTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, attributeTypesTypeOffset.Value, 0);
	}

	public static VectorOffset CreateAttributeTypesTypeVector(FlatBufferBuilder builder, TPlayerAttribute[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAttributeTypesTypeVectorBlock(FlatBufferBuilder builder, TPlayerAttribute[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TPlayerAttribute>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAttributeTypesTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TPlayerAttribute> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TPlayerAttribute>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAttributeTypesTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TPlayerAttribute>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAttributeTypesTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddAttributeTypes(FlatBufferBuilder builder, VectorOffset attributeTypesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, attributeTypesOffset.Value, 0);
	}

	public static VectorOffset CreateAttributeTypesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAttributeTypesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAttributeTypesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAttributeTypesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAttributeTypesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IPlayerAttribute> EndIPlayerAttribute(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayerAttribute>(builder.EndTable());
	}

	public IPlayerAttributeT UnPack()
	{
		IPlayerAttributeT playerAttributeT = new IPlayerAttributeT();
		UnPackTo(playerAttributeT);
		return playerAttributeT;
	}

	public void UnPackTo(IPlayerAttributeT _o)
	{
		_o.Type = Type;
		_o.Option = Option;
		_o.AttributeTypes = new List<TPlayerAttributeUnion>();
		for (int i = 0; i < AttributeTypesLength; i++)
		{
			TPlayerAttributeUnion tPlayerAttributeUnion = new TPlayerAttributeUnion();
			tPlayerAttributeUnion.Type = AttributeTypesType(i);
			switch (AttributeTypesType(i))
			{
			case TPlayerAttribute.IHealthAttribute:
				tPlayerAttributeUnion.Value = (this.AttributeTypes<IHealthAttribute>(i).HasValue ? this.AttributeTypes<IHealthAttribute>(i).Value.UnPack() : null);
				break;
			case TPlayerAttribute.IStabilityPointAttribute:
				tPlayerAttributeUnion.Value = (this.AttributeTypes<IStabilityPointAttribute>(i).HasValue ? this.AttributeTypes<IStabilityPointAttribute>(i).Value.UnPack() : null);
				break;
			}
			_o.AttributeTypes.Add(tPlayerAttributeUnion);
		}
	}

	public static Offset<IPlayerAttribute> Pack(FlatBufferBuilder builder, IPlayerAttributeT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset attributeTypes_typeOffset = default;
		if (_o.AttributeTypes != null)
		{
			TPlayerAttribute[] array = new TPlayerAttribute[_o.AttributeTypes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.AttributeTypes[i].Type;
			}
			attributeTypes_typeOffset = CreateAttributeTypesTypeVector(builder, array);
		}
		VectorOffset attributeTypesOffset = default;
		if (_o.AttributeTypes != null)
		{
			int[] array2 = new int[_o.AttributeTypes.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TPlayerAttributeUnion.Pack(builder, _o.AttributeTypes[j]);
			}
			attributeTypesOffset = CreateAttributeTypesVector(builder, array2);
		}
		return CreateIPlayerAttribute(builder, _o.Type, _o.Option, attributeTypes_typeOffset, attributeTypesOffset);
	}
}
