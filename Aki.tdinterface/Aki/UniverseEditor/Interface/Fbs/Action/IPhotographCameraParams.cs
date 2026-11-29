using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPhotographCameraParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPhotographCameraTransformAbsolute? CameraTransform
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPhotographCameraTransformAbsolute).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Fov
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

	public static IPhotographCameraParams GetRootAsIPhotographCameraParams(ByteBuffer _bb)
	{
		return GetRootAsIPhotographCameraParams(_bb, default);
	}

	public static IPhotographCameraParams GetRootAsIPhotographCameraParams(ByteBuffer _bb, IPhotographCameraParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographCameraParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotographCameraParams> CreateIPhotographCameraParams(FlatBufferBuilder builder, Offset<IPhotographCameraTransformAbsolute> CameraTransformOffset = default(Offset<IPhotographCameraTransformAbsolute>), float Fov = 0f, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFov(builder, Fov);
		AddCameraTransform(builder, CameraTransformOffset);
		AddNullMask(builder, NullMask);
		return EndIPhotographCameraParams(builder);
	}

	public static void StartIPhotographCameraParams(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCameraTransform(FlatBufferBuilder builder, Offset<IPhotographCameraTransformAbsolute> cameraTransformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, cameraTransformOffset.Value, 0);
	}

	public static void AddFov(FlatBufferBuilder builder, float fov)
	{
		builder.AddFloat(1, fov, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IPhotographCameraParams> EndIPhotographCameraParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographCameraParams>(builder.EndTable());
	}

	public IPhotographCameraParamsT UnPack()
	{
		IPhotographCameraParamsT photographCameraParamsT = new IPhotographCameraParamsT();
		UnPackTo(photographCameraParamsT);
		return photographCameraParamsT;
	}

	public void UnPackTo(IPhotographCameraParamsT _o)
	{
		_o.CameraTransform = (CameraTransform.HasValue ? CameraTransform.Value.UnPack() : null);
		_o.Fov = Fov;
		_o.NullMask = NullMask;
	}

	public static Offset<IPhotographCameraParams> Pack(FlatBufferBuilder builder, IPhotographCameraParamsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPhotographCameraTransformAbsolute> cameraTransformOffset = ((_o.CameraTransform == null) ? default(Offset<IPhotographCameraTransformAbsolute>) : IPhotographCameraTransformAbsolute.Pack(builder, _o.CameraTransform));
		return CreateIPhotographCameraParams(builder, cameraTransformOffset, _o.Fov, _o.NullMask);
	}
}
