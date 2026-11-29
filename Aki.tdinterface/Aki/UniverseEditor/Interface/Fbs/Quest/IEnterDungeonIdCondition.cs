using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IEnterDungeonIdCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDungeonConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDungeonConditionType.DungeonSubType;
			}
			return (EDungeonConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DungeonId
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

	public static IEnterDungeonIdCondition GetRootAsIEnterDungeonIdCondition(ByteBuffer _bb)
	{
		return GetRootAsIEnterDungeonIdCondition(_bb, default);
	}

	public static IEnterDungeonIdCondition GetRootAsIEnterDungeonIdCondition(ByteBuffer _bb, IEnterDungeonIdCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterDungeonIdCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnterDungeonIdCondition> CreateIEnterDungeonIdCondition(FlatBufferBuilder builder, EDungeonConditionType Type = EDungeonConditionType.DungeonSubType, int DungeonId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDungeonId(builder, DungeonId);
		AddType(builder, Type);
		return EndIEnterDungeonIdCondition(builder);
	}

	public static void StartIEnterDungeonIdCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDungeonConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(1, dungeonId, 0);
	}

	public static Offset<IEnterDungeonIdCondition> EndIEnterDungeonIdCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterDungeonIdCondition>(builder.EndTable());
	}

	public IEnterDungeonIdConditionT UnPack()
	{
		IEnterDungeonIdConditionT enterDungeonIdConditionT = new IEnterDungeonIdConditionT();
		UnPackTo(enterDungeonIdConditionT);
		return enterDungeonIdConditionT;
	}

	public void UnPackTo(IEnterDungeonIdConditionT _o)
	{
		_o.Type = Type;
		_o.DungeonId = DungeonId;
	}

	public static Offset<IEnterDungeonIdCondition> Pack(FlatBufferBuilder builder, IEnterDungeonIdConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnterDungeonIdCondition(builder, _o.Type, _o.DungeonId);
	}
}
