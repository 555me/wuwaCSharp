using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInstrumentQteConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public EInstrumentType InstrumentType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EInstrumentType.ChineseZither;
			}
			return (EInstrumentType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Description
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int QteSequenceLength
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

	public string PreludeAsset
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInstrumentQteConfig GetRootAsIInstrumentQteConfig(ByteBuffer _bb)
	{
		return GetRootAsIInstrumentQteConfig(_bb, default);
	}

	public static IInstrumentQteConfig GetRootAsIInstrumentQteConfig(ByteBuffer _bb, IInstrumentQteConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInstrumentQteConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public IInstrumentQteConfig_QteSequenceRow? QteSequence(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IInstrumentQteConfig_QteSequenceRow).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetPreludeAssetBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetPreludeAssetArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IInstrumentQteConfig> CreateIInstrumentQteConfig(FlatBufferBuilder builder, int Id = 0, EInstrumentType InstrumentType = EInstrumentType.ChineseZither, StringOffset DescriptionOffset = default(StringOffset), VectorOffset QteSequenceOffset = default(VectorOffset), StringOffset PreludeAssetOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddPreludeAsset(builder, PreludeAssetOffset);
		AddQteSequence(builder, QteSequenceOffset);
		AddDescription(builder, DescriptionOffset);
		AddId(builder, Id);
		AddInstrumentType(builder, InstrumentType);
		return EndIInstrumentQteConfig(builder);
	}

	public static void StartIInstrumentQteConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddInstrumentType(FlatBufferBuilder builder, EInstrumentType instrumentType)
	{
		builder.AddByte(1, (byte)instrumentType, (byte)0);
	}

	public static void AddDescription(FlatBufferBuilder builder, StringOffset descriptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, descriptionOffset.Value, 0);
	}

	public static void AddQteSequence(FlatBufferBuilder builder, VectorOffset qteSequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, qteSequenceOffset.Value, 0);
	}

	public static VectorOffset CreateQteSequenceVector(FlatBufferBuilder builder, Offset<IInstrumentQteConfig_QteSequenceRow>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateQteSequenceVectorBlock(FlatBufferBuilder builder, Offset<IInstrumentQteConfig_QteSequenceRow>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IInstrumentQteConfig_QteSequenceRow>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQteSequenceVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IInstrumentQteConfig_QteSequenceRow>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IInstrumentQteConfig_QteSequenceRow>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQteSequenceVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IInstrumentQteConfig_QteSequenceRow>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartQteSequenceVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPreludeAsset(FlatBufferBuilder builder, StringOffset preludeAssetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, preludeAssetOffset.Value, 0);
	}

	public static Offset<IInstrumentQteConfig> EndIInstrumentQteConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInstrumentQteConfig>(builder.EndTable());
	}

	public IInstrumentQteConfigT UnPack()
	{
		IInstrumentQteConfigT instrumentQteConfigT = new IInstrumentQteConfigT();
		UnPackTo(instrumentQteConfigT);
		return instrumentQteConfigT;
	}

	public void UnPackTo(IInstrumentQteConfigT _o)
	{
		_o.Id = Id;
		_o.InstrumentType = InstrumentType;
		_o.Description = Description;
		_o.QteSequence = new List<IInstrumentQteConfig_QteSequenceRowT>();
		for (int i = 0; i < QteSequenceLength; i++)
		{
			_o.QteSequence.Add(QteSequence(i).HasValue ? QteSequence(i).Value.UnPack() : null);
		}
		_o.PreludeAsset = PreludeAsset;
	}

	public static Offset<IInstrumentQteConfig> Pack(FlatBufferBuilder builder, IInstrumentQteConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset descriptionOffset = ((_o.Description == null) ? default(StringOffset) : builder.CreateString(_o.Description));
		VectorOffset qteSequenceOffset = default;
		if (_o.QteSequence != null)
		{
			Offset<IInstrumentQteConfig_QteSequenceRow>[] array = new Offset<IInstrumentQteConfig_QteSequenceRow>[_o.QteSequence.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IInstrumentQteConfig_QteSequenceRow.Pack(builder, _o.QteSequence[i]);
			}
			qteSequenceOffset = CreateQteSequenceVector(builder, array);
		}
		StringOffset preludeAssetOffset = ((_o.PreludeAsset == null) ? default(StringOffset) : builder.CreateString(_o.PreludeAsset));
		return CreateIInstrumentQteConfig(builder, _o.Id, _o.InstrumentType, descriptionOffset, qteSequenceOffset, preludeAssetOffset);
	}
}
