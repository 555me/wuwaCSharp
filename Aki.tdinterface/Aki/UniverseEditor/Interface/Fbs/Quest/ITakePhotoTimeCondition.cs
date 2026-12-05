using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhotoTimeCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IHourToHour? TimeRange
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IHourToHour).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidDescription
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITakePhotoTimeCondition GetRootAsITakePhotoTimeCondition(ByteBuffer _bb)
	{
		return GetRootAsITakePhotoTimeCondition(_bb, default);
	}

	public static ITakePhotoTimeCondition GetRootAsITakePhotoTimeCondition(ByteBuffer _bb, ITakePhotoTimeCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhotoTimeCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTidDescriptionArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ITakePhotoTimeCondition> CreateITakePhotoTimeCondition(FlatBufferBuilder builder, Offset<IHourToHour> TimeRangeOffset = default(Offset<IHourToHour>), ECompare Compare = ECompare.Eq, StringOffset TidDescriptionOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTidDescription(builder, TidDescriptionOffset);
		AddTimeRange(builder, TimeRangeOffset);
		AddCompare(builder, Compare);
		return EndITakePhotoTimeCondition(builder);
	}

	public static void StartITakePhotoTimeCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTimeRange(FlatBufferBuilder builder, Offset<IHourToHour> timeRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, timeRangeOffset.Value, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddTidDescription(FlatBufferBuilder builder, StringOffset tidDescriptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tidDescriptionOffset.Value, 0);
	}

	public static Offset<ITakePhotoTimeCondition> EndITakePhotoTimeCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhotoTimeCondition>(builder.EndTable());
	}

	public ITakePhotoTimeConditionT UnPack()
	{
		ITakePhotoTimeConditionT takePhotoTimeConditionT = new ITakePhotoTimeConditionT();
		UnPackTo(takePhotoTimeConditionT);
		return takePhotoTimeConditionT;
	}

	public void UnPackTo(ITakePhotoTimeConditionT _o)
	{
		_o.TimeRange = (TimeRange.HasValue ? TimeRange.Value.UnPack() : null);
		_o.Compare = Compare;
		_o.TidDescription = TidDescription;
	}

	public static Offset<ITakePhotoTimeCondition> Pack(FlatBufferBuilder builder, ITakePhotoTimeConditionT _o)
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
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IHourToHour> timeRangeOffset = ((_o.TimeRange == null) ? default(Offset<IHourToHour>) : IHourToHour.Pack(builder, _o.TimeRange));
		StringOffset tidDescriptionOffset = ((_o.TidDescription == null) ? default(StringOffset) : builder.CreateString(_o.TidDescription));
		return CreateITakePhotoTimeCondition(builder, timeRangeOffset, _o.Compare, tidDescriptionOffset);
	}
}
