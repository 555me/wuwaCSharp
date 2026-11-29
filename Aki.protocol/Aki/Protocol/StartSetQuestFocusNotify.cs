using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.StartSetQuestFocusNotify)]
public sealed class StartSetQuestFocusNotify : IMessage<StartSetQuestFocusNotify>, IMessage, IEquatable<StartSetQuestFocusNotify>, IDeepCloneable<StartSetQuestFocusNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FocusQuestIdFieldNumber = 7;

	private int focusQuestId_;

	public const int ReasonFieldNumber = 12;

	private QuestFocusReason reason_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FocusQuestId
	{
		get
		{
			return focusQuestId_;
		}
		set
		{
			focusQuestId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestFocusReason Reason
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

	public static StartSetQuestFocusNotify Create()
	{
		return new StartSetQuestFocusNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StartSetQuestFocusNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StartSetQuestFocusNotify(StartSetQuestFocusNotify other)
		: this()
	{
		focusQuestId_ = other.focusQuestId_;
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StartSetQuestFocusNotify Clone()
	{
		return new StartSetQuestFocusNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as StartSetQuestFocusNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(StartSetQuestFocusNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FocusQuestId != other.FocusQuestId)
		{
			return false;
		}
		if (Reason != other.Reason)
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
		if (FocusQuestId != 0)
		{
			num ^= FocusQuestId.GetHashCode();
		}
		if (Reason != QuestFocusReason.Request)
		{
			num ^= Reason.GetHashCode();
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
		if (FocusQuestId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(FocusQuestId);
		}
		if (Reason != QuestFocusReason.Request)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)Reason);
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
		if (FocusQuestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FocusQuestId);
		}
		if (Reason != QuestFocusReason.Request)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(StartSetQuestFocusNotify other)
	{
		if (other != null)
		{
			if (other.FocusQuestId != 0)
			{
				FocusQuestId = other.FocusQuestId;
			}
			if (other.Reason != QuestFocusReason.Request)
			{
				Reason = other.Reason;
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
			case 56u:
				FocusQuestId = input.ReadInt32();
				break;
			case 96u:
				Reason = (QuestFocusReason)input.ReadEnum();
				break;
			}
		}
	}
}
