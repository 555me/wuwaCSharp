using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class QuestRecallInstMarkCtx : IMessage<QuestRecallInstMarkCtx>, IMessage, IEquatable<QuestRecallInstMarkCtx>, IDeepCloneable<QuestRecallInstMarkCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RecallIdFieldNumber = 1;

	private int recallId_;

	public const int MarkIdFieldNumber = 2;

	private int markId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecallId
	{
		get
		{
			return recallId_;
		}
		set
		{
			recallId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MarkId
	{
		get
		{
			return markId_;
		}
		set
		{
			markId_ = value;
		}
	}

	public static QuestRecallInstMarkCtx Create()
	{
		return new QuestRecallInstMarkCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRecallInstMarkCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRecallInstMarkCtx(QuestRecallInstMarkCtx other)
		: this()
	{
		recallId_ = other.recallId_;
		markId_ = other.markId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRecallInstMarkCtx Clone()
	{
		return new QuestRecallInstMarkCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestRecallInstMarkCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestRecallInstMarkCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RecallId != other.RecallId)
		{
			return false;
		}
		if (MarkId != other.MarkId)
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
		if (RecallId != 0)
		{
			num ^= RecallId.GetHashCode();
		}
		if (MarkId != 0)
		{
			num ^= MarkId.GetHashCode();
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
		if (RecallId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RecallId);
		}
		if (MarkId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MarkId);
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
		if (RecallId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecallId);
		}
		if (MarkId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MarkId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuestRecallInstMarkCtx other)
	{
		if (other != null)
		{
			if (other.RecallId != 0)
			{
				RecallId = other.RecallId;
			}
			if (other.MarkId != 0)
			{
				MarkId = other.MarkId;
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
				RecallId = input.ReadInt32();
				break;
			case 16u:
				MarkId = input.ReadInt32();
				break;
			}
		}
	}
}
