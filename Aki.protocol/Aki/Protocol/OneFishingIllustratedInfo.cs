using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneFishingIllustratedInfo : IMessage<OneFishingIllustratedInfo>, IMessage, IEquatable<OneFishingIllustratedInfo>, IDeepCloneable<OneFishingIllustratedInfo>, IBufferMessage
{
	private static readonly MessageParser<OneFishingIllustratedInfo> _parser = new MessageParser<OneFishingIllustratedInfo>((Func<OneFishingIllustratedInfo>)(() => new OneFishingIllustratedInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int MaxSizeFieldNumber = 2;

	private int maxSize_;

	public const int MinSizeFieldNumber = 3;

	private int minSize_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneFishingIllustratedInfo> Parser => _parser;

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
	public int MaxSize
	{
		get
		{
			return maxSize_;
		}
		set
		{
			maxSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinSize
	{
		get
		{
			return minSize_;
		}
		set
		{
			minSize_ = value;
		}
	}

	public static OneFishingIllustratedInfo Create()
	{
		return new OneFishingIllustratedInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneFishingIllustratedInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneFishingIllustratedInfo(OneFishingIllustratedInfo other)
		: this()
	{
		id_ = other.id_;
		maxSize_ = other.maxSize_;
		minSize_ = other.minSize_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneFishingIllustratedInfo Clone()
	{
		return new OneFishingIllustratedInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneFishingIllustratedInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneFishingIllustratedInfo other)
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
		if (MaxSize != other.MaxSize)
		{
			return false;
		}
		if (MinSize != other.MinSize)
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
		if (MaxSize != 0)
		{
			num ^= MaxSize.GetHashCode();
		}
		if (MinSize != 0)
		{
			num ^= MinSize.GetHashCode();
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
		if (MaxSize != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MaxSize);
		}
		if (MinSize != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MinSize);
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
		if (MaxSize != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxSize);
		}
		if (MinSize != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinSize);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OneFishingIllustratedInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.MaxSize != 0)
			{
				MaxSize = other.MaxSize;
			}
			if (other.MinSize != 0)
			{
				MinSize = other.MinSize;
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
				MaxSize = input.ReadInt32();
				break;
			case 24u:
				MinSize = input.ReadInt32();
				break;
			}
		}
	}
}
