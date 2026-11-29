using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckHonamiStoryUnlockSlot : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ActivityId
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

	public EHonamiStoryRoleSlot RoleSlot
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EHonamiStoryPluginSlot.None;
			}
			return (EHonamiStoryPluginSlot)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsUnlocked
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckHonamiStoryUnlockSlot GetRootAsICheckHonamiStoryUnlockSlot(ByteBuffer _bb)
	{
		return GetRootAsICheckHonamiStoryUnlockSlot(_bb, default);
	}

	public static ICheckHonamiStoryUnlockSlot GetRootAsICheckHonamiStoryUnlockSlot(ByteBuffer _bb, ICheckHonamiStoryUnlockSlot obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckHonamiStoryUnlockSlot __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckHonamiStoryUnlockSlot> CreateICheckHonamiStoryUnlockSlot(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int ActivityId = 0, EHonamiStoryRoleSlot RoleSlot = EHonamiStoryRoleSlot.None, EHonamiStoryPluginSlot PluginSlot = EHonamiStoryPluginSlot.None, bool IsUnlocked = false)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddActivityId(builder, ActivityId);
		AddIsUnlocked(builder, IsUnlocked);
		AddPluginSlot(builder, PluginSlot);
		AddRoleSlot(builder, RoleSlot);
		AddType(builder, Type);
		return EndICheckHonamiStoryUnlockSlot(builder);
	}

	public static void StartICheckHonamiStoryUnlockSlot(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddActivityId(FlatBufferBuilder builder, int activityId)
	{
		builder.AddInt(1, activityId, 0);
	}

	public static void AddRoleSlot(FlatBufferBuilder builder, EHonamiStoryRoleSlot roleSlot)
	{
		builder.AddByte(2, (byte)roleSlot, (byte)0);
	}

	public static void AddPluginSlot(FlatBufferBuilder builder, EHonamiStoryPluginSlot pluginSlot)
	{
		builder.AddByte(3, (byte)pluginSlot, (byte)0);
	}

	public static void AddIsUnlocked(FlatBufferBuilder builder, bool isUnlocked)
	{
		builder.AddBool(4, isUnlocked, false);
	}

	public static Offset<ICheckHonamiStoryUnlockSlot> EndICheckHonamiStoryUnlockSlot(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckHonamiStoryUnlockSlot>(builder.EndTable());
	}

	public ICheckHonamiStoryUnlockSlotT UnPack()
	{
		ICheckHonamiStoryUnlockSlotT checkHonamiStoryUnlockSlotT = new ICheckHonamiStoryUnlockSlotT();
		UnPackTo(checkHonamiStoryUnlockSlotT);
		return checkHonamiStoryUnlockSlotT;
	}

	public void UnPackTo(ICheckHonamiStoryUnlockSlotT _o)
	{
		_o.Type = Type;
		_o.ActivityId = ActivityId;
		_o.RoleSlot = RoleSlot;
		_o.PluginSlot = PluginSlot;
		_o.IsUnlocked = IsUnlocked;
	}

	public static Offset<ICheckHonamiStoryUnlockSlot> Pack(FlatBufferBuilder builder, ICheckHonamiStoryUnlockSlotT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckHonamiStoryUnlockSlot(builder, _o.Type, _o.ActivityId, _o.RoleSlot, _o.PluginSlot, _o.IsUnlocked);
	}
}
