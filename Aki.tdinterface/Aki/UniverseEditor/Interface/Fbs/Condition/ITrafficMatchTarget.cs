using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ITrafficMatchTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool MatchPlayer
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ITrafficMatchTargetByEntityLogic? MatchTargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITrafficMatchTargetByEntityLogic).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrafficMatchTarget GetRootAsITrafficMatchTarget(ByteBuffer _bb)
	{
		return GetRootAsITrafficMatchTarget(_bb, default);
	}

	public static ITrafficMatchTarget GetRootAsITrafficMatchTarget(ByteBuffer _bb, ITrafficMatchTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrafficMatchTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrafficMatchTarget> CreateITrafficMatchTarget(FlatBufferBuilder builder, bool MatchPlayer = false, Offset<ITrafficMatchTargetByEntityLogic> MatchTargetTypeOffset = default(Offset<ITrafficMatchTargetByEntityLogic>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMatchTargetType(builder, MatchTargetTypeOffset);
		AddMatchPlayer(builder, MatchPlayer);
		return EndITrafficMatchTarget(builder);
	}

	public static void StartITrafficMatchTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMatchPlayer(FlatBufferBuilder builder, bool matchPlayer)
	{
		builder.AddBool(0, matchPlayer, false);
	}

	public static void AddMatchTargetType(FlatBufferBuilder builder, Offset<ITrafficMatchTargetByEntityLogic> matchTargetTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, matchTargetTypeOffset.Value, 0);
	}

	public static Offset<ITrafficMatchTarget> EndITrafficMatchTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrafficMatchTarget>(builder.EndTable());
	}

	public ITrafficMatchTargetT UnPack()
	{
		ITrafficMatchTargetT trafficMatchTargetT = new ITrafficMatchTargetT();
		UnPackTo(trafficMatchTargetT);
		return trafficMatchTargetT;
	}

	public void UnPackTo(ITrafficMatchTargetT _o)
	{
		_o.MatchPlayer = MatchPlayer;
		_o.MatchTargetType = (MatchTargetType.HasValue ? MatchTargetType.Value.UnPack() : null);
	}

	public static Offset<ITrafficMatchTarget> Pack(FlatBufferBuilder builder, ITrafficMatchTargetT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITrafficMatchTargetByEntityLogic> matchTargetTypeOffset = ((_o.MatchTargetType == null) ? default(Offset<ITrafficMatchTargetByEntityLogic>) : ITrafficMatchTargetByEntityLogic.Pack(builder, _o.MatchTargetType));
		return CreateITrafficMatchTarget(builder, _o.MatchPlayer, matchTargetTypeOffset);
	}
}
