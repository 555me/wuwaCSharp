using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class IllustratedEntry : IMessage<IllustratedEntry>, IMessage, IEquatable<IllustratedEntry>, IDeepCloneable<IllustratedEntry>, IBufferMessage
{
	private static readonly MessageParser<IllustratedEntry> _parser = new MessageParser<IllustratedEntry>((Func<IllustratedEntry>)(() => new IllustratedEntry()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int CreateTimeFieldNumber = 2;

	private uint createTime_;

	public const int NumFieldNumber = 3;

	private int num_;

	public const int IsReadFieldNumber = 4;

	private bool isRead_;

	public const int PhotographSubTypeFieldNumber = 5;

	private static readonly PhotographSubType PhotographSubTypeDefaultValue = PhotographSubType.None;

	private PhotographSubType photographSubType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IllustratedEntry> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CreateTime
	{
		get
		{
			return createTime_;
		}
		set
		{
			createTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Num
	{
		get
		{
			return num_;
		}
		set
		{
			num_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRead
	{
		get
		{
			return isRead_;
		}
		set
		{
			isRead_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotographSubType PhotographSubType
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return photographSubType_;
			}
			return PhotographSubTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			photographSubType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPhotographSubType => (_hasBits0 & 1) != 0;

	public static IllustratedEntry Create()
	{
		return new IllustratedEntry();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IllustratedEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IllustratedEntry(IllustratedEntry other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		id_ = other.id_;
		createTime_ = other.createTime_;
		num_ = other.num_;
		isRead_ = other.isRead_;
		photographSubType_ = other.photographSubType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IllustratedEntry Clone()
	{
		return new IllustratedEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPhotographSubType()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as IllustratedEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IllustratedEntry other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (CreateTime != other.CreateTime)
		{
			return false;
		}
		if (Num != other.Num)
		{
			return false;
		}
		if (IsRead != other.IsRead)
		{
			return false;
		}
		if (PhotographSubType != other.PhotographSubType)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (CreateTime != 0)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (Num != 0)
		{
			num ^= Num.GetHashCode();
		}
		if (IsRead)
		{
			num ^= IsRead.GetHashCode();
		}
		if (HasPhotographSubType)
		{
			num ^= PhotographSubType.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (CreateTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteUInt32(CreateTime);
		}
		if (Num != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Num);
		}
		if (IsRead)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsRead);
		}
		if (HasPhotographSubType)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)PhotographSubType);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (CreateTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CreateTime);
		}
		if (Num != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Num);
		}
		if (IsRead)
		{
			num += 2;
		}
		if (HasPhotographSubType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PhotographSubType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IllustratedEntry other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.CreateTime != 0)
			{
				CreateTime = other.CreateTime;
			}
			if (other.Num != 0)
			{
				Num = other.Num;
			}
			if (other.IsRead)
			{
				IsRead = other.IsRead;
			}
			if (other.HasPhotographSubType)
			{
				PhotographSubType = other.PhotographSubType;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				CreateTime = input.ReadUInt32();
				break;
			case 24u:
				Num = input.ReadInt32();
				break;
			case 32u:
				IsRead = input.ReadBool();
				break;
			case 40u:
				PhotographSubType = (PhotographSubType)input.ReadEnum();
				break;
			}
		}
	}
}
