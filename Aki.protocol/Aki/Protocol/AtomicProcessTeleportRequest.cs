using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AtomicProcessTeleportRequest)]
public sealed class AtomicProcessTeleportRequest : IMessage<AtomicProcessTeleportRequest>, IMessage, IEquatable<AtomicProcessTeleportRequest>, IDeepCloneable<AtomicProcessTeleportRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreeOwnerIdFieldNumber = 7;

	private int treeOwnerId_;

	public const int TreeIncIdFieldNumber = 3;

	private long treeIncId_;

	public const int NodeIdFieldNumber = 15;

	private int nodeId_;

	public const int SplineEntityIdFieldNumber = 14;

	private int splineEntityId_;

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
	public int SplineEntityId
	{
		get
		{
			return splineEntityId_;
		}
		set
		{
			splineEntityId_ = value;
		}
	}

	public static AtomicProcessTeleportRequest Create()
	{
		return new AtomicProcessTeleportRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AtomicProcessTeleportRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AtomicProcessTeleportRequest(AtomicProcessTeleportRequest other)
		: this()
	{
		treeOwnerId_ = other.treeOwnerId_;
		treeIncId_ = other.treeIncId_;
		nodeId_ = other.nodeId_;
		splineEntityId_ = other.splineEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AtomicProcessTeleportRequest Clone()
	{
		return new AtomicProcessTeleportRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AtomicProcessTeleportRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AtomicProcessTeleportRequest other)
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
		if (SplineEntityId != other.SplineEntityId)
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
		if (SplineEntityId != 0)
		{
			num ^= SplineEntityId.GetHashCode();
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
		if (TreeIncId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(TreeIncId);
		}
		if (TreeOwnerId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(TreeOwnerId);
		}
		if (SplineEntityId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(SplineEntityId);
		}
		if (NodeId != 0)
		{
			output.WriteRawTag((byte)120);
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
		if (SplineEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SplineEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AtomicProcessTeleportRequest other)
	{
		if (other != null)
		{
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
			if (other.SplineEntityId != 0)
			{
				SplineEntityId = other.SplineEntityId;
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
			case 24u:
				TreeIncId = input.ReadInt64();
				break;
			case 56u:
				TreeOwnerId = input.ReadInt32();
				break;
			case 112u:
				SplineEntityId = input.ReadInt32();
				break;
			case 120u:
				NodeId = input.ReadInt32();
				break;
			}
		}
	}
}
