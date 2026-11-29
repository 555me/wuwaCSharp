using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Physics;

public struct IPhysicsAngularLimit : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TAngularConstraintMotion Swing1MotionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TAngularConstraintMotion.NONE;
			}
			return (TAngularConstraintMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TAngularConstraintMotion Swing2MotionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TAngularConstraintMotion.NONE;
			}
			return (TAngularConstraintMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TAngularConstraintMotion TwistMotionType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TAngularConstraintMotion.NONE;
			}
			return (TAngularConstraintMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? AngularRotationOffset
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhysicsAngularLimit GetRootAsIPhysicsAngularLimit(ByteBuffer _bb)
	{
		return GetRootAsIPhysicsAngularLimit(_bb, default);
	}

	public static IPhysicsAngularLimit GetRootAsIPhysicsAngularLimit(ByteBuffer _bb, IPhysicsAngularLimit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhysicsAngularLimit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Swing1Motion<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAcmFree Swing1MotionAsIAcmFree()
	{
		return this.Swing1Motion<IAcmFree>().Value;
	}

	public IAcmLimited Swing1MotionAsIAcmLimited()
	{
		return this.Swing1Motion<IAcmLimited>().Value;
	}

	public IAcmLocked Swing1MotionAsIAcmLocked()
	{
		return this.Swing1Motion<IAcmLocked>().Value;
	}

	public TTable? Swing2Motion<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAcmFree Swing2MotionAsIAcmFree()
	{
		return this.Swing2Motion<IAcmFree>().Value;
	}

	public IAcmLimited Swing2MotionAsIAcmLimited()
	{
		return this.Swing2Motion<IAcmLimited>().Value;
	}

	public IAcmLocked Swing2MotionAsIAcmLocked()
	{
		return this.Swing2Motion<IAcmLocked>().Value;
	}

	public TTable? TwistMotion<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAcmFree TwistMotionAsIAcmFree()
	{
		return this.TwistMotion<IAcmFree>().Value;
	}

	public IAcmLimited TwistMotionAsIAcmLimited()
	{
		return this.TwistMotion<IAcmLimited>().Value;
	}

	public IAcmLocked TwistMotionAsIAcmLocked()
	{
		return this.TwistMotion<IAcmLocked>().Value;
	}

	public static Offset<IPhysicsAngularLimit> CreateIPhysicsAngularLimit(FlatBufferBuilder builder, TAngularConstraintMotion Swing1Motion_type = TAngularConstraintMotion.NONE, int Swing1MotionOffset = 0, TAngularConstraintMotion Swing2Motion_type = TAngularConstraintMotion.NONE, int Swing2MotionOffset = 0, TAngularConstraintMotion TwistMotion_type = TAngularConstraintMotion.NONE, int TwistMotionOffset = 0, Offset<IVectorInfo> AngularRotationOffsetOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddAngularRotationOffset(builder, AngularRotationOffsetOffset);
		AddTwistMotion(builder, TwistMotionOffset);
		AddSwing2Motion(builder, Swing2MotionOffset);
		AddSwing1Motion(builder, Swing1MotionOffset);
		AddTwistMotionType(builder, TwistMotion_type);
		AddSwing2MotionType(builder, Swing2Motion_type);
		AddSwing1MotionType(builder, Swing1Motion_type);
		return EndIPhysicsAngularLimit(builder);
	}

	public static void StartIPhysicsAngularLimit(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddSwing1MotionType(FlatBufferBuilder builder, TAngularConstraintMotion swing1MotionType)
	{
		builder.AddByte(0, (byte)swing1MotionType, (byte)0);
	}

	public static void AddSwing1Motion(FlatBufferBuilder builder, int swing1MotionOffset)
	{
		builder.AddOffset(1, swing1MotionOffset, 0);
	}

	public static void AddSwing2MotionType(FlatBufferBuilder builder, TAngularConstraintMotion swing2MotionType)
	{
		builder.AddByte(2, (byte)swing2MotionType, (byte)0);
	}

	public static void AddSwing2Motion(FlatBufferBuilder builder, int swing2MotionOffset)
	{
		builder.AddOffset(3, swing2MotionOffset, 0);
	}

	public static void AddTwistMotionType(FlatBufferBuilder builder, TAngularConstraintMotion twistMotionType)
	{
		builder.AddByte(4, (byte)twistMotionType, (byte)0);
	}

	public static void AddTwistMotion(FlatBufferBuilder builder, int twistMotionOffset)
	{
		builder.AddOffset(5, twistMotionOffset, 0);
	}

	public static void AddAngularRotationOffset(FlatBufferBuilder builder, Offset<IVectorInfo> angularRotationOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, angularRotationOffsetOffset.Value, 0);
	}

	public static Offset<IPhysicsAngularLimit> EndIPhysicsAngularLimit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhysicsAngularLimit>(builder.EndTable());
	}

	public IPhysicsAngularLimitT UnPack()
	{
		IPhysicsAngularLimitT physicsAngularLimitT = new IPhysicsAngularLimitT();
		UnPackTo(physicsAngularLimitT);
		return physicsAngularLimitT;
	}

	public void UnPackTo(IPhysicsAngularLimitT _o)
	{
		_o.Swing1Motion = new TAngularConstraintMotionUnion();
		_o.Swing1Motion.Type = Swing1MotionType;
		switch (Swing1MotionType)
		{
		case TAngularConstraintMotion.IAcmFree:
			_o.Swing1Motion.Value = (this.Swing1Motion<IAcmFree>().HasValue ? this.Swing1Motion<IAcmFree>().Value.UnPack() : null);
			break;
		case TAngularConstraintMotion.IAcmLimited:
			_o.Swing1Motion.Value = (this.Swing1Motion<IAcmLimited>().HasValue ? this.Swing1Motion<IAcmLimited>().Value.UnPack() : null);
			break;
		case TAngularConstraintMotion.IAcmLocked:
			_o.Swing1Motion.Value = (this.Swing1Motion<IAcmLocked>().HasValue ? this.Swing1Motion<IAcmLocked>().Value.UnPack() : null);
			break;
		}
		_o.Swing2Motion = new TAngularConstraintMotionUnion();
		_o.Swing2Motion.Type = Swing2MotionType;
		switch (Swing2MotionType)
		{
		case TAngularConstraintMotion.IAcmFree:
			_o.Swing2Motion.Value = (this.Swing2Motion<IAcmFree>().HasValue ? this.Swing2Motion<IAcmFree>().Value.UnPack() : null);
			break;
		case TAngularConstraintMotion.IAcmLimited:
			_o.Swing2Motion.Value = (this.Swing2Motion<IAcmLimited>().HasValue ? this.Swing2Motion<IAcmLimited>().Value.UnPack() : null);
			break;
		case TAngularConstraintMotion.IAcmLocked:
			_o.Swing2Motion.Value = (this.Swing2Motion<IAcmLocked>().HasValue ? this.Swing2Motion<IAcmLocked>().Value.UnPack() : null);
			break;
		}
		_o.TwistMotion = new TAngularConstraintMotionUnion();
		_o.TwistMotion.Type = TwistMotionType;
		switch (TwistMotionType)
		{
		case TAngularConstraintMotion.IAcmFree:
			_o.TwistMotion.Value = (this.TwistMotion<IAcmFree>().HasValue ? this.TwistMotion<IAcmFree>().Value.UnPack() : null);
			break;
		case TAngularConstraintMotion.IAcmLimited:
			_o.TwistMotion.Value = (this.TwistMotion<IAcmLimited>().HasValue ? this.TwistMotion<IAcmLimited>().Value.UnPack() : null);
			break;
		case TAngularConstraintMotion.IAcmLocked:
			_o.TwistMotion.Value = (this.TwistMotion<IAcmLocked>().HasValue ? this.TwistMotion<IAcmLocked>().Value.UnPack() : null);
			break;
		}
		_o.AngularRotationOffset = (AngularRotationOffset.HasValue ? AngularRotationOffset.Value.UnPack() : null);
	}

	public static Offset<IPhysicsAngularLimit> Pack(FlatBufferBuilder builder, IPhysicsAngularLimitT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAngularConstraintMotion swing1Motion_type = ((_o.Swing1Motion != null) ? _o.Swing1Motion.Type : TAngularConstraintMotion.NONE);
		int swing1MotionOffset = ((_o.Swing1Motion != null) ? TAngularConstraintMotionUnion.Pack(builder, _o.Swing1Motion) : 0);
		TAngularConstraintMotion swing2Motion_type = ((_o.Swing2Motion != null) ? _o.Swing2Motion.Type : TAngularConstraintMotion.NONE);
		int swing2MotionOffset = ((_o.Swing2Motion != null) ? TAngularConstraintMotionUnion.Pack(builder, _o.Swing2Motion) : 0);
		TAngularConstraintMotion twistMotion_type = ((_o.TwistMotion != null) ? _o.TwistMotion.Type : TAngularConstraintMotion.NONE);
		int twistMotionOffset = ((_o.TwistMotion != null) ? TAngularConstraintMotionUnion.Pack(builder, _o.TwistMotion) : 0);
		Offset<IVectorInfo> angularRotationOffsetOffset = ((_o.AngularRotationOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.AngularRotationOffset));
		return CreateIPhysicsAngularLimit(builder, swing1Motion_type, swing1MotionOffset, swing2Motion_type, swing2MotionOffset, twistMotion_type, twistMotionOffset, angularRotationOffsetOffset);
	}
}
