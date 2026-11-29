using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHonamiStoryRoleSetting : IFlatbufferObject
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

	public int RoleId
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

	public static IHonamiStoryRoleSetting GetRootAsIHonamiStoryRoleSetting(ByteBuffer _bb)
	{
		return GetRootAsIHonamiStoryRoleSetting(_bb, default);
	}

	public static IHonamiStoryRoleSetting GetRootAsIHonamiStoryRoleSetting(ByteBuffer _bb, IHonamiStoryRoleSetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHonamiStoryRoleSetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHonamiStoryRoleSetting> CreateIHonamiStoryRoleSetting(FlatBufferBuilder builder, EHonamiStoryRoleSlot RoleSlot = EHonamiStoryRoleSlot.None, int RoleId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRoleId(builder, RoleId);
		AddRoleSlot(builder, RoleSlot);
		return EndIHonamiStoryRoleSetting(builder);
	}

	public static void StartIHonamiStoryRoleSetting(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRoleSlot(FlatBufferBuilder builder, EHonamiStoryRoleSlot roleSlot)
	{
		builder.AddByte(0, (byte)roleSlot, (byte)0);
	}

	public static void AddRoleId(FlatBufferBuilder builder, int roleId)
	{
		builder.AddInt(1, roleId, 0);
	}

	public static Offset<IHonamiStoryRoleSetting> EndIHonamiStoryRoleSetting(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHonamiStoryRoleSetting>(builder.EndTable());
	}

	public IHonamiStoryRoleSettingT UnPack()
	{
		IHonamiStoryRoleSettingT honamiStoryRoleSettingT = new IHonamiStoryRoleSettingT();
		UnPackTo(honamiStoryRoleSettingT);
		return honamiStoryRoleSettingT;
	}

	public void UnPackTo(IHonamiStoryRoleSettingT _o)
	{
		_o.RoleSlot = RoleSlot;
		_o.RoleId = RoleId;
	}

	public static Offset<IHonamiStoryRoleSetting> Pack(FlatBufferBuilder builder, IHonamiStoryRoleSettingT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHonamiStoryRoleSetting(builder, _o.RoleSlot, _o.RoleId);
	}
}
