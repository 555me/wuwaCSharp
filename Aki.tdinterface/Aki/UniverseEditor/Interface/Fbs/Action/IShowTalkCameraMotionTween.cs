using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowTalkCameraMotionTween : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowTalkCameraMotionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowTalkCameraMotionType.Preset;
			}
			return (EShowTalkCameraMotionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICameraParams? Start
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICameraParams? End
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Duration
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public EEaseType EaseType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EEaseType.Linear;
			}
			return (EEaseType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IFlowCameraShake? CamShake
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowCameraShake).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IShowTalkCameraMotionTween GetRootAsIShowTalkCameraMotionTween(ByteBuffer _bb)
	{
		return GetRootAsIShowTalkCameraMotionTween(_bb, default);
	}

	public static IShowTalkCameraMotionTween GetRootAsIShowTalkCameraMotionTween(ByteBuffer _bb, IShowTalkCameraMotionTween obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTalkCameraMotionTween __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowTalkCameraMotionTween> CreateIShowTalkCameraMotionTween(FlatBufferBuilder builder, EShowTalkCameraMotionType Type = EShowTalkCameraMotionType.Preset, Offset<ICameraParams> StartOffset = default(Offset<ICameraParams>), Offset<ICameraParams> EndOffset = default(Offset<ICameraParams>), float Duration = 0f, EEaseType EaseType = EEaseType.Linear, Offset<IFlowCameraShake> CamShakeOffset = default(Offset<IFlowCameraShake>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddCamShake(builder, CamShakeOffset);
		AddDuration(builder, Duration);
		AddEnd(builder, EndOffset);
		AddStart(builder, StartOffset);
		AddNullMask(builder, NullMask);
		AddEaseType(builder, EaseType);
		AddType(builder, Type);
		return EndIShowTalkCameraMotionTween(builder);
	}

	public static void StartIShowTalkCameraMotionTween(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EShowTalkCameraMotionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStart(FlatBufferBuilder builder, Offset<ICameraParams> startOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, startOffset.Value, 0);
	}

	public static void AddEnd(FlatBufferBuilder builder, Offset<ICameraParams> endOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, endOffset.Value, 0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(3, duration, 0.0);
	}

	public static void AddEaseType(FlatBufferBuilder builder, EEaseType easeType)
	{
		builder.AddByte(4, (byte)easeType, (byte)0);
	}

	public static void AddCamShake(FlatBufferBuilder builder, Offset<IFlowCameraShake> camShakeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, camShakeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IShowTalkCameraMotionTween> EndIShowTalkCameraMotionTween(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTalkCameraMotionTween>(builder.EndTable());
	}

	public IShowTalkCameraMotionTweenT UnPack()
	{
		IShowTalkCameraMotionTweenT showTalkCameraMotionTweenT = new IShowTalkCameraMotionTweenT();
		UnPackTo(showTalkCameraMotionTweenT);
		return showTalkCameraMotionTweenT;
	}

	public void UnPackTo(IShowTalkCameraMotionTweenT _o)
	{
		_o.Type = Type;
		_o.Start = (Start.HasValue ? Start.Value.UnPack() : null);
		_o.End = (End.HasValue ? End.Value.UnPack() : null);
		_o.Duration = Duration;
		_o.EaseType = EaseType;
		_o.CamShake = (CamShake.HasValue ? CamShake.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IShowTalkCameraMotionTween> Pack(FlatBufferBuilder builder, IShowTalkCameraMotionTweenT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICameraParams> startOffset = ((_o.Start == null) ? default(Offset<ICameraParams>) : ICameraParams.Pack(builder, _o.Start));
		Offset<ICameraParams> endOffset = ((_o.End == null) ? default(Offset<ICameraParams>) : ICameraParams.Pack(builder, _o.End));
		Offset<IFlowCameraShake> camShakeOffset = ((_o.CamShake == null) ? default(Offset<IFlowCameraShake>) : IFlowCameraShake.Pack(builder, _o.CamShake));
		return CreateIShowTalkCameraMotionTween(builder, _o.Type, startOffset, endOffset, _o.Duration, _o.EaseType, camShakeOffset, _o.NullMask);
	}
}
