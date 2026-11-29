using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct INpcOccupationData : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcOccupationData GetRootAsINpcOccupationData(ByteBuffer _bb)
	{
		return GetRootAsINpcOccupationData(_bb, default);
	}

	public static INpcOccupationData GetRootAsINpcOccupationData(ByteBuffer _bb, INpcOccupationData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcOccupationData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcOccupationData> CreateINpcOccupationData(FlatBufferBuilder builder, EOccupationType Type = EOccupationType.Npc)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINpcOccupationData(builder);
	}

	public static void StartINpcOccupationData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EOccupationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INpcOccupationData> EndINpcOccupationData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcOccupationData>(builder.EndTable());
	}

	public INpcOccupationDataT UnPack()
	{
		INpcOccupationDataT npcOccupationDataT = new INpcOccupationDataT();
		UnPackTo(npcOccupationDataT);
		return npcOccupationDataT;
	}

	public void UnPackTo(INpcOccupationDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INpcOccupationData> Pack(FlatBufferBuilder builder, INpcOccupationDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcOccupationData(builder, _o.Type);
	}
}
