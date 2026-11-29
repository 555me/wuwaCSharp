using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct TCsvTeleportTransitionData : IFlatbufferObject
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

	public ITeleportTransitionType_Union DataType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ITeleportTransitionType_Union.NONE;
			}
			return (ITeleportTransitionType_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TCsvTeleportTransitionData GetRootAsTCsvTeleportTransitionData(ByteBuffer _bb)
	{
		return GetRootAsTCsvTeleportTransitionData(_bb, default);
	}

	public static TCsvTeleportTransitionData GetRootAsTCsvTeleportTransitionData(ByteBuffer _bb, TCsvTeleportTransitionData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvTeleportTransitionData __assign(int _i, ByteBuffer _bb)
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

	public ITeleportTransitionType DataAsITeleportTransitionType()
	{
		return this.Data<ITeleportTransitionType>().Value;
	}

	public ITeleportTransitionWithMp4 DataAsITeleportTransitionWithMp4()
	{
		return this.Data<ITeleportTransitionWithMp4>().Value;
	}

	public ITeleportTransitionWithEffect DataAsITeleportTransitionWithEffect()
	{
		return this.Data<ITeleportTransitionWithEffect>().Value;
	}

	public ITeleportTransitionWithCenterText DataAsITeleportTransitionWithCenterText()
	{
		return this.Data<ITeleportTransitionWithCenterText>().Value;
	}

	public ITeleportTransitionWithFadeInScreen DataAsITeleportTransitionWithFadeInScreen()
	{
		return this.Data<ITeleportTransitionWithFadeInScreen>().Value;
	}

	public ITeleportTransitionInDigitalScreen DataAsITeleportTransitionInDigitalScreen()
	{
		return this.Data<ITeleportTransitionInDigitalScreen>().Value;
	}

	public ITeleportTransitionWithCustomLoading DataAsITeleportTransitionWithCustomLoading()
	{
		return this.Data<ITeleportTransitionWithCustomLoading>().Value;
	}

	public ITeleportTransitionWithSpecialCustomLoading DataAsITeleportTransitionWithSpecialCustomLoading()
	{
		return this.Data<ITeleportTransitionWithSpecialCustomLoading>().Value;
	}

	public ITeleportTransitionWithPlayFlow DataAsITeleportTransitionWithPlayFlow()
	{
		return this.Data<ITeleportTransitionWithPlayFlow>().Value;
	}

	public ITeleportTransitionWithCustomScreen DataAsITeleportTransitionWithCustomScreen()
	{
		return this.Data<ITeleportTransitionWithCustomScreen>().Value;
	}

	public ITeleportTransitionInSeamlessType DataAsITeleportTransitionInSeamlessType()
	{
		return this.Data<ITeleportTransitionInSeamlessType>().Value;
	}

	public ITeleportTransitionWithCharacterDisplay DataAsITeleportTransitionWithCharacterDisplay()
	{
		return this.Data<ITeleportTransitionWithCharacterDisplay>().Value;
	}

	public static Offset<TCsvTeleportTransitionData> CreateTCsvTeleportTransitionData(FlatBufferBuilder builder, int Id = 0, ITeleportTransitionType_Union Data_type = ITeleportTransitionType_Union.NONE, int DataOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddData(builder, DataOffset);
		AddId(builder, Id);
		AddDataType(builder, Data_type);
		return EndTCsvTeleportTransitionData(builder);
	}

	public static void StartTCsvTeleportTransitionData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddDataType(FlatBufferBuilder builder, ITeleportTransitionType_Union dataType)
	{
		builder.AddByte(1, (byte)dataType, (byte)0);
	}

	public static void AddData(FlatBufferBuilder builder, int dataOffset)
	{
		builder.AddOffset(2, dataOffset, 0);
	}

	public static Offset<TCsvTeleportTransitionData> EndTCsvTeleportTransitionData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<TCsvTeleportTransitionData>(builder.EndTable());
	}

	public TCsvTeleportTransitionDataT UnPack()
	{
		TCsvTeleportTransitionDataT tCsvTeleportTransitionDataT = new TCsvTeleportTransitionDataT();
		UnPackTo(tCsvTeleportTransitionDataT);
		return tCsvTeleportTransitionDataT;
	}

	public void UnPackTo(TCsvTeleportTransitionDataT _o)
	{
		_o.Id = Id;
		_o.Data = new ITeleportTransitionType_UnionUnion();
		_o.Data.Type = DataType;
		switch (DataType)
		{
		case ITeleportTransitionType_Union.ITeleportTransitionType:
			_o.Data.Value = (this.Data<ITeleportTransitionType>().HasValue ? this.Data<ITeleportTransitionType>().Value.UnPack() : null);
			break;
		case ITeleportTransitionType_Union.ITeleportTransitionWithMp4:
			_o.Data.Value = (this.Data<ITeleportTransitionWithMp4>().HasValue ? this.Data<ITeleportTransitionWithMp4>().Value.UnPack() : null);
			break;
		case ITeleportTransitionType_Union.ITeleportTransitionWithEffect:
			_o.Data.Value = (this.Data<ITeleportTransitionWithEffect>().HasValue ? this.Data<ITeleportTransitionWithEffect>().Value.UnPack() : null);
			break;
		case ITeleportTransitionType_Union.ITeleportTransitionWithCenterText:
			_o.Data.Value = (this.Data<ITeleportTransitionWithCenterText>().HasValue ? this.Data<ITeleportTransitionWithCenterText>().Value.UnPack() : null);
			break;
		case ITeleportTransitionType_Union.ITeleportTransitionWithFadeInScreen:
			_o.Data.Value = (this.Data<ITeleportTransitionWithFadeInScreen>().HasValue ? this.Data<ITeleportTransitionWithFadeInScreen>().Value.UnPack() : null);
			break;
		case ITeleportTransitionType_Union.ITeleportTransitionInDigitalScreen:
			_o.Data.Value = (this.Data<ITeleportTransitionInDigitalScreen>().HasValue ? this.Data<ITeleportTransitionInDigitalScreen>().Value.UnPack() : null);
			break;
		case ITeleportTransitionType_Union.ITeleportTransitionWithCustomLoading:
			_o.Data.Value = (this.Data<ITeleportTransitionWithCustomLoading>().HasValue ? this.Data<ITeleportTransitionWithCustomLoading>().Value.UnPack() : null);
			break;
		case ITeleportTransitionType_Union.ITeleportTransitionWithSpecialCustomLoading:
			_o.Data.Value = (this.Data<ITeleportTransitionWithSpecialCustomLoading>().HasValue ? this.Data<ITeleportTransitionWithSpecialCustomLoading>().Value.UnPack() : null);
			break;
		case ITeleportTransitionType_Union.ITeleportTransitionWithPlayFlow:
			_o.Data.Value = (this.Data<ITeleportTransitionWithPlayFlow>().HasValue ? this.Data<ITeleportTransitionWithPlayFlow>().Value.UnPack() : null);
			break;
		case ITeleportTransitionType_Union.ITeleportTransitionWithCustomScreen:
			_o.Data.Value = (this.Data<ITeleportTransitionWithCustomScreen>().HasValue ? this.Data<ITeleportTransitionWithCustomScreen>().Value.UnPack() : null);
			break;
		case ITeleportTransitionType_Union.ITeleportTransitionInSeamlessType:
			_o.Data.Value = (this.Data<ITeleportTransitionInSeamlessType>().HasValue ? this.Data<ITeleportTransitionInSeamlessType>().Value.UnPack() : null);
			break;
		case ITeleportTransitionType_Union.ITeleportTransitionWithCharacterDisplay:
			_o.Data.Value = (this.Data<ITeleportTransitionWithCharacterDisplay>().HasValue ? this.Data<ITeleportTransitionWithCharacterDisplay>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<TCsvTeleportTransitionData> Pack(FlatBufferBuilder builder, TCsvTeleportTransitionDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		ITeleportTransitionType_Union data_type = ((_o.Data != null) ? _o.Data.Type : ITeleportTransitionType_Union.NONE);
		int dataOffset = ((_o.Data != null) ? ITeleportTransitionType_UnionUnion.Pack(builder, _o.Data) : 0);
		return CreateTCsvTeleportTransitionData(builder, _o.Id, data_type, dataOffset);
	}
}
