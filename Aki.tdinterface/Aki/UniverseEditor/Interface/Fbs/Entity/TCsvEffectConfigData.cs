using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct TCsvEffectConfigData : IFlatbufferObject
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

	public IEffectConfigBase_Union DataType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return IEffectConfigBase_Union.NONE;
			}
			return (IEffectConfigBase_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TCsvEffectConfigData GetRootAsTCsvEffectConfigData(ByteBuffer _bb)
	{
		return GetRootAsTCsvEffectConfigData(_bb, default);
	}

	public static TCsvEffectConfigData GetRootAsTCsvEffectConfigData(ByteBuffer _bb, TCsvEffectConfigData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvEffectConfigData __assign(int _i, ByteBuffer _bb)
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

	public IEffectConfigBase DataAsIEffectConfigBase()
	{
		return this.Data<IEffectConfigBase>().Value;
	}

	public IEffectConfigMonsterDeath DataAsIEffectConfigMonsterDeath()
	{
		return this.Data<IEffectConfigMonsterDeath>().Value;
	}

	public IEffectConfigMonsterDeathGroup DataAsIEffectConfigMonsterDeathGroup()
	{
		return this.Data<IEffectConfigMonsterDeathGroup>().Value;
	}

	public static Offset<TCsvEffectConfigData> CreateTCsvEffectConfigData(FlatBufferBuilder builder, int Id = 0, IEffectConfigBase_Union Data_type = IEffectConfigBase_Union.NONE, int DataOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddData(builder, DataOffset);
		AddId(builder, Id);
		AddDataType(builder, Data_type);
		return EndTCsvEffectConfigData(builder);
	}

	public static void StartTCsvEffectConfigData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddDataType(FlatBufferBuilder builder, IEffectConfigBase_Union dataType)
	{
		builder.AddByte(1, (byte)dataType, (byte)0);
	}

	public static void AddData(FlatBufferBuilder builder, int dataOffset)
	{
		builder.AddOffset(2, dataOffset, 0);
	}

	public static Offset<TCsvEffectConfigData> EndTCsvEffectConfigData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<TCsvEffectConfigData>(builder.EndTable());
	}

	public TCsvEffectConfigDataT UnPack()
	{
		TCsvEffectConfigDataT tCsvEffectConfigDataT = new TCsvEffectConfigDataT();
		UnPackTo(tCsvEffectConfigDataT);
		return tCsvEffectConfigDataT;
	}

	public void UnPackTo(TCsvEffectConfigDataT _o)
	{
		_o.Id = Id;
		_o.Data = new IEffectConfigBase_UnionUnion();
		_o.Data.Type = DataType;
		switch (DataType)
		{
		case IEffectConfigBase_Union.IEffectConfigBase:
			_o.Data.Value = (this.Data<IEffectConfigBase>().HasValue ? this.Data<IEffectConfigBase>().Value.UnPack() : null);
			break;
		case IEffectConfigBase_Union.IEffectConfigMonsterDeath:
			_o.Data.Value = (this.Data<IEffectConfigMonsterDeath>().HasValue ? this.Data<IEffectConfigMonsterDeath>().Value.UnPack() : null);
			break;
		case IEffectConfigBase_Union.IEffectConfigMonsterDeathGroup:
			_o.Data.Value = (this.Data<IEffectConfigMonsterDeathGroup>().HasValue ? this.Data<IEffectConfigMonsterDeathGroup>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<TCsvEffectConfigData> Pack(FlatBufferBuilder builder, TCsvEffectConfigDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		IEffectConfigBase_Union data_type = ((_o.Data != null) ? _o.Data.Type : IEffectConfigBase_Union.NONE);
		int dataOffset = ((_o.Data != null) ? IEffectConfigBase_UnionUnion.Pack(builder, _o.Data) : 0);
		return CreateTCsvEffectConfigData(builder, _o.Id, data_type, dataOffset);
	}
}
