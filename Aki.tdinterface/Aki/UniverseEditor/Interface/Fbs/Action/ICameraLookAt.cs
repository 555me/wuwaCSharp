using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraLookAt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? Pos
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int PosEntityId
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

	public float FadeInTime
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

	public float StayTime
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

	public float FadeOutTime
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

	public bool LockCamera
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IVectorInfo? CameraPos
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

	public int CameraPosEntityId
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

	public bool IsLockCameraPos
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int Fov
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ArmLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool BanInput
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool HideUi
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool CancelBuffer
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool CancelBlendOut
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableCameraOffSet
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICameraLookAt GetRootAsICameraLookAt(ByteBuffer _bb)
	{
		return GetRootAsICameraLookAt(_bb, default);
	}

	public static ICameraLookAt GetRootAsICameraLookAt(ByteBuffer _bb, ICameraLookAt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraLookAt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraLookAt> CreateICameraLookAt(FlatBufferBuilder builder, Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>), int PosEntityId = 0, float FadeInTime = 0f, float StayTime = 0f, float FadeOutTime = 0f, bool LockCamera = false, Offset<IVectorInfo> CameraPosOffset = default(Offset<IVectorInfo>), int CameraPosEntityId = 0, bool IsLockCameraPos = false, int Fov = 0, int ArmLength = 0, bool BanInput = false, bool HideUi = false, bool CancelBuffer = false, bool CancelBlendOut = false, bool DisableCameraOffSet = false, ushort NullMask = 0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(17);
		AddArmLength(builder, ArmLength);
		AddFov(builder, Fov);
		AddCameraPosEntityId(builder, CameraPosEntityId);
		AddCameraPos(builder, CameraPosOffset);
		AddFadeOutTime(builder, FadeOutTime);
		AddStayTime(builder, StayTime);
		AddFadeInTime(builder, FadeInTime);
		AddPosEntityId(builder, PosEntityId);
		AddPos(builder, PosOffset);
		AddNullMask(builder, NullMask);
		AddDisableCameraOffSet(builder, DisableCameraOffSet);
		AddCancelBlendOut(builder, CancelBlendOut);
		AddCancelBuffer(builder, CancelBuffer);
		AddHideUi(builder, HideUi);
		AddBanInput(builder, BanInput);
		AddIsLockCameraPos(builder, IsLockCameraPos);
		AddLockCamera(builder, LockCamera);
		return EndICameraLookAt(builder);
	}

	public static void StartICameraLookAt(FlatBufferBuilder builder)
	{
		builder.StartTable(17);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, posOffset.Value, 0);
	}

	public static void AddPosEntityId(FlatBufferBuilder builder, int posEntityId)
	{
		builder.AddInt(1, posEntityId, 0);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(2, fadeInTime, 0.0);
	}

	public static void AddStayTime(FlatBufferBuilder builder, float stayTime)
	{
		builder.AddFloat(3, stayTime, 0.0);
	}

	public static void AddFadeOutTime(FlatBufferBuilder builder, float fadeOutTime)
	{
		builder.AddFloat(4, fadeOutTime, 0.0);
	}

	public static void AddLockCamera(FlatBufferBuilder builder, bool lockCamera)
	{
		builder.AddBool(5, lockCamera, false);
	}

	public static void AddCameraPos(FlatBufferBuilder builder, Offset<IVectorInfo> cameraPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, cameraPosOffset.Value, 0);
	}

	public static void AddCameraPosEntityId(FlatBufferBuilder builder, int cameraPosEntityId)
	{
		builder.AddInt(7, cameraPosEntityId, 0);
	}

	public static void AddIsLockCameraPos(FlatBufferBuilder builder, bool isLockCameraPos)
	{
		builder.AddBool(8, isLockCameraPos, false);
	}

	public static void AddFov(FlatBufferBuilder builder, int fov)
	{
		builder.AddInt(9, fov, 0);
	}

	public static void AddArmLength(FlatBufferBuilder builder, int armLength)
	{
		builder.AddInt(10, armLength, 0);
	}

	public static void AddBanInput(FlatBufferBuilder builder, bool banInput)
	{
		builder.AddBool(11, banInput, false);
	}

	public static void AddHideUi(FlatBufferBuilder builder, bool hideUi)
	{
		builder.AddBool(12, hideUi, false);
	}

	public static void AddCancelBuffer(FlatBufferBuilder builder, bool cancelBuffer)
	{
		builder.AddBool(13, cancelBuffer, false);
	}

	public static void AddCancelBlendOut(FlatBufferBuilder builder, bool cancelBlendOut)
	{
		builder.AddBool(14, cancelBlendOut, false);
	}

	public static void AddDisableCameraOffSet(FlatBufferBuilder builder, bool disableCameraOffSet)
	{
		builder.AddBool(15, disableCameraOffSet, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(16, nullMask, (ushort)0);
	}

	public static Offset<ICameraLookAt> EndICameraLookAt(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraLookAt>(builder.EndTable());
	}

	public ICameraLookAtT UnPack()
	{
		ICameraLookAtT cameraLookAtT = new ICameraLookAtT();
		UnPackTo(cameraLookAtT);
		return cameraLookAtT;
	}

	public void UnPackTo(ICameraLookAtT _o)
	{
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
		_o.PosEntityId = PosEntityId;
		_o.FadeInTime = FadeInTime;
		_o.StayTime = StayTime;
		_o.FadeOutTime = FadeOutTime;
		_o.LockCamera = LockCamera;
		_o.CameraPos = (CameraPos.HasValue ? CameraPos.Value.UnPack() : null);
		_o.CameraPosEntityId = CameraPosEntityId;
		_o.IsLockCameraPos = IsLockCameraPos;
		_o.Fov = Fov;
		_o.ArmLength = ArmLength;
		_o.BanInput = BanInput;
		_o.HideUi = HideUi;
		_o.CancelBuffer = CancelBuffer;
		_o.CancelBlendOut = CancelBlendOut;
		_o.DisableCameraOffSet = DisableCameraOffSet;
		_o.NullMask = NullMask;
	}

	public static Offset<ICameraLookAt> Pack(FlatBufferBuilder builder, ICameraLookAtT _o)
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
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		Offset<IVectorInfo> cameraPosOffset = ((_o.CameraPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CameraPos));
		return CreateICameraLookAt(builder, posOffset, _o.PosEntityId, _o.FadeInTime, _o.StayTime, _o.FadeOutTime, _o.LockCamera, cameraPosOffset, _o.CameraPosEntityId, _o.IsLockCameraPos, _o.Fov, _o.ArmLength, _o.BanInput, _o.HideUi, _o.CancelBuffer, _o.CancelBlendOut, _o.DisableCameraOffSet, _o.NullMask);
	}
}
