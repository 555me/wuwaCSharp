using System;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAdjustFixedCamera : IFlatbufferObject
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

	public IVectorInfo? CenterPos
	{
		get
		{
			int num = __p.__offset(48);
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
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBlendFunction? BlendIn
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return null;
			}
			return default(IBlendFunction).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBlendFunction? BlendOut
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return default(IBlendFunction).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IAdjustFixedCameraOrthogonalConfig? OrthogonalConfig
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return null;
			}
			return default(IAdjustFixedCameraOrthogonalConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IAdjustFixedCameraRotateConfig? RotateConfig
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return default(IAdjustFixedCameraRotateConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TTargetEntity FollowTargetType
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsPlotEnable
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool HidePlayer
	{
		get
		{
			int num = __p.__offset(66);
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
			int num = __p.__offset(68);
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

	public static IAdjustFixedCamera GetRootAsIAdjustFixedCamera(ByteBuffer _bb)
	{
		return GetRootAsIAdjustFixedCamera(_bb, default);
	}

	public static IAdjustFixedCamera GetRootAsIAdjustFixedCamera(ByteBuffer _bb, IAdjustFixedCamera obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAdjustFixedCamera __assign(int _i, ByteBuffer _bb)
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

	public TTable? FollowTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(62);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity FollowTargetAsIPlayerEntity()
	{
		return this.FollowTarget<IPlayerEntity>().Value;
	}

	public ISelfEntity FollowTargetAsISelfEntity()
	{
		return this.FollowTarget<ISelfEntity>().Value;
	}

	public ITargetEntity FollowTargetAsITargetEntity()
	{
		return this.FollowTarget<ITargetEntity>().Value;
	}

	public ITriggeredEntity FollowTargetAsITriggeredEntity()
	{
		return this.FollowTarget<ITriggeredEntity>().Value;
	}

	public IVehicleEntity FollowTargetAsIVehicleEntity()
	{
		return this.FollowTarget<IVehicleEntity>().Value;
	}

	public static Offset<IAdjustFixedCamera> CreateIAdjustFixedCamera(FlatBufferBuilder builder, EAdjustPlayerCamera Type = EAdjustPlayerCamera.Basic, int Priority = 0, float FadeInTime = 0f, Offset<IBaseCurve> FadeInCurveOffset = default(Offset<IBaseCurve>), float FadeOutTime = 0f, Offset<IBaseCurve> FadeOutCurveOffset = default(Offset<IBaseCurve>), float ArmLength = 0f, float MinumArmLength = 0f, float MaxiumArmLength = 0f, Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> ArmOffsetOffset = default(Offset<IVectorInfo>), float YawLimitMin = 0f, float YawLimitMax = 0f, float PitchLimitMin = 0f, float PitchLimitMax = 0f, float Fov = 0f, bool IsDisableResetFocus = false, TGravityDirection GravityDirection_type = TGravityDirection.NONE, int GravityDirectionOffset = 0, bool IsDisableCollision = false, bool IsDisableDither = false, StringOffset SubScreenBindKeyOffset = default(StringOffset), Offset<IVectorInfo> CenterPosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> CenterRotOffset = default(Offset<IVectorInfo>), Offset<IBlendFunction> BlendInOffset = default(Offset<IBlendFunction>), Offset<IBlendFunction> BlendOutOffset = default(Offset<IBlendFunction>), Offset<IAdjustFixedCameraOrthogonalConfig> OrthogonalConfigOffset = default(Offset<IAdjustFixedCameraOrthogonalConfig>), Offset<IAdjustFixedCameraRotateConfig> RotateConfigOffset = default(Offset<IAdjustFixedCameraRotateConfig>), TTargetEntity FollowTarget_type = TTargetEntity.NONE, int FollowTargetOffset = 0, bool IsPlotEnable = false, bool HidePlayer = false, ushort NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(33);
		AddFollowTarget(builder, FollowTargetOffset);
		AddRotateConfig(builder, RotateConfigOffset);
		AddOrthogonalConfig(builder, OrthogonalConfigOffset);
		AddBlendOut(builder, BlendOutOffset);
		AddBlendIn(builder, BlendInOffset);
		AddCenterRot(builder, CenterRotOffset);
		AddCenterPos(builder, CenterPosOffset);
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
		AddHidePlayer(builder, HidePlayer);
		AddIsPlotEnable(builder, IsPlotEnable);
		AddFollowTargetType(builder, FollowTarget_type);
		AddIsDisableDither(builder, IsDisableDither);
		AddIsDisableCollision(builder, IsDisableCollision);
		AddGravityDirectionType(builder, GravityDirection_type);
		AddIsDisableResetFocus(builder, IsDisableResetFocus);
		AddType(builder, Type);
		return EndIAdjustFixedCamera(builder);
	}

	public static void StartIAdjustFixedCamera(FlatBufferBuilder builder)
	{
		builder.StartTable(33);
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

	public static void AddCenterPos(FlatBufferBuilder builder, Offset<IVectorInfo> centerPosOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(22, centerPosOffset.Value, 0);
	}

	public static void AddCenterRot(FlatBufferBuilder builder, Offset<IVectorInfo> centerRotOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(23, centerRotOffset.Value, 0);
	}

	public static void AddBlendIn(FlatBufferBuilder builder, Offset<IBlendFunction> blendInOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(24, blendInOffset.Value, 0);
	}

	public static void AddBlendOut(FlatBufferBuilder builder, Offset<IBlendFunction> blendOutOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(25, blendOutOffset.Value, 0);
	}

	public static void AddOrthogonalConfig(FlatBufferBuilder builder, Offset<IAdjustFixedCameraOrthogonalConfig> orthogonalConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(26, orthogonalConfigOffset.Value, 0);
	}

	public static void AddRotateConfig(FlatBufferBuilder builder, Offset<IAdjustFixedCameraRotateConfig> rotateConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(27, rotateConfigOffset.Value, 0);
	}

	public static void AddFollowTargetType(FlatBufferBuilder builder, TTargetEntity followTargetType)
	{
		builder.AddByte(28, (byte)followTargetType, (byte)0);
	}

	public static void AddFollowTarget(FlatBufferBuilder builder, int followTargetOffset)
	{
		builder.AddOffset(29, followTargetOffset, 0);
	}

	public static void AddIsPlotEnable(FlatBufferBuilder builder, bool isPlotEnable)
	{
		builder.AddBool(30, isPlotEnable, false);
	}

	public static void AddHidePlayer(FlatBufferBuilder builder, bool hidePlayer)
	{
		builder.AddBool(31, hidePlayer, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(32, nullMask, (ushort)0);
	}

	public static Offset<IAdjustFixedCamera> EndIAdjustFixedCamera(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAdjustFixedCamera>(builder.EndTable());
	}

	public IAdjustFixedCameraT UnPack()
	{
		IAdjustFixedCameraT adjustFixedCameraT = new IAdjustFixedCameraT();
		UnPackTo(adjustFixedCameraT);
		return adjustFixedCameraT;
	}

	public void UnPackTo(IAdjustFixedCameraT _o)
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
		_o.CenterPos = (CenterPos.HasValue ? CenterPos.Value.UnPack() : null);
		_o.CenterRot = (CenterRot.HasValue ? CenterRot.Value.UnPack() : null);
		_o.BlendIn = (BlendIn.HasValue ? BlendIn.Value.UnPack() : null);
		_o.BlendOut = (BlendOut.HasValue ? BlendOut.Value.UnPack() : null);
		_o.OrthogonalConfig = (OrthogonalConfig.HasValue ? OrthogonalConfig.Value.UnPack() : null);
		_o.RotateConfig = (RotateConfig.HasValue ? RotateConfig.Value.UnPack() : null);
		_o.FollowTarget = new TTargetEntityUnion();
		_o.FollowTarget.Type = FollowTargetType;
		switch (FollowTargetType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.FollowTarget.Value = (this.FollowTarget<IPlayerEntity>().HasValue ? this.FollowTarget<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.FollowTarget.Value = (this.FollowTarget<ISelfEntity>().HasValue ? this.FollowTarget<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.FollowTarget.Value = (this.FollowTarget<ITargetEntity>().HasValue ? this.FollowTarget<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.FollowTarget.Value = (this.FollowTarget<ITriggeredEntity>().HasValue ? this.FollowTarget<ITriggeredEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.IVehicleEntity:
			_o.FollowTarget.Value = (this.FollowTarget<IVehicleEntity>().HasValue ? this.FollowTarget<IVehicleEntity>().Value.UnPack() : null);
			break;
		}
		_o.IsPlotEnable = IsPlotEnable;
		_o.HidePlayer = HidePlayer;
		_o.NullMask = NullMask;
	}

	public static Offset<IAdjustFixedCamera> Pack(FlatBufferBuilder builder, IAdjustFixedCameraT _o)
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
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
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
		Offset<IVectorInfo> centerPosOffset = ((_o.CenterPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CenterPos));
		Offset<IVectorInfo> centerRotOffset = ((_o.CenterRot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CenterRot));
		Offset<IBlendFunction> blendInOffset = ((_o.BlendIn == null) ? default(Offset<IBlendFunction>) : IBlendFunction.Pack(builder, _o.BlendIn));
		Offset<IBlendFunction> blendOutOffset = ((_o.BlendOut == null) ? default(Offset<IBlendFunction>) : IBlendFunction.Pack(builder, _o.BlendOut));
		Offset<IAdjustFixedCameraOrthogonalConfig> orthogonalConfigOffset = ((_o.OrthogonalConfig == null) ? default(Offset<IAdjustFixedCameraOrthogonalConfig>) : IAdjustFixedCameraOrthogonalConfig.Pack(builder, _o.OrthogonalConfig));
		Offset<IAdjustFixedCameraRotateConfig> rotateConfigOffset = ((_o.RotateConfig == null) ? default(Offset<IAdjustFixedCameraRotateConfig>) : IAdjustFixedCameraRotateConfig.Pack(builder, _o.RotateConfig));
		TTargetEntity followTarget_type = ((_o.FollowTarget != null) ? _o.FollowTarget.Type : TTargetEntity.NONE);
		int followTargetOffset = ((_o.FollowTarget != null) ? TTargetEntityUnion.Pack(builder, _o.FollowTarget) : 0);
		return CreateIAdjustFixedCamera(builder, _o.Type, _o.Priority, _o.FadeInTime, fadeInCurveOffset, _o.FadeOutTime, fadeOutCurveOffset, _o.ArmLength, _o.MinumArmLength, _o.MaxiumArmLength, offsetOffset, armOffsetOffset, _o.YawLimitMin, _o.YawLimitMax, _o.PitchLimitMin, _o.PitchLimitMax, _o.Fov, _o.IsDisableResetFocus, gravityDirection_type, gravityDirectionOffset, _o.IsDisableCollision, _o.IsDisableDither, subScreenBindKeyOffset, centerPosOffset, centerRotOffset, blendInOffset, blendOutOffset, orthogonalConfigOffset, rotateConfigOffset, followTarget_type, followTargetOffset, _o.IsPlotEnable, _o.HidePlayer, _o.NullMask);
	}
}
