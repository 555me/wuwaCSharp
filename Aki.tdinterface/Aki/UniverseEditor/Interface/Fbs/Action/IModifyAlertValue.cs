using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyAlertValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAlertSystemOption Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAlertSystemOption.EnableAlertArea;
			}
			return (EAlertSystemOption)__p.bb.Get(num + __p.bb_pos);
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

	public TSetAlertValueType SetTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TSetAlertValueType.NONE;
			}
			return (TSetAlertValueType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TAlertValueChangeSpeed ChangeSpeedType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TAlertValueChangeSpeed.NONE;
			}
			return (TAlertValueChangeSpeed)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IModifyAlertValue GetRootAsIModifyAlertValue(ByteBuffer _bb)
	{
		return GetRootAsIModifyAlertValue(_bb, default);
	}

	public static IModifyAlertValue GetRootAsIModifyAlertValue(ByteBuffer _bb, IModifyAlertValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyAlertValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SetType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAddOrSubAlertValue SetTypeAsIAddOrSubAlertValue()
	{
		return this.SetType<IAddOrSubAlertValue>().Value;
	}

	public ICustomAlertValue SetTypeAsICustomAlertValue()
	{
		return this.SetType<ICustomAlertValue>().Value;
	}

	public IMaxAlertValue SetTypeAsIMaxAlertValue()
	{
		return this.SetType<IMaxAlertValue>().Value;
	}

	public IMinAlertValue SetTypeAsIMinAlertValue()
	{
		return this.SetType<IMinAlertValue>().Value;
	}

	public TTable? ChangeSpeed<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAddOrSubAlertValueChangeSpeed ChangeSpeedAsIAddOrSubAlertValueChangeSpeed()
	{
		return this.ChangeSpeed<IAddOrSubAlertValueChangeSpeed>().Value;
	}

	public ICustomAlertValueChangeSpeed ChangeSpeedAsICustomAlertValueChangeSpeed()
	{
		return this.ChangeSpeed<ICustomAlertValueChangeSpeed>().Value;
	}

	public static Offset<IModifyAlertValue> CreateIModifyAlertValue(FlatBufferBuilder builder, EAlertSystemOption Type = EAlertSystemOption.EnableAlertArea, int AreaId = 0, TSetAlertValueType SetType_type = TSetAlertValueType.NONE, int SetTypeOffset = 0, TAlertValueChangeSpeed ChangeSpeed_type = TAlertValueChangeSpeed.NONE, int ChangeSpeedOffset = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddChangeSpeed(builder, ChangeSpeedOffset);
		AddSetType(builder, SetTypeOffset);
		AddAreaId(builder, AreaId);
		AddChangeSpeedType(builder, ChangeSpeed_type);
		AddSetTypeType(builder, SetType_type);
		AddType(builder, Type);
		return EndIModifyAlertValue(builder);
	}

	public static void StartIModifyAlertValue(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EAlertSystemOption type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAreaId(FlatBufferBuilder builder, int areaId)
	{
		builder.AddInt(1, areaId, 0);
	}

	public static void AddSetTypeType(FlatBufferBuilder builder, TSetAlertValueType setTypeType)
	{
		builder.AddByte(2, (byte)setTypeType, (byte)0);
	}

	public static void AddSetType(FlatBufferBuilder builder, int setTypeOffset)
	{
		builder.AddOffset(3, setTypeOffset, 0);
	}

	public static void AddChangeSpeedType(FlatBufferBuilder builder, TAlertValueChangeSpeed changeSpeedType)
	{
		builder.AddByte(4, (byte)changeSpeedType, (byte)0);
	}

	public static void AddChangeSpeed(FlatBufferBuilder builder, int changeSpeedOffset)
	{
		builder.AddOffset(5, changeSpeedOffset, 0);
	}

	public static Offset<IModifyAlertValue> EndIModifyAlertValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModifyAlertValue>(builder.EndTable());
	}

	public IModifyAlertValueT UnPack()
	{
		IModifyAlertValueT modifyAlertValueT = new IModifyAlertValueT();
		UnPackTo(modifyAlertValueT);
		return modifyAlertValueT;
	}

	public void UnPackTo(IModifyAlertValueT _o)
	{
		_o.Type = Type;
		_o.AreaId = AreaId;
		_o.SetType = new TSetAlertValueTypeUnion();
		_o.SetType.Type = SetTypeType;
		switch (SetTypeType)
		{
		case TSetAlertValueType.IAddOrSubAlertValue:
			_o.SetType.Value = (this.SetType<IAddOrSubAlertValue>().HasValue ? this.SetType<IAddOrSubAlertValue>().Value.UnPack() : null);
			break;
		case TSetAlertValueType.ICustomAlertValue:
			_o.SetType.Value = (this.SetType<ICustomAlertValue>().HasValue ? this.SetType<ICustomAlertValue>().Value.UnPack() : null);
			break;
		case TSetAlertValueType.IMaxAlertValue:
			_o.SetType.Value = (this.SetType<IMaxAlertValue>().HasValue ? this.SetType<IMaxAlertValue>().Value.UnPack() : null);
			break;
		case TSetAlertValueType.IMinAlertValue:
			_o.SetType.Value = (this.SetType<IMinAlertValue>().HasValue ? this.SetType<IMinAlertValue>().Value.UnPack() : null);
			break;
		}
		_o.ChangeSpeed = new TAlertValueChangeSpeedUnion();
		_o.ChangeSpeed.Type = ChangeSpeedType;
		switch (ChangeSpeedType)
		{
		case TAlertValueChangeSpeed.IAddOrSubAlertValueChangeSpeed:
			_o.ChangeSpeed.Value = (this.ChangeSpeed<IAddOrSubAlertValueChangeSpeed>().HasValue ? this.ChangeSpeed<IAddOrSubAlertValueChangeSpeed>().Value.UnPack() : null);
			break;
		case TAlertValueChangeSpeed.ICustomAlertValueChangeSpeed:
			_o.ChangeSpeed.Value = (this.ChangeSpeed<ICustomAlertValueChangeSpeed>().HasValue ? this.ChangeSpeed<ICustomAlertValueChangeSpeed>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IModifyAlertValue> Pack(FlatBufferBuilder builder, IModifyAlertValueT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSetAlertValueType setType_type = ((_o.SetType != null) ? _o.SetType.Type : TSetAlertValueType.NONE);
		int setTypeOffset = ((_o.SetType != null) ? TSetAlertValueTypeUnion.Pack(builder, _o.SetType) : 0);
		TAlertValueChangeSpeed changeSpeed_type = ((_o.ChangeSpeed != null) ? _o.ChangeSpeed.Type : TAlertValueChangeSpeed.NONE);
		int changeSpeedOffset = ((_o.ChangeSpeed != null) ? TAlertValueChangeSpeedUnion.Pack(builder, _o.ChangeSpeed) : 0);
		return CreateIModifyAlertValue(builder, _o.Type, _o.AreaId, setType_type, setTypeOffset, changeSpeed_type, changeSpeedOffset);
	}
}
