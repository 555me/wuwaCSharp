using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MulGetAdventureRewardResponse)]
public sealed class MulGetAdventureRewardResponse : IMessage<MulGetAdventureRewardResponse>, IMessage, IEquatable<MulGetAdventureRewardResponse>, IDeepCloneable<MulGetAdventureRewardResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 10;

	private ErrorCode code_;

	public const int IdFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_id_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> id_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Id => id_;

	public static MulGetAdventureRewardResponse Create()
	{
		return new MulGetAdventureRewardResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MulGetAdventureRewardResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MulGetAdventureRewardResponse(MulGetAdventureRewardResponse other)
		: this()
	{
		code_ = other.code_;
		id_ = other.id_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MulGetAdventureRewardResponse Clone()
	{
		return new MulGetAdventureRewardResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MulGetAdventureRewardResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MulGetAdventureRewardResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (!id_.Equals(other.id_))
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		num ^= ((object)id_).GetHashCode();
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
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)Code);
		}
		id_.WriteTo(ref output, _repeated_id_codec);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		num += id_.CalculateSize(_repeated_id_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MulGetAdventureRewardResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			id_.Add((IEnumerable<int>)other.id_);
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
			case 80u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 120u:
			case 122u:
				id_.AddEntriesFrom(ref input, _repeated_id_codec);
				break;
			}
		}
	}
}
