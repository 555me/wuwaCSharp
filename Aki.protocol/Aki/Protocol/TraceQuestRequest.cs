using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TraceQuestRequest)]
public sealed class TraceQuestRequest : IMessage<TraceQuestRequest>, IMessage, IEquatable<TraceQuestRequest>, IDeepCloneable<TraceQuestRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TraceTypeFieldNumber = 13;

	private int traceType_;

	public const int QuestIdFieldNumber = 10;

	private int questId_;

	public const int OperateFieldNumber = 5;

	private int operate_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TraceType
	{
		get
		{
			return traceType_;
		}
		set
		{
			traceType_ = value;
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
	public int Operate
	{
		get
		{
			return operate_;
		}
		set
		{
			operate_ = value;
		}
	}

	public static TraceQuestRequest Create()
	{
		return new TraceQuestRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TraceQuestRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TraceQuestRequest(TraceQuestRequest other)
		: this()
	{
		traceType_ = other.traceType_;
		questId_ = other.questId_;
		operate_ = other.operate_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TraceQuestRequest Clone()
	{
		return new TraceQuestRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TraceQuestRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TraceQuestRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TraceType != other.TraceType)
		{
			return false;
		}
		if (QuestId != other.QuestId)
		{
			return false;
		}
		if (Operate != other.Operate)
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
		if (TraceType != 0)
		{
			num ^= TraceType.GetHashCode();
		}
		if (QuestId != 0)
		{
			num ^= QuestId.GetHashCode();
		}
		if (Operate != 0)
		{
			num ^= Operate.GetHashCode();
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
		if (Operate != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Operate);
		}
		if (QuestId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(QuestId);
		}
		if (TraceType != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TraceType);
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
		if (TraceType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TraceType);
		}
		if (QuestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuestId);
		}
		if (Operate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Operate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TraceQuestRequest other)
	{
		if (other != null)
		{
			if (other.TraceType != 0)
			{
				TraceType = other.TraceType;
			}
			if (other.QuestId != 0)
			{
				QuestId = other.QuestId;
			}
			if (other.Operate != 0)
			{
				Operate = other.Operate;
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
			case 40u:
				Operate = input.ReadInt32();
				break;
			case 80u:
				QuestId = input.ReadInt32();
				break;
			case 104u:
				TraceType = input.ReadInt32();
				break;
			}
		}
	}
}
