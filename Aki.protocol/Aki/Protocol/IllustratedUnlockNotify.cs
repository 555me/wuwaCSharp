using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.IllustratedUnlockNotify)]
public sealed class IllustratedUnlockNotify : IMessage<IllustratedUnlockNotify>, IMessage, IEquatable<IllustratedUnlockNotify>, IDeepCloneable<IllustratedUnlockNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 9;

	private IllustratedType type_;

	public const int EntryFieldNumber = 11;

	private IllustratedEntry entry_;

	public const int IsNewFieldNumber = 4;

	private bool isNew_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IllustratedType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IllustratedEntry Entry
	{
		get
		{
			return entry_;
		}
		set
		{
			entry_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNew
	{
		get
		{
			return isNew_;
		}
		set
		{
			isNew_ = value;
		}
	}

	public static IllustratedUnlockNotify Create()
	{
		return new IllustratedUnlockNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IllustratedUnlockNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IllustratedUnlockNotify(IllustratedUnlockNotify other)
		: this()
	{
		type_ = other.type_;
		entry_ = ((other.entry_ != null) ? other.entry_.Clone() : null);
		isNew_ = other.isNew_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IllustratedUnlockNotify Clone()
	{
		return new IllustratedUnlockNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as IllustratedUnlockNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IllustratedUnlockNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (!object.Equals(Entry, other.Entry))
		{
			return false;
		}
		if (IsNew != other.IsNew)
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
		if (Type != IllustratedType.Monster)
		{
			num ^= Type.GetHashCode();
		}
		if (entry_ != null)
		{
			num ^= Entry.GetHashCode();
		}
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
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
		if (IsNew)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsNew);
		}
		if (Type != IllustratedType.Monster)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)Type);
		}
		if (entry_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)Entry);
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
		if (Type != IllustratedType.Monster)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (entry_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Entry);
		}
		if (IsNew)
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
	public void MergeFrom(IllustratedUnlockNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Type != IllustratedType.Monster)
		{
			Type = other.Type;
		}
		if (other.entry_ != null)
		{
			if (entry_ == null)
			{
				Entry = new IllustratedEntry();
			}
			Entry.MergeFrom(other.Entry);
		}
		if (other.IsNew)
		{
			IsNew = other.IsNew;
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
			case 32u:
				IsNew = input.ReadBool();
				break;
			case 72u:
				Type = (IllustratedType)input.ReadEnum();
				break;
			case 90u:
				if (entry_ == null)
				{
					Entry = new IllustratedEntry();
				}
				input.ReadMessage((IMessage)(object)Entry);
				break;
			}
		}
	}
}
