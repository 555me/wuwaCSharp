using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ILevelPlayTrackRadius : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TrackRadius
	{
		get
		{
			int num = __p.__offset(4);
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

	public static ILevelPlayTrackRadius GetRootAsILevelPlayTrackRadius(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayTrackRadius(_bb, default);
	}

	public static ILevelPlayTrackRadius GetRootAsILevelPlayTrackRadius(ByteBuffer _bb, ILevelPlayTrackRadius obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayTrackRadius __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelPlayTrackRadius> CreateILevelPlayTrackRadius(FlatBufferBuilder builder, int TrackRadius = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddTrackRadius(builder, TrackRadius);
		return EndILevelPlayTrackRadius(builder);
	}

	public static void StartILevelPlayTrackRadius(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddTrackRadius(FlatBufferBuilder builder, int trackRadius)
	{
		builder.AddInt(0, trackRadius, 0);
	}

	public static Offset<ILevelPlayTrackRadius> EndILevelPlayTrackRadius(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayTrackRadius>(builder.EndTable());
	}

	public ILevelPlayTrackRadiusT UnPack()
	{
		ILevelPlayTrackRadiusT levelPlayTrackRadiusT = new ILevelPlayTrackRadiusT();
		UnPackTo(levelPlayTrackRadiusT);
		return levelPlayTrackRadiusT;
	}

	public void UnPackTo(ILevelPlayTrackRadiusT _o)
	{
		_o.TrackRadius = TrackRadius;
	}

	public static Offset<ILevelPlayTrackRadius> Pack(FlatBufferBuilder builder, ILevelPlayTrackRadiusT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevelPlayTrackRadius(builder, _o.TrackRadius);
	}
}
