using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct TCsvGiantAnimData : IFlatbufferObject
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

	public IGiantAnimDataType_Union DataType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return IGiantAnimDataType_Union.NONE;
			}
			return (IGiantAnimDataType_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TCsvGiantAnimData GetRootAsTCsvGiantAnimData(ByteBuffer _bb)
	{
		return GetRootAsTCsvGiantAnimData(_bb, default);
	}

	public static TCsvGiantAnimData GetRootAsTCsvGiantAnimData(ByteBuffer _bb, TCsvGiantAnimData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvGiantAnimData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Data<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IGiantAnimDataType DataAsIGiantAnimDataType()
	{
		return this.Data<IGiantAnimDataType>().Value;
	}

	public IGiantIdleAnimData DataAsIGiantIdleAnimData()
	{
		return this.Data<IGiantIdleAnimData>().Value;
	}

	public IGiantSpecialAnimData DataAsIGiantSpecialAnimData()
	{
		return this.Data<IGiantSpecialAnimData>().Value;
	}

	public static Offset<TCsvGiantAnimData> CreateTCsvGiantAnimData(FlatBufferBuilder builder, int Id = 0, IGiantAnimDataType_Union Data_type = IGiantAnimDataType_Union.NONE, int DataOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddData(builder, DataOffset);
		AddId(builder, Id);
		AddDataType(builder, Data_type);
		return EndTCsvGiantAnimData(builder);
	}

	public static void StartTCsvGiantAnimData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddDataType(FlatBufferBuilder builder, IGiantAnimDataType_Union dataType)
	{
		builder.AddByte(1, (byte)dataType, (byte)0);
	}

	public static void AddData(FlatBufferBuilder builder, int dataOffset)
	{
		builder.AddOffset(2, dataOffset, 0);
	}

	public static Offset<TCsvGiantAnimData> EndTCsvGiantAnimData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<TCsvGiantAnimData>(builder.EndTable());
	}

	public TCsvGiantAnimDataT UnPack()
	{
		TCsvGiantAnimDataT tCsvGiantAnimDataT = new TCsvGiantAnimDataT();
		UnPackTo(tCsvGiantAnimDataT);
		return tCsvGiantAnimDataT;
	}

	public void UnPackTo(TCsvGiantAnimDataT _o)
	{
		_o.Id = Id;
		_o.Data = new IGiantAnimDataType_UnionUnion();
		_o.Data.Type = DataType;
		switch (DataType)
		{
		case IGiantAnimDataType_Union.IGiantAnimDataType:
			_o.Data.Value = (this.Data<IGiantAnimDataType>().HasValue ? this.Data<IGiantAnimDataType>().Value.UnPack() : null);
			break;
		case IGiantAnimDataType_Union.IGiantIdleAnimData:
			_o.Data.Value = (this.Data<IGiantIdleAnimData>().HasValue ? this.Data<IGiantIdleAnimData>().Value.UnPack() : null);
			break;
		case IGiantAnimDataType_Union.IGiantSpecialAnimData:
			_o.Data.Value = (this.Data<IGiantSpecialAnimData>().HasValue ? this.Data<IGiantSpecialAnimData>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<TCsvGiantAnimData> Pack(FlatBufferBuilder builder, TCsvGiantAnimDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		IGiantAnimDataType_Union data_type = ((_o.Data != null) ? _o.Data.Type : IGiantAnimDataType_Union.NONE);
		int dataOffset = ((_o.Data != null) ? IGiantAnimDataType_UnionUnion.Pack(builder, _o.Data) : 0);
		return CreateTCsvGiantAnimData(builder, _o.Id, data_type, dataOffset);
	}
}
