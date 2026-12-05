using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FallbackViewOp : IMessage<FallbackViewOp>, IMessage, IEquatable<FallbackViewOp>, IDeepCloneable<FallbackViewOp>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ShowRestCountFieldNumber = 1;

	private bool showRestCount_;

	public const int RestCountFieldNumber = 2;

	private int restCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ShowRestCount
	{
		get
		{
			return showRestCount_;
		}
		set
		{
			showRestCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RestCount
	{
		get
		{
			return restCount_;
		}
		set
		{
			restCount_ = value;
		}
	}

	public static FallbackViewOp Create()
	{
		return new FallbackViewOp();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FallbackViewOp()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FallbackViewOp(FallbackViewOp other)
		: this()
	{
		showRestCount_ = other.showRestCount_;
		restCount_ = other.restCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FallbackViewOp Clone()
	{
		return new FallbackViewOp(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FallbackViewOp);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FallbackViewOp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ShowRestCount != other.ShowRestCount)
		{
			return false;
		}
		if (RestCount != other.RestCount)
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
		if (ShowRestCount)
		{
			num ^= ShowRestCount.GetHashCode();
		}
		if (RestCount != 0)
		{
			num ^= RestCount.GetHashCode();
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
		if (ShowRestCount)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(ShowRestCount);
		}
		if (RestCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RestCount);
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
		if (ShowRestCount)
		{
			num += 2;
		}
		if (RestCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RestCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FallbackViewOp other)
	{
		if (other != null)
		{
			if (other.ShowRestCount)
			{
				ShowRestCount = other.ShowRestCount;
			}
			if (other.RestCount != 0)
			{
				RestCount = other.RestCount;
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
				ShowRestCount = input.ReadBool();
				break;
			case 16u:
				RestCount = input.ReadInt32();
				break;
			}
		}
	}
}
