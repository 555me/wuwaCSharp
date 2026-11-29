using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayWalkingOverlayMontage : IFlatbufferObject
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

	public int OverlapMontageId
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

	public static IPlayWalkingOverlayMontage GetRootAsIPlayWalkingOverlayMontage(ByteBuffer _bb)
	{
		return GetRootAsIPlayWalkingOverlayMontage(_bb, default);
	}

	public static IPlayWalkingOverlayMontage GetRootAsIPlayWalkingOverlayMontage(ByteBuffer _bb, IPlayWalkingOverlayMontage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayWalkingOverlayMontage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayWalkingOverlayMontage> CreateIPlayWalkingOverlayMontage(FlatBufferBuilder builder, int EntityId = 0, int OverlapMontageId = 0, float LoopDuration = 0f, int RepeatTimes = 0, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddRepeatTimes(builder, RepeatTimes);
		AddLoopDuration(builder, LoopDuration);
		AddOverlapMontageId(builder, OverlapMontageId);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		return EndIPlayWalkingOverlayMontage(builder);
	}

	public static void StartIPlayWalkingOverlayMontage(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddOverlapMontageId(FlatBufferBuilder builder, int overlapMontageId)
	{
		builder.AddInt(1, overlapMontageId, 0);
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

	public static Offset<IPlayWalkingOverlayMontage> EndIPlayWalkingOverlayMontage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayWalkingOverlayMontage>(builder.EndTable());
	}

	public IPlayWalkingOverlayMontageT UnPack()
	{
		IPlayWalkingOverlayMontageT playWalkingOverlayMontageT = new IPlayWalkingOverlayMontageT();
		UnPackTo(playWalkingOverlayMontageT);
		return playWalkingOverlayMontageT;
	}

	public void UnPackTo(IPlayWalkingOverlayMontageT _o)
	{
		_o.EntityId = EntityId;
		_o.OverlapMontageId = OverlapMontageId;
		_o.LoopDuration = LoopDuration;
		_o.RepeatTimes = RepeatTimes;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayWalkingOverlayMontage> Pack(FlatBufferBuilder builder, IPlayWalkingOverlayMontageT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayWalkingOverlayMontage(builder, _o.EntityId, _o.OverlapMontageId, _o.LoopDuration, _o.RepeatTimes, _o.NullMask);
	}
}
