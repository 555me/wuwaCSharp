using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IWeaponLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFormationRoleInfoType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFormationRoleInfoType.RoleLevel;
			}
			return (EFormationRoleInfoType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ISpecifyRoleWeaponLevel? Option
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISpecifyRoleWeaponLevel).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWeaponLevel GetRootAsIWeaponLevel(ByteBuffer _bb)
	{
		return GetRootAsIWeaponLevel(_bb, default);
	}

	public static IWeaponLevel GetRootAsIWeaponLevel(ByteBuffer _bb, IWeaponLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWeaponLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWeaponLevel> CreateIWeaponLevel(FlatBufferBuilder builder, EFormationRoleInfoType Type = EFormationRoleInfoType.RoleLevel, Offset<ISpecifyRoleWeaponLevel> OptionOffset = default(Offset<ISpecifyRoleWeaponLevel>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOption(builder, OptionOffset);
		AddType(builder, Type);
		return EndIWeaponLevel(builder);
	}

	public static void StartIWeaponLevel(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EFormationRoleInfoType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, Offset<ISpecifyRoleWeaponLevel> optionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, optionOffset.Value, 0);
	}

	public static Offset<IWeaponLevel> EndIWeaponLevel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWeaponLevel>(builder.EndTable());
	}

	public IWeaponLevelT UnPack()
	{
		IWeaponLevelT weaponLevelT = new IWeaponLevelT();
		UnPackTo(weaponLevelT);
		return weaponLevelT;
	}

	public void UnPackTo(IWeaponLevelT _o)
	{
		_o.Type = Type;
		_o.Option = (Option.HasValue ? Option.Value.UnPack() : null);
	}

	public static Offset<IWeaponLevel> Pack(FlatBufferBuilder builder, IWeaponLevelT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISpecifyRoleWeaponLevel> optionOffset = ((_o.Option == null) ? default(Offset<ISpecifyRoleWeaponLevel>) : ISpecifyRoleWeaponLevel.Pack(builder, _o.Option));
		return CreateIWeaponLevel(builder, _o.Type, optionOffset);
	}
}
