using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2TargetPlayMontageCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string MontagePath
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

	public static ITakePhoto2TargetPlayMontageCondition GetRootAsITakePhoto2TargetPlayMontageCondition(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2TargetPlayMontageCondition(_bb, default);
	}

	public static ITakePhoto2TargetPlayMontageCondition GetRootAsITakePhoto2TargetPlayMontageCondition(ByteBuffer _bb, ITakePhoto2TargetPlayMontageCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2TargetPlayMontageCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMontagePathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetMontagePathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ITakePhoto2TargetPlayMontageCondition> CreateITakePhoto2TargetPlayMontageCondition(FlatBufferBuilder builder, StringOffset MontagePathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddMontagePath(builder, MontagePathOffset);
		return EndITakePhoto2TargetPlayMontageCondition(builder);
	}

	public static void StartITakePhoto2TargetPlayMontageCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddMontagePath(FlatBufferBuilder builder, StringOffset montagePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, montagePathOffset.Value, 0);
	}

	public static Offset<ITakePhoto2TargetPlayMontageCondition> EndITakePhoto2TargetPlayMontageCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2TargetPlayMontageCondition>(builder.EndTable());
	}

	public ITakePhoto2TargetPlayMontageConditionT UnPack()
	{
		ITakePhoto2TargetPlayMontageConditionT takePhoto2TargetPlayMontageConditionT = new ITakePhoto2TargetPlayMontageConditionT();
		UnPackTo(takePhoto2TargetPlayMontageConditionT);
		return takePhoto2TargetPlayMontageConditionT;
	}

	public void UnPackTo(ITakePhoto2TargetPlayMontageConditionT _o)
	{
		_o.MontagePath = MontagePath;
	}

	public static Offset<ITakePhoto2TargetPlayMontageCondition> Pack(FlatBufferBuilder builder, ITakePhoto2TargetPlayMontageConditionT _o)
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
		StringOffset montagePathOffset = ((_o.MontagePath == null) ? default(StringOffset) : builder.CreateString(_o.MontagePath));
		return CreateITakePhoto2TargetPlayMontageCondition(builder, montagePathOffset);
	}
}
