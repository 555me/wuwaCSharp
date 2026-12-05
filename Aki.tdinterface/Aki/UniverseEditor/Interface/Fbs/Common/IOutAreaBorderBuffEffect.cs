using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IOutAreaBorderBuffEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOutAreaBorderEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOutAreaBorderEffectType.BuffId;
			}
			return (EOutAreaBorderEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BuffIdListLength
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

	public static IOutAreaBorderBuffEffect GetRootAsIOutAreaBorderBuffEffect(ByteBuffer _bb)
	{
		return GetRootAsIOutAreaBorderBuffEffect(_bb, default);
	}

	public static IOutAreaBorderBuffEffect GetRootAsIOutAreaBorderBuffEffect(ByteBuffer _bb, IOutAreaBorderBuffEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOutAreaBorderBuffEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BuffIdList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBuffIdListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetBuffIdListArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IOutAreaBorderBuffEffect> CreateIOutAreaBorderBuffEffect(FlatBufferBuilder builder, EOutAreaBorderEffectType Type = EOutAreaBorderEffectType.BuffId, VectorOffset BuffIdListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBuffIdList(builder, BuffIdListOffset);
		AddType(builder, Type);
		return EndIOutAreaBorderBuffEffect(builder);
	}

	public static void StartIOutAreaBorderBuffEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EOutAreaBorderEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBuffIdList(FlatBufferBuilder builder, VectorOffset buffIdListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, buffIdListOffset.Value, 0);
	}

	public static VectorOffset CreateBuffIdListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBuffIdListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IOutAreaBorderBuffEffect> EndIOutAreaBorderBuffEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOutAreaBorderBuffEffect>(builder.EndTable());
	}

	public IOutAreaBorderBuffEffectT UnPack()
	{
		IOutAreaBorderBuffEffectT outAreaBorderBuffEffectT = new IOutAreaBorderBuffEffectT();
		UnPackTo(outAreaBorderBuffEffectT);
		return outAreaBorderBuffEffectT;
	}

	public void UnPackTo(IOutAreaBorderBuffEffectT _o)
	{
		_o.Type = Type;
		_o.BuffIdList = new List<int>();
		for (int i = 0; i < BuffIdListLength; i++)
		{
			_o.BuffIdList.Add(BuffIdList(i));
		}
	}

	public static Offset<IOutAreaBorderBuffEffect> Pack(FlatBufferBuilder builder, IOutAreaBorderBuffEffectT _o)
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
		VectorOffset buffIdListOffset = default;
		if (_o.BuffIdList != null)
		{
			int[] data = _o.BuffIdList.ToArray();
			buffIdListOffset = CreateBuffIdListVector(builder, data);
		}
		return CreateIOutAreaBorderBuffEffect(builder, _o.Type, buffIdListOffset);
	}
}
