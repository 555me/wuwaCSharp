using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimeStopComponent : IFlatbufferObject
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

	public string ActiveState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int StopTime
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

	public ITimeStopTarget? Target
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeStopTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static ITimeStopComponent GetRootAsITimeStopComponent(ByteBuffer _bb)
	{
		return GetRootAsITimeStopComponent(_bb, default);
	}

	public static ITimeStopComponent GetRootAsITimeStopComponent(ByteBuffer _bb, ITimeStopComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeStopComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActiveStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetActiveStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITimeStopComponent> CreateITimeStopComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset ActiveStateOffset = default(StringOffset), int StopTime = 0, Offset<ITimeStopTarget> TargetOffset = default(Offset<ITimeStopTarget>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTarget(builder, TargetOffset);
		AddStopTime(builder, StopTime);
		AddActiveState(builder, ActiveStateOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndITimeStopComponent(builder);
	}

	public static void StartITimeStopComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddActiveState(FlatBufferBuilder builder, StringOffset activeStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, activeStateOffset.Value, 0);
	}

	public static void AddStopTime(FlatBufferBuilder builder, int stopTime)
	{
		builder.AddInt(2, stopTime, 0);
	}

	public static void AddTarget(FlatBufferBuilder builder, Offset<ITimeStopTarget> targetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, targetOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ITimeStopComponent> EndITimeStopComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeStopComponent>(builder.EndTable());
	}

	public ITimeStopComponentT UnPack()
	{
		ITimeStopComponentT timeStopComponentT = new ITimeStopComponentT();
		UnPackTo(timeStopComponentT);
		return timeStopComponentT;
	}

	public void UnPackTo(ITimeStopComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ActiveState = ActiveState;
		_o.StopTime = StopTime;
		_o.Target = (Target.HasValue ? Target.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITimeStopComponent> Pack(FlatBufferBuilder builder, ITimeStopComponentT _o)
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
		StringOffset activeStateOffset = ((_o.ActiveState == null) ? default(StringOffset) : builder.CreateString(_o.ActiveState));
		Offset<ITimeStopTarget> targetOffset = ((_o.Target == null) ? default(Offset<ITimeStopTarget>) : ITimeStopTarget.Pack(builder, _o.Target));
		return CreateITimeStopComponent(builder, _o.Disabled, activeStateOffset, _o.StopTime, targetOffset, _o.NullMask);
	}
}
