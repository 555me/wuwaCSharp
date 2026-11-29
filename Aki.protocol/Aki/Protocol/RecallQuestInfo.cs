using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RecallQuestInfo : IMessage<RecallQuestInfo>, IMessage, IEquatable<RecallQuestInfo>, IDeepCloneable<RecallQuestInfo>, IBufferMessage
{
	private static readonly MessageParser<RecallQuestInfo> _parser = new MessageParser<RecallQuestInfo>((Func<RecallQuestInfo>)(() => new RecallQuestInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RecallQuestIdFieldNumber = 1;

	private int recallQuestId_;

	public const int StatusFieldNumber = 2;

	private RecallQuestStatus status_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RecallQuestInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecallQuestId
	{
		get
		{
			return recallQuestId_;
		}
		set
		{
			recallQuestId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestStatus Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	public static RecallQuestInfo Create()
	{
		return new RecallQuestInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestInfo(RecallQuestInfo other)
		: this()
	{
		recallQuestId_ = other.recallQuestId_;
		status_ = other.status_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestInfo Clone()
	{
		return new RecallQuestInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecallQuestInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecallQuestInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RecallQuestId != other.RecallQuestId)
		{
			return false;
		}
		if (Status != other.Status)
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
		if (RecallQuestId != 0)
		{
			num ^= RecallQuestId.GetHashCode();
		}
		if (Status != RecallQuestStatus.InActive)
		{
			num ^= Status.GetHashCode();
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
		if (RecallQuestId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RecallQuestId);
		}
		if (Status != RecallQuestStatus.InActive)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Status);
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
		if (RecallQuestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecallQuestId);
		}
		if (Status != RecallQuestStatus.InActive)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Status);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RecallQuestInfo other)
	{
		if (other != null)
		{
			if (other.RecallQuestId != 0)
			{
				RecallQuestId = other.RecallQuestId;
			}
			if (other.Status != RecallQuestStatus.InActive)
			{
				Status = other.Status;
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
				RecallQuestId = input.ReadInt32();
				break;
			case 16u:
				Status = (RecallQuestStatus)input.ReadEnum();
				break;
			}
		}
	}
}
