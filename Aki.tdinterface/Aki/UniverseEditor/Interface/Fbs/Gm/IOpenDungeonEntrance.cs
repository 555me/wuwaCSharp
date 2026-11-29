using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IOpenDungeonEntrance : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntranceId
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

	public static IOpenDungeonEntrance GetRootAsIOpenDungeonEntrance(ByteBuffer _bb)
	{
		return GetRootAsIOpenDungeonEntrance(_bb, default);
	}

	public static IOpenDungeonEntrance GetRootAsIOpenDungeonEntrance(ByteBuffer _bb, IOpenDungeonEntrance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenDungeonEntrance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOpenDungeonEntrance> CreateIOpenDungeonEntrance(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int EntranceId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntranceId(builder, EntranceId);
		AddType(builder, Type);
		return EndIOpenDungeonEntrance(builder);
	}

	public static void StartIOpenDungeonEntrance(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntranceId(FlatBufferBuilder builder, int entranceId)
	{
		builder.AddInt(1, entranceId, 0);
	}

	public static Offset<IOpenDungeonEntrance> EndIOpenDungeonEntrance(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenDungeonEntrance>(builder.EndTable());
	}

	public IOpenDungeonEntranceT UnPack()
	{
		IOpenDungeonEntranceT openDungeonEntranceT = new IOpenDungeonEntranceT();
		UnPackTo(openDungeonEntranceT);
		return openDungeonEntranceT;
	}

	public void UnPackTo(IOpenDungeonEntranceT _o)
	{
		_o.Type = Type;
		_o.EntranceId = EntranceId;
	}

	public static Offset<IOpenDungeonEntrance> Pack(FlatBufferBuilder builder, IOpenDungeonEntranceT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOpenDungeonEntrance(builder, _o.Type, _o.EntranceId);
	}
}
