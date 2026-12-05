using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMovieModeFadeOutMaskConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsEnableMask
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

	public float TransitionTime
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IMovieModeFadeOutMaskConfig GetRootAsIMovieModeFadeOutMaskConfig(ByteBuffer _bb)
	{
		return GetRootAsIMovieModeFadeOutMaskConfig(_bb, default);
	}

	public static IMovieModeFadeOutMaskConfig GetRootAsIMovieModeFadeOutMaskConfig(ByteBuffer _bb, IMovieModeFadeOutMaskConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMovieModeFadeOutMaskConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMovieModeFadeOutMaskConfig> CreateIMovieModeFadeOutMaskConfig(FlatBufferBuilder builder, bool IsEnableMask = false, float TransitionTime = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTransitionTime(builder, TransitionTime);
		AddNullMask(builder, NullMask);
		AddIsEnableMask(builder, IsEnableMask);
		return EndIMovieModeFadeOutMaskConfig(builder);
	}

	public static void StartIMovieModeFadeOutMaskConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddIsEnableMask(FlatBufferBuilder builder, bool isEnableMask)
	{
		builder.AddBool(0, isEnableMask, false);
	}

	public static void AddTransitionTime(FlatBufferBuilder builder, float transitionTime)
	{
		builder.AddFloat(1, transitionTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IMovieModeFadeOutMaskConfig> EndIMovieModeFadeOutMaskConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMovieModeFadeOutMaskConfig>(builder.EndTable());
	}

	public IMovieModeFadeOutMaskConfigT UnPack()
	{
		IMovieModeFadeOutMaskConfigT movieModeFadeOutMaskConfigT = new IMovieModeFadeOutMaskConfigT();
		UnPackTo(movieModeFadeOutMaskConfigT);
		return movieModeFadeOutMaskConfigT;
	}

	public void UnPackTo(IMovieModeFadeOutMaskConfigT _o)
	{
		_o.IsEnableMask = IsEnableMask;
		_o.TransitionTime = TransitionTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IMovieModeFadeOutMaskConfig> Pack(FlatBufferBuilder builder, IMovieModeFadeOutMaskConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMovieModeFadeOutMaskConfig(builder, _o.IsEnableMask, _o.TransitionTime, _o.NullMask);
	}
}
