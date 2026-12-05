using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BossPilingLevelInfoUpdateNotify)]
public sealed class BossPilingLevelInfoUpdateNotify : IMessage<BossPilingLevelInfoUpdateNotify>, IMessage, IEquatable<BossPilingLevelInfoUpdateNotify>, IDeepCloneable<BossPilingLevelInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BossPilingLevelInfoFieldNumber = 11;

	private static readonly FieldCodec<BossPilingLevelInfo> _repeated_bossPilingLevelInfo_codec = FieldCodec.ForMessage<BossPilingLevelInfo>(90u, Aki.Protocol.BossPilingLevelInfo.Parser);

	private readonly RepeatedField<BossPilingLevelInfo> bossPilingLevelInfo_ = new RepeatedField<BossPilingLevelInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BossPilingLevelInfo> BossPilingLevelInfo => bossPilingLevelInfo_;

	public static BossPilingLevelInfoUpdateNotify Create()
	{
		return new BossPilingLevelInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingLevelInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingLevelInfoUpdateNotify(BossPilingLevelInfoUpdateNotify other)
		: this()
	{
		bossPilingLevelInfo_ = other.bossPilingLevelInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingLevelInfoUpdateNotify Clone()
	{
		return new BossPilingLevelInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BossPilingLevelInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BossPilingLevelInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!bossPilingLevelInfo_.Equals(other.bossPilingLevelInfo_))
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
		num ^= ((object)bossPilingLevelInfo_).GetHashCode();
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
		bossPilingLevelInfo_.WriteTo(ref output, _repeated_bossPilingLevelInfo_codec);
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
		num += bossPilingLevelInfo_.CalculateSize(_repeated_bossPilingLevelInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BossPilingLevelInfoUpdateNotify other)
	{
		if (other != null)
		{
			bossPilingLevelInfo_.Add((IEnumerable<BossPilingLevelInfo>)other.bossPilingLevelInfo_);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				bossPilingLevelInfo_.AddEntriesFrom(ref input, _repeated_bossPilingLevelInfo_codec);
			}
		}
	}
}
