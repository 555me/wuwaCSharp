using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayWalkingOverlayRenderMontage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public IMontageId? OverlapMontageId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float LoopDuration
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int RepeatTimes
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static IPlayWalkingOverlayRenderMontage GetRootAsIPlayWalkingOverlayRenderMontage(ByteBuffer _bb)
	{
		return GetRootAsIPlayWalkingOverlayRenderMontage(_bb, default);
	}

	public static IPlayWalkingOverlayRenderMontage GetRootAsIPlayWalkingOverlayRenderMontage(ByteBuffer _bb, IPlayWalkingOverlayRenderMontage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayWalkingOverlayRenderMontage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayWalkingOverlayRenderMontage> CreateIPlayWalkingOverlayRenderMontage(FlatBufferBuilder builder, int EntityId = 0, Offset<IMontageId> OverlapMontageIdOffset = default(Offset<IMontageId>), float LoopDuration = 0f, int RepeatTimes = 0, byte NullMask = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddRepeatTimes(builder, RepeatTimes);
		AddLoopDuration(builder, LoopDuration);
		AddOverlapMontageId(builder, OverlapMontageIdOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		return EndIPlayWalkingOverlayRenderMontage(builder);
	}

	public static void StartIPlayWalkingOverlayRenderMontage(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddOverlapMontageId(FlatBufferBuilder builder, Offset<IMontageId> overlapMontageIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, overlapMontageIdOffset.Value, 0);
	}

	public static void AddLoopDuration(FlatBufferBuilder builder, float loopDuration)
	{
		builder.AddFloat(2, loopDuration, 0.0);
	}

	public static void AddRepeatTimes(FlatBufferBuilder builder, int repeatTimes)
	{
		builder.AddInt(3, repeatTimes, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPlayWalkingOverlayRenderMontage> EndIPlayWalkingOverlayRenderMontage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayWalkingOverlayRenderMontage>(builder.EndTable());
	}

	public IPlayWalkingOverlayRenderMontageT UnPack()
	{
		IPlayWalkingOverlayRenderMontageT playWalkingOverlayRenderMontageT = new IPlayWalkingOverlayRenderMontageT();
		UnPackTo(playWalkingOverlayRenderMontageT);
		return playWalkingOverlayRenderMontageT;
	}

	public void UnPackTo(IPlayWalkingOverlayRenderMontageT _o)
	{
		_o.EntityId = EntityId;
		_o.OverlapMontageId = (OverlapMontageId.HasValue ? OverlapMontageId.Value.UnPack() : null);
		_o.LoopDuration = LoopDuration;
		_o.RepeatTimes = RepeatTimes;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayWalkingOverlayRenderMontage> Pack(FlatBufferBuilder builder, IPlayWalkingOverlayRenderMontageT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMontageId> overlapMontageIdOffset = ((_o.OverlapMontageId == null) ? default(Offset<IMontageId>) : IMontageId.Pack(builder, _o.OverlapMontageId));
		return CreateIPlayWalkingOverlayRenderMontage(builder, _o.EntityId, overlapMontageIdOffset, _o.LoopDuration, _o.RepeatTimes, _o.NullMask);
	}
}
