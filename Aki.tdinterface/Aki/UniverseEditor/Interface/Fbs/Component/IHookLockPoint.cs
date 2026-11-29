using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHookLockPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ISphereTriggerShape? Range
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISphereTriggerShape).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float NonInteractiveInnerRadius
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

	public int MatchRoleOptionTypeLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MatchRoleOptionLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IgnorePlayCollision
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

	public bool UseRangeComponent
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ICameraGaze? CameraGaze
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraGaze).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IGazeNextPointAfterInteract? GazeNextPointAfterInteract
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IGazeNextPointAfterInteract).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool InheritSpeed
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string NormalEffect
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsClimb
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

	public int PlayerStateRestritionId
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IConditionGroup? HookEnableCondition
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float HookLockCd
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

	public bool IsDestroyedSelf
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

	public bool IsHideSelf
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

	public THookLockScreenDetectType ScreenDetectTypeType
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return THookLockScreenDetectType.NONE;
			}
			return (THookLockScreenDetectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public THookInteractConfig HookInteractConfigType
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return THookInteractConfig.NONE;
			}
			return (THookInteractConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMechHookInteractConfig? MechHookInteractConfig
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return default(IMechHookInteractConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IMotorHookConfig? MotorHookConfig
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return default(IMotorHookConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IHookGravityConfig? GravityConfig
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return default(IHookGravityConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool DisableAtCreateStage
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IHookPerformanceConfig? HookPerformanceConfig
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return default(IHookPerformanceConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(56);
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

	public static IHookLockPoint GetRootAsIHookLockPoint(ByteBuffer _bb)
	{
		return GetRootAsIHookLockPoint(_bb, default);
	}

	public static IHookLockPoint GetRootAsIHookLockPoint(ByteBuffer _bb, IHookLockPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHookLockPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TMatchRoleOption MatchRoleOptionType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TMatchRoleOption.NONE;
		}
		return (TMatchRoleOption)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TMatchRoleOption> GetMatchRoleOptionTypeBytes()
	{
		return __p.__vector_as_span<TMatchRoleOption>(10, 1);
	}

	public TMatchRoleOption[] GetMatchRoleOptionTypeArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TMatchRoleOption[] array = new TMatchRoleOption[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TMatchRoleOption)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? MatchRoleOption<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetNormalEffectBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetNormalEffectArray()
	{
		return __p.__vector_as_array<byte>(24);
	}

	public TTable? ScreenDetectType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHookLockScreenDetectTypeCentralEllipse ScreenDetectTypeAsIHookLockScreenDetectTypeCentralEllipse()
	{
		return this.ScreenDetectType<IHookLockScreenDetectTypeCentralEllipse>().Value;
	}

	public IHookLockScreenDetectTypeFullScreen ScreenDetectTypeAsIHookLockScreenDetectTypeFullScreen()
	{
		return this.ScreenDetectType<IHookLockScreenDetectTypeFullScreen>().Value;
	}

	public TTable? HookInteractConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICableWay HookInteractConfigAsICableWay()
	{
		return this.HookInteractConfig<ICableWay>().Value;
	}

	public IChargeSlashHook HookInteractConfigAsIChargeSlashHook()
	{
		return this.HookInteractConfig<IChargeSlashHook>().Value;
	}

	public IChongLouHook HookInteractConfigAsIChongLouHook()
	{
		return this.HookInteractConfig<IChongLouHook>().Value;
	}

	public IFixedPointHook HookInteractConfigAsIFixedPointHook()
	{
		return this.HookInteractConfig<IFixedPointHook>().Value;
	}

	public IFlyingFeather HookInteractConfigAsIFlyingFeather()
	{
		return this.HookInteractConfig<IFlyingFeather>().Value;
	}

	public IFollowerShoot HookInteractConfigAsIFollowerShoot()
	{
		return this.HookInteractConfig<IFollowerShoot>().Value;
	}

	public IFoxJumpingPoint HookInteractConfigAsIFoxJumpingPoint()
	{
		return this.HookInteractConfig<IFoxJumpingPoint>().Value;
	}

	public IGravityHook HookInteractConfigAsIGravityHook()
	{
		return this.HookInteractConfig<IGravityHook>().Value;
	}

	public IHookSpaceStationEnergyCore HookInteractConfigAsIHookSpaceStationEnergyCore()
	{
		return this.HookInteractConfig<IHookSpaceStationEnergyCore>().Value;
	}

	public IKiteHook HookInteractConfigAsIKiteHook()
	{
		return this.HookInteractConfig<IKiteHook>().Value;
	}

	public IMechTransformHook HookInteractConfigAsIMechTransformHook()
	{
		return this.HookInteractConfig<IMechTransformHook>().Value;
	}

	public IMotorEjectHook HookInteractConfigAsIMotorEjectHook()
	{
		return this.HookInteractConfig<IMotorEjectHook>().Value;
	}

	public IMotorPullInteract HookInteractConfigAsIMotorPullInteract()
	{
		return this.HookInteractConfig<IMotorPullInteract>().Value;
	}

	public IMovementPointHook HookInteractConfigAsIMovementPointHook()
	{
		return this.HookInteractConfig<IMovementPointHook>().Value;
	}

	public IPilotThrow HookInteractConfigAsIPilotThrow()
	{
		return this.HookInteractConfig<IPilotThrow>().Value;
	}

	public IRagDollClimbingPoint HookInteractConfigAsIRagDollClimbingPoint()
	{
		return this.HookInteractConfig<IRagDollClimbingPoint>().Value;
	}

	public IRagDollJumpingPoint HookInteractConfigAsIRagDollJumpingPoint()
	{
		return this.HookInteractConfig<IRagDollJumpingPoint>().Value;
	}

	public ISlashHook HookInteractConfigAsISlashHook()
	{
		return this.HookInteractConfig<ISlashHook>().Value;
	}

	public ISuiGuangHook HookInteractConfigAsISuiGuangHook()
	{
		return this.HookInteractConfig<ISuiGuangHook>().Value;
	}

	public ISunSpiritLauncher HookInteractConfigAsISunSpiritLauncher()
	{
		return this.HookInteractConfig<ISunSpiritLauncher>().Value;
	}

	public IWaterBoxBigWeaponHook HookInteractConfigAsIWaterBoxBigWeaponHook()
	{
		return this.HookInteractConfig<IWaterBoxBigWeaponHook>().Value;
	}

	public static Offset<IHookLockPoint> CreateIHookLockPoint(FlatBufferBuilder builder, bool Disabled = false, Offset<ISphereTriggerShape> RangeOffset = default(Offset<ISphereTriggerShape>), float NonInteractiveInnerRadius = 0f, VectorOffset MatchRoleOption_typeOffset = default(VectorOffset), VectorOffset MatchRoleOptionOffset = default(VectorOffset), bool IgnorePlayCollision = false, bool UseRangeComponent = false, Offset<ICameraGaze> CameraGazeOffset = default(Offset<ICameraGaze>), Offset<IGazeNextPointAfterInteract> GazeNextPointAfterInteractOffset = default(Offset<IGazeNextPointAfterInteract>), bool InheritSpeed = false, StringOffset NormalEffectOffset = default(StringOffset), bool IsClimb = false, int PlayerStateRestritionId = 0, Offset<IConditionGroup> HookEnableConditionOffset = default(Offset<IConditionGroup>), float HookLockCd = 0f, bool IsDestroyedSelf = false, bool IsHideSelf = false, THookLockScreenDetectType ScreenDetectType_type = THookLockScreenDetectType.NONE, int ScreenDetectTypeOffset = 0, THookInteractConfig HookInteractConfig_type = THookInteractConfig.NONE, int HookInteractConfigOffset = 0, Offset<IMechHookInteractConfig> MechHookInteractConfigOffset = default(Offset<IMechHookInteractConfig>), Offset<IMotorHookConfig> MotorHookConfigOffset = default(Offset<IMotorHookConfig>), Offset<IHookGravityConfig> GravityConfigOffset = default(Offset<IHookGravityConfig>), bool DisableAtCreateStage = false, Offset<IHookPerformanceConfig> HookPerformanceConfigOffset = default(Offset<IHookPerformanceConfig>), ushort NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(27);
		AddHookPerformanceConfig(builder, HookPerformanceConfigOffset);
		AddGravityConfig(builder, GravityConfigOffset);
		AddMotorHookConfig(builder, MotorHookConfigOffset);
		AddMechHookInteractConfig(builder, MechHookInteractConfigOffset);
		AddHookInteractConfig(builder, HookInteractConfigOffset);
		AddScreenDetectType(builder, ScreenDetectTypeOffset);
		AddHookLockCd(builder, HookLockCd);
		AddHookEnableCondition(builder, HookEnableConditionOffset);
		AddPlayerStateRestritionId(builder, PlayerStateRestritionId);
		AddNormalEffect(builder, NormalEffectOffset);
		AddGazeNextPointAfterInteract(builder, GazeNextPointAfterInteractOffset);
		AddCameraGaze(builder, CameraGazeOffset);
		AddMatchRoleOption(builder, MatchRoleOptionOffset);
		AddMatchRoleOptionType(builder, MatchRoleOption_typeOffset);
		AddNonInteractiveInnerRadius(builder, NonInteractiveInnerRadius);
		AddRange(builder, RangeOffset);
		AddNullMask(builder, NullMask);
		AddDisableAtCreateStage(builder, DisableAtCreateStage);
		AddHookInteractConfigType(builder, HookInteractConfig_type);
		AddScreenDetectTypeType(builder, ScreenDetectType_type);
		AddIsHideSelf(builder, IsHideSelf);
		AddIsDestroyedSelf(builder, IsDestroyedSelf);
		AddIsClimb(builder, IsClimb);
		AddInheritSpeed(builder, InheritSpeed);
		AddUseRangeComponent(builder, UseRangeComponent);
		AddIgnorePlayCollision(builder, IgnorePlayCollision);
		AddDisabled(builder, Disabled);
		return EndIHookLockPoint(builder);
	}

	public static void StartIHookLockPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(27);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRange(FlatBufferBuilder builder, Offset<ISphereTriggerShape> rangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rangeOffset.Value, 0);
	}

	public static void AddNonInteractiveInnerRadius(FlatBufferBuilder builder, float nonInteractiveInnerRadius)
	{
		builder.AddFloat(2, nonInteractiveInnerRadius, 0.0);
	}

	public static void AddMatchRoleOptionType(FlatBufferBuilder builder, VectorOffset matchRoleOptionTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, matchRoleOptionTypeOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionTypeVector(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TMatchRoleOption> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TMatchRoleOption>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddMatchRoleOption(FlatBufferBuilder builder, VectorOffset matchRoleOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, matchRoleOptionOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIgnorePlayCollision(FlatBufferBuilder builder, bool ignorePlayCollision)
	{
		builder.AddBool(5, ignorePlayCollision, false);
	}

	public static void AddUseRangeComponent(FlatBufferBuilder builder, bool useRangeComponent)
	{
		builder.AddBool(6, useRangeComponent, false);
	}

	public static void AddCameraGaze(FlatBufferBuilder builder, Offset<ICameraGaze> cameraGazeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, cameraGazeOffset.Value, 0);
	}

	public static void AddGazeNextPointAfterInteract(FlatBufferBuilder builder, Offset<IGazeNextPointAfterInteract> gazeNextPointAfterInteractOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, gazeNextPointAfterInteractOffset.Value, 0);
	}

	public static void AddInheritSpeed(FlatBufferBuilder builder, bool inheritSpeed)
	{
		builder.AddBool(9, inheritSpeed, false);
	}

	public static void AddNormalEffect(FlatBufferBuilder builder, StringOffset normalEffectOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, normalEffectOffset.Value, 0);
	}

	public static void AddIsClimb(FlatBufferBuilder builder, bool isClimb)
	{
		builder.AddBool(11, isClimb, false);
	}

	public static void AddPlayerStateRestritionId(FlatBufferBuilder builder, int playerStateRestritionId)
	{
		builder.AddInt(12, playerStateRestritionId, 0);
	}

	public static void AddHookEnableCondition(FlatBufferBuilder builder, Offset<IConditionGroup> hookEnableConditionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, hookEnableConditionOffset.Value, 0);
	}

	public static void AddHookLockCd(FlatBufferBuilder builder, float hookLockCd)
	{
		builder.AddFloat(14, hookLockCd, 0.0);
	}

	public static void AddIsDestroyedSelf(FlatBufferBuilder builder, bool isDestroyedSelf)
	{
		builder.AddBool(15, isDestroyedSelf, false);
	}

	public static void AddIsHideSelf(FlatBufferBuilder builder, bool isHideSelf)
	{
		builder.AddBool(16, isHideSelf, false);
	}

	public static void AddScreenDetectTypeType(FlatBufferBuilder builder, THookLockScreenDetectType screenDetectTypeType)
	{
		builder.AddByte(17, (byte)screenDetectTypeType, (byte)0);
	}

	public static void AddScreenDetectType(FlatBufferBuilder builder, int screenDetectTypeOffset)
	{
		builder.AddOffset(18, screenDetectTypeOffset, 0);
	}

	public static void AddHookInteractConfigType(FlatBufferBuilder builder, THookInteractConfig hookInteractConfigType)
	{
		builder.AddByte(19, (byte)hookInteractConfigType, (byte)0);
	}

	public static void AddHookInteractConfig(FlatBufferBuilder builder, int hookInteractConfigOffset)
	{
		builder.AddOffset(20, hookInteractConfigOffset, 0);
	}

	public static void AddMechHookInteractConfig(FlatBufferBuilder builder, Offset<IMechHookInteractConfig> mechHookInteractConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(21, mechHookInteractConfigOffset.Value, 0);
	}

	public static void AddMotorHookConfig(FlatBufferBuilder builder, Offset<IMotorHookConfig> motorHookConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(22, motorHookConfigOffset.Value, 0);
	}

	public static void AddGravityConfig(FlatBufferBuilder builder, Offset<IHookGravityConfig> gravityConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(23, gravityConfigOffset.Value, 0);
	}

	public static void AddDisableAtCreateStage(FlatBufferBuilder builder, bool disableAtCreateStage)
	{
		builder.AddBool(24, disableAtCreateStage, false);
	}

	public static void AddHookPerformanceConfig(FlatBufferBuilder builder, Offset<IHookPerformanceConfig> hookPerformanceConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(25, hookPerformanceConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(26, nullMask, (ushort)0);
	}

	public static Offset<IHookLockPoint> EndIHookLockPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHookLockPoint>(builder.EndTable());
	}

	public IHookLockPointT UnPack()
	{
		IHookLockPointT hookLockPointT = new IHookLockPointT();
		UnPackTo(hookLockPointT);
		return hookLockPointT;
	}

	public void UnPackTo(IHookLockPointT _o)
	{
		_o.Disabled = Disabled;
		_o.Range = (Range.HasValue ? Range.Value.UnPack() : null);
		_o.NonInteractiveInnerRadius = NonInteractiveInnerRadius;
		_o.MatchRoleOption = new List<TMatchRoleOptionUnion>();
		for (int i = 0; i < MatchRoleOptionLength; i++)
		{
			TMatchRoleOptionUnion tMatchRoleOptionUnion = new TMatchRoleOptionUnion();
			tMatchRoleOptionUnion.Type = MatchRoleOptionType(i);
			switch (MatchRoleOptionType(i))
			{
			case TMatchRoleOption.IMatchAssistCharacterRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchAssistCharacterRole>(i).HasValue ? this.MatchRoleOption<IMatchAssistCharacterRole>(i).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPhantomRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPhantomRole>(i).HasValue ? this.MatchRoleOption<IMatchPhantomRole>(i).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPlayerRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPlayerRole>(i).HasValue ? this.MatchRoleOption<IMatchPlayerRole>(i).Value.UnPack() : null);
				break;
			}
			_o.MatchRoleOption.Add(tMatchRoleOptionUnion);
		}
		_o.IgnorePlayCollision = IgnorePlayCollision;
		_o.UseRangeComponent = UseRangeComponent;
		_o.CameraGaze = (CameraGaze.HasValue ? CameraGaze.Value.UnPack() : null);
		_o.GazeNextPointAfterInteract = (GazeNextPointAfterInteract.HasValue ? GazeNextPointAfterInteract.Value.UnPack() : null);
		_o.InheritSpeed = InheritSpeed;
		_o.NormalEffect = NormalEffect;
		_o.IsClimb = IsClimb;
		_o.PlayerStateRestritionId = PlayerStateRestritionId;
		_o.HookEnableCondition = (HookEnableCondition.HasValue ? HookEnableCondition.Value.UnPack() : null);
		_o.HookLockCd = HookLockCd;
		_o.IsDestroyedSelf = IsDestroyedSelf;
		_o.IsHideSelf = IsHideSelf;
		_o.ScreenDetectType = new THookLockScreenDetectTypeUnion();
		_o.ScreenDetectType.Type = ScreenDetectTypeType;
		switch (ScreenDetectTypeType)
		{
		case THookLockScreenDetectType.IHookLockScreenDetectTypeCentralEllipse:
			_o.ScreenDetectType.Value = (this.ScreenDetectType<IHookLockScreenDetectTypeCentralEllipse>().HasValue ? this.ScreenDetectType<IHookLockScreenDetectTypeCentralEllipse>().Value.UnPack() : null);
			break;
		case THookLockScreenDetectType.IHookLockScreenDetectTypeFullScreen:
			_o.ScreenDetectType.Value = (this.ScreenDetectType<IHookLockScreenDetectTypeFullScreen>().HasValue ? this.ScreenDetectType<IHookLockScreenDetectTypeFullScreen>().Value.UnPack() : null);
			break;
		}
		_o.HookInteractConfig = new THookInteractConfigUnion();
		_o.HookInteractConfig.Type = HookInteractConfigType;
		switch (HookInteractConfigType)
		{
		case THookInteractConfig.ICableWay:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<ICableWay>().HasValue ? this.HookInteractConfig<ICableWay>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IChargeSlashHook:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IChargeSlashHook>().HasValue ? this.HookInteractConfig<IChargeSlashHook>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IChongLouHook:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IChongLouHook>().HasValue ? this.HookInteractConfig<IChongLouHook>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IFixedPointHook:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IFixedPointHook>().HasValue ? this.HookInteractConfig<IFixedPointHook>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IFlyingFeather:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IFlyingFeather>().HasValue ? this.HookInteractConfig<IFlyingFeather>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IFollowerShoot:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IFollowerShoot>().HasValue ? this.HookInteractConfig<IFollowerShoot>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IFoxJumpingPoint:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IFoxJumpingPoint>().HasValue ? this.HookInteractConfig<IFoxJumpingPoint>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IGravityHook:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IGravityHook>().HasValue ? this.HookInteractConfig<IGravityHook>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IHookSpaceStationEnergyCore:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IHookSpaceStationEnergyCore>().HasValue ? this.HookInteractConfig<IHookSpaceStationEnergyCore>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IKiteHook:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IKiteHook>().HasValue ? this.HookInteractConfig<IKiteHook>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IMechTransformHook:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IMechTransformHook>().HasValue ? this.HookInteractConfig<IMechTransformHook>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IMotorEjectHook:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IMotorEjectHook>().HasValue ? this.HookInteractConfig<IMotorEjectHook>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IMotorPullInteract:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IMotorPullInteract>().HasValue ? this.HookInteractConfig<IMotorPullInteract>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IMovementPointHook:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IMovementPointHook>().HasValue ? this.HookInteractConfig<IMovementPointHook>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IPilotThrow:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IPilotThrow>().HasValue ? this.HookInteractConfig<IPilotThrow>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IRagDollClimbingPoint:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IRagDollClimbingPoint>().HasValue ? this.HookInteractConfig<IRagDollClimbingPoint>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IRagDollJumpingPoint:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IRagDollJumpingPoint>().HasValue ? this.HookInteractConfig<IRagDollJumpingPoint>().Value.UnPack() : null);
			break;
		case THookInteractConfig.ISlashHook:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<ISlashHook>().HasValue ? this.HookInteractConfig<ISlashHook>().Value.UnPack() : null);
			break;
		case THookInteractConfig.ISuiGuangHook:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<ISuiGuangHook>().HasValue ? this.HookInteractConfig<ISuiGuangHook>().Value.UnPack() : null);
			break;
		case THookInteractConfig.ISunSpiritLauncher:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<ISunSpiritLauncher>().HasValue ? this.HookInteractConfig<ISunSpiritLauncher>().Value.UnPack() : null);
			break;
		case THookInteractConfig.IWaterBoxBigWeaponHook:
			_o.HookInteractConfig.Value = (this.HookInteractConfig<IWaterBoxBigWeaponHook>().HasValue ? this.HookInteractConfig<IWaterBoxBigWeaponHook>().Value.UnPack() : null);
			break;
		}
		_o.MechHookInteractConfig = (MechHookInteractConfig.HasValue ? MechHookInteractConfig.Value.UnPack() : null);
		_o.MotorHookConfig = (MotorHookConfig.HasValue ? MotorHookConfig.Value.UnPack() : null);
		_o.GravityConfig = (GravityConfig.HasValue ? GravityConfig.Value.UnPack() : null);
		_o.DisableAtCreateStage = DisableAtCreateStage;
		_o.HookPerformanceConfig = (HookPerformanceConfig.HasValue ? HookPerformanceConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IHookLockPoint> Pack(FlatBufferBuilder builder, IHookLockPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISphereTriggerShape> rangeOffset = ((_o.Range == null) ? default(Offset<ISphereTriggerShape>) : ISphereTriggerShape.Pack(builder, _o.Range));
		VectorOffset matchRoleOption_typeOffset = default;
		if (_o.MatchRoleOption != null)
		{
			TMatchRoleOption[] array = new TMatchRoleOption[_o.MatchRoleOption.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.MatchRoleOption[i].Type;
			}
			matchRoleOption_typeOffset = CreateMatchRoleOptionTypeVector(builder, array);
		}
		VectorOffset matchRoleOptionOffset = default;
		if (_o.MatchRoleOption != null)
		{
			int[] array2 = new int[_o.MatchRoleOption.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TMatchRoleOptionUnion.Pack(builder, _o.MatchRoleOption[j]);
			}
			matchRoleOptionOffset = CreateMatchRoleOptionVector(builder, array2);
		}
		Offset<ICameraGaze> cameraGazeOffset = ((_o.CameraGaze == null) ? default(Offset<ICameraGaze>) : ICameraGaze.Pack(builder, _o.CameraGaze));
		Offset<IGazeNextPointAfterInteract> gazeNextPointAfterInteractOffset = ((_o.GazeNextPointAfterInteract == null) ? default(Offset<IGazeNextPointAfterInteract>) : IGazeNextPointAfterInteract.Pack(builder, _o.GazeNextPointAfterInteract));
		StringOffset normalEffectOffset = ((_o.NormalEffect == null) ? default(StringOffset) : builder.CreateString(_o.NormalEffect));
		Offset<IConditionGroup> hookEnableConditionOffset = ((_o.HookEnableCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.HookEnableCondition));
		THookLockScreenDetectType screenDetectType_type = ((_o.ScreenDetectType != null) ? _o.ScreenDetectType.Type : THookLockScreenDetectType.NONE);
		int screenDetectTypeOffset = ((_o.ScreenDetectType != null) ? THookLockScreenDetectTypeUnion.Pack(builder, _o.ScreenDetectType) : 0);
		THookInteractConfig hookInteractConfig_type = ((_o.HookInteractConfig != null) ? _o.HookInteractConfig.Type : THookInteractConfig.NONE);
		int hookInteractConfigOffset = ((_o.HookInteractConfig != null) ? THookInteractConfigUnion.Pack(builder, _o.HookInteractConfig) : 0);
		Offset<IMechHookInteractConfig> mechHookInteractConfigOffset = ((_o.MechHookInteractConfig == null) ? default(Offset<IMechHookInteractConfig>) : IMechHookInteractConfig.Pack(builder, _o.MechHookInteractConfig));
		Offset<IMotorHookConfig> motorHookConfigOffset = ((_o.MotorHookConfig == null) ? default(Offset<IMotorHookConfig>) : IMotorHookConfig.Pack(builder, _o.MotorHookConfig));
		Offset<IHookGravityConfig> gravityConfigOffset = ((_o.GravityConfig == null) ? default(Offset<IHookGravityConfig>) : IHookGravityConfig.Pack(builder, _o.GravityConfig));
		Offset<IHookPerformanceConfig> hookPerformanceConfigOffset = ((_o.HookPerformanceConfig == null) ? default(Offset<IHookPerformanceConfig>) : IHookPerformanceConfig.Pack(builder, _o.HookPerformanceConfig));
		return CreateIHookLockPoint(builder, _o.Disabled, rangeOffset, _o.NonInteractiveInnerRadius, matchRoleOption_typeOffset, matchRoleOptionOffset, _o.IgnorePlayCollision, _o.UseRangeComponent, cameraGazeOffset, gazeNextPointAfterInteractOffset, _o.InheritSpeed, normalEffectOffset, _o.IsClimb, _o.PlayerStateRestritionId, hookEnableConditionOffset, _o.HookLockCd, _o.IsDestroyedSelf, _o.IsHideSelf, screenDetectType_type, screenDetectTypeOffset, hookInteractConfig_type, hookInteractConfigOffset, mechHookInteractConfigOffset, motorHookConfigOffset, gravityConfigOffset, _o.DisableAtCreateStage, hookPerformanceConfigOffset, _o.NullMask);
	}
}
