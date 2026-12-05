using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UpdateNodeProgressNotify)]
public sealed class UpdateNodeProgressNotify : IMessage<UpdateNodeProgressNotify>, IMessage, IEquatable<UpdateNodeProgressNotify>, IDeepCloneable<UpdateNodeProgressNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreeOwnerIdFieldNumber = 11;

	private int treeOwnerId_;

	public const int TreeIncIdFieldNumber = 7;

	private long treeIncId_;

	public const int NodeIdFieldNumber = 14;

	private int nodeId_;

	public const int ProgressFieldNumber = 6;

	private ChildQuestNodeProgress progress_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TreeOwnerId
	{
		get
		{
			return treeOwnerId_;
		}
		set
		{
			treeOwnerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TreeIncId
	{
		get
		{
			return treeIncId_;
		}
		set
		{
			treeIncId_ = value;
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
	public ChildQuestNodeProgress Progress
	{
		get
		{
			return progress_;
		}
		set
		{
			progress_ = value;
		}
	}

	public static UpdateNodeProgressNotify Create()
	{
		return new UpdateNodeProgressNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateNodeProgressNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateNodeProgressNotify(UpdateNodeProgressNotify other)
		: this()
	{
		treeOwnerId_ = other.treeOwnerId_;
		treeIncId_ = other.treeIncId_;
		nodeId_ = other.nodeId_;
		progress_ = ((other.progress_ != null) ? other.progress_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateNodeProgressNotify Clone()
	{
		return new UpdateNodeProgressNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UpdateNodeProgressNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UpdateNodeProgressNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TreeOwnerId != other.TreeOwnerId)
		{
			return false;
		}
		if (TreeIncId != other.TreeIncId)
		{
			return false;
		}
		if (NodeId != other.NodeId)
		{
			return false;
		}
		if (!object.Equals(Progress, other.Progress))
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
		if (TreeOwnerId != 0)
		{
			num ^= TreeOwnerId.GetHashCode();
		}
		if (TreeIncId != 0L)
		{
			num ^= TreeIncId.GetHashCode();
		}
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
		}
		if (progress_ != null)
		{
			num ^= Progress.GetHashCode();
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
		if (progress_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Progress);
		}
		if (TreeIncId != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(TreeIncId);
		}
		if (TreeOwnerId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(TreeOwnerId);
		}
		if (NodeId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(NodeId);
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
		if (TreeOwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreeOwnerId);
		}
		if (TreeIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TreeIncId);
		}
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		if (progress_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Progress);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UpdateNodeProgressNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TreeOwnerId != 0)
		{
			TreeOwnerId = other.TreeOwnerId;
		}
		if (other.TreeIncId != 0L)
		{
			TreeIncId = other.TreeIncId;
		}
		if (other.NodeId != 0)
		{
			NodeId = other.NodeId;
		}
		if (other.progress_ != null)
		{
			if (progress_ == null)
			{
				Progress = new ChildQuestNodeProgress();
			}
			Progress.MergeFrom(other.Progress);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 50u:
				if (progress_ == null)
				{
					Progress = new ChildQuestNodeProgress();
				}
				input.ReadMessage((IMessage)(object)Progress);
				break;
			case 56u:
				TreeIncId = input.ReadInt64();
				break;
			case 88u:
				TreeOwnerId = input.ReadInt32();
				break;
			case 112u:
				NodeId = input.ReadInt32();
				break;
			}
		}
	}
}
