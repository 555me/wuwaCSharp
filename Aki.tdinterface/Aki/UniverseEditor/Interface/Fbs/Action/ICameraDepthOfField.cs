using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraDepthOfField : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Fstop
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

	public float Distance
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

	public float BlurAmount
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

	public float BlurRadius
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

	public static ICameraDepthOfField GetRootAsICameraDepthOfField(ByteBuffer _bb)
	{
		return GetRootAsICameraDepthOfField(_bb, default);
	}

	public static ICameraDepthOfField GetRootAsICameraDepthOfField(ByteBuffer _bb, ICameraDepthOfField obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraDepthOfField __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraDepthOfField> CreateICameraDepthOfField(FlatBufferBuilder builder, float Fstop = 0f, float Distance = 0f, float BlurAmount = 0f, float BlurRadius = 0f, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBlurRadius(builder, BlurRadius);
		AddBlurAmount(builder, BlurAmount);
		AddDistance(builder, Distance);
		AddFstop(builder, Fstop);
		AddNullMask(builder, NullMask);
		return EndICameraDepthOfField(builder);
	}

	public static void StartICameraDepthOfField(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddFstop(FlatBufferBuilder builder, float fstop)
	{
		builder.AddFloat(0, fstop, 0.0);
	}

	public static void AddDistance(FlatBufferBuilder builder, float distance)
	{
		builder.AddFloat(1, distance, 0.0);
	}

	public static void AddBlurAmount(FlatBufferBuilder builder, float blurAmount)
	{
		builder.AddFloat(2, blurAmount, 0.0);
	}

	public static void AddBlurRadius(FlatBufferBuilder builder, float blurRadius)
	{
		builder.AddFloat(3, blurRadius, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ICameraDepthOfField> EndICameraDepthOfField(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraDepthOfField>(builder.EndTable());
	}

	public ICameraDepthOfFieldT UnPack()
	{
		ICameraDepthOfFieldT cameraDepthOfFieldT = new ICameraDepthOfFieldT();
		UnPackTo(cameraDepthOfFieldT);
		return cameraDepthOfFieldT;
	}

	public void UnPackTo(ICameraDepthOfFieldT _o)
	{
		_o.Fstop = Fstop;
		_o.Distance = Distance;
		_o.BlurAmount = BlurAmount;
		_o.BlurRadius = BlurRadius;
		_o.NullMask = NullMask;
	}

	public static Offset<ICameraDepthOfField> Pack(FlatBufferBuilder builder, ICameraDepthOfFieldT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICameraDepthOfField(builder, _o.Fstop, _o.Distance, _o.BlurAmount, _o.BlurRadius, _o.NullMask);
	}
}
