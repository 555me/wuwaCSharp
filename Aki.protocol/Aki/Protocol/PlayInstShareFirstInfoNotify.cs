using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayInstShareFirstInfoNotify)]
public sealed class PlayInstShareFirstInfoNotify : IMessage<PlayInstShareFirstInfoNotify>, IMessage, IEquatable<PlayInstShareFirstInfoNotify>, IDeepCloneable<PlayInstShareFirstInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FirstInfoFieldNumber = 15;

	private static readonly FieldCodec<PlayInstShareFirstInfo> _repeated_firstInfo_codec = FieldCodec.ForMessage<PlayInstShareFirstInfo>(122u, PlayInstShareFirstInfo.Parser);

	private readonly RepeatedField<PlayInstShareFirstInfo> firstInfo_ = new RepeatedField<PlayInstShareFirstInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PlayInstShareFirstInfo> FirstInfo => firstInfo_;

	public static PlayInstShareFirstInfoNotify Create()
	{
		return new PlayInstShareFirstInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayInstShareFirstInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayInstShareFirstInfoNotify(PlayInstShareFirstInfoNotify other)
		: this()
	{
		firstInfo_ = other.firstInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayInstShareFirstInfoNotify Clone()
	{
		return new PlayInstShareFirstInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayInstShareFirstInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayInstShareFirstInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!firstInfo_.Equals(other.firstInfo_))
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
		num ^= ((object)firstInfo_).GetHashCode();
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
		firstInfo_.WriteTo(ref output, _repeated_firstInfo_codec);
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
		num += firstInfo_.CalculateSize(_repeated_firstInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayInstShareFirstInfoNotify other)
	{
		if (other != null)
		{
			firstInfo_.Add((IEnumerable<PlayInstShareFirstInfo>)other.firstInfo_);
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
				firstInfo_.AddEntriesFrom(ref input, _repeated_firstInfo_codec);
			}
		}
	}
}
