using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IOutOfRangeTrackTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? TrackPos
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Center
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Radius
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

	public bool OverrideChildNodeTrackTarget
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOutOfRangeTrackTarget GetRootAsIOutOfRangeTrackTarget(ByteBuffer _bb)
	{
		return GetRootAsIOutOfRangeTrackTarget(_bb, default);
	}

	public static IOutOfRangeTrackTarget GetRootAsIOutOfRangeTrackTarget(ByteBuffer _bb, IOutOfRangeTrackTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOutOfRangeTrackTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOutOfRangeTrackTarget> CreateIOutOfRangeTrackTarget(FlatBufferBuilder builder, Offset<IVectorInfo> TrackPosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> CenterOffset = default(Offset<IVectorInfo>), int Radius = 0, bool OverrideChildNodeTrackTarget = false, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddRadius(builder, Radius);
		AddCenter(builder, CenterOffset);
		AddTrackPos(builder, TrackPosOffset);
		AddNullMask(builder, NullMask);
		AddOverrideChildNodeTrackTarget(builder, OverrideChildNodeTrackTarget);
		return EndIOutOfRangeTrackTarget(builder);
	}

	public static void StartIOutOfRangeTrackTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddTrackPos(FlatBufferBuilder builder, Offset<IVectorInfo> trackPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, trackPosOffset.Value, 0);
	}

	public static void AddCenter(FlatBufferBuilder builder, Offset<IVectorInfo> centerOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, centerOffset.Value, 0);
	}

	public static void AddRadius(FlatBufferBuilder builder, int radius)
	{
		builder.AddInt(2, radius, 0);
	}

	public static void AddOverrideChildNodeTrackTarget(FlatBufferBuilder builder, bool overrideChildNodeTrackTarget)
	{
		builder.AddBool(3, overrideChildNodeTrackTarget, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IOutOfRangeTrackTarget> EndIOutOfRangeTrackTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOutOfRangeTrackTarget>(builder.EndTable());
	}

	public IOutOfRangeTrackTargetT UnPack()
	{
		IOutOfRangeTrackTargetT outOfRangeTrackTargetT = new IOutOfRangeTrackTargetT();
		UnPackTo(outOfRangeTrackTargetT);
		return outOfRangeTrackTargetT;
	}

	public void UnPackTo(IOutOfRangeTrackTargetT _o)
	{
		_o.TrackPos = (TrackPos.HasValue ? TrackPos.Value.UnPack() : null);
		_o.Center = (Center.HasValue ? Center.Value.UnPack() : null);
		_o.Radius = Radius;
		_o.OverrideChildNodeTrackTarget = OverrideChildNodeTrackTarget;
		_o.NullMask = NullMask;
	}

	public static Offset<IOutOfRangeTrackTarget> Pack(FlatBufferBuilder builder, IOutOfRangeTrackTargetT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> trackPosOffset = ((_o.TrackPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.TrackPos));
		Offset<IVectorInfo> centerOffset = ((_o.Center == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Center));
		return CreateIOutOfRangeTrackTarget(builder, trackPosOffset, centerOffset, _o.Radius, _o.OverrideChildNodeTrackTarget, _o.NullMask);
	}
}
