using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraSetting : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Aperture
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

	public float FocalLength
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

	public float FocusDistance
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

	public float FocalRegion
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

	public float Fov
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

	public static ICameraSetting GetRootAsICameraSetting(ByteBuffer _bb)
	{
		return GetRootAsICameraSetting(_bb, default);
	}

	public static ICameraSetting GetRootAsICameraSetting(ByteBuffer _bb, ICameraSetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraSetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraSetting> CreateICameraSetting(FlatBufferBuilder builder, float Aperture = 0f, float FocalLength = 0f, float FocusDistance = 0f, float FocalRegion = 0f, float Fov = 0f, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddFov(builder, Fov);
		AddFocalRegion(builder, FocalRegion);
		AddFocusDistance(builder, FocusDistance);
		AddFocalLength(builder, FocalLength);
		AddAperture(builder, Aperture);
		AddNullMask(builder, NullMask);
		return EndICameraSetting(builder);
	}

	public static void StartICameraSetting(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddAperture(FlatBufferBuilder builder, float aperture)
	{
		builder.AddFloat(0, aperture, 0.0);
	}

	public static void AddFocalLength(FlatBufferBuilder builder, float focalLength)
	{
		builder.AddFloat(1, focalLength, 0.0);
	}

	public static void AddFocusDistance(FlatBufferBuilder builder, float focusDistance)
	{
		builder.AddFloat(2, focusDistance, 0.0);
	}

	public static void AddFocalRegion(FlatBufferBuilder builder, float focalRegion)
	{
		builder.AddFloat(3, focalRegion, 0.0);
	}

	public static void AddFov(FlatBufferBuilder builder, float fov)
	{
		builder.AddFloat(4, fov, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ICameraSetting> EndICameraSetting(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraSetting>(builder.EndTable());
	}

	public ICameraSettingT UnPack()
	{
		ICameraSettingT cameraSettingT = new ICameraSettingT();
		UnPackTo(cameraSettingT);
		return cameraSettingT;
	}

	public void UnPackTo(ICameraSettingT _o)
	{
		_o.Aperture = Aperture;
		_o.FocalLength = FocalLength;
		_o.FocusDistance = FocusDistance;
		_o.FocalRegion = FocalRegion;
		_o.Fov = Fov;
		_o.NullMask = NullMask;
	}

	public static Offset<ICameraSetting> Pack(FlatBufferBuilder builder, ICameraSettingT _o)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICameraSetting(builder, _o.Aperture, _o.FocalLength, _o.FocusDistance, _o.FocalRegion, _o.Fov, _o.NullMask);
	}
}
