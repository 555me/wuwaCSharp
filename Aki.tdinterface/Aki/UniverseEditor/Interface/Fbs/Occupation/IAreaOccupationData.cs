using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct IAreaOccupationData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOccupationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOccupationType.Npc;
			}
			return (EOccupationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LevelId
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

	public int IdentifyEntityId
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

	public static IAreaOccupationData GetRootAsIAreaOccupationData(ByteBuffer _bb)
	{
		return GetRootAsIAreaOccupationData(_bb, default);
	}

	public static IAreaOccupationData GetRootAsIAreaOccupationData(ByteBuffer _bb, IAreaOccupationData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAreaOccupationData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAreaOccupationData> CreateIAreaOccupationData(FlatBufferBuilder builder, EOccupationType Type = EOccupationType.Npc, int LevelId = 0, int IdentifyEntityId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddIdentifyEntityId(builder, IdentifyEntityId);
		AddLevelId(builder, LevelId);
		AddType(builder, Type);
		return EndIAreaOccupationData(builder);
	}

	public static void StartIAreaOccupationData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EOccupationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(1, levelId, 0);
	}

	public static void AddIdentifyEntityId(FlatBufferBuilder builder, int identifyEntityId)
	{
		builder.AddInt(2, identifyEntityId, 0);
	}

	public static Offset<IAreaOccupationData> EndIAreaOccupationData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAreaOccupationData>(builder.EndTable());
	}

	public IAreaOccupationDataT UnPack()
	{
		IAreaOccupationDataT areaOccupationDataT = new IAreaOccupationDataT();
		UnPackTo(areaOccupationDataT);
		return areaOccupationDataT;
	}

	public void UnPackTo(IAreaOccupationDataT _o)
	{
		_o.Type = Type;
		_o.LevelId = LevelId;
		_o.IdentifyEntityId = IdentifyEntityId;
	}

	public static Offset<IAreaOccupationData> Pack(FlatBufferBuilder builder, IAreaOccupationDataT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAreaOccupationData(builder, _o.Type, _o.LevelId, _o.IdentifyEntityId);
	}
}
