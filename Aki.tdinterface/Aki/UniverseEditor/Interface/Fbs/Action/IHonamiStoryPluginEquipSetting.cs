using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHonamiStoryPluginEquipSetting : IFlatbufferObject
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

	public EHonamiStoryPluginSlot PluginSlot
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EHonamiStoryPluginSlot.None;
			}
			return (EHonamiStoryPluginSlot)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PluginId
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IHonamiStoryPluginEquipSetting GetRootAsIHonamiStoryPluginEquipSetting(ByteBuffer _bb)
	{
		return GetRootAsIHonamiStoryPluginEquipSetting(_bb, default);
	}

	public static IHonamiStoryPluginEquipSetting GetRootAsIHonamiStoryPluginEquipSetting(ByteBuffer _bb, IHonamiStoryPluginEquipSetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHonamiStoryPluginEquipSetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHonamiStoryPluginEquipSetting> CreateIHonamiStoryPluginEquipSetting(FlatBufferBuilder builder, EHonamiStoryRoleSlot RoleSlot = EHonamiStoryRoleSlot.None, EHonamiStoryPluginSlot PluginSlot = EHonamiStoryPluginSlot.None, int PluginId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPluginId(builder, PluginId);
		AddPluginSlot(builder, PluginSlot);
		AddRoleSlot(builder, RoleSlot);
		return EndIHonamiStoryPluginEquipSetting(builder);
	}

	public static void StartIHonamiStoryPluginEquipSetting(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddRoleSlot(FlatBufferBuilder builder, EHonamiStoryRoleSlot roleSlot)
	{
		builder.AddByte(0, (byte)roleSlot, (byte)0);
	}

	public static void AddPluginSlot(FlatBufferBuilder builder, EHonamiStoryPluginSlot pluginSlot)
	{
		builder.AddByte(1, (byte)pluginSlot, (byte)0);
	}

	public static void AddPluginId(FlatBufferBuilder builder, int pluginId)
	{
		builder.AddInt(2, pluginId, 0);
	}

	public static Offset<IHonamiStoryPluginEquipSetting> EndIHonamiStoryPluginEquipSetting(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHonamiStoryPluginEquipSetting>(builder.EndTable());
	}

	public IHonamiStoryPluginEquipSettingT UnPack()
	{
		IHonamiStoryPluginEquipSettingT honamiStoryPluginEquipSettingT = new IHonamiStoryPluginEquipSettingT();
		UnPackTo(honamiStoryPluginEquipSettingT);
		return honamiStoryPluginEquipSettingT;
	}

	public void UnPackTo(IHonamiStoryPluginEquipSettingT _o)
	{
		_o.RoleSlot = RoleSlot;
		_o.PluginSlot = PluginSlot;
		_o.PluginId = PluginId;
	}

	public static Offset<IHonamiStoryPluginEquipSetting> Pack(FlatBufferBuilder builder, IHonamiStoryPluginEquipSettingT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHonamiStoryPluginEquipSetting(builder, _o.RoleSlot, _o.PluginSlot, _o.PluginId);
	}
}
