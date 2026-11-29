using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IMusicBeatsConditionBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMusicEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMusicEventType.HcMusicBattle;
			}
			return (EMusicEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMusicBeatsConditionBase GetRootAsIMusicBeatsConditionBase(ByteBuffer _bb)
	{
		return GetRootAsIMusicBeatsConditionBase(_bb, default);
	}

	public static IMusicBeatsConditionBase GetRootAsIMusicBeatsConditionBase(ByteBuffer _bb, IMusicBeatsConditionBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMusicBeatsConditionBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMusicBeatsConditionBase> CreateIMusicBeatsConditionBase(FlatBufferBuilder builder, EMusicEventType Type = EMusicEventType.HcMusicBattle)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMusicBeatsConditionBase(builder);
	}

	public static void StartIMusicBeatsConditionBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMusicEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMusicBeatsConditionBase> EndIMusicBeatsConditionBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMusicBeatsConditionBase>(builder.EndTable());
	}

	public IMusicBeatsConditionBaseT UnPack()
	{
		IMusicBeatsConditionBaseT musicBeatsConditionBaseT = new IMusicBeatsConditionBaseT();
		UnPackTo(musicBeatsConditionBaseT);
		return musicBeatsConditionBaseT;
	}

	public void UnPackTo(IMusicBeatsConditionBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMusicBeatsConditionBase> Pack(FlatBufferBuilder builder, IMusicBeatsConditionBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMusicBeatsConditionBase(builder, _o.Type);
	}
}
