using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckTrackMoonPopularity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Popularity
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

	public static ICheckTrackMoonPopularity GetRootAsICheckTrackMoonPopularity(ByteBuffer _bb)
	{
		return GetRootAsICheckTrackMoonPopularity(_bb, default);
	}

	public static ICheckTrackMoonPopularity GetRootAsICheckTrackMoonPopularity(ByteBuffer _bb, ICheckTrackMoonPopularity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckTrackMoonPopularity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckTrackMoonPopularity> CreateICheckTrackMoonPopularity(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, ECompare Compare = ECompare.Eq, int Popularity = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPopularity(builder, Popularity);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckTrackMoonPopularity(builder);
	}

	public static void StartICheckTrackMoonPopularity(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddPopularity(FlatBufferBuilder builder, int popularity)
	{
		builder.AddInt(2, popularity, 0);
	}

	public static Offset<ICheckTrackMoonPopularity> EndICheckTrackMoonPopularity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckTrackMoonPopularity>(builder.EndTable());
	}

	public ICheckTrackMoonPopularityT UnPack()
	{
		ICheckTrackMoonPopularityT checkTrackMoonPopularityT = new ICheckTrackMoonPopularityT();
		UnPackTo(checkTrackMoonPopularityT);
		return checkTrackMoonPopularityT;
	}

	public void UnPackTo(ICheckTrackMoonPopularityT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.Popularity = Popularity;
	}

	public static Offset<ICheckTrackMoonPopularity> Pack(FlatBufferBuilder builder, ICheckTrackMoonPopularityT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckTrackMoonPopularity(builder, _o.Type, _o.Compare, _o.Popularity);
	}
}
