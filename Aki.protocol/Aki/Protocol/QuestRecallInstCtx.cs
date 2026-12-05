using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class QuestRecallInstCtx : IMessage<QuestRecallInstCtx>, IMessage, IEquatable<QuestRecallInstCtx>, IDeepCloneable<QuestRecallInstCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ContinueFieldNumber = 1;

	private bool continue_;

	public const int RecallIdFieldNumber = 2;

	private int recallId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Continue
	{
		get
		{
			return continue_;
		}
		set
		{
			continue_ = value;
		}
	}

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

	public static QuestRecallInstCtx Create()
	{
		return new QuestRecallInstCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRecallInstCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRecallInstCtx(QuestRecallInstCtx other)
		: this()
	{
		continue_ = other.continue_;
		recallId_ = other.recallId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRecallInstCtx Clone()
	{
		return new QuestRecallInstCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestRecallInstCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestRecallInstCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Continue != other.Continue)
		{
			return false;
		}
		if (RecallId != other.RecallId)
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
		if (Continue)
		{
			num ^= Continue.GetHashCode();
		}
		if (RecallId != 0)
		{
			num ^= RecallId.GetHashCode();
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
		if (Continue)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(Continue);
		}
		if (RecallId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RecallId);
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
		if (Continue)
		{
			num += 2;
		}
		if (RecallId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecallId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuestRecallInstCtx other)
	{
		if (other != null)
		{
			if (other.Continue)
			{
				Continue = other.Continue;
			}
			if (other.RecallId != 0)
			{
				RecallId = other.RecallId;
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
				Continue = input.ReadBool();
				break;
			case 16u:
				RecallId = input.ReadInt32();
				break;
			}
		}
	}
}
