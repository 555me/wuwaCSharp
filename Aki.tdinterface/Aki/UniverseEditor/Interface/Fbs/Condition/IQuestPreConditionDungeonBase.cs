using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IQuestPreConditionDungeonBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestPreConditionDungeonType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestPreConditionDungeonType.DungeonId;
			}
			return (EQuestPreConditionDungeonType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestPreConditionDungeonBase GetRootAsIQuestPreConditionDungeonBase(ByteBuffer _bb)
	{
		return GetRootAsIQuestPreConditionDungeonBase(_bb, default);
	}

	public static IQuestPreConditionDungeonBase GetRootAsIQuestPreConditionDungeonBase(ByteBuffer _bb, IQuestPreConditionDungeonBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestPreConditionDungeonBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestPreConditionDungeonBase> CreateIQuestPreConditionDungeonBase(FlatBufferBuilder builder, EQuestPreConditionDungeonType Type = EQuestPreConditionDungeonType.DungeonId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIQuestPreConditionDungeonBase(builder);
	}

	public static void StartIQuestPreConditionDungeonBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EQuestPreConditionDungeonType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IQuestPreConditionDungeonBase> EndIQuestPreConditionDungeonBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestPreConditionDungeonBase>(builder.EndTable());
	}

	public IQuestPreConditionDungeonBaseT UnPack()
	{
		IQuestPreConditionDungeonBaseT questPreConditionDungeonBaseT = new IQuestPreConditionDungeonBaseT();
		UnPackTo(questPreConditionDungeonBaseT);
		return questPreConditionDungeonBaseT;
	}

	public void UnPackTo(IQuestPreConditionDungeonBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IQuestPreConditionDungeonBase> Pack(FlatBufferBuilder builder, IQuestPreConditionDungeonBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestPreConditionDungeonBase(builder, _o.Type);
	}
}
