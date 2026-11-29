using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class QuestLockInfo : IMessage<QuestLockInfo>, IMessage, IEquatable<QuestLockInfo>, IDeepCloneable<QuestLockInfo>, IBufferMessage
{
	private static readonly MessageParser<QuestLockInfo> _parser = new MessageParser<QuestLockInfo>((Func<QuestLockInfo>)(() => new QuestLockInfo()));

	private UnknownFieldSet _unknownFields;

	public const int QuestIdFieldNumber = 1;

	private int questId_;

	public const int MultiModeLockFieldNumber = 2;

	private bool multiModeLock_;

	public const int LockTypeFieldNumber = 3;

	private QuestLockType lockType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<QuestLockInfo> Parser => _parser;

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
	public bool MultiModeLock
	{
		get
		{
			return multiModeLock_;
		}
		set
		{
			multiModeLock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestLockType LockType
	{
		get
		{
			return lockType_;
		}
		set
		{
			lockType_ = value;
		}
	}

	public static QuestLockInfo Create()
	{
		return new QuestLockInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestLockInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestLockInfo(QuestLockInfo other)
		: this()
	{
		questId_ = other.questId_;
		multiModeLock_ = other.multiModeLock_;
		lockType_ = other.lockType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestLockInfo Clone()
	{
		return new QuestLockInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestLockInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestLockInfo other)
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
		if (MultiModeLock != other.MultiModeLock)
		{
			return false;
		}
		if (LockType != other.LockType)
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
		if (MultiModeLock)
		{
			num ^= MultiModeLock.GetHashCode();
		}
		if (LockType != QuestLockType.QuestResource)
		{
			num ^= LockType.GetHashCode();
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
		if (QuestId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(QuestId);
		}
		if (MultiModeLock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(MultiModeLock);
		}
		if (LockType != QuestLockType.QuestResource)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)LockType);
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
		if (MultiModeLock)
		{
			num += 2;
		}
		if (LockType != QuestLockType.QuestResource)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LockType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuestLockInfo other)
	{
		if (other != null)
		{
			if (other.QuestId != 0)
			{
				QuestId = other.QuestId;
			}
			if (other.MultiModeLock)
			{
				MultiModeLock = other.MultiModeLock;
			}
			if (other.LockType != QuestLockType.QuestResource)
			{
				LockType = other.LockType;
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
				QuestId = input.ReadInt32();
				break;
			case 16u:
				MultiModeLock = input.ReadBool();
				break;
			case 24u:
				LockType = (QuestLockType)input.ReadEnum();
				break;
			}
		}
	}
}
