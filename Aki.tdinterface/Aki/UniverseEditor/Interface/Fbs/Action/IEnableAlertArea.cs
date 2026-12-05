using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableAlertArea : IFlatbufferObject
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

	public bool IsEnable
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TDisableAlertCondition AutoDisableConditionType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TDisableAlertCondition.NONE;
			}
			return (TDisableAlertCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableAlertArea GetRootAsIEnableAlertArea(ByteBuffer _bb)
	{
		return GetRootAsIEnableAlertArea(_bb, default);
	}

	public static IEnableAlertArea GetRootAsIEnableAlertArea(ByteBuffer _bb, IEnableAlertArea obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableAlertArea __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? AutoDisableCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDisableAlertAreaDungeonCondition AutoDisableConditionAsIDisableAlertAreaDungeonCondition()
	{
		return this.AutoDisableCondition<IDisableAlertAreaDungeonCondition>().Value;
	}

	public IDisableAlertAreaQuestCondition AutoDisableConditionAsIDisableAlertAreaQuestCondition()
	{
		return this.AutoDisableCondition<IDisableAlertAreaQuestCondition>().Value;
	}

	public static Offset<IEnableAlertArea> CreateIEnableAlertArea(FlatBufferBuilder builder, EAlertSystemOption Type = EAlertSystemOption.EnableAlertArea, int AreaId = 0, bool IsEnable = false, TDisableAlertCondition AutoDisableCondition_type = TDisableAlertCondition.NONE, int AutoDisableConditionOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddAutoDisableCondition(builder, AutoDisableConditionOffset);
		AddAreaId(builder, AreaId);
		AddAutoDisableConditionType(builder, AutoDisableCondition_type);
		AddIsEnable(builder, IsEnable);
		AddType(builder, Type);
		return EndIEnableAlertArea(builder);
	}

	public static void StartIEnableAlertArea(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EAlertSystemOption type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAreaId(FlatBufferBuilder builder, int areaId)
	{
		builder.AddInt(1, areaId, 0);
	}

	public static void AddIsEnable(FlatBufferBuilder builder, bool isEnable)
	{
		builder.AddBool(2, isEnable, false);
	}

	public static void AddAutoDisableConditionType(FlatBufferBuilder builder, TDisableAlertCondition autoDisableConditionType)
	{
		builder.AddByte(3, (byte)autoDisableConditionType, (byte)0);
	}

	public static void AddAutoDisableCondition(FlatBufferBuilder builder, int autoDisableConditionOffset)
	{
		builder.AddOffset(4, autoDisableConditionOffset, 0);
	}

	public static Offset<IEnableAlertArea> EndIEnableAlertArea(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableAlertArea>(builder.EndTable());
	}

	public IEnableAlertAreaT UnPack()
	{
		IEnableAlertAreaT enableAlertAreaT = new IEnableAlertAreaT();
		UnPackTo(enableAlertAreaT);
		return enableAlertAreaT;
	}

	public void UnPackTo(IEnableAlertAreaT _o)
	{
		_o.Type = Type;
		_o.AreaId = AreaId;
		_o.IsEnable = IsEnable;
		_o.AutoDisableCondition = new TDisableAlertConditionUnion();
		_o.AutoDisableCondition.Type = AutoDisableConditionType;
		switch (AutoDisableConditionType)
		{
		case TDisableAlertCondition.IDisableAlertAreaDungeonCondition:
			_o.AutoDisableCondition.Value = (this.AutoDisableCondition<IDisableAlertAreaDungeonCondition>().HasValue ? this.AutoDisableCondition<IDisableAlertAreaDungeonCondition>().Value.UnPack() : null);
			break;
		case TDisableAlertCondition.IDisableAlertAreaQuestCondition:
			_o.AutoDisableCondition.Value = (this.AutoDisableCondition<IDisableAlertAreaQuestCondition>().HasValue ? this.AutoDisableCondition<IDisableAlertAreaQuestCondition>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IEnableAlertArea> Pack(FlatBufferBuilder builder, IEnableAlertAreaT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TDisableAlertCondition autoDisableCondition_type = ((_o.AutoDisableCondition != null) ? _o.AutoDisableCondition.Type : TDisableAlertCondition.NONE);
		int autoDisableConditionOffset = ((_o.AutoDisableCondition != null) ? TDisableAlertConditionUnion.Pack(builder, _o.AutoDisableCondition) : 0);
		return CreateIEnableAlertArea(builder, _o.Type, _o.AreaId, _o.IsEnable, autoDisableCondition_type, autoDisableConditionOffset);
	}
}
