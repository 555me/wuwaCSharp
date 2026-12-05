using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHoldCfg : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IHoldingTrackTarget? TrackTarget
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IHoldingTrackTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHoldCfg GetRootAsIHoldCfg(ByteBuffer _bb)
	{
		return GetRootAsIHoldCfg(_bb, default);
	}

	public static IHoldCfg GetRootAsIHoldCfg(ByteBuffer _bb, IHoldCfg obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHoldCfg __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHoldCfg> CreateIHoldCfg(FlatBufferBuilder builder, Offset<IHoldingTrackTarget> TrackTargetOffset = default(Offset<IHoldingTrackTarget>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddTrackTarget(builder, TrackTargetOffset);
		return EndIHoldCfg(builder);
	}

	public static void StartIHoldCfg(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddTrackTarget(FlatBufferBuilder builder, Offset<IHoldingTrackTarget> trackTargetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, trackTargetOffset.Value, 0);
	}

	public static Offset<IHoldCfg> EndIHoldCfg(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHoldCfg>(builder.EndTable());
	}

	public IHoldCfgT UnPack()
	{
		IHoldCfgT holdCfgT = new IHoldCfgT();
		UnPackTo(holdCfgT);
		return holdCfgT;
	}

	public void UnPackTo(IHoldCfgT _o)
	{
		_o.TrackTarget = (TrackTarget.HasValue ? TrackTarget.Value.UnPack() : null);
	}

	public static Offset<IHoldCfg> Pack(FlatBufferBuilder builder, IHoldCfgT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IHoldingTrackTarget> trackTargetOffset = ((_o.TrackTarget == null) ? default(Offset<IHoldingTrackTarget>) : IHoldingTrackTarget.Pack(builder, _o.TrackTarget));
		return CreateIHoldCfg(builder, trackTargetOffset);
	}
}
