using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BtSuspendNotify)]
public sealed class BtSuspendNotify : IMessage<BtSuspendNotify>, IMessage, IEquatable<BtSuspendNotify>, IDeepCloneable<BtSuspendNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreeOwnerIdFieldNumber = 11;

	private int treeOwnerId_;

	public const int TreeIncIdFieldNumber = 12;

	private long treeIncId_;

	public const int NodeIdFieldNumber = 2;

	private int nodeId_;

	public const int OccupationInfoFieldNumber = 5;

	private static readonly FieldCodec<OccupationPbInfo> _repeated_occupationInfo_codec = FieldCodec.ForMessage<OccupationPbInfo>(42u, OccupationPbInfo.Parser);

	private readonly RepeatedField<OccupationPbInfo> occupationInfo_ = new RepeatedField<OccupationPbInfo>();

	public const int SuspendTypeFieldNumber = 3;

	private int suspendType_;

	public const int IsScreenOccupyFieldNumber = 13;

	private bool isScreenOccupy_;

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
	public RepeatedField<OccupationPbInfo> OccupationInfo => occupationInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SuspendType
	{
		get
		{
			return suspendType_;
		}
		set
		{
			suspendType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsScreenOccupy
	{
		get
		{
			return isScreenOccupy_;
		}
		set
		{
			isScreenOccupy_ = value;
		}
	}

	public static BtSuspendNotify Create()
	{
		return new BtSuspendNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtSuspendNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtSuspendNotify(BtSuspendNotify other)
		: this()
	{
		treeOwnerId_ = other.treeOwnerId_;
		treeIncId_ = other.treeIncId_;
		nodeId_ = other.nodeId_;
		occupationInfo_ = other.occupationInfo_.Clone();
		suspendType_ = other.suspendType_;
		isScreenOccupy_ = other.isScreenOccupy_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtSuspendNotify Clone()
	{
		return new BtSuspendNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BtSuspendNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BtSuspendNotify other)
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
		if (!occupationInfo_.Equals(other.occupationInfo_))
		{
			return false;
		}
		if (SuspendType != other.SuspendType)
		{
			return false;
		}
		if (IsScreenOccupy != other.IsScreenOccupy)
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
		num ^= ((object)occupationInfo_).GetHashCode();
		if (SuspendType != 0)
		{
			num ^= SuspendType.GetHashCode();
		}
		if (IsScreenOccupy)
		{
			num ^= IsScreenOccupy.GetHashCode();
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
			output.WriteRawTag((byte)16);
			output.WriteInt32(NodeId);
		}
		if (SuspendType != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SuspendType);
		}
		occupationInfo_.WriteTo(ref output, _repeated_occupationInfo_codec);
		if (TreeOwnerId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(TreeOwnerId);
		}
		if (TreeIncId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(TreeIncId);
		}
		if (IsScreenOccupy)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(IsScreenOccupy);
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
		num += occupationInfo_.CalculateSize(_repeated_occupationInfo_codec);
		if (SuspendType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuspendType);
		}
		if (IsScreenOccupy)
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
	public void MergeFrom(BtSuspendNotify other)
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
			occupationInfo_.Add((IEnumerable<OccupationPbInfo>)other.occupationInfo_);
			if (other.SuspendType != 0)
			{
				SuspendType = other.SuspendType;
			}
			if (other.IsScreenOccupy)
			{
				IsScreenOccupy = other.IsScreenOccupy;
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
			case 16u:
				NodeId = input.ReadInt32();
				break;
			case 24u:
				SuspendType = input.ReadInt32();
				break;
			case 42u:
				occupationInfo_.AddEntriesFrom(ref input, _repeated_occupationInfo_codec);
				break;
			case 88u:
				TreeOwnerId = input.ReadInt32();
				break;
			case 96u:
				TreeIncId = input.ReadInt64();
				break;
			case 104u:
				IsScreenOccupy = input.ReadBool();
				break;
			}
		}
	}
}
