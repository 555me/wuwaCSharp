using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraParams : IFlatbufferObject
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

	public IVectorInfo? Pos
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Rot
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static ICameraParams GetRootAsICameraParams(ByteBuffer _bb)
	{
		return GetRootAsICameraParams(_bb, default);
	}

	public static ICameraParams GetRootAsICameraParams(ByteBuffer _bb, ICameraParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraParams> CreateICameraParams(FlatBufferBuilder builder, float Aperture = 0f, float FocalLength = 0f, float FocusDistance = 0f, float FocalRegion = 0f, float Fov = 0f, Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotOffset = default(Offset<IVectorInfo>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddRot(builder, RotOffset);
		AddPos(builder, PosOffset);
		AddFov(builder, Fov);
		AddFocalRegion(builder, FocalRegion);
		AddFocusDistance(builder, FocusDistance);
		AddFocalLength(builder, FocalLength);
		AddAperture(builder, Aperture);
		AddNullMask(builder, NullMask);
		return EndICameraParams(builder);
	}

	public static void StartICameraParams(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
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

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, posOffset.Value, 0);
	}

	public static void AddRot(FlatBufferBuilder builder, Offset<IVectorInfo> rotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, rotOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ICameraParams> EndICameraParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraParams>(builder.EndTable());
	}

	public ICameraParamsT UnPack()
	{
		ICameraParamsT cameraParamsT = new ICameraParamsT();
		UnPackTo(cameraParamsT);
		return cameraParamsT;
	}

	public void UnPackTo(ICameraParamsT _o)
	{
		_o.Aperture = Aperture;
		_o.FocalLength = FocalLength;
		_o.FocusDistance = FocusDistance;
		_o.FocalRegion = FocalRegion;
		_o.Fov = Fov;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
		_o.Rot = (Rot.HasValue ? Rot.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ICameraParams> Pack(FlatBufferBuilder builder, ICameraParamsT _o)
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
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		Offset<IVectorInfo> rotOffset = ((_o.Rot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rot));
		return CreateICameraParams(builder, _o.Aperture, _o.FocalLength, _o.FocusDistance, _o.FocalRegion, _o.Fov, posOffset, rotOffset, _o.NullMask);
	}
}
