using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableFuncConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float DelayDuration
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool IsEnableEsc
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

	public bool IsEnablePhoto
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IEnableFuncConfig GetRootAsIEnableFuncConfig(ByteBuffer _bb)
	{
		return GetRootAsIEnableFuncConfig(_bb, default);
	}

	public static IEnableFuncConfig GetRootAsIEnableFuncConfig(ByteBuffer _bb, IEnableFuncConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableFuncConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableFuncConfig> CreateIEnableFuncConfig(FlatBufferBuilder builder, float DelayDuration = 0f, bool IsEnableEsc = false, bool IsEnablePhoto = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDelayDuration(builder, DelayDuration);
		AddNullMask(builder, NullMask);
		AddIsEnablePhoto(builder, IsEnablePhoto);
		AddIsEnableEsc(builder, IsEnableEsc);
		return EndIEnableFuncConfig(builder);
	}

	public static void StartIEnableFuncConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDelayDuration(FlatBufferBuilder builder, float delayDuration)
	{
		builder.AddFloat(0, delayDuration, 0.0);
	}

	public static void AddIsEnableEsc(FlatBufferBuilder builder, bool isEnableEsc)
	{
		builder.AddBool(1, isEnableEsc, false);
	}

	public static void AddIsEnablePhoto(FlatBufferBuilder builder, bool isEnablePhoto)
	{
		builder.AddBool(2, isEnablePhoto, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IEnableFuncConfig> EndIEnableFuncConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableFuncConfig>(builder.EndTable());
	}

	public IEnableFuncConfigT UnPack()
	{
		IEnableFuncConfigT enableFuncConfigT = new IEnableFuncConfigT();
		UnPackTo(enableFuncConfigT);
		return enableFuncConfigT;
	}

	public void UnPackTo(IEnableFuncConfigT _o)
	{
		_o.DelayDuration = DelayDuration;
		_o.IsEnableEsc = IsEnableEsc;
		_o.IsEnablePhoto = IsEnablePhoto;
		_o.NullMask = NullMask;
	}

	public static Offset<IEnableFuncConfig> Pack(FlatBufferBuilder builder, IEnableFuncConfigT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableFuncConfig(builder, _o.DelayDuration, _o.IsEnableEsc, _o.IsEnablePhoto, _o.NullMask);
	}
}
