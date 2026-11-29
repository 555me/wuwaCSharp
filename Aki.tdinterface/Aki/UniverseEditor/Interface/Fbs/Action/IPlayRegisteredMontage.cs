using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayRegisteredMontage : IFlatbufferObject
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

	public int MontageId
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

	public bool IsOverlayMontage
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsAbpMontage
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

	public int FaceExpressionId
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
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
			int num = __p.__offset(20);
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
			int num = __p.__offset(22);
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

	public static IPlayRegisteredMontage GetRootAsIPlayRegisteredMontage(ByteBuffer _bb)
	{
		return GetRootAsIPlayRegisteredMontage(_bb, default);
	}

	public static IPlayRegisteredMontage GetRootAsIPlayRegisteredMontage(ByteBuffer _bb, IPlayRegisteredMontage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayRegisteredMontage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayRegisteredMontage> CreateIPlayRegisteredMontage(FlatBufferBuilder builder, int EntityId = 0, int MontageId = 0, bool IsOverlayMontage = false, bool IsAbpMontage = false, int FaceExpressionId = 0, float LoopDuration = 0f, int RepeatTimes = 0, bool KeepMontageWhenEnd = false, bool KeepMontageAfterFlow = false, byte NullMask = 0)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddRepeatTimes(builder, RepeatTimes);
		AddLoopDuration(builder, LoopDuration);
		AddFaceExpressionId(builder, FaceExpressionId);
		AddMontageId(builder, MontageId);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddKeepMontageAfterFlow(builder, KeepMontageAfterFlow);
		AddKeepMontageWhenEnd(builder, KeepMontageWhenEnd);
		AddIsAbpMontage(builder, IsAbpMontage);
		AddIsOverlayMontage(builder, IsOverlayMontage);
		return EndIPlayRegisteredMontage(builder);
	}

	public static void StartIPlayRegisteredMontage(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddMontageId(FlatBufferBuilder builder, int montageId)
	{
		builder.AddInt(1, montageId, 0);
	}

	public static void AddIsOverlayMontage(FlatBufferBuilder builder, bool isOverlayMontage)
	{
		builder.AddBool(2, isOverlayMontage, false);
	}

	public static void AddIsAbpMontage(FlatBufferBuilder builder, bool isAbpMontage)
	{
		builder.AddBool(3, isAbpMontage, false);
	}

	public static void AddFaceExpressionId(FlatBufferBuilder builder, int faceExpressionId)
	{
		builder.AddInt(4, faceExpressionId, 0);
	}

	public static void AddLoopDuration(FlatBufferBuilder builder, float loopDuration)
	{
		builder.AddFloat(5, loopDuration, 0.0);
	}

	public static void AddRepeatTimes(FlatBufferBuilder builder, int repeatTimes)
	{
		builder.AddInt(6, repeatTimes, 0);
	}

	public static void AddKeepMontageWhenEnd(FlatBufferBuilder builder, bool keepMontageWhenEnd)
	{
		builder.AddBool(7, keepMontageWhenEnd, false);
	}

	public static void AddKeepMontageAfterFlow(FlatBufferBuilder builder, bool keepMontageAfterFlow)
	{
		builder.AddBool(8, keepMontageAfterFlow, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IPlayRegisteredMontage> EndIPlayRegisteredMontage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayRegisteredMontage>(builder.EndTable());
	}

	public IPlayRegisteredMontageT UnPack()
	{
		IPlayRegisteredMontageT playRegisteredMontageT = new IPlayRegisteredMontageT();
		UnPackTo(playRegisteredMontageT);
		return playRegisteredMontageT;
	}

	public void UnPackTo(IPlayRegisteredMontageT _o)
	{
		_o.EntityId = EntityId;
		_o.MontageId = MontageId;
		_o.IsOverlayMontage = IsOverlayMontage;
		_o.IsAbpMontage = IsAbpMontage;
		_o.FaceExpressionId = FaceExpressionId;
		_o.LoopDuration = LoopDuration;
		_o.RepeatTimes = RepeatTimes;
		_o.KeepMontageWhenEnd = KeepMontageWhenEnd;
		_o.KeepMontageAfterFlow = KeepMontageAfterFlow;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayRegisteredMontage> Pack(FlatBufferBuilder builder, IPlayRegisteredMontageT _o)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayRegisteredMontage(builder, _o.EntityId, _o.MontageId, _o.IsOverlayMontage, _o.IsAbpMontage, _o.FaceExpressionId, _o.LoopDuration, _o.RepeatTimes, _o.KeepMontageWhenEnd, _o.KeepMontageAfterFlow, _o.NullMask);
	}
}
