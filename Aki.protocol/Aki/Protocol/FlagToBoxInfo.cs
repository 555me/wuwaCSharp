using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FlagToBoxInfo : IMessage<FlagToBoxInfo>, IMessage, IEquatable<FlagToBoxInfo>, IDeepCloneable<FlagToBoxInfo>, IBufferMessage
{
	private static readonly MessageParser<FlagToBoxInfo> _parser = new MessageParser<FlagToBoxInfo>((Func<FlagToBoxInfo>)(() => new FlagToBoxInfo()));

	private UnknownFieldSet _unknownFields;

	public const int FlagIdFieldNumber = 1;

	private int flagId_;

	public const int BoxGetCountFieldNumber = 2;

	private int boxGetCount_;

	public const int TotalCountFieldNumber = 3;

	private int totalCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FlagToBoxInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FlagId
	{
		get
		{
			return flagId_;
		}
		set
		{
			flagId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BoxGetCount
	{
		get
		{
			return boxGetCount_;
		}
		set
		{
			boxGetCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalCount
	{
		get
		{
			return totalCount_;
		}
		set
		{
			totalCount_ = value;
		}
	}

	public static FlagToBoxInfo Create()
	{
		return new FlagToBoxInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagToBoxInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagToBoxInfo(FlagToBoxInfo other)
		: this()
	{
		flagId_ = other.flagId_;
		boxGetCount_ = other.boxGetCount_;
		totalCount_ = other.totalCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagToBoxInfo Clone()
	{
		return new FlagToBoxInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlagToBoxInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlagToBoxInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FlagId != other.FlagId)
		{
			return false;
		}
		if (BoxGetCount != other.BoxGetCount)
		{
			return false;
		}
		if (TotalCount != other.TotalCount)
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
		if (FlagId != 0)
		{
			num ^= FlagId.GetHashCode();
		}
		if (BoxGetCount != 0)
		{
			num ^= BoxGetCount.GetHashCode();
		}
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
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
		if (FlagId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FlagId);
		}
		if (BoxGetCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(BoxGetCount);
		}
		if (TotalCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TotalCount);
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
		if (FlagId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FlagId);
		}
		if (BoxGetCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoxGetCount);
		}
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlagToBoxInfo other)
	{
		if (other != null)
		{
			if (other.FlagId != 0)
			{
				FlagId = other.FlagId;
			}
			if (other.BoxGetCount != 0)
			{
				BoxGetCount = other.BoxGetCount;
			}
			if (other.TotalCount != 0)
			{
				TotalCount = other.TotalCount;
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
				FlagId = input.ReadInt32();
				break;
			case 16u:
				BoxGetCount = input.ReadInt32();
				break;
			case 24u:
				TotalCount = input.ReadInt32();
				break;
			}
		}
	}
}
