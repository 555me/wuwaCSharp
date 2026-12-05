using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayRegisteredMontageRender : IFlatbufferObject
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

	public bool IsOverlayMontage
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IMontageId? MontageId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FaceExpressionId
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

	public float LoopDuration
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool KeepMontageWhenEnd
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool KeepMontageAfterFlow
	{
		get
		{
			int num = __p.__offset(18);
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
			int num = __p.__offset(20);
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

	public static IPlayRegisteredMontageRender GetRootAsIPlayRegisteredMontageRender(ByteBuffer _bb)
	{
		return GetRootAsIPlayRegisteredMontageRender(_bb, default);
	}

	public static IPlayRegisteredMontageRender GetRootAsIPlayRegisteredMontageRender(ByteBuffer _bb, IPlayRegisteredMontageRender obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayRegisteredMontageRender __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayRegisteredMontageRender> CreateIPlayRegisteredMontageRender(FlatBufferBuilder builder, int EntityId = 0, bool IsOverlayMontage = false, Offset<IMontageId> MontageIdOffset = default(Offset<IMontageId>), int FaceExpressionId = 0, float LoopDuration = 0f, int RepeatTimes = 0, bool KeepMontageWhenEnd = false, bool KeepMontageAfterFlow = false, byte NullMask = 0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddRepeatTimes(builder, RepeatTimes);
		AddLoopDuration(builder, LoopDuration);
		AddFaceExpressionId(builder, FaceExpressionId);
		AddMontageId(builder, MontageIdOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddKeepMontageAfterFlow(builder, KeepMontageAfterFlow);
		AddKeepMontageWhenEnd(builder, KeepMontageWhenEnd);
		AddIsOverlayMontage(builder, IsOverlayMontage);
		return EndIPlayRegisteredMontageRender(builder);
	}

	public static void StartIPlayRegisteredMontageRender(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddIsOverlayMontage(FlatBufferBuilder builder, bool isOverlayMontage)
	{
		builder.AddBool(1, isOverlayMontage, false);
	}

	public static void AddMontageId(FlatBufferBuilder builder, Offset<IMontageId> montageIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, montageIdOffset.Value, 0);
	}

	public static void AddFaceExpressionId(FlatBufferBuilder builder, int faceExpressionId)
	{
		builder.AddInt(3, faceExpressionId, 0);
	}

	public static void AddLoopDuration(FlatBufferBuilder builder, float loopDuration)
	{
		builder.AddFloat(4, loopDuration, 0.0);
	}

	public static void AddRepeatTimes(FlatBufferBuilder builder, int repeatTimes)
	{
		builder.AddInt(5, repeatTimes, 0);
	}

	public static void AddKeepMontageWhenEnd(FlatBufferBuilder builder, bool keepMontageWhenEnd)
	{
		builder.AddBool(6, keepMontageWhenEnd, false);
	}

	public static void AddKeepMontageAfterFlow(FlatBufferBuilder builder, bool keepMontageAfterFlow)
	{
		builder.AddBool(7, keepMontageAfterFlow, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IPlayRegisteredMontageRender> EndIPlayRegisteredMontageRender(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayRegisteredMontageRender>(builder.EndTable());
	}

	public IPlayRegisteredMontageRenderT UnPack()
	{
		IPlayRegisteredMontageRenderT playRegisteredMontageRenderT = new IPlayRegisteredMontageRenderT();
		UnPackTo(playRegisteredMontageRenderT);
		return playRegisteredMontageRenderT;
	}

	public void UnPackTo(IPlayRegisteredMontageRenderT _o)
	{
		_o.EntityId = EntityId;
		_o.IsOverlayMontage = IsOverlayMontage;
		_o.MontageId = (MontageId.HasValue ? MontageId.Value.UnPack() : null);
		_o.FaceExpressionId = FaceExpressionId;
		_o.LoopDuration = LoopDuration;
		_o.RepeatTimes = RepeatTimes;
		_o.KeepMontageWhenEnd = KeepMontageWhenEnd;
		_o.KeepMontageAfterFlow = KeepMontageAfterFlow;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayRegisteredMontageRender> Pack(FlatBufferBuilder builder, IPlayRegisteredMontageRenderT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMontageId> montageIdOffset = ((_o.MontageId == null) ? default(Offset<IMontageId>) : IMontageId.Pack(builder, _o.MontageId));
		return CreateIPlayRegisteredMontageRender(builder, _o.EntityId, _o.IsOverlayMontage, montageIdOffset, _o.FaceExpressionId, _o.LoopDuration, _o.RepeatTimes, _o.KeepMontageWhenEnd, _o.KeepMontageAfterFlow, _o.NullMask);
	}
}
