using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPhotographCameraCheckBlurIntensity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhotographCameraCheckType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhotographCameraCheckType.CameraTemplate;
			}
			return (EPhotographCameraCheckType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MinBlurIntensity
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

	public int MaxBlurIntensity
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhotographCameraCheckBlurIntensity GetRootAsIPhotographCameraCheckBlurIntensity(ByteBuffer _bb)
	{
		return GetRootAsIPhotographCameraCheckBlurIntensity(_bb, default);
	}

	public static IPhotographCameraCheckBlurIntensity GetRootAsIPhotographCameraCheckBlurIntensity(ByteBuffer _bb, IPhotographCameraCheckBlurIntensity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographCameraCheckBlurIntensity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotographCameraCheckBlurIntensity> CreateIPhotographCameraCheckBlurIntensity(FlatBufferBuilder builder, EPhotographCameraCheckType Type = EPhotographCameraCheckType.CameraTemplate, int MinBlurIntensity = 0, int MaxBlurIntensity = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMaxBlurIntensity(builder, MaxBlurIntensity);
		AddMinBlurIntensity(builder, MinBlurIntensity);
		AddType(builder, Type);
		return EndIPhotographCameraCheckBlurIntensity(builder);
	}

	public static void StartIPhotographCameraCheckBlurIntensity(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotographCameraCheckType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMinBlurIntensity(FlatBufferBuilder builder, int minBlurIntensity)
	{
		builder.AddInt(1, minBlurIntensity, 0);
	}

	public static void AddMaxBlurIntensity(FlatBufferBuilder builder, int maxBlurIntensity)
	{
		builder.AddInt(2, maxBlurIntensity, 0);
	}

	public static Offset<IPhotographCameraCheckBlurIntensity> EndIPhotographCameraCheckBlurIntensity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographCameraCheckBlurIntensity>(builder.EndTable());
	}

	public IPhotographCameraCheckBlurIntensityT UnPack()
	{
		IPhotographCameraCheckBlurIntensityT photographCameraCheckBlurIntensityT = new IPhotographCameraCheckBlurIntensityT();
		UnPackTo(photographCameraCheckBlurIntensityT);
		return photographCameraCheckBlurIntensityT;
	}

	public void UnPackTo(IPhotographCameraCheckBlurIntensityT _o)
	{
		_o.Type = Type;
		_o.MinBlurIntensity = MinBlurIntensity;
		_o.MaxBlurIntensity = MaxBlurIntensity;
	}

	public static Offset<IPhotographCameraCheckBlurIntensity> Pack(FlatBufferBuilder builder, IPhotographCameraCheckBlurIntensityT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhotographCameraCheckBlurIntensity(builder, _o.Type, _o.MinBlurIntensity, _o.MaxBlurIntensity);
	}
}
