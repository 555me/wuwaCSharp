using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IEnterDungeon : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnterDungeon GetRootAsIEnterDungeon(ByteBuffer _bb)
	{
		return GetRootAsIEnterDungeon(_bb, default);
	}

	public static IEnterDungeon GetRootAsIEnterDungeon(ByteBuffer _bb, IEnterDungeon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterDungeon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnterDungeon> CreateIEnterDungeon(FlatBufferBuilder builder, EDungeonConditionType Type = EDungeonConditionType.DungeonSubType)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEnterDungeon(builder);
	}

	public static void StartIEnterDungeon(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDungeonConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEnterDungeon> EndIEnterDungeon(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterDungeon>(builder.EndTable());
	}

	public IEnterDungeonT UnPack()
	{
		IEnterDungeonT enterDungeonT = new IEnterDungeonT();
		UnPackTo(enterDungeonT);
		return enterDungeonT;
	}

	public void UnPackTo(IEnterDungeonT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEnterDungeon> Pack(FlatBufferBuilder builder, IEnterDungeonT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnterDungeon(builder, _o.Type);
	}
}
