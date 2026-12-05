using System;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAdjustFixedLookAtCamera : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAdjustPlayerCamera Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAdjustPlayerCamera.Basic;
			}
			return (EAdjustPlayerCamera)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Priority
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

	public IBaseCurve? FadeInCurve
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IBaseCurve).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public IBaseCurve? FadeOutCurve
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IBaseCurve).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float ArmLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MinumArmLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxiumArmLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? ArmOffset
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float YawLimitMin
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float YawLimitMax
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float PitchLimitMin
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float PitchLimitMax
	{
		get
		{
			int num = __p.__offset(32);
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
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool IsDisableResetFocus
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TGravityDirection GravityDirectionType
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return TGravityDirection.NONE;
			}
			return (TGravityDirection)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsDisableCollision
	{
		get
		{
			int num = __p.__offset(42);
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
			int num = __p.__offset(44);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string SubScreenBindKey
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IAdjustFixedLookAtTargetRangeEntity? TargetType
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return default(IAdjustFixedLookAtTargetRangeEntity).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EPlayerMoveTag PlayerMoveTag
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return EPlayerMoveTag.VehicleMotorHighSpeed;
			}
			return (EPlayerMoveTag)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(52);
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

	public static IAdjustFixedLookAtCamera GetRootAsIAdjustFixedLookAtCamera(ByteBuffer _bb)
	{
		return GetRootAsIAdjustFixedLookAtCamera(_bb, default);
	}

	public static IAdjustFixedLookAtCamera GetRootAsIAdjustFixedLookAtCamera(ByteBuffer _bb, IAdjustFixedLookAtCamera obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAdjustFixedLookAtCamera __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? GravityDirection<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IGravityDirectionByEntityGravity GravityDirectionAsIGravityDirectionByEntityGravity()
	{
		return this.GravityDirection<IGravityDirectionByEntityGravity>().Value;
	}

	public IGravityDirectionSelfRotation GravityDirectionAsIGravityDirectionSelfRotation()
	{
		return this.GravityDirection<IGravityDirectionSelfRotation>().Value;
	}

	public IGravityDirectionVectorInfo GravityDirectionAsIGravityDirectionVectorInfo()
	{
		return this.GravityDirection<IGravityDirectionVectorInfo>().Value;
	}

	public IGravityDirectionWorldAxis GravityDirectionAsIGravityDirectionWorldAxis()
	{
		return this.GravityDirection<IGravityDirectionWorldAxis>().Value;
	}

	public Span<byte> GetSubScreenBindKeyBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetSubScreenBindKeyArray()
	{
		return __p.__vector_as_array<byte>(46);
	}

	public static Offset<IAdjustFixedLookAtCamera> CreateIAdjustFixedLookAtCamera(FlatBufferBuilder builder, EAdjustPlayerCamera Type = EAdjustPlayerCamera.Basic, int Priority = 0, float FadeInTime = 0f, Offset<IBaseCurve> FadeInCurveOffset = default(Offset<IBaseCurve>), float FadeOutTime = 0f, Offset<IBaseCurve> FadeOutCurveOffset = default(Offset<IBaseCurve>), float ArmLength = 0f, float MinumArmLength = 0f, float MaxiumArmLength = 0f, Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> ArmOffsetOffset = default(Offset<IVectorInfo>), float YawLimitMin = 0f, float YawLimitMax = 0f, float PitchLimitMin = 0f, float PitchLimitMax = 0f, float Fov = 0f, bool IsDisableResetFocus = false, TGravityDirection GravityDirection_type = TGravityDirection.NONE, int GravityDirectionOffset = 0, bool IsDisableCollision = false, bool IsDisableDither = false, StringOffset SubScreenBindKeyOffset = default(StringOffset), Offset<IAdjustFixedLookAtTargetRangeEntity> TargetTypeOffset = default(Offset<IAdjustFixedLookAtTargetRangeEntity>), EPlayerMoveTag PlayerMoveTag = EPlayerMoveTag.VehicleMotorHighSpeed, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(25);
		AddTargetType(builder, TargetTypeOffset);
		AddSubScreenBindKey(builder, SubScreenBindKeyOffset);
		AddGravityDirection(builder, GravityDirectionOffset);
		AddFov(builder, Fov);
		AddPitchLimitMax(builder, PitchLimitMax);
		AddPitchLimitMin(builder, PitchLimitMin);
		AddYawLimitMax(builder, YawLimitMax);
		AddYawLimitMin(builder, YawLimitMin);
		AddArmOffset(builder, ArmOffsetOffset);
		AddOffset(builder, OffsetOffset);
		AddMaxiumArmLength(builder, MaxiumArmLength);
		AddMinumArmLength(builder, MinumArmLength);
		AddArmLength(builder, ArmLength);
		AddFadeOutCurve(builder, FadeOutCurveOffset);
		AddFadeOutTime(builder, FadeOutTime);
		AddFadeInCurve(builder, FadeInCurveOffset);
		AddFadeInTime(builder, FadeInTime);
		AddPriority(builder, Priority);
		AddNullMask(builder, NullMask);
		AddPlayerMoveTag(builder, PlayerMoveTag);
		AddIsDisableDither(builder, IsDisableDither);
		AddIsDisableCollision(builder, IsDisableCollision);
		AddGravityDirectionType(builder, GravityDirection_type);
		AddIsDisableResetFocus(builder, IsDisableResetFocus);
		AddType(builder, Type);
		return EndIAdjustFixedLookAtCamera(builder);
	}

	public static void StartIAdjustFixedLookAtCamera(FlatBufferBuilder builder)
	{
		builder.StartTable(25);
	}

	public static void AddType(FlatBufferBuilder builder, EAdjustPlayerCamera type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPriority(FlatBufferBuilder builder, int priority)
	{
		builder.AddInt(1, priority, 0);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(2, fadeInTime, 0.0);
	}

	public static void AddFadeInCurve(FlatBufferBuilder builder, Offset<IBaseCurve> fadeInCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, fadeInCurveOffset.Value, 0);
	}

	public static void AddFadeOutTime(FlatBufferBuilder builder, float fadeOutTime)
	{
		builder.AddFloat(4, fadeOutTime, 0.0);
	}

	public static void AddFadeOutCurve(FlatBufferBuilder builder, Offset<IBaseCurve> fadeOutCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, fadeOutCurveOffset.Value, 0);
	}

	public static void AddArmLength(FlatBufferBuilder builder, float armLength)
	{
		builder.AddFloat(6, armLength, 0.0);
	}

	public static void AddMinumArmLength(FlatBufferBuilder builder, float minumArmLength)
	{
		builder.AddFloat(7, minumArmLength, 0.0);
	}

	public static void AddMaxiumArmLength(FlatBufferBuilder builder, float maxiumArmLength)
	{
		builder.AddFloat(8, maxiumArmLength, 0.0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, offsetOffset.Value, 0);
	}

	public static void AddArmOffset(FlatBufferBuilder builder, Offset<IVectorInfo> armOffsetOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, armOffsetOffset.Value, 0);
	}

	public static void AddYawLimitMin(FlatBufferBuilder builder, float yawLimitMin)
	{
		builder.AddFloat(11, yawLimitMin, 0.0);
	}

	public static void AddYawLimitMax(FlatBufferBuilder builder, float yawLimitMax)
	{
		builder.AddFloat(12, yawLimitMax, 0.0);
	}

	public static void AddPitchLimitMin(FlatBufferBuilder builder, float pitchLimitMin)
	{
		builder.AddFloat(13, pitchLimitMin, 0.0);
	}

	public static void AddPitchLimitMax(FlatBufferBuilder builder, float pitchLimitMax)
	{
		builder.AddFloat(14, pitchLimitMax, 0.0);
	}

	public static void AddFov(FlatBufferBuilder builder, float fov)
	{
		builder.AddFloat(15, fov, 0.0);
	}

	public static void AddIsDisableResetFocus(FlatBufferBuilder builder, bool isDisableResetFocus)
	{
		builder.AddBool(16, isDisableResetFocus, false);
	}

	public static void AddGravityDirectionType(FlatBufferBuilder builder, TGravityDirection gravityDirectionType)
	{
		builder.AddByte(17, (byte)gravityDirectionType, (byte)0);
	}

	public static void AddGravityDirection(FlatBufferBuilder builder, int gravityDirectionOffset)
	{
		builder.AddOffset(18, gravityDirectionOffset, 0);
	}

	public static void AddIsDisableCollision(FlatBufferBuilder builder, bool isDisableCollision)
	{
		builder.AddBool(19, isDisableCollision, false);
	}

	public static void AddIsDisableDither(FlatBufferBuilder builder, bool isDisableDither)
	{
		builder.AddBool(20, isDisableDither, false);
	}

	public static void AddSubScreenBindKey(FlatBufferBuilder builder, StringOffset subScreenBindKeyOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(21, subScreenBindKeyOffset.Value, 0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, Offset<IAdjustFixedLookAtTargetRangeEntity> targetTypeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(22, targetTypeOffset.Value, 0);
	}

	public static void AddPlayerMoveTag(FlatBufferBuilder builder, EPlayerMoveTag playerMoveTag)
	{
		builder.AddByte(23, (byte)playerMoveTag, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(24, nullMask, (byte)0);
	}

	public static Offset<IAdjustFixedLookAtCamera> EndIAdjustFixedLookAtCamera(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAdjustFixedLookAtCamera>(builder.EndTable());
	}

	public IAdjustFixedLookAtCameraT UnPack()
	{
		IAdjustFixedLookAtCameraT adjustFixedLookAtCameraT = new IAdjustFixedLookAtCameraT();
		UnPackTo(adjustFixedLookAtCameraT);
		return adjustFixedLookAtCameraT;
	}

	public void UnPackTo(IAdjustFixedLookAtCameraT _o)
	{
		_o.Type = Type;
		_o.Priority = Priority;
		_o.FadeInTime = FadeInTime;
		_o.FadeInCurve = (FadeInCurve.HasValue ? FadeInCurve.Value.UnPack() : null);
		_o.FadeOutTime = FadeOutTime;
		_o.FadeOutCurve = (FadeOutCurve.HasValue ? FadeOutCurve.Value.UnPack() : null);
		_o.ArmLength = ArmLength;
		_o.MinumArmLength = MinumArmLength;
		_o.MaxiumArmLength = MaxiumArmLength;
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.ArmOffset = (ArmOffset.HasValue ? ArmOffset.Value.UnPack() : null);
		_o.YawLimitMin = YawLimitMin;
		_o.YawLimitMax = YawLimitMax;
		_o.PitchLimitMin = PitchLimitMin;
		_o.PitchLimitMax = PitchLimitMax;
		_o.Fov = Fov;
		_o.IsDisableResetFocus = IsDisableResetFocus;
		_o.GravityDirection = new TGravityDirectionUnion();
		_o.GravityDirection.Type = GravityDirectionType;
		switch (GravityDirectionType)
		{
		case TGravityDirection.IGravityDirectionByEntityGravity:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionByEntityGravity>().HasValue ? this.GravityDirection<IGravityDirectionByEntityGravity>().Value.UnPack() : null);
			break;
		case TGravityDirection.IGravityDirectionSelfRotation:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionSelfRotation>().HasValue ? this.GravityDirection<IGravityDirectionSelfRotation>().Value.UnPack() : null);
			break;
		case TGravityDirection.IGravityDirectionVectorInfo:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionVectorInfo>().HasValue ? this.GravityDirection<IGravityDirectionVectorInfo>().Value.UnPack() : null);
			break;
		case TGravityDirection.IGravityDirectionWorldAxis:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionWorldAxis>().HasValue ? this.GravityDirection<IGravityDirectionWorldAxis>().Value.UnPack() : null);
			break;
		}
		_o.IsDisableCollision = IsDisableCollision;
		_o.IsDisableDither = IsDisableDither;
		_o.SubScreenBindKey = SubScreenBindKey;
		_o.TargetType = (TargetType.HasValue ? TargetType.Value.UnPack() : null);
		_o.PlayerMoveTag = PlayerMoveTag;
		_o.NullMask = NullMask;
	}

	public static Offset<IAdjustFixedLookAtCamera> Pack(FlatBufferBuilder builder, IAdjustFixedLookAtCameraT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IBaseCurve> fadeInCurveOffset = ((_o.FadeInCurve == null) ? default(Offset<IBaseCurve>) : IBaseCurve.Pack(builder, _o.FadeInCurve));
		Offset<IBaseCurve> fadeOutCurveOffset = ((_o.FadeOutCurve == null) ? default(Offset<IBaseCurve>) : IBaseCurve.Pack(builder, _o.FadeOutCurve));
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		Offset<IVectorInfo> armOffsetOffset = ((_o.ArmOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.ArmOffset));
		TGravityDirection gravityDirection_type = ((_o.GravityDirection != null) ? _o.GravityDirection.Type : TGravityDirection.NONE);
		int gravityDirectionOffset = ((_o.GravityDirection != null) ? TGravityDirectionUnion.Pack(builder, _o.GravityDirection) : 0);
		StringOffset subScreenBindKeyOffset = ((_o.SubScreenBindKey == null) ? default(StringOffset) : builder.CreateString(_o.SubScreenBindKey));
		Offset<IAdjustFixedLookAtTargetRangeEntity> targetTypeOffset = ((_o.TargetType == null) ? default(Offset<IAdjustFixedLookAtTargetRangeEntity>) : IAdjustFixedLookAtTargetRangeEntity.Pack(builder, _o.TargetType));
		return CreateIAdjustFixedLookAtCamera(builder, _o.Type, _o.Priority, _o.FadeInTime, fadeInCurveOffset, _o.FadeOutTime, fadeOutCurveOffset, _o.ArmLength, _o.MinumArmLength, _o.MaxiumArmLength, offsetOffset, armOffsetOffset, _o.YawLimitMin, _o.YawLimitMax, _o.PitchLimitMin, _o.PitchLimitMax, _o.Fov, _o.IsDisableResetFocus, gravityDirection_type, gravityDirectionOffset, _o.IsDisableCollision, _o.IsDisableDither, subScreenBindKeyOffset, targetTypeOffset, _o.PlayerMoveTag, _o.NullMask);
	}
}
