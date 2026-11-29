using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHonamiStoryWeaponEquipSetting : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHonamiStoryRoleSlot RoleSlot
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHonamiStoryRoleSlot.None;
			}
			return (EHonamiStoryRoleSlot)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int WeaponId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHonamiStoryWeaponEquipSetting GetRootAsIHonamiStoryWeaponEquipSetting(ByteBuffer _bb)
	{
		return GetRootAsIHonamiStoryWeaponEquipSetting(_bb, default);
	}

	public static IHonamiStoryWeaponEquipSetting GetRootAsIHonamiStoryWeaponEquipSetting(ByteBuffer _bb, IHonamiStoryWeaponEquipSetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHonamiStoryWeaponEquipSetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHonamiStoryWeaponEquipSetting> CreateIHonamiStoryWeaponEquipSetting(FlatBufferBuilder builder, EHonamiStoryRoleSlot RoleSlot = EHonamiStoryRoleSlot.None, int WeaponId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddWeaponId(builder, WeaponId);
		AddRoleSlot(builder, RoleSlot);
		return EndIHonamiStoryWeaponEquipSetting(builder);
	}

	public static void StartIHonamiStoryWeaponEquipSetting(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRoleSlot(FlatBufferBuilder builder, EHonamiStoryRoleSlot roleSlot)
	{
		builder.AddByte(0, (byte)roleSlot, (byte)0);
	}

	public static void AddWeaponId(FlatBufferBuilder builder, int weaponId)
	{
		builder.AddInt(1, weaponId, 0);
	}

	public static Offset<IHonamiStoryWeaponEquipSetting> EndIHonamiStoryWeaponEquipSetting(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHonamiStoryWeaponEquipSetting>(builder.EndTable());
	}

	public IHonamiStoryWeaponEquipSettingT UnPack()
	{
		IHonamiStoryWeaponEquipSettingT honamiStoryWeaponEquipSettingT = new IHonamiStoryWeaponEquipSettingT();
		UnPackTo(honamiStoryWeaponEquipSettingT);
		return honamiStoryWeaponEquipSettingT;
	}

	public void UnPackTo(IHonamiStoryWeaponEquipSettingT _o)
	{
		_o.RoleSlot = RoleSlot;
		_o.WeaponId = WeaponId;
	}

	public static Offset<IHonamiStoryWeaponEquipSetting> Pack(FlatBufferBuilder builder, IHonamiStoryWeaponEquipSettingT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHonamiStoryWeaponEquipSetting(builder, _o.RoleSlot, _o.WeaponId);
	}
}
