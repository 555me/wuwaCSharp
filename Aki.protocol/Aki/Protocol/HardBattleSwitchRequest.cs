using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HardBattleSwitchRequest)]
public sealed class HardBattleSwitchRequest : IMessage<HardBattleSwitchRequest>, IMessage, IEquatable<HardBattleSwitchRequest>, IDeepCloneable<HardBattleSwitchRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsOpenFieldNumber = 13;

	private bool isOpen_;

	public const int ReasonFieldNumber = 1;

	private HardBattleChangeReason reason_;

	public const int QuestIdFieldNumber = 2;

	private int questId_;

	public const int StepIdFieldNumber = 15;

	private int stepId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsOpen
	{
		get
		{
			return isOpen_;
		}
		set
		{
			isOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HardBattleChangeReason Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QuestId
	{
		get
		{
			return questId_;
		}
		set
		{
			questId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StepId
	{
		get
		{
			return stepId_;
		}
		set
		{
			stepId_ = value;
		}
	}

	public static HardBattleSwitchRequest Create()
	{
		return new HardBattleSwitchRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HardBattleSwitchRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HardBattleSwitchRequest(HardBattleSwitchRequest other)
		: this()
	{
		isOpen_ = other.isOpen_;
		reason_ = other.reason_;
		questId_ = other.questId_;
		stepId_ = other.stepId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HardBattleSwitchRequest Clone()
	{
		return new HardBattleSwitchRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HardBattleSwitchRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HardBattleSwitchRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsOpen != other.IsOpen)
		{
			return false;
		}
		if (Reason != other.Reason)
		{
			return false;
		}
		if (QuestId != other.QuestId)
		{
			return false;
		}
		if (StepId != other.StepId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsOpen)
		{
			num ^= IsOpen.GetHashCode();
		}
		if (Reason != HardBattleChangeReason.Hbcrquest)
		{
			num ^= Reason.GetHashCode();
		}
		if (QuestId != 0)
		{
			num ^= QuestId.GetHashCode();
		}
		if (StepId != 0)
		{
			num ^= StepId.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (Reason != HardBattleChangeReason.Hbcrquest)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Reason);
		}
		if (QuestId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(QuestId);
		}
		if (IsOpen)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(IsOpen);
		}
		if (StepId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(StepId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IsOpen)
		{
			num += 2;
		}
		if (Reason != HardBattleChangeReason.Hbcrquest)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (QuestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuestId);
		}
		if (StepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StepId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HardBattleSwitchRequest other)
	{
		if (other != null)
		{
			if (other.IsOpen)
			{
				IsOpen = other.IsOpen;
			}
			if (other.Reason != HardBattleChangeReason.Hbcrquest)
			{
				Reason = other.Reason;
			}
			if (other.QuestId != 0)
			{
				QuestId = other.QuestId;
			}
			if (other.StepId != 0)
			{
				StepId = other.StepId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				Reason = (HardBattleChangeReason)input.ReadEnum();
				break;
			case 16u:
				QuestId = input.ReadInt32();
				break;
			case 104u:
				IsOpen = input.ReadBool();
				break;
			case 120u:
				StepId = input.ReadInt32();
				break;
			}
		}
	}
}
