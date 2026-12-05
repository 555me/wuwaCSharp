using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICharacterConnectorComponent : IFlatbufferObject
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

	public ICharacterConnectorRange? LogicType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICharacterConnectorRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ICharacterConnectorComponent GetRootAsICharacterConnectorComponent(ByteBuffer _bb)
	{
		return GetRootAsICharacterConnectorComponent(_bb, default);
	}

	public static ICharacterConnectorComponent GetRootAsICharacterConnectorComponent(ByteBuffer _bb, ICharacterConnectorComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICharacterConnectorComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICharacterConnectorComponent> CreateICharacterConnectorComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<ICharacterConnectorRange> LogicTypeOffset = default(Offset<ICharacterConnectorRange>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLogicType(builder, LogicTypeOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndICharacterConnectorComponent(builder);
	}

	public static void StartICharacterConnectorComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddLogicType(FlatBufferBuilder builder, Offset<ICharacterConnectorRange> logicTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, logicTypeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ICharacterConnectorComponent> EndICharacterConnectorComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICharacterConnectorComponent>(builder.EndTable());
	}

	public ICharacterConnectorComponentT UnPack()
	{
		ICharacterConnectorComponentT characterConnectorComponentT = new ICharacterConnectorComponentT();
		UnPackTo(characterConnectorComponentT);
		return characterConnectorComponentT;
	}

	public void UnPackTo(ICharacterConnectorComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.LogicType = (LogicType.HasValue ? LogicType.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ICharacterConnectorComponent> Pack(FlatBufferBuilder builder, ICharacterConnectorComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICharacterConnectorRange> logicTypeOffset = ((_o.LogicType == null) ? default(Offset<ICharacterConnectorRange>) : ICharacterConnectorRange.Pack(builder, _o.LogicType));
		return CreateICharacterConnectorComponent(builder, _o.Disabled, logicTypeOffset, _o.NullMask);
	}
}
