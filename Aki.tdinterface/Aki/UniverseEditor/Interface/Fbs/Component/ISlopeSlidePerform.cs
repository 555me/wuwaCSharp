using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISlopeSlidePerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESlidePerformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESlidePerformType.SlopeSlide;
			}
			return (ESlidePerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TriggerLandingDistance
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

	public int FallbackLandingPointId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsAllowJump
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ISlopeSlidePerform GetRootAsISlopeSlidePerform(ByteBuffer _bb)
	{
		return GetRootAsISlopeSlidePerform(_bb, default);
	}

	public static ISlopeSlidePerform GetRootAsISlopeSlidePerform(ByteBuffer _bb, ISlopeSlidePerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlopeSlidePerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISlopeSlidePerform> CreateISlopeSlidePerform(FlatBufferBuilder builder, ESlidePerformType Type = ESlidePerformType.SlopeSlide, int TriggerLandingDistance = 0, int FallbackLandingPointId = 0, bool IsAllowJump = false, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddFallbackLandingPointId(builder, FallbackLandingPointId);
		AddTriggerLandingDistance(builder, TriggerLandingDistance);
		AddNullMask(builder, NullMask);
		AddIsAllowJump(builder, IsAllowJump);
		AddType(builder, Type);
		return EndISlopeSlidePerform(builder);
	}

	public static void StartISlopeSlidePerform(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ESlidePerformType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTriggerLandingDistance(FlatBufferBuilder builder, int triggerLandingDistance)
	{
		builder.AddInt(1, triggerLandingDistance, 0);
	}

	public static void AddFallbackLandingPointId(FlatBufferBuilder builder, int fallbackLandingPointId)
	{
		builder.AddInt(2, fallbackLandingPointId, 0);
	}

	public static void AddIsAllowJump(FlatBufferBuilder builder, bool isAllowJump)
	{
		builder.AddBool(3, isAllowJump, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ISlopeSlidePerform> EndISlopeSlidePerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISlopeSlidePerform>(builder.EndTable());
	}

	public ISlopeSlidePerformT UnPack()
	{
		ISlopeSlidePerformT slopeSlidePerformT = new ISlopeSlidePerformT();
		UnPackTo(slopeSlidePerformT);
		return slopeSlidePerformT;
	}

	public void UnPackTo(ISlopeSlidePerformT _o)
	{
		_o.Type = Type;
		_o.TriggerLandingDistance = TriggerLandingDistance;
		_o.FallbackLandingPointId = FallbackLandingPointId;
		_o.IsAllowJump = IsAllowJump;
		_o.NullMask = NullMask;
	}

	public static Offset<ISlopeSlidePerform> Pack(FlatBufferBuilder builder, ISlopeSlidePerformT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISlopeSlidePerform(builder, _o.Type, _o.TriggerLandingDistance, _o.FallbackLandingPointId, _o.IsAllowJump, _o.NullMask);
	}
}
