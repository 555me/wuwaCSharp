using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFixedCameraConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float FadeInTime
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

	public float FadeOutTime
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

	public float Fov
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

	public bool IsDisableCollision
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsDisableDither
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IVectorInfo? CenterPos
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

	public IVectorInfo? CenterRot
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

	public static IFixedCameraConfig GetRootAsIFixedCameraConfig(ByteBuffer _bb)
	{
		return GetRootAsIFixedCameraConfig(_bb, default);
	}

	public static IFixedCameraConfig GetRootAsIFixedCameraConfig(ByteBuffer _bb, IFixedCameraConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFixedCameraConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFixedCameraConfig> CreateIFixedCameraConfig(FlatBufferBuilder builder, float FadeInTime = 0f, float FadeOutTime = 0f, float Fov = 0f, bool IsDisableCollision = false, bool IsDisableDither = false, Offset<IVectorInfo> CenterPosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> CenterRotOffset = default(Offset<IVectorInfo>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddCenterRot(builder, CenterRotOffset);
		AddCenterPos(builder, CenterPosOffset);
		AddFov(builder, Fov);
		AddFadeOutTime(builder, FadeOutTime);
		AddFadeInTime(builder, FadeInTime);
		AddNullMask(builder, NullMask);
		AddIsDisableDither(builder, IsDisableDither);
		AddIsDisableCollision(builder, IsDisableCollision);
		return EndIFixedCameraConfig(builder);
	}

	public static void StartIFixedCameraConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(0, fadeInTime, 0.0);
	}

	public static void AddFadeOutTime(FlatBufferBuilder builder, float fadeOutTime)
	{
		builder.AddFloat(1, fadeOutTime, 0.0);
	}

	public static void AddFov(FlatBufferBuilder builder, float fov)
	{
		builder.AddFloat(2, fov, 0.0);
	}

	public static void AddIsDisableCollision(FlatBufferBuilder builder, bool isDisableCollision)
	{
		builder.AddBool(3, isDisableCollision, false);
	}

	public static void AddIsDisableDither(FlatBufferBuilder builder, bool isDisableDither)
	{
		builder.AddBool(4, isDisableDither, false);
	}

	public static void AddCenterPos(FlatBufferBuilder builder, Offset<IVectorInfo> centerPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, centerPosOffset.Value, 0);
	}

	public static void AddCenterRot(FlatBufferBuilder builder, Offset<IVectorInfo> centerRotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, centerRotOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IFixedCameraConfig> EndIFixedCameraConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFixedCameraConfig>(builder.EndTable());
	}

	public IFixedCameraConfigT UnPack()
	{
		IFixedCameraConfigT fixedCameraConfigT = new IFixedCameraConfigT();
		UnPackTo(fixedCameraConfigT);
		return fixedCameraConfigT;
	}

	public void UnPackTo(IFixedCameraConfigT _o)
	{
		_o.FadeInTime = FadeInTime;
		_o.FadeOutTime = FadeOutTime;
		_o.Fov = Fov;
		_o.IsDisableCollision = IsDisableCollision;
		_o.IsDisableDither = IsDisableDither;
		_o.CenterPos = (CenterPos.HasValue ? CenterPos.Value.UnPack() : null);
		_o.CenterRot = (CenterRot.HasValue ? CenterRot.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IFixedCameraConfig> Pack(FlatBufferBuilder builder, IFixedCameraConfigT _o)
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
		Offset<IVectorInfo> centerPosOffset = ((_o.CenterPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CenterPos));
		Offset<IVectorInfo> centerRotOffset = ((_o.CenterRot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CenterRot));
		return CreateIFixedCameraConfig(builder, _o.FadeInTime, _o.FadeOutTime, _o.Fov, _o.IsDisableCollision, _o.IsDisableDither, centerPosOffset, centerRotOffset, _o.NullMask);
	}
}
