using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPathLineMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMovePattern Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMovePattern.PathLine;
			}
			return (ESplineMovePattern)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float MaxOffsetDistance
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

	public bool IsOneWay
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float LayerVerticalLimit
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

	public bool DynamicGravity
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

	public float GravitySwitchAngularVelocity
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int AutoExitDistance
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

	public TPathLineFacingConfig FacingConfigType
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return TPathLineFacingConfig.NONE;
			}
			return (TPathLineFacingConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string SplineMoveConfigDaPath
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsAdaptiveClimbInput
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsDisableStopAnim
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

	public bool IsAllowEarlyExitClimb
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

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(30);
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

	public static IPathLineMove GetRootAsIPathLineMove(ByteBuffer _bb)
	{
		return GetRootAsIPathLineMove(_bb, default);
	}

	public static IPathLineMove GetRootAsIPathLineMove(ByteBuffer _bb, IPathLineMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPathLineMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? FacingConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPathLineFacingCurrentDirection FacingConfigAsIPathLineFacingCurrentDirection()
	{
		return this.FacingConfig<IPathLineFacingCurrentDirection>().Value;
	}

	public IPathLineFacingCustomDirection FacingConfigAsIPathLineFacingCustomDirection()
	{
		return this.FacingConfig<IPathLineFacingCustomDirection>().Value;
	}

	public Span<byte> GetSplineMoveConfigDaPathBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetSplineMoveConfigDaPathArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public static Offset<IPathLineMove> CreateIPathLineMove(FlatBufferBuilder builder, ESplineMovePattern Type = ESplineMovePattern.PathLine, float MaxOffsetDistance = 0f, bool IsOneWay = false, float LayerVerticalLimit = 0f, bool DynamicGravity = false, float GravitySwitchAngularVelocity = 0f, int AutoExitDistance = 0, TPathLineFacingConfig FacingConfig_type = TPathLineFacingConfig.NONE, int FacingConfigOffset = 0, StringOffset SplineMoveConfigDaPathOffset = default(StringOffset), bool IsAdaptiveClimbInput = false, bool IsDisableStopAnim = false, bool IsAllowEarlyExitClimb = false, ushort NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(14);
		AddSplineMoveConfigDaPath(builder, SplineMoveConfigDaPathOffset);
		AddFacingConfig(builder, FacingConfigOffset);
		AddAutoExitDistance(builder, AutoExitDistance);
		AddGravitySwitchAngularVelocity(builder, GravitySwitchAngularVelocity);
		AddLayerVerticalLimit(builder, LayerVerticalLimit);
		AddMaxOffsetDistance(builder, MaxOffsetDistance);
		AddNullMask(builder, NullMask);
		AddIsAllowEarlyExitClimb(builder, IsAllowEarlyExitClimb);
		AddIsDisableStopAnim(builder, IsDisableStopAnim);
		AddIsAdaptiveClimbInput(builder, IsAdaptiveClimbInput);
		AddFacingConfigType(builder, FacingConfig_type);
		AddDynamicGravity(builder, DynamicGravity);
		AddIsOneWay(builder, IsOneWay);
		AddType(builder, Type);
		return EndIPathLineMove(builder);
	}

	public static void StartIPathLineMove(FlatBufferBuilder builder)
	{
		builder.StartTable(14);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineMovePattern type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMaxOffsetDistance(FlatBufferBuilder builder, float maxOffsetDistance)
	{
		builder.AddFloat(1, maxOffsetDistance, 0.0);
	}

	public static void AddIsOneWay(FlatBufferBuilder builder, bool isOneWay)
	{
		builder.AddBool(2, isOneWay, false);
	}

	public static void AddLayerVerticalLimit(FlatBufferBuilder builder, float layerVerticalLimit)
	{
		builder.AddFloat(3, layerVerticalLimit, 0.0);
	}

	public static void AddDynamicGravity(FlatBufferBuilder builder, bool dynamicGravity)
	{
		builder.AddBool(4, dynamicGravity, false);
	}

	public static void AddGravitySwitchAngularVelocity(FlatBufferBuilder builder, float gravitySwitchAngularVelocity)
	{
		builder.AddFloat(5, gravitySwitchAngularVelocity, 0.0);
	}

	public static void AddAutoExitDistance(FlatBufferBuilder builder, int autoExitDistance)
	{
		builder.AddInt(6, autoExitDistance, 0);
	}

	public static void AddFacingConfigType(FlatBufferBuilder builder, TPathLineFacingConfig facingConfigType)
	{
		builder.AddByte(7, (byte)facingConfigType, (byte)0);
	}

	public static void AddFacingConfig(FlatBufferBuilder builder, int facingConfigOffset)
	{
		builder.AddOffset(8, facingConfigOffset, 0);
	}

	public static void AddSplineMoveConfigDaPath(FlatBufferBuilder builder, StringOffset splineMoveConfigDaPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, splineMoveConfigDaPathOffset.Value, 0);
	}

	public static void AddIsAdaptiveClimbInput(FlatBufferBuilder builder, bool isAdaptiveClimbInput)
	{
		builder.AddBool(10, isAdaptiveClimbInput, false);
	}

	public static void AddIsDisableStopAnim(FlatBufferBuilder builder, bool isDisableStopAnim)
	{
		builder.AddBool(11, isDisableStopAnim, false);
	}

	public static void AddIsAllowEarlyExitClimb(FlatBufferBuilder builder, bool isAllowEarlyExitClimb)
	{
		builder.AddBool(12, isAllowEarlyExitClimb, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(13, nullMask, (ushort)0);
	}

	public static Offset<IPathLineMove> EndIPathLineMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPathLineMove>(builder.EndTable());
	}

	public IPathLineMoveT UnPack()
	{
		IPathLineMoveT pathLineMoveT = new IPathLineMoveT();
		UnPackTo(pathLineMoveT);
		return pathLineMoveT;
	}

	public void UnPackTo(IPathLineMoveT _o)
	{
		_o.Type = Type;
		_o.MaxOffsetDistance = MaxOffsetDistance;
		_o.IsOneWay = IsOneWay;
		_o.LayerVerticalLimit = LayerVerticalLimit;
		_o.DynamicGravity = DynamicGravity;
		_o.GravitySwitchAngularVelocity = GravitySwitchAngularVelocity;
		_o.AutoExitDistance = AutoExitDistance;
		_o.FacingConfig = new TPathLineFacingConfigUnion();
		_o.FacingConfig.Type = FacingConfigType;
		switch (FacingConfigType)
		{
		case TPathLineFacingConfig.IPathLineFacingCurrentDirection:
			_o.FacingConfig.Value = (this.FacingConfig<IPathLineFacingCurrentDirection>().HasValue ? this.FacingConfig<IPathLineFacingCurrentDirection>().Value.UnPack() : null);
			break;
		case TPathLineFacingConfig.IPathLineFacingCustomDirection:
			_o.FacingConfig.Value = (this.FacingConfig<IPathLineFacingCustomDirection>().HasValue ? this.FacingConfig<IPathLineFacingCustomDirection>().Value.UnPack() : null);
			break;
		}
		_o.SplineMoveConfigDaPath = SplineMoveConfigDaPath;
		_o.IsAdaptiveClimbInput = IsAdaptiveClimbInput;
		_o.IsDisableStopAnim = IsDisableStopAnim;
		_o.IsAllowEarlyExitClimb = IsAllowEarlyExitClimb;
		_o.NullMask = NullMask;
	}

	public static Offset<IPathLineMove> Pack(FlatBufferBuilder builder, IPathLineMoveT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TPathLineFacingConfig facingConfig_type = ((_o.FacingConfig != null) ? _o.FacingConfig.Type : TPathLineFacingConfig.NONE);
		int facingConfigOffset = ((_o.FacingConfig != null) ? TPathLineFacingConfigUnion.Pack(builder, _o.FacingConfig) : 0);
		StringOffset splineMoveConfigDaPathOffset = ((_o.SplineMoveConfigDaPath == null) ? default(StringOffset) : builder.CreateString(_o.SplineMoveConfigDaPath));
		return CreateIPathLineMove(builder, _o.Type, _o.MaxOffsetDistance, _o.IsOneWay, _o.LayerVerticalLimit, _o.DynamicGravity, _o.GravitySwitchAngularVelocity, _o.AutoExitDistance, facingConfig_type, facingConfigOffset, splineMoveConfigDaPathOffset, _o.IsAdaptiveClimbInput, _o.IsDisableStopAnim, _o.IsAllowEarlyExitClimb, _o.NullMask);
	}
}
