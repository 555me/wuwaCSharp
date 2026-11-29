using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class QuestReviewNodeInfo : IMessage<QuestReviewNodeInfo>, IMessage, IEquatable<QuestReviewNodeInfo>, IDeepCloneable<QuestReviewNodeInfo>, IBufferMessage
{
	private static readonly MessageParser<QuestReviewNodeInfo> _parser = new MessageParser<QuestReviewNodeInfo>((Func<QuestReviewNodeInfo>)(() => new QuestReviewNodeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int NodeIdFieldNumber = 1;

	private int nodeId_;

	public const int UnlockConditionFieldNumber = 2;

	private bool unlockCondition_;

	public const int InProgressConditionFieldNumber = 3;

	private bool inProgressCondition_;

	public const int FinishConditionFieldNumber = 4;

	private bool finishCondition_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<QuestReviewNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NodeId
	{
		get
		{
			return nodeId_;
		}
		set
		{
			nodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UnlockCondition
	{
		get
		{
			return unlockCondition_;
		}
		set
		{
			unlockCondition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool InProgressCondition
	{
		get
		{
			return inProgressCondition_;
		}
		set
		{
			inProgressCondition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FinishCondition
	{
		get
		{
			return finishCondition_;
		}
		set
		{
			finishCondition_ = value;
		}
	}

	public static QuestReviewNodeInfo Create()
	{
		return new QuestReviewNodeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewNodeInfo(QuestReviewNodeInfo other)
		: this()
	{
		nodeId_ = other.nodeId_;
		unlockCondition_ = other.unlockCondition_;
		inProgressCondition_ = other.inProgressCondition_;
		finishCondition_ = other.finishCondition_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestReviewNodeInfo Clone()
	{
		return new QuestReviewNodeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestReviewNodeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestReviewNodeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NodeId != other.NodeId)
		{
			return false;
		}
		if (UnlockCondition != other.UnlockCondition)
		{
			return false;
		}
		if (InProgressCondition != other.InProgressCondition)
		{
			return false;
		}
		if (FinishCondition != other.FinishCondition)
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
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
		}
		if (UnlockCondition)
		{
			num ^= UnlockCondition.GetHashCode();
		}
		if (InProgressCondition)
		{
			num ^= InProgressCondition.GetHashCode();
		}
		if (FinishCondition)
		{
			num ^= FinishCondition.GetHashCode();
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
		if (NodeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(NodeId);
		}
		if (UnlockCondition)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(UnlockCondition);
		}
		if (InProgressCondition)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(InProgressCondition);
		}
		if (FinishCondition)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(FinishCondition);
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
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		if (UnlockCondition)
		{
			num += 2;
		}
		if (InProgressCondition)
		{
			num += 2;
		}
		if (FinishCondition)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuestReviewNodeInfo other)
	{
		if (other != null)
		{
			if (other.NodeId != 0)
			{
				NodeId = other.NodeId;
			}
			if (other.UnlockCondition)
			{
				UnlockCondition = other.UnlockCondition;
			}
			if (other.InProgressCondition)
			{
				InProgressCondition = other.InProgressCondition;
			}
			if (other.FinishCondition)
			{
				FinishCondition = other.FinishCondition;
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
				NodeId = input.ReadInt32();
				break;
			case 16u:
				UnlockCondition = input.ReadBool();
				break;
			case 24u:
				InProgressCondition = input.ReadBool();
				break;
			case 32u:
				FinishCondition = input.ReadBool();
				break;
			}
		}
	}
}
