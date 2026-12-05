using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IQteHourglass : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int QteIdsLength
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

	public int QteConfigsLength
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

	public static IQteHourglass GetRootAsIQteHourglass(ByteBuffer _bb)
	{
		return GetRootAsIQteHourglass(_bb, default);
	}

	public static IQteHourglass GetRootAsIQteHourglass(ByteBuffer _bb, IQteHourglass obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQteHourglass __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int QteIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetQteIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetQteIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public IQteHourglassConfig? QteConfigs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IQteHourglassConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IQteHourglass> CreateIQteHourglass(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, VectorOffset QteIdsOffset = default(VectorOffset), VectorOffset QteConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddQteConfigs(builder, QteConfigsOffset);
		AddQteIds(builder, QteIdsOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIQteHourglass(builder);
	}

	public static void StartIQteHourglass(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddQteIds(FlatBufferBuilder builder, VectorOffset qteIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, qteIdsOffset.Value, 0);
	}

	public static VectorOffset CreateQteIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateQteIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQteIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQteIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartQteIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddQteConfigs(FlatBufferBuilder builder, VectorOffset qteConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, qteConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateQteConfigsVector(FlatBufferBuilder builder, Offset<IQteHourglassConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateQteConfigsVectorBlock(FlatBufferBuilder builder, Offset<IQteHourglassConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IQteHourglassConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQteConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IQteHourglassConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IQteHourglassConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQteConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IQteHourglassConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartQteConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IQteHourglass> EndIQteHourglass(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQteHourglass>(builder.EndTable());
	}

	public IQteHourglassT UnPack()
	{
		IQteHourglassT qteHourglassT = new IQteHourglassT();
		UnPackTo(qteHourglassT);
		return qteHourglassT;
	}

	public void UnPackTo(IQteHourglassT _o)
	{
		_o.Type = Type;
		_o.QteIds = new List<int>();
		for (int i = 0; i < QteIdsLength; i++)
		{
			_o.QteIds.Add(QteIds(i));
		}
		_o.QteConfigs = new List<IQteHourglassConfigT>();
		for (int j = 0; j < QteConfigsLength; j++)
		{
			_o.QteConfigs.Add(QteConfigs(j).HasValue ? QteConfigs(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IQteHourglass> Pack(FlatBufferBuilder builder, IQteHourglassT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset qteIdsOffset = default;
		if (_o.QteIds != null)
		{
			int[] data = _o.QteIds.ToArray();
			qteIdsOffset = CreateQteIdsVector(builder, data);
		}
		VectorOffset qteConfigsOffset = default;
		if (_o.QteConfigs != null)
		{
			Offset<IQteHourglassConfig>[] array = new Offset<IQteHourglassConfig>[_o.QteConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IQteHourglassConfig.Pack(builder, _o.QteConfigs[i]);
			}
			qteConfigsOffset = CreateQteConfigsVector(builder, array);
		}
		return CreateIQteHourglass(builder, _o.Type, qteIdsOffset, qteConfigsOffset, _o.NullMask);
	}
}
