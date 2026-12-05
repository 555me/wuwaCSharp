using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDartGameplay : IFlatbufferObject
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

	public int MachineEntityId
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

	public TDartInteractType InteractTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TDartInteractType.NONE;
			}
			return (TDartInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDartGameplay GetRootAsIDartGameplay(ByteBuffer _bb)
	{
		return GetRootAsIDartGameplay(_bb, default);
	}

	public static IDartGameplay GetRootAsIDartGameplay(ByteBuffer _bb, IDartGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InteractType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDartChampionOwnerInteractType InteractTypeAsIDartChampionOwnerInteractType()
	{
		return this.InteractType<IDartChampionOwnerInteractType>().Value;
	}

	public IDartMachineInteractType InteractTypeAsIDartMachineInteractType()
	{
		return this.InteractType<IDartMachineInteractType>().Value;
	}

	public IDartPlayableRoleInteractType InteractTypeAsIDartPlayableRoleInteractType()
	{
		return this.InteractType<IDartPlayableRoleInteractType>().Value;
	}

	public static Offset<IDartGameplay> CreateIDartGameplay(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, int MachineEntityId = 0, TDartInteractType InteractType_type = TDartInteractType.NONE, int InteractTypeOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddInteractType(builder, InteractTypeOffset);
		AddMachineEntityId(builder, MachineEntityId);
		AddInteractTypeType(builder, InteractType_type);
		AddType(builder, Type);
		return EndIDartGameplay(builder);
	}

	public static void StartIDartGameplay(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMachineEntityId(FlatBufferBuilder builder, int machineEntityId)
	{
		builder.AddInt(1, machineEntityId, 0);
	}

	public static void AddInteractTypeType(FlatBufferBuilder builder, TDartInteractType interactTypeType)
	{
		builder.AddByte(2, (byte)interactTypeType, (byte)0);
	}

	public static void AddInteractType(FlatBufferBuilder builder, int interactTypeOffset)
	{
		builder.AddOffset(3, interactTypeOffset, 0);
	}

	public static Offset<IDartGameplay> EndIDartGameplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartGameplay>(builder.EndTable());
	}

	public IDartGameplayT UnPack()
	{
		IDartGameplayT dartGameplayT = new IDartGameplayT();
		UnPackTo(dartGameplayT);
		return dartGameplayT;
	}

	public void UnPackTo(IDartGameplayT _o)
	{
		_o.Type = Type;
		_o.MachineEntityId = MachineEntityId;
		_o.InteractType = new TDartInteractTypeUnion();
		_o.InteractType.Type = InteractTypeType;
		switch (InteractTypeType)
		{
		case TDartInteractType.IDartChampionOwnerInteractType:
			_o.InteractType.Value = (this.InteractType<IDartChampionOwnerInteractType>().HasValue ? this.InteractType<IDartChampionOwnerInteractType>().Value.UnPack() : null);
			break;
		case TDartInteractType.IDartMachineInteractType:
			_o.InteractType.Value = (this.InteractType<IDartMachineInteractType>().HasValue ? this.InteractType<IDartMachineInteractType>().Value.UnPack() : null);
			break;
		case TDartInteractType.IDartPlayableRoleInteractType:
			_o.InteractType.Value = (this.InteractType<IDartPlayableRoleInteractType>().HasValue ? this.InteractType<IDartPlayableRoleInteractType>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IDartGameplay> Pack(FlatBufferBuilder builder, IDartGameplayT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TDartInteractType interactType_type = ((_o.InteractType != null) ? _o.InteractType.Type : TDartInteractType.NONE);
		int interactTypeOffset = ((_o.InteractType != null) ? TDartInteractTypeUnion.Pack(builder, _o.InteractType) : 0);
		return CreateIDartGameplay(builder, _o.Type, _o.MachineEntityId, interactType_type, interactTypeOffset);
	}
}
