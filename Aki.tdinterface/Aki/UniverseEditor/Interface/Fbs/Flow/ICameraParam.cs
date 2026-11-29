using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public struct ICameraParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CameraId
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

	public string Name
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Pos
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Fov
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

	public int Aperture
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FocalLength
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

	public int FocusDistance
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static ICameraParam GetRootAsICameraParam(ByteBuffer _bb)
	{
		return GetRootAsICameraParam(_bb, default);
	}

	public static ICameraParam GetRootAsICameraParam(ByteBuffer _bb, ICameraParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICameraParam> CreateICameraParam(FlatBufferBuilder builder, int CameraId = 0, StringOffset NameOffset = default(StringOffset), Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotOffset = default(Offset<IVectorInfo>), int Fov = 0, int Aperture = 0, int FocalLength = 0, int FocusDistance = 0, byte NullMask = 0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddFocusDistance(builder, FocusDistance);
		AddFocalLength(builder, FocalLength);
		AddAperture(builder, Aperture);
		AddFov(builder, Fov);
		AddRot(builder, RotOffset);
		AddPos(builder, PosOffset);
		AddName(builder, NameOffset);
		AddCameraId(builder, CameraId);
		AddNullMask(builder, NullMask);
		return EndICameraParam(builder);
	}

	public static void StartICameraParam(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddCameraId(FlatBufferBuilder builder, int cameraId)
	{
		builder.AddInt(0, cameraId, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameOffset.Value, 0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, posOffset.Value, 0);
	}

	public static void AddRot(FlatBufferBuilder builder, Offset<IVectorInfo> rotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rotOffset.Value, 0);
	}

	public static void AddFov(FlatBufferBuilder builder, int fov)
	{
		builder.AddInt(4, fov, 0);
	}

	public static void AddAperture(FlatBufferBuilder builder, int aperture)
	{
		builder.AddInt(5, aperture, 0);
	}

	public static void AddFocalLength(FlatBufferBuilder builder, int focalLength)
	{
		builder.AddInt(6, focalLength, 0);
	}

	public static void AddFocusDistance(FlatBufferBuilder builder, int focusDistance)
	{
		builder.AddInt(7, focusDistance, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<ICameraParam> EndICameraParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraParam>(builder.EndTable());
	}

	public ICameraParamT UnPack()
	{
		ICameraParamT cameraParamT = new ICameraParamT();
		UnPackTo(cameraParamT);
		return cameraParamT;
	}

	public void UnPackTo(ICameraParamT _o)
	{
		_o.CameraId = CameraId;
		_o.Name = Name;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
		_o.Rot = (Rot.HasValue ? Rot.Value.UnPack() : null);
		_o.Fov = Fov;
		_o.Aperture = Aperture;
		_o.FocalLength = FocalLength;
		_o.FocusDistance = FocusDistance;
		_o.NullMask = NullMask;
	}

	public static Offset<ICameraParam> Pack(FlatBufferBuilder builder, ICameraParamT _o)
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
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		Offset<IVectorInfo> rotOffset = ((_o.Rot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rot));
		return CreateICameraParam(builder, _o.CameraId, nameOffset, posOffset, rotOffset, _o.Fov, _o.Aperture, _o.FocalLength, _o.FocusDistance, _o.NullMask);
	}
}
