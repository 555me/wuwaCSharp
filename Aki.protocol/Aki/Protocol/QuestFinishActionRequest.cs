using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.QuestFinishActionRequest)]
public sealed class QuestFinishActionRequest : IMessage<QuestFinishActionRequest>, IMessage, IEquatable<QuestFinishActionRequest>, IDeepCloneable<QuestFinishActionRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int QuestIdFieldNumber = 14;

	private int questId_;

	public const int NodeIdFieldNumber = 7;

	private int nodeId_;

	public const int ActionIdFieldNumber = 13;

	private int actionId_;

	public const int ActTimeFieldNumber = 8;

	private ActionTime actTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int ActionId
	{
		get
		{
			return actionId_;
		}
		set
		{
			actionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionTime ActTime
	{
		get
		{
			return actTime_;
		}
		set
		{
			actTime_ = value;
		}
	}

	public static QuestFinishActionRequest Create()
	{
		return new QuestFinishActionRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestFinishActionRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestFinishActionRequest(QuestFinishActionRequest other)
		: this()
	{
		questId_ = other.questId_;
		nodeId_ = other.nodeId_;
		actionId_ = other.actionId_;
		actTime_ = other.actTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestFinishActionRequest Clone()
	{
		return new QuestFinishActionRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestFinishActionRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestFinishActionRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (QuestId != other.QuestId)
		{
			return false;
		}
		if (NodeId != other.NodeId)
		{
			return false;
		}
		if (ActionId != other.ActionId)
		{
			return false;
		}
		if (ActTime != other.ActTime)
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
		if (QuestId != 0)
		{
			num ^= QuestId.GetHashCode();
		}
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
		}
		if (ActionId != 0)
		{
			num ^= ActionId.GetHashCode();
		}
		if (ActTime != ActionTime.Enter)
		{
			num ^= ActTime.GetHashCode();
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
			output.WriteRawTag((byte)56);
			output.WriteInt32(NodeId);
		}
		if (ActTime != ActionTime.Enter)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)ActTime);
		}
		if (ActionId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(ActionId);
		}
		if (QuestId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(QuestId);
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
		if (QuestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuestId);
		}
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		if (ActionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionId);
		}
		if (ActTime != ActionTime.Enter)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuestFinishActionRequest other)
	{
		if (other != null)
		{
			if (other.QuestId != 0)
			{
				QuestId = other.QuestId;
			}
			if (other.NodeId != 0)
			{
				NodeId = other.NodeId;
			}
			if (other.ActionId != 0)
			{
				ActionId = other.ActionId;
			}
			if (other.ActTime != ActionTime.Enter)
			{
				ActTime = other.ActTime;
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
				NodeId = input.ReadInt32();
				break;
			case 64u:
				ActTime = (ActionTime)input.ReadEnum();
				break;
			case 104u:
				ActionId = input.ReadInt32();
				break;
			case 112u:
				QuestId = input.ReadInt32();
				break;
			}
		}
	}
}
