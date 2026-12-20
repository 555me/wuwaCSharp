using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RecallQuestFinishActionRequest)]
public sealed class RecallQuestFinishActionRequest : IMessage<RecallQuestFinishActionRequest>, IMessage, IEquatable<RecallQuestFinishActionRequest>, IDeepCloneable<RecallQuestFinishActionRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RecallQuestIdFieldNumber = 15;

	private int recallQuestId_;

	public const int NodeIdFieldNumber = 9;

	private int nodeId_;

	public const int ActionIdFieldNumber = 7;

	private int actionId_;

	public const int ActTimeFieldNumber = 4;

	private ActionTime actTime_;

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

	public static RecallQuestFinishActionRequest Create()
	{
		return new RecallQuestFinishActionRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestFinishActionRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestFinishActionRequest(RecallQuestFinishActionRequest other)
		: this()
	{
		recallQuestId_ = other.recallQuestId_;
		nodeId_ = other.nodeId_;
		actionId_ = other.actionId_;
		actTime_ = other.actTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestFinishActionRequest Clone()
	{
		return new RecallQuestFinishActionRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecallQuestFinishActionRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecallQuestFinishActionRequest other)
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
		if (RecallQuestId != 0)
		{
			num ^= RecallQuestId.GetHashCode();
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
		if (ActTime != ActionTime.Enter)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ActTime);
		}
		if (ActionId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ActionId);
		}
		if (NodeId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(NodeId);
		}
		if (RecallQuestId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(RecallQuestId);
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
	public void MergeFrom(RecallQuestFinishActionRequest other)
	{
		if (other != null)
		{
			if (other.RecallQuestId != 0)
			{
				RecallQuestId = other.RecallQuestId;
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
			case 32u:
				ActTime = (ActionTime)input.ReadEnum();
				break;
			case 56u:
				ActionId = input.ReadInt32();
				break;
			case 72u:
				NodeId = input.ReadInt32();
				break;
			case 120u:
				RecallQuestId = input.ReadInt32();
				break;
			}
		}
	}
}
