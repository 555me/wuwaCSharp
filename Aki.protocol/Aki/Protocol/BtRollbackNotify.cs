using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BtRollbackNotify)]
public sealed class BtRollbackNotify : IMessage<BtRollbackNotify>, IMessage, IEquatable<BtRollbackNotify>, IDeepCloneable<BtRollbackNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreeOwnerIdFieldNumber = 9;

	private int treeOwnerId_;

	public const int TreeIncIdFieldNumber = 6;

	private long treeIncId_;

	public const int BtRollbackInfoFieldNumber = 3;

	private BtRollbackInfo btRollbackInfo_;

	public const int FailNodeIdFieldNumber = 15;

	private int failNodeId_;

	public const int FailReasonFieldNumber = 4;

	private FailReason failReason_;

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
	public BtRollbackInfo BtRollbackInfo
	{
		get
		{
			return btRollbackInfo_;
		}
		set
		{
			btRollbackInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FailNodeId
	{
		get
		{
			return failNodeId_;
		}
		set
		{
			failNodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FailReason FailReason
	{
		get
		{
			return failReason_;
		}
		set
		{
			failReason_ = value;
		}
	}

	public static BtRollbackNotify Create()
	{
		return new BtRollbackNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtRollbackNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtRollbackNotify(BtRollbackNotify other)
		: this()
	{
		treeOwnerId_ = other.treeOwnerId_;
		treeIncId_ = other.treeIncId_;
		btRollbackInfo_ = ((other.btRollbackInfo_ != null) ? other.btRollbackInfo_.Clone() : null);
		failNodeId_ = other.failNodeId_;
		failReason_ = other.failReason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtRollbackNotify Clone()
	{
		return new BtRollbackNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BtRollbackNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BtRollbackNotify other)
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
		if (!object.Equals(BtRollbackInfo, other.BtRollbackInfo))
		{
			return false;
		}
		if (FailNodeId != other.FailNodeId)
		{
			return false;
		}
		if (FailReason != other.FailReason)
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
		if (btRollbackInfo_ != null)
		{
			num ^= BtRollbackInfo.GetHashCode();
		}
		if (FailNodeId != 0)
		{
			num ^= FailNodeId.GetHashCode();
		}
		if (FailReason != FailReason.DefaultFail)
		{
			num ^= FailReason.GetHashCode();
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
		if (btRollbackInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)BtRollbackInfo);
		}
		if (FailReason != FailReason.DefaultFail)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)FailReason);
		}
		if (TreeIncId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(TreeIncId);
		}
		if (TreeOwnerId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(TreeOwnerId);
		}
		if (FailNodeId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(FailNodeId);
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
		if (btRollbackInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BtRollbackInfo);
		}
		if (FailNodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailNodeId);
		}
		if (FailReason != FailReason.DefaultFail)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FailReason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BtRollbackNotify other)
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
		if (other.btRollbackInfo_ != null)
		{
			if (btRollbackInfo_ == null)
			{
				BtRollbackInfo = new BtRollbackInfo();
			}
			BtRollbackInfo.MergeFrom(other.BtRollbackInfo);
		}
		if (other.FailNodeId != 0)
		{
			FailNodeId = other.FailNodeId;
		}
		if (other.FailReason != FailReason.DefaultFail)
		{
			FailReason = other.FailReason;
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
			case 26u:
				if (btRollbackInfo_ == null)
				{
					BtRollbackInfo = new BtRollbackInfo();
				}
				input.ReadMessage((IMessage)(object)BtRollbackInfo);
				break;
			case 32u:
				FailReason = (FailReason)input.ReadEnum();
				break;
			case 48u:
				TreeIncId = input.ReadInt64();
				break;
			case 72u:
				TreeOwnerId = input.ReadInt32();
				break;
			case 120u:
				FailNodeId = input.ReadInt32();
				break;
			}
		}
	}
}
