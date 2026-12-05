using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WuWuKujiGachaResponse)]
public sealed class WuWuKujiGachaResponse : IMessage<WuWuKujiGachaResponse>, IMessage, IEquatable<WuWuKujiGachaResponse>, IDeepCloneable<WuWuKujiGachaResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 7;

	private ErrorCode errorCode_;

	public const int TrickTypeFieldNumber = 3;

	private int trickType_;

	public const int AwardsFieldNumber = 13;

	private static readonly FieldCodec<SingleGachaAwardPb> _repeated_awards_codec = FieldCodec.ForMessage<SingleGachaAwardPb>(106u, SingleGachaAwardPb.Parser);

	private readonly RepeatedField<SingleGachaAwardPb> awards_ = new RepeatedField<SingleGachaAwardPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TrickType
	{
		get
		{
			return trickType_;
		}
		set
		{
			trickType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SingleGachaAwardPb> Awards => awards_;

	public static WuWuKujiGachaResponse Create()
	{
		return new WuWuKujiGachaResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WuWuKujiGachaResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WuWuKujiGachaResponse(WuWuKujiGachaResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		trickType_ = other.trickType_;
		awards_ = other.awards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WuWuKujiGachaResponse Clone()
	{
		return new WuWuKujiGachaResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WuWuKujiGachaResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WuWuKujiGachaResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (TrickType != other.TrickType)
		{
			return false;
		}
		if (!awards_.Equals(other.awards_))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (TrickType != 0)
		{
			num ^= TrickType.GetHashCode();
		}
		num ^= ((object)awards_).GetHashCode();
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
		if (TrickType != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TrickType);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)ErrorCode);
		}
		awards_.WriteTo(ref output, _repeated_awards_codec);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (TrickType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrickType);
		}
		num += awards_.CalculateSize(_repeated_awards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WuWuKujiGachaResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.TrickType != 0)
			{
				TrickType = other.TrickType;
			}
			awards_.Add((IEnumerable<SingleGachaAwardPb>)other.awards_);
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
				TrickType = input.ReadInt32();
				break;
			case 56u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 106u:
				awards_.AddEntriesFrom(ref input, _repeated_awards_codec);
				break;
			}
		}
	}
}
