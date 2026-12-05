using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhotoPosCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RangeEntity
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string TidDescription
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITakePhotoPosCondition GetRootAsITakePhotoPosCondition(ByteBuffer _bb)
	{
		return GetRootAsITakePhotoPosCondition(_bb, default);
	}

	public static ITakePhotoPosCondition GetRootAsITakePhotoPosCondition(ByteBuffer _bb, ITakePhotoPosCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhotoPosCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidDescriptionArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITakePhotoPosCondition> CreateITakePhotoPosCondition(FlatBufferBuilder builder, int RangeEntity = 0, StringOffset TidDescriptionOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTidDescription(builder, TidDescriptionOffset);
		AddRangeEntity(builder, RangeEntity);
		return EndITakePhotoPosCondition(builder);
	}

	public static void StartITakePhotoPosCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRangeEntity(FlatBufferBuilder builder, int rangeEntity)
	{
		builder.AddInt(0, rangeEntity, 0);
	}

	public static void AddTidDescription(FlatBufferBuilder builder, StringOffset tidDescriptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidDescriptionOffset.Value, 0);
	}

	public static Offset<ITakePhotoPosCondition> EndITakePhotoPosCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhotoPosCondition>(builder.EndTable());
	}

	public ITakePhotoPosConditionT UnPack()
	{
		ITakePhotoPosConditionT takePhotoPosConditionT = new ITakePhotoPosConditionT();
		UnPackTo(takePhotoPosConditionT);
		return takePhotoPosConditionT;
	}

	public void UnPackTo(ITakePhotoPosConditionT _o)
	{
		_o.RangeEntity = RangeEntity;
		_o.TidDescription = TidDescription;
	}

	public static Offset<ITakePhotoPosCondition> Pack(FlatBufferBuilder builder, ITakePhotoPosConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidDescriptionOffset = ((_o.TidDescription == null) ? default(StringOffset) : builder.CreateString(_o.TidDescription));
		return CreateITakePhotoPosCondition(builder, _o.RangeEntity, tidDescriptionOffset);
	}
}
