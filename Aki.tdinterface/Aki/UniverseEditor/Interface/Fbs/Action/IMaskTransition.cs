using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMaskTransition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelSequenceTransition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelSequenceTransition.Camera;
			}
			return (ELevelSequenceTransition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Duration
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ETransitionMask Mask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ETransitionMask.BlackMask;
			}
			return (ETransitionMask)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IEaseData? FadeIn
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IEaseData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEaseData? FadeOut
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IEaseData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IMaskTransition GetRootAsIMaskTransition(ByteBuffer _bb)
	{
		return GetRootAsIMaskTransition(_bb, default);
	}

	public static IMaskTransition GetRootAsIMaskTransition(ByteBuffer _bb, IMaskTransition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMaskTransition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMaskTransition> CreateIMaskTransition(FlatBufferBuilder builder, ELevelSequenceTransition Type = ELevelSequenceTransition.Camera, float Duration = 0f, ETransitionMask Mask = ETransitionMask.BlackMask, Offset<IEaseData> FadeInOffset = default(Offset<IEaseData>), Offset<IEaseData> FadeOutOffset = default(Offset<IEaseData>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddFadeOut(builder, FadeOutOffset);
		AddFadeIn(builder, FadeInOffset);
		AddDuration(builder, Duration);
		AddNullMask(builder, NullMask);
		AddMask(builder, Mask);
		AddType(builder, Type);
		return EndIMaskTransition(builder);
	}

	public static void StartIMaskTransition(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelSequenceTransition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(1, duration, 0.0);
	}

	public static void AddMask(FlatBufferBuilder builder, ETransitionMask mask)
	{
		builder.AddByte(2, (byte)mask, (byte)0);
	}

	public static void AddFadeIn(FlatBufferBuilder builder, Offset<IEaseData> fadeInOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, fadeInOffset.Value, 0);
	}

	public static void AddFadeOut(FlatBufferBuilder builder, Offset<IEaseData> fadeOutOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, fadeOutOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IMaskTransition> EndIMaskTransition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMaskTransition>(builder.EndTable());
	}

	public IMaskTransitionT UnPack()
	{
		IMaskTransitionT maskTransitionT = new IMaskTransitionT();
		UnPackTo(maskTransitionT);
		return maskTransitionT;
	}

	public void UnPackTo(IMaskTransitionT _o)
	{
		_o.Type = Type;
		_o.Duration = Duration;
		_o.Mask = Mask;
		_o.FadeIn = (FadeIn.HasValue ? FadeIn.Value.UnPack() : null);
		_o.FadeOut = (FadeOut.HasValue ? FadeOut.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IMaskTransition> Pack(FlatBufferBuilder builder, IMaskTransitionT _o)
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
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEaseData> fadeInOffset = ((_o.FadeIn == null) ? default(Offset<IEaseData>) : IEaseData.Pack(builder, _o.FadeIn));
		Offset<IEaseData> fadeOutOffset = ((_o.FadeOut == null) ? default(Offset<IEaseData>) : IEaseData.Pack(builder, _o.FadeOut));
		return CreateIMaskTransition(builder, _o.Type, _o.Duration, _o.Mask, fadeInOffset, fadeOutOffset, _o.NullMask);
	}
}
