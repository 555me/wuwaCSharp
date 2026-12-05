using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BehaviorTreeCtxPb : IMessage<BehaviorTreeCtxPb>, IMessage, IEquatable<BehaviorTreeCtxPb>, IDeepCloneable<BehaviorTreeCtxPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 1;

	private long incId_;

	public const int BtTypeFieldNumber = 2;

	private int btType_;

	public const int BtIdFieldNumber = 3;

	private int btId_;

	public const int NodeIdFieldNumber = 4;

	private int nodeId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BtType
	{
		get
		{
			return btType_;
		}
		set
		{
			btType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BtId
	{
		get
		{
			return btId_;
		}
		set
		{
			btId_ = value;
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

	public static BehaviorTreeCtxPb Create()
	{
		return new BehaviorTreeCtxPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BehaviorTreeCtxPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BehaviorTreeCtxPb(BehaviorTreeCtxPb other)
		: this()
	{
		incId_ = other.incId_;
		btType_ = other.btType_;
		btId_ = other.btId_;
		nodeId_ = other.nodeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BehaviorTreeCtxPb Clone()
	{
		return new BehaviorTreeCtxPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BehaviorTreeCtxPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BehaviorTreeCtxPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (BtType != other.BtType)
		{
			return false;
		}
		if (BtId != other.BtId)
		{
			return false;
		}
		if (NodeId != other.NodeId)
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
		if (IncId != 0L)
		{
			num ^= IncId.GetHashCode();
		}
		if (BtType != 0)
		{
			num ^= BtType.GetHashCode();
		}
		if (BtId != 0)
		{
			num ^= BtId.GetHashCode();
		}
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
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
		if (IncId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(IncId);
		}
		if (BtType != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(BtType);
		}
		if (BtId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(BtId);
		}
		if (NodeId != 0)
		{
			output.WriteRawTag((byte)32);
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
		if (IncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IncId);
		}
		if (BtType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BtType);
		}
		if (BtId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BtId);
		}
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BehaviorTreeCtxPb other)
	{
		if (other != null)
		{
			if (other.IncId != 0L)
			{
				IncId = other.IncId;
			}
			if (other.BtType != 0)
			{
				BtType = other.BtType;
			}
			if (other.BtId != 0)
			{
				BtId = other.BtId;
			}
			if (other.NodeId != 0)
			{
				NodeId = other.NodeId;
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
				IncId = input.ReadInt64();
				break;
			case 16u:
				BtType = input.ReadInt32();
				break;
			case 24u:
				BtId = input.ReadInt32();
				break;
			case 32u:
				NodeId = input.ReadInt32();
				break;
			}
		}
	}
}
