using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareAlertValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AreaId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ECompare CompareType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TComparedAlertValue CompareValueType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TComparedAlertValue.NONE;
			}
			return (TComparedAlertValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICompareAlertValue GetRootAsICompareAlertValue(ByteBuffer _bb)
	{
		return GetRootAsICompareAlertValue(_bb, default);
	}

	public static ICompareAlertValue GetRootAsICompareAlertValue(ByteBuffer _bb, ICompareAlertValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareAlertValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CompareValue<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICompareCustomAlertValue CompareValueAsICompareCustomAlertValue()
	{
		return this.CompareValue<ICompareCustomAlertValue>().Value;
	}

	public ICompareMaxAlertValue CompareValueAsICompareMaxAlertValue()
	{
		return this.CompareValue<ICompareMaxAlertValue>().Value;
	}

	public ICompareMinAlertValue CompareValueAsICompareMinAlertValue()
	{
		return this.CompareValue<ICompareMinAlertValue>().Value;
	}

	public static Offset<ICompareAlertValue> CreateICompareAlertValue(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int AreaId = 0, ECompare CompareType = ECompare.Eq, TComparedAlertValue CompareValue_type = TComparedAlertValue.NONE, int CompareValueOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCompareValue(builder, CompareValueOffset);
		AddAreaId(builder, AreaId);
		AddCompareValueType(builder, CompareValue_type);
		AddCompareType(builder, CompareType);
		AddType(builder, Type);
		return EndICompareAlertValue(builder);
	}

	public static void StartICompareAlertValue(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAreaId(FlatBufferBuilder builder, int areaId)
	{
		builder.AddInt(1, areaId, 0);
	}

	public static void AddCompareType(FlatBufferBuilder builder, ECompare compareType)
	{
		builder.AddByte(2, (byte)compareType, (byte)0);
	}

	public static void AddCompareValueType(FlatBufferBuilder builder, TComparedAlertValue compareValueType)
	{
		builder.AddByte(3, (byte)compareValueType, (byte)0);
	}

	public static void AddCompareValue(FlatBufferBuilder builder, int compareValueOffset)
	{
		builder.AddOffset(4, compareValueOffset, 0);
	}

	public static Offset<ICompareAlertValue> EndICompareAlertValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareAlertValue>(builder.EndTable());
	}

	public ICompareAlertValueT UnPack()
	{
		ICompareAlertValueT compareAlertValueT = new ICompareAlertValueT();
		UnPackTo(compareAlertValueT);
		return compareAlertValueT;
	}

	public void UnPackTo(ICompareAlertValueT _o)
	{
		_o.Type = Type;
		_o.AreaId = AreaId;
		_o.CompareType = CompareType;
		_o.CompareValue = new TComparedAlertValueUnion();
		_o.CompareValue.Type = CompareValueType;
		switch (CompareValueType)
		{
		case TComparedAlertValue.ICompareCustomAlertValue:
			_o.CompareValue.Value = (this.CompareValue<ICompareCustomAlertValue>().HasValue ? this.CompareValue<ICompareCustomAlertValue>().Value.UnPack() : null);
			break;
		case TComparedAlertValue.ICompareMaxAlertValue:
			_o.CompareValue.Value = (this.CompareValue<ICompareMaxAlertValue>().HasValue ? this.CompareValue<ICompareMaxAlertValue>().Value.UnPack() : null);
			break;
		case TComparedAlertValue.ICompareMinAlertValue:
			_o.CompareValue.Value = (this.CompareValue<ICompareMinAlertValue>().HasValue ? this.CompareValue<ICompareMinAlertValue>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICompareAlertValue> Pack(FlatBufferBuilder builder, ICompareAlertValueT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TComparedAlertValue compareValue_type = ((_o.CompareValue != null) ? _o.CompareValue.Type : TComparedAlertValue.NONE);
		int compareValueOffset = ((_o.CompareValue != null) ? TComparedAlertValueUnion.Pack(builder, _o.CompareValue) : 0);
		return CreateICompareAlertValue(builder, _o.Type, _o.AreaId, _o.CompareType, compareValue_type, compareValueOffset);
	}
}
