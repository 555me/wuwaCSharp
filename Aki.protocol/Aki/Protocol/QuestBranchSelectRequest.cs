using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.QuestBranchSelectRequest)]
public sealed class QuestBranchSelectRequest : IMessage<QuestBranchSelectRequest>, IMessage, IEquatable<QuestBranchSelectRequest>, IDeepCloneable<QuestBranchSelectRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BranchPageIdFieldNumber = 13;

	private int branchPageId_;

	public const int BranchIdFieldNumber = 6;

	private int branchId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BranchPageId
	{
		get
		{
			return branchPageId_;
		}
		set
		{
			branchPageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BranchId
	{
		get
		{
			return branchId_;
		}
		set
		{
			branchId_ = value;
		}
	}

	public static QuestBranchSelectRequest Create()
	{
		return new QuestBranchSelectRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestBranchSelectRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestBranchSelectRequest(QuestBranchSelectRequest other)
		: this()
	{
		branchPageId_ = other.branchPageId_;
		branchId_ = other.branchId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestBranchSelectRequest Clone()
	{
		return new QuestBranchSelectRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestBranchSelectRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestBranchSelectRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BranchPageId != other.BranchPageId)
		{
			return false;
		}
		if (BranchId != other.BranchId)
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
		if (BranchPageId != 0)
		{
			num ^= BranchPageId.GetHashCode();
		}
		if (BranchId != 0)
		{
			num ^= BranchId.GetHashCode();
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
		if (BranchId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(BranchId);
		}
		if (BranchPageId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(BranchPageId);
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
		if (BranchPageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BranchPageId);
		}
		if (BranchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BranchId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuestBranchSelectRequest other)
	{
		if (other != null)
		{
			if (other.BranchPageId != 0)
			{
				BranchPageId = other.BranchPageId;
			}
			if (other.BranchId != 0)
			{
				BranchId = other.BranchId;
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
			case 48u:
				BranchId = input.ReadInt32();
				break;
			case 104u:
				BranchPageId = input.ReadInt32();
				break;
			}
		}
	}
}
