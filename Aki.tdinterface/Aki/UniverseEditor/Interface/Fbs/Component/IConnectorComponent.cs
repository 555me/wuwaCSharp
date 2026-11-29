using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConnectorComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TConnectorLogic LogicTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TConnectorLogic.NONE;
			}
			return (TConnectorLogic)__p.bb.Get(num + __p.bb_pos);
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

	public static IConnectorComponent GetRootAsIConnectorComponent(ByteBuffer _bb)
	{
		return GetRootAsIConnectorComponent(_bb, default);
	}

	public static IConnectorComponent GetRootAsIConnectorComponent(ByteBuffer _bb, IConnectorComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConnectorComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? LogicType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConnectorPointToPointPathAdvance LogicTypeAsIConnectorPointToPointPathAdvance()
	{
		return this.LogicType<IConnectorPointToPointPathAdvance>().Value;
	}

	public IConnectorRange LogicTypeAsIConnectorRange()
	{
		return this.LogicType<IConnectorRange>().Value;
	}

	public static Offset<IConnectorComponent> CreateIConnectorComponent(FlatBufferBuilder builder, bool Disabled = false, TConnectorLogic LogicType_type = TConnectorLogic.NONE, int LogicTypeOffset = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddLogicType(builder, LogicTypeOffset);
		AddNullMask(builder, NullMask);
		AddLogicTypeType(builder, LogicType_type);
		AddDisabled(builder, Disabled);
		return EndIConnectorComponent(builder);
	}

	public static void StartIConnectorComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddLogicTypeType(FlatBufferBuilder builder, TConnectorLogic logicTypeType)
	{
		builder.AddByte(1, (byte)logicTypeType, (byte)0);
	}

	public static void AddLogicType(FlatBufferBuilder builder, int logicTypeOffset)
	{
		builder.AddOffset(2, logicTypeOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IConnectorComponent> EndIConnectorComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConnectorComponent>(builder.EndTable());
	}

	public IConnectorComponentT UnPack()
	{
		IConnectorComponentT connectorComponentT = new IConnectorComponentT();
		UnPackTo(connectorComponentT);
		return connectorComponentT;
	}

	public void UnPackTo(IConnectorComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.LogicType = new TConnectorLogicUnion();
		_o.LogicType.Type = LogicTypeType;
		switch (LogicTypeType)
		{
		case TConnectorLogic.IConnectorPointToPointPathAdvance:
			_o.LogicType.Value = (this.LogicType<IConnectorPointToPointPathAdvance>().HasValue ? this.LogicType<IConnectorPointToPointPathAdvance>().Value.UnPack() : null);
			break;
		case TConnectorLogic.IConnectorRange:
			_o.LogicType.Value = (this.LogicType<IConnectorRange>().HasValue ? this.LogicType<IConnectorRange>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IConnectorComponent> Pack(FlatBufferBuilder builder, IConnectorComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TConnectorLogic logicType_type = ((_o.LogicType != null) ? _o.LogicType.Type : TConnectorLogic.NONE);
		int logicTypeOffset = ((_o.LogicType != null) ? TConnectorLogicUnion.Pack(builder, _o.LogicType) : 0);
		return CreateIConnectorComponent(builder, _o.Disabled, logicType_type, logicTypeOffset, _o.NullMask);
	}
}
