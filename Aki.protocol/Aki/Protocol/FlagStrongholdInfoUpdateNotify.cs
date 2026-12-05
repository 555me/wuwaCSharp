using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlagStrongholdInfoUpdateNotify)]
public sealed class FlagStrongholdInfoUpdateNotify : IMessage<FlagStrongholdInfoUpdateNotify>, IMessage, IEquatable<FlagStrongholdInfoUpdateNotify>, IDeepCloneable<FlagStrongholdInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FlagStrongholdInfoFieldNumber = 15;

	private static readonly FieldCodec<FlagStrongholdInfo> _repeated_flagStrongholdInfo_codec = FieldCodec.ForMessage<FlagStrongholdInfo>(122u, Aki.Protocol.FlagStrongholdInfo.Parser);

	private readonly RepeatedField<FlagStrongholdInfo> flagStrongholdInfo_ = new RepeatedField<FlagStrongholdInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FlagStrongholdInfo> FlagStrongholdInfo => flagStrongholdInfo_;

	public static FlagStrongholdInfoUpdateNotify Create()
	{
		return new FlagStrongholdInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagStrongholdInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagStrongholdInfoUpdateNotify(FlagStrongholdInfoUpdateNotify other)
		: this()
	{
		flagStrongholdInfo_ = other.flagStrongholdInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagStrongholdInfoUpdateNotify Clone()
	{
		return new FlagStrongholdInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlagStrongholdInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlagStrongholdInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!flagStrongholdInfo_.Equals(other.flagStrongholdInfo_))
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
		num ^= ((object)flagStrongholdInfo_).GetHashCode();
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
		flagStrongholdInfo_.WriteTo(ref output, _repeated_flagStrongholdInfo_codec);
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
		num += flagStrongholdInfo_.CalculateSize(_repeated_flagStrongholdInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlagStrongholdInfoUpdateNotify other)
	{
		if (other != null)
		{
			flagStrongholdInfo_.Add((IEnumerable<FlagStrongholdInfo>)other.flagStrongholdInfo_);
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
			if (num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				flagStrongholdInfo_.AddEntriesFrom(ref input, _repeated_flagStrongholdInfo_codec);
			}
		}
	}
}
