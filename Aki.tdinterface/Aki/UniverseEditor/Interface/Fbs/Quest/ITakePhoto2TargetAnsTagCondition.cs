using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2TargetAnsTagCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string MontageTag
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITakePhoto2TargetAnsTagCondition GetRootAsITakePhoto2TargetAnsTagCondition(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2TargetAnsTagCondition(_bb, default);
	}

	public static ITakePhoto2TargetAnsTagCondition GetRootAsITakePhoto2TargetAnsTagCondition(ByteBuffer _bb, ITakePhoto2TargetAnsTagCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2TargetAnsTagCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMontageTagBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetMontageTagArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ITakePhoto2TargetAnsTagCondition> CreateITakePhoto2TargetAnsTagCondition(FlatBufferBuilder builder, StringOffset MontageTagOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddMontageTag(builder, MontageTagOffset);
		return EndITakePhoto2TargetAnsTagCondition(builder);
	}

	public static void StartITakePhoto2TargetAnsTagCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddMontageTag(FlatBufferBuilder builder, StringOffset montageTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, montageTagOffset.Value, 0);
	}

	public static Offset<ITakePhoto2TargetAnsTagCondition> EndITakePhoto2TargetAnsTagCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2TargetAnsTagCondition>(builder.EndTable());
	}

	public ITakePhoto2TargetAnsTagConditionT UnPack()
	{
		ITakePhoto2TargetAnsTagConditionT takePhoto2TargetAnsTagConditionT = new ITakePhoto2TargetAnsTagConditionT();
		UnPackTo(takePhoto2TargetAnsTagConditionT);
		return takePhoto2TargetAnsTagConditionT;
	}

	public void UnPackTo(ITakePhoto2TargetAnsTagConditionT _o)
	{
		_o.MontageTag = MontageTag;
	}

	public static Offset<ITakePhoto2TargetAnsTagCondition> Pack(FlatBufferBuilder builder, ITakePhoto2TargetAnsTagConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset montageTagOffset = ((_o.MontageTag == null) ? default(StringOffset) : builder.CreateString(_o.MontageTag));
		return CreateITakePhoto2TargetAnsTagCondition(builder, montageTagOffset);
	}
}
