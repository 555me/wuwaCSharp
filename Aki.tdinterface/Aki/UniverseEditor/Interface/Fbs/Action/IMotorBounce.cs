using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorBounce : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Height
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

	public float Time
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

	public string MotionCurve
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public EMotorBounceSkillType SkillType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EMotorBounceSkillType.None;
			}
			return (EMotorBounceSkillType)__p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IMotorBounce GetRootAsIMotorBounce(ByteBuffer _bb)
	{
		return GetRootAsIMotorBounce(_bb, default);
	}

	public static IMotorBounce GetRootAsIMotorBounce(ByteBuffer _bb, IMotorBounce obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorBounce __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMotionCurveBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMotionCurveArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IMotorBounce> CreateIMotorBounce(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, int Height = 0, float Time = 0f, StringOffset MotionCurveOffset = default(StringOffset), EMotorBounceSkillType SkillType = EMotorBounceSkillType.None, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddSkillType(builder, SkillType);
		AddMotionCurve(builder, MotionCurveOffset);
		AddTime(builder, Time);
		AddHeight(builder, Height);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIMotorBounce(builder);
	}

	public static void StartIMotorBounce(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHeight(FlatBufferBuilder builder, int height)
	{
		builder.AddInt(1, height, 0);
	}

	public static void AddTime(FlatBufferBuilder builder, float time)
	{
		builder.AddFloat(2, time, 0.0);
	}

	public static void AddMotionCurve(FlatBufferBuilder builder, StringOffset motionCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, motionCurveOffset.Value, 0);
	}

	public static void AddSkillType(FlatBufferBuilder builder, EMotorBounceSkillType skillType)
	{
		builder.AddInt(4, (int)skillType, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IMotorBounce> EndIMotorBounce(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorBounce>(builder.EndTable());
	}

	public IMotorBounceT UnPack()
	{
		IMotorBounceT motorBounceT = new IMotorBounceT();
		UnPackTo(motorBounceT);
		return motorBounceT;
	}

	public void UnPackTo(IMotorBounceT _o)
	{
		_o.Type = Type;
		_o.Height = Height;
		_o.Time = Time;
		_o.MotionCurve = MotionCurve;
		_o.SkillType = SkillType;
		_o.NullMask = NullMask;
	}

	public static Offset<IMotorBounce> Pack(FlatBufferBuilder builder, IMotorBounceT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset motionCurveOffset = ((_o.MotionCurve == null) ? default(StringOffset) : builder.CreateString(_o.MotionCurve));
		return CreateIMotorBounce(builder, _o.Type, _o.Height, _o.Time, motionCurveOffset, _o.SkillType, _o.NullMask);
	}
}
