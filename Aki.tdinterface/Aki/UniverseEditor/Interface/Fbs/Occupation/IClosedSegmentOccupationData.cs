using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct IClosedSegmentOccupationData : IFlatbufferObject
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

	public static IClosedSegmentOccupationData GetRootAsIClosedSegmentOccupationData(ByteBuffer _bb)
	{
		return GetRootAsIClosedSegmentOccupationData(_bb, default);
	}

	public static IClosedSegmentOccupationData GetRootAsIClosedSegmentOccupationData(ByteBuffer _bb, IClosedSegmentOccupationData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClosedSegmentOccupationData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClosedSegmentOccupationData> CreateIClosedSegmentOccupationData(FlatBufferBuilder builder, EOccupationType Type = EOccupationType.Npc)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClosedSegmentOccupationData(builder);
	}

	public static void StartIClosedSegmentOccupationData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EOccupationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClosedSegmentOccupationData> EndIClosedSegmentOccupationData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClosedSegmentOccupationData>(builder.EndTable());
	}

	public IClosedSegmentOccupationDataT UnPack()
	{
		IClosedSegmentOccupationDataT closedSegmentOccupationDataT = new IClosedSegmentOccupationDataT();
		UnPackTo(closedSegmentOccupationDataT);
		return closedSegmentOccupationDataT;
	}

	public void UnPackTo(IClosedSegmentOccupationDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClosedSegmentOccupationData> Pack(FlatBufferBuilder builder, IClosedSegmentOccupationDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClosedSegmentOccupationData(builder, _o.Type);
	}
}
