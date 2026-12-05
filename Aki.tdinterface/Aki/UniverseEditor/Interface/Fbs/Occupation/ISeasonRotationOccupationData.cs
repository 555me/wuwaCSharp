using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct ISeasonRotationOccupationData : IFlatbufferObject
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

	public static ISeasonRotationOccupationData GetRootAsISeasonRotationOccupationData(ByteBuffer _bb)
	{
		return GetRootAsISeasonRotationOccupationData(_bb, default);
	}

	public static ISeasonRotationOccupationData GetRootAsISeasonRotationOccupationData(ByteBuffer _bb, ISeasonRotationOccupationData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISeasonRotationOccupationData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISeasonRotationOccupationData> CreateISeasonRotationOccupationData(FlatBufferBuilder builder, EOccupationType Type = EOccupationType.Npc)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISeasonRotationOccupationData(builder);
	}

	public static void StartISeasonRotationOccupationData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EOccupationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISeasonRotationOccupationData> EndISeasonRotationOccupationData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISeasonRotationOccupationData>(builder.EndTable());
	}

	public ISeasonRotationOccupationDataT UnPack()
	{
		ISeasonRotationOccupationDataT seasonRotationOccupationDataT = new ISeasonRotationOccupationDataT();
		UnPackTo(seasonRotationOccupationDataT);
		return seasonRotationOccupationDataT;
	}

	public void UnPackTo(ISeasonRotationOccupationDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISeasonRotationOccupationData> Pack(FlatBufferBuilder builder, ISeasonRotationOccupationDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISeasonRotationOccupationData(builder, _o.Type);
	}
}
