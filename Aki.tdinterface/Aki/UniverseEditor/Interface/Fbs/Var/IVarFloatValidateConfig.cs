using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IVarFloatValidateConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVar Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVar.Boolean;
			}
			return (EVar)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ValidListLength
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

	public float MinValue
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxValue
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IVarFloatValidateConfig GetRootAsIVarFloatValidateConfig(ByteBuffer _bb)
	{
		return GetRootAsIVarFloatValidateConfig(_bb, default);
	}

	public static IVarFloatValidateConfig GetRootAsIVarFloatValidateConfig(ByteBuffer _bb, IVarFloatValidateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVarFloatValidateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float ValidList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetValidListBytes()
	{
		return __p.__vector_as_span<float>(6, 4);
	}

	public float[] GetValidListArray()
	{
		return __p.__vector_as_array<float>(6);
	}

	public static Offset<IVarFloatValidateConfig> CreateIVarFloatValidateConfig(FlatBufferBuilder builder, EVar Type = EVar.Boolean, VectorOffset ValidListOffset = default(VectorOffset), float MinValue = 0f, float MaxValue = 0f, byte NullMask = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMaxValue(builder, MaxValue);
		AddMinValue(builder, MinValue);
		AddValidList(builder, ValidListOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIVarFloatValidateConfig(builder);
	}

	public static void StartIVarFloatValidateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EVar type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddValidList(FlatBufferBuilder builder, VectorOffset validListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, validListOffset.Value, 0);
	}

	public static VectorOffset CreateValidListVector(FlatBufferBuilder builder, float[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddFloat(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateValidListVectorBlock(FlatBufferBuilder builder, float[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<float>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValidListVectorBlock(FlatBufferBuilder builder, ArraySegment<float> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<float>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValidListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<float>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartValidListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddMinValue(FlatBufferBuilder builder, float minValue)
	{
		builder.AddFloat(2, minValue, 0.0);
	}

	public static void AddMaxValue(FlatBufferBuilder builder, float maxValue)
	{
		builder.AddFloat(3, maxValue, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IVarFloatValidateConfig> EndIVarFloatValidateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVarFloatValidateConfig>(builder.EndTable());
	}

	public IVarFloatValidateConfigT UnPack()
	{
		IVarFloatValidateConfigT varFloatValidateConfigT = new IVarFloatValidateConfigT();
		UnPackTo(varFloatValidateConfigT);
		return varFloatValidateConfigT;
	}

	public void UnPackTo(IVarFloatValidateConfigT _o)
	{
		_o.Type = Type;
		_o.ValidList = new List<float>();
		for (int i = 0; i < ValidListLength; i++)
		{
			_o.ValidList.Add(ValidList(i));
		}
		_o.MinValue = MinValue;
		_o.MaxValue = MaxValue;
		_o.NullMask = NullMask;
	}

	public static Offset<IVarFloatValidateConfig> Pack(FlatBufferBuilder builder, IVarFloatValidateConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset validListOffset = default;
		if (_o.ValidList != null)
		{
			float[] data = _o.ValidList.ToArray();
			validListOffset = CreateValidListVector(builder, data);
		}
		return CreateIVarFloatValidateConfig(builder, _o.Type, validListOffset, _o.MinValue, _o.MaxValue, _o.NullMask);
	}
}
