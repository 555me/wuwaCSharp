using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct IFrequencyDetectTalkConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFrequencyDetectTalkTriggerTiming TriggerTiming
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFrequencyDetectTalkTriggerTiming.AiStartPaint;
			}
			return (EFrequencyDetectTalkTriggerTiming)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string LineId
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

	public bool IsBlockPlayerOperation
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ICommonTalkMessage? Message
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ICommonTalkMessage).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFrequencyDetectTalkConfig GetRootAsIFrequencyDetectTalkConfig(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyDetectTalkConfig(_bb, default);
	}

	public static IFrequencyDetectTalkConfig GetRootAsIFrequencyDetectTalkConfig(ByteBuffer _bb, IFrequencyDetectTalkConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyDetectTalkConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLineIdBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetLineIdArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IFrequencyDetectTalkConfig> CreateIFrequencyDetectTalkConfig(FlatBufferBuilder builder, EFrequencyDetectTalkTriggerTiming TriggerTiming = EFrequencyDetectTalkTriggerTiming.AiStartPaint, StringOffset LineIdOffset = default(StringOffset), bool IsBlockPlayerOperation = false, Offset<ICommonTalkMessage> MessageOffset = default(Offset<ICommonTalkMessage>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMessage(builder, MessageOffset);
		AddLineId(builder, LineIdOffset);
		AddIsBlockPlayerOperation(builder, IsBlockPlayerOperation);
		AddTriggerTiming(builder, TriggerTiming);
		return EndIFrequencyDetectTalkConfig(builder);
	}

	public static void StartIFrequencyDetectTalkConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddTriggerTiming(FlatBufferBuilder builder, EFrequencyDetectTalkTriggerTiming triggerTiming)
	{
		builder.AddByte(0, (byte)triggerTiming, (byte)0);
	}

	public static void AddLineId(FlatBufferBuilder builder, StringOffset lineIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, lineIdOffset.Value, 0);
	}

	public static void AddIsBlockPlayerOperation(FlatBufferBuilder builder, bool isBlockPlayerOperation)
	{
		builder.AddBool(2, isBlockPlayerOperation, false);
	}

	public static void AddMessage(FlatBufferBuilder builder, Offset<ICommonTalkMessage> messageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, messageOffset.Value, 0);
	}

	public static Offset<IFrequencyDetectTalkConfig> EndIFrequencyDetectTalkConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrequencyDetectTalkConfig>(builder.EndTable());
	}

	public IFrequencyDetectTalkConfigT UnPack()
	{
		IFrequencyDetectTalkConfigT frequencyDetectTalkConfigT = new IFrequencyDetectTalkConfigT();
		UnPackTo(frequencyDetectTalkConfigT);
		return frequencyDetectTalkConfigT;
	}

	public void UnPackTo(IFrequencyDetectTalkConfigT _o)
	{
		_o.TriggerTiming = TriggerTiming;
		_o.LineId = LineId;
		_o.IsBlockPlayerOperation = IsBlockPlayerOperation;
		_o.Message = (Message.HasValue ? Message.Value.UnPack() : null);
	}

	public static Offset<IFrequencyDetectTalkConfig> Pack(FlatBufferBuilder builder, IFrequencyDetectTalkConfigT _o)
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
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset lineIdOffset = ((_o.LineId == null) ? default(StringOffset) : builder.CreateString(_o.LineId));
		Offset<ICommonTalkMessage> messageOffset = ((_o.Message == null) ? default(Offset<ICommonTalkMessage>) : ICommonTalkMessage.Pack(builder, _o.Message));
		return CreateIFrequencyDetectTalkConfig(builder, _o.TriggerTiming, lineIdOffset, _o.IsBlockPlayerOperation, messageOffset);
	}
}
