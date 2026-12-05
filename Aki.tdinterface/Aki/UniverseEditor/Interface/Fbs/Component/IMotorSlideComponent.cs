using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMotorSlideComponent : IFlatbufferObject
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

	public IConditionGroup? EnableConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float MaxAngle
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

	public string MotorSlideDtName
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IMotorSlideComponent GetRootAsIMotorSlideComponent(ByteBuffer _bb)
	{
		return GetRootAsIMotorSlideComponent(_bb, default);
	}

	public static IMotorSlideComponent GetRootAsIMotorSlideComponent(ByteBuffer _bb, IMotorSlideComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorSlideComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMotorSlideDtNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMotorSlideDtNameArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IMotorSlideComponent> CreateIMotorSlideComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IConditionGroup> EnableConditionsOffset = default(Offset<IConditionGroup>), float MaxAngle = 0f, StringOffset MotorSlideDtNameOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMotorSlideDtName(builder, MotorSlideDtNameOffset);
		AddMaxAngle(builder, MaxAngle);
		AddEnableConditions(builder, EnableConditionsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIMotorSlideComponent(builder);
	}

	public static void StartIMotorSlideComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddEnableConditions(FlatBufferBuilder builder, Offset<IConditionGroup> enableConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, enableConditionsOffset.Value, 0);
	}

	public static void AddMaxAngle(FlatBufferBuilder builder, float maxAngle)
	{
		builder.AddFloat(2, maxAngle, 0.0);
	}

	public static void AddMotorSlideDtName(FlatBufferBuilder builder, StringOffset motorSlideDtNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, motorSlideDtNameOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IMotorSlideComponent> EndIMotorSlideComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorSlideComponent>(builder.EndTable());
	}

	public IMotorSlideComponentT UnPack()
	{
		IMotorSlideComponentT motorSlideComponentT = new IMotorSlideComponentT();
		UnPackTo(motorSlideComponentT);
		return motorSlideComponentT;
	}

	public void UnPackTo(IMotorSlideComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.EnableConditions = (EnableConditions.HasValue ? EnableConditions.Value.UnPack() : null);
		_o.MaxAngle = MaxAngle;
		_o.MotorSlideDtName = MotorSlideDtName;
		_o.NullMask = NullMask;
	}

	public static Offset<IMotorSlideComponent> Pack(FlatBufferBuilder builder, IMotorSlideComponentT _o)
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> enableConditionsOffset = ((_o.EnableConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.EnableConditions));
		StringOffset motorSlideDtNameOffset = ((_o.MotorSlideDtName == null) ? default(StringOffset) : builder.CreateString(_o.MotorSlideDtName));
		return CreateIMotorSlideComponent(builder, _o.Disabled, enableConditionsOffset, _o.MaxAngle, motorSlideDtNameOffset, _o.NullMask);
	}
}
