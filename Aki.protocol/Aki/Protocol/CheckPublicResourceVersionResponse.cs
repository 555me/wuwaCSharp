using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CheckPublicResourceVersionResponse)]
public sealed class CheckPublicResourceVersionResponse : IMessage<CheckPublicResourceVersionResponse>, IMessage, IEquatable<CheckPublicResourceVersionResponse>, IDeepCloneable<CheckPublicResourceVersionResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorIdFieldNumber = 3;

	private ErrorCode errorId_;

	public const int TipLevelFieldNumber = 10;

	private int tipLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorId
	{
		get
		{
			return errorId_;
		}
		set
		{
			errorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TipLevel
	{
		get
		{
			return tipLevel_;
		}
		set
		{
			tipLevel_ = value;
		}
	}

	public static CheckPublicResourceVersionResponse Create()
	{
		return new CheckPublicResourceVersionResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CheckPublicResourceVersionResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CheckPublicResourceVersionResponse(CheckPublicResourceVersionResponse other)
		: this()
	{
		errorId_ = other.errorId_;
		tipLevel_ = other.tipLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CheckPublicResourceVersionResponse Clone()
	{
		return new CheckPublicResourceVersionResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CheckPublicResourceVersionResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CheckPublicResourceVersionResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorId != other.ErrorId)
		{
			return false;
		}
		if (TipLevel != other.TipLevel)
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
		if (ErrorId != ErrorCode.Success)
		{
			num ^= ErrorId.GetHashCode();
		}
		if (TipLevel != 0)
		{
			num ^= TipLevel.GetHashCode();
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
		if (ErrorId != ErrorCode.Success)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ErrorId);
		}
		if (TipLevel != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(TipLevel);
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
		if (ErrorId != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorId);
		}
		if (TipLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TipLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CheckPublicResourceVersionResponse other)
	{
		if (other != null)
		{
			if (other.ErrorId != ErrorCode.Success)
			{
				ErrorId = other.ErrorId;
			}
			if (other.TipLevel != 0)
			{
				TipLevel = other.TipLevel;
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
			case 24u:
				ErrorId = (ErrorCode)input.ReadEnum();
				break;
			case 80u:
				TipLevel = input.ReadInt32();
				break;
			}
		}
	}
}
