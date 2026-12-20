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
}
