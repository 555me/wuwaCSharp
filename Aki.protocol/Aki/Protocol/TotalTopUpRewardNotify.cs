using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TotalTopUpRewardNotify)]
public sealed class TotalTopUpRewardNotify : IMessage<TotalTopUpRewardNotify>, IMessage, IEquatable<TotalTopUpRewardNotify>, IDeepCloneable<TotalTopUpRewardNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TotalTopUpRewardInfoFieldNumber = 7;

	private static readonly FieldCodec<TotalTopUpRewardInfo> _repeated_totalTopUpRewardInfo_codec = FieldCodec.ForMessage<TotalTopUpRewardInfo>(58u, Aki.Protocol.TotalTopUpRewardInfo.Parser);

	private readonly RepeatedField<TotalTopUpRewardInfo> totalTopUpRewardInfo_ = new RepeatedField<TotalTopUpRewardInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TotalTopUpRewardInfo> TotalTopUpRewardInfo => totalTopUpRewardInfo_;

	public static TotalTopUpRewardNotify Create()
	{
		return new TotalTopUpRewardNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpRewardNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpRewardNotify(TotalTopUpRewardNotify other)
		: this()
	{
		totalTopUpRewardInfo_ = other.totalTopUpRewardInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpRewardNotify Clone()
	{
		return new TotalTopUpRewardNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TotalTopUpRewardNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TotalTopUpRewardNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!totalTopUpRewardInfo_.Equals(other.totalTopUpRewardInfo_))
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
		num ^= ((object)totalTopUpRewardInfo_).GetHashCode();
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
		totalTopUpRewardInfo_.WriteTo(ref output, _repeated_totalTopUpRewardInfo_codec);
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
		num += totalTopUpRewardInfo_.CalculateSize(_repeated_totalTopUpRewardInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TotalTopUpRewardNotify other)
	{
		if (other != null)
		{
			totalTopUpRewardInfo_.Add((IEnumerable<TotalTopUpRewardInfo>)other.totalTopUpRewardInfo_);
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
			if (num != 58)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				totalTopUpRewardInfo_.AddEntriesFrom(ref input, _repeated_totalTopUpRewardInfo_codec);
			}
		}
	}
}
