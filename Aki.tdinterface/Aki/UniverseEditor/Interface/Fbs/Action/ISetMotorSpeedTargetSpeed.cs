using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetMotorSpeedTargetSpeed : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorSpeedType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorSpeedType.TargetSpeed;
			}
			return (EMotorSpeedType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float TargetSpeed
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

	public float TransitionTime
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

	public TEaseCurveType ChangeSpeedCurveType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TEaseCurveType.NONE;
			}
			return (TEaseCurveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool NotAllowSpeedAdjustmentIfExceed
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

	public bool NotAllowSpeedAdjustmentIfBelow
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

	public static ISetMotorSpeedTargetSpeed GetRootAsISetMotorSpeedTargetSpeed(ByteBuffer _bb)
	{
		return GetRootAsISetMotorSpeedTargetSpeed(_bb, default);
	}

	public static ISetMotorSpeedTargetSpeed GetRootAsISetMotorSpeedTargetSpeed(ByteBuffer _bb, ISetMotorSpeedTargetSpeed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetMotorSpeedTargetSpeed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ChangeSpeedCurve<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEaseCurveCustom ChangeSpeedCurveAsIEaseCurveCustom()
	{
		return this.ChangeSpeedCurve<IEaseCurveCustom>().Value;
	}

	public IEaseCurvePreset ChangeSpeedCurveAsIEaseCurvePreset()
	{
		return this.ChangeSpeedCurve<IEaseCurvePreset>().Value;
	}

	public static Offset<ISetMotorSpeedTargetSpeed> CreateISetMotorSpeedTargetSpeed(FlatBufferBuilder builder, EMotorSpeedType Type = EMotorSpeedType.TargetSpeed, float TargetSpeed = 0f, float TransitionTime = 0f, TEaseCurveType ChangeSpeedCurve_type = TEaseCurveType.NONE, int ChangeSpeedCurveOffset = 0, bool NotAllowSpeedAdjustmentIfExceed = false, bool NotAllowSpeedAdjustmentIfBelow = false, byte NullMask = 0)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddChangeSpeedCurve(builder, ChangeSpeedCurveOffset);
		AddTransitionTime(builder, TransitionTime);
		AddTargetSpeed(builder, TargetSpeed);
		AddNullMask(builder, NullMask);
		AddNotAllowSpeedAdjustmentIfBelow(builder, NotAllowSpeedAdjustmentIfBelow);
		AddNotAllowSpeedAdjustmentIfExceed(builder, NotAllowSpeedAdjustmentIfExceed);
		AddChangeSpeedCurveType(builder, ChangeSpeedCurve_type);
		AddType(builder, Type);
		return EndISetMotorSpeedTargetSpeed(builder);
	}

	public static void StartISetMotorSpeedTargetSpeed(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorSpeedType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetSpeed(FlatBufferBuilder builder, float targetSpeed)
	{
		builder.AddFloat(1, targetSpeed, 0.0);
	}

	public static void AddTransitionTime(FlatBufferBuilder builder, float transitionTime)
	{
		builder.AddFloat(2, transitionTime, 0.0);
	}

	public static void AddChangeSpeedCurveType(FlatBufferBuilder builder, TEaseCurveType changeSpeedCurveType)
	{
		builder.AddByte(3, (byte)changeSpeedCurveType, (byte)0);
	}

	public static void AddChangeSpeedCurve(FlatBufferBuilder builder, int changeSpeedCurveOffset)
	{
		builder.AddOffset(4, changeSpeedCurveOffset, 0);
	}

	public static void AddNotAllowSpeedAdjustmentIfExceed(FlatBufferBuilder builder, bool notAllowSpeedAdjustmentIfExceed)
	{
		builder.AddBool(5, notAllowSpeedAdjustmentIfExceed, false);
	}

	public static void AddNotAllowSpeedAdjustmentIfBelow(FlatBufferBuilder builder, bool notAllowSpeedAdjustmentIfBelow)
	{
		builder.AddBool(6, notAllowSpeedAdjustmentIfBelow, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ISetMotorSpeedTargetSpeed> EndISetMotorSpeedTargetSpeed(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetMotorSpeedTargetSpeed>(builder.EndTable());
	}

	public ISetMotorSpeedTargetSpeedT UnPack()
	{
		ISetMotorSpeedTargetSpeedT setMotorSpeedTargetSpeedT = new ISetMotorSpeedTargetSpeedT();
		UnPackTo(setMotorSpeedTargetSpeedT);
		return setMotorSpeedTargetSpeedT;
	}

	public void UnPackTo(ISetMotorSpeedTargetSpeedT _o)
	{
		_o.Type = Type;
		_o.TargetSpeed = TargetSpeed;
		_o.TransitionTime = TransitionTime;
		_o.ChangeSpeedCurve = new TEaseCurveTypeUnion();
		_o.ChangeSpeedCurve.Type = ChangeSpeedCurveType;
		switch (ChangeSpeedCurveType)
		{
		case TEaseCurveType.IEaseCurveCustom:
			_o.ChangeSpeedCurve.Value = (this.ChangeSpeedCurve<IEaseCurveCustom>().HasValue ? this.ChangeSpeedCurve<IEaseCurveCustom>().Value.UnPack() : null);
			break;
		case TEaseCurveType.IEaseCurvePreset:
			_o.ChangeSpeedCurve.Value = (this.ChangeSpeedCurve<IEaseCurvePreset>().HasValue ? this.ChangeSpeedCurve<IEaseCurvePreset>().Value.UnPack() : null);
			break;
		}
		_o.NotAllowSpeedAdjustmentIfExceed = NotAllowSpeedAdjustmentIfExceed;
		_o.NotAllowSpeedAdjustmentIfBelow = NotAllowSpeedAdjustmentIfBelow;
		_o.NullMask = NullMask;
	}

	public static Offset<ISetMotorSpeedTargetSpeed> Pack(FlatBufferBuilder builder, ISetMotorSpeedTargetSpeedT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TEaseCurveType changeSpeedCurve_type = ((_o.ChangeSpeedCurve != null) ? _o.ChangeSpeedCurve.Type : TEaseCurveType.NONE);
		int changeSpeedCurveOffset = ((_o.ChangeSpeedCurve != null) ? TEaseCurveTypeUnion.Pack(builder, _o.ChangeSpeedCurve) : 0);
		return CreateISetMotorSpeedTargetSpeed(builder, _o.Type, _o.TargetSpeed, _o.TransitionTime, changeSpeedCurve_type, changeSpeedCurveOffset, _o.NotAllowSpeedAdjustmentIfExceed, _o.NotAllowSpeedAdjustmentIfBelow, _o.NullMask);
	}
}
