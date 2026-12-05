using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWindDirectionalStateGrade : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string State
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float Speed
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

	public float Strength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWindDirectionalStateGrade GetRootAsIWindDirectionalStateGrade(ByteBuffer _bb)
	{
		return GetRootAsIWindDirectionalStateGrade(_bb, default);
	}

	public static IWindDirectionalStateGrade GetRootAsIWindDirectionalStateGrade(ByteBuffer _bb, IWindDirectionalStateGrade obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWindDirectionalStateGrade __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IWindDirectionalStateGrade> CreateIWindDirectionalStateGrade(FlatBufferBuilder builder, StringOffset StateOffset = default(StringOffset), float Speed = 0f, float Strength = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStrength(builder, Strength);
		AddSpeed(builder, Speed);
		AddState(builder, StateOffset);
		return EndIWindDirectionalStateGrade(builder);
	}

	public static void StartIWindDirectionalStateGrade(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateOffset.Value, 0);
	}

	public static void AddSpeed(FlatBufferBuilder builder, float speed)
	{
		builder.AddFloat(1, speed, 0.0);
	}

	public static void AddStrength(FlatBufferBuilder builder, float strength)
	{
		builder.AddFloat(2, strength, 0.0);
	}

	public static Offset<IWindDirectionalStateGrade> EndIWindDirectionalStateGrade(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWindDirectionalStateGrade>(builder.EndTable());
	}

	public IWindDirectionalStateGradeT UnPack()
	{
		IWindDirectionalStateGradeT windDirectionalStateGradeT = new IWindDirectionalStateGradeT();
		UnPackTo(windDirectionalStateGradeT);
		return windDirectionalStateGradeT;
	}

	public void UnPackTo(IWindDirectionalStateGradeT _o)
	{
		_o.State = State;
		_o.Speed = Speed;
		_o.Strength = Strength;
	}

	public static Offset<IWindDirectionalStateGrade> Pack(FlatBufferBuilder builder, IWindDirectionalStateGradeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateIWindDirectionalStateGrade(builder, stateOffset, _o.Speed, _o.Strength);
	}
}
