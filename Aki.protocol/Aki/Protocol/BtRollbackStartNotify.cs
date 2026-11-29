using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BtRollbackStartNotify)]
public sealed class BtRollbackStartNotify : IMessage<BtRollbackStartNotify>, IMessage, IEquatable<BtRollbackStartNotify>, IDeepCloneable<BtRollbackStartNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreeOwnerIdFieldNumber = 15;

	private int treeOwnerId_;

	public const int TreeIncIdFieldNumber = 8;

	private long treeIncId_;

	public const int IsRollbackSubLevelFieldNumber = 11;

	private bool isRollbackSubLevel_;

	public const int IsRollbackPosFieldNumber = 12;

	private bool isRollbackPos_;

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
	public bool IsRollbackSubLevel
	{
		get
		{
			return isRollbackSubLevel_;
		}
		set
		{
			isRollbackSubLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRollbackPos
	{
		get
		{
			return isRollbackPos_;
		}
		set
		{
			isRollbackPos_ = value;
		}
	}

	public static BtRollbackStartNotify Create()
	{
		return new BtRollbackStartNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtRollbackStartNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtRollbackStartNotify(BtRollbackStartNotify other)
		: this()
	{
		treeOwnerId_ = other.treeOwnerId_;
		treeIncId_ = other.treeIncId_;
		isRollbackSubLevel_ = other.isRollbackSubLevel_;
		isRollbackPos_ = other.isRollbackPos_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtRollbackStartNotify Clone()
	{
		return new BtRollbackStartNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BtRollbackStartNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BtRollbackStartNotify other)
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
		if (IsRollbackSubLevel != other.IsRollbackSubLevel)
		{
			return false;
		}
		if (IsRollbackPos != other.IsRollbackPos)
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
		if (IsRollbackSubLevel)
		{
			num ^= IsRollbackSubLevel.GetHashCode();
		}
		if (IsRollbackPos)
		{
			num ^= IsRollbackPos.GetHashCode();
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
			output.WriteRawTag((byte)64);
			output.WriteInt64(TreeIncId);
		}
		if (IsRollbackSubLevel)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsRollbackSubLevel);
		}
		if (IsRollbackPos)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsRollbackPos);
		}
		if (TreeOwnerId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(TreeOwnerId);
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
		if (IsRollbackSubLevel)
		{
			num += 2;
		}
		if (IsRollbackPos)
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
	public void MergeFrom(BtRollbackStartNotify other)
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
			if (other.IsRollbackSubLevel)
			{
				IsRollbackSubLevel = other.IsRollbackSubLevel;
			}
			if (other.IsRollbackPos)
			{
				IsRollbackPos = other.IsRollbackPos;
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
			case 64u:
				TreeIncId = input.ReadInt64();
				break;
			case 88u:
				IsRollbackSubLevel = input.ReadBool();
				break;
			case 96u:
				IsRollbackPos = input.ReadBool();
				break;
			case 120u:
				TreeOwnerId = input.ReadInt32();
				break;
			}
		}
	}
}
