using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AbyssSelfPassResponse)]
public sealed class AbyssSelfPassResponse : IMessage<AbyssSelfPassResponse>, IMessage, IEquatable<AbyssSelfPassResponse>, IDeepCloneable<AbyssSelfPassResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SelfPassDataFieldNumber = 8;

	private static readonly FieldCodec<AbyssChallengeInfo> _repeated_selfPassData_codec = FieldCodec.ForMessage<AbyssChallengeInfo>(66u, AbyssChallengeInfo.Parser);

	private readonly RepeatedField<AbyssChallengeInfo> selfPassData_ = new RepeatedField<AbyssChallengeInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssChallengeInfo> SelfPassData => selfPassData_;

	public static AbyssSelfPassResponse Create()
	{
		return new AbyssSelfPassResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssSelfPassResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssSelfPassResponse(AbyssSelfPassResponse other)
		: this()
	{
		selfPassData_ = other.selfPassData_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssSelfPassResponse Clone()
	{
		return new AbyssSelfPassResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssSelfPassResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssSelfPassResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!selfPassData_.Equals(other.selfPassData_))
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
		num ^= ((object)selfPassData_).GetHashCode();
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
		selfPassData_.WriteTo(ref output, _repeated_selfPassData_codec);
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
		num += selfPassData_.CalculateSize(_repeated_selfPassData_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssSelfPassResponse other)
	{
		if (other != null)
		{
			selfPassData_.Add((IEnumerable<AbyssChallengeInfo>)other.selfPassData_);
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
			if (num != 66)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				selfPassData_.AddEntriesFrom(ref input, _repeated_selfPassData_codec);
			}
		}
	}
}
