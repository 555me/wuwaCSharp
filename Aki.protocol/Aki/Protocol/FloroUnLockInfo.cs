using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroUnLockInfo : IMessage<FloroUnLockInfo>, IMessage, IEquatable<FloroUnLockInfo>, IDeepCloneable<FloroUnLockInfo>, IBufferMessage
{
	private static readonly MessageParser<FloroUnLockInfo> _parser = new MessageParser<FloroUnLockInfo>((Func<FloroUnLockInfo>)(() => new FloroUnLockInfo()));

	private UnknownFieldSet _unknownFields;

	public const int KeyFieldNumber = 1;

	private int key_;

	public const int UnLockConditionFieldNumber = 2;

	private int unLockCondition_;

	public const int UnLockFieldNumber = 3;

	private bool unLock_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FloroUnLockInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Key
	{
		get
		{
			return key_;
		}
		set
		{
			key_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnLockCondition
	{
		get
		{
			return unLockCondition_;
		}
		set
		{
			unLockCondition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UnLock
	{
		get
		{
			return unLock_;
		}
		set
		{
			unLock_ = value;
		}
	}

	public static FloroUnLockInfo Create()
	{
		return new FloroUnLockInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroUnLockInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroUnLockInfo(FloroUnLockInfo other)
		: this()
	{
		key_ = other.key_;
		unLockCondition_ = other.unLockCondition_;
		unLock_ = other.unLock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroUnLockInfo Clone()
	{
		return new FloroUnLockInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroUnLockInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroUnLockInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Key != other.Key)
		{
			return false;
		}
		if (UnLockCondition != other.UnLockCondition)
		{
			return false;
		}
		if (UnLock != other.UnLock)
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
		if (Key != 0)
		{
			num ^= Key.GetHashCode();
		}
		if (UnLockCondition != 0)
		{
			num ^= UnLockCondition.GetHashCode();
		}
		if (UnLock)
		{
			num ^= UnLock.GetHashCode();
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
		if (Key != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Key);
		}
		if (UnLockCondition != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(UnLockCondition);
		}
		if (UnLock)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(UnLock);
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
		if (Key != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Key);
		}
		if (UnLockCondition != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnLockCondition);
		}
		if (UnLock)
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
	public void MergeFrom(FloroUnLockInfo other)
	{
		if (other != null)
		{
			if (other.Key != 0)
			{
				Key = other.Key;
			}
			if (other.UnLockCondition != 0)
			{
				UnLockCondition = other.UnLockCondition;
			}
			if (other.UnLock)
			{
				UnLock = other.UnLock;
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
				Key = input.ReadInt32();
				break;
			case 16u:
				UnLockCondition = input.ReadInt32();
				break;
			case 24u:
				UnLock = input.ReadBool();
				break;
			}
		}
	}
}
