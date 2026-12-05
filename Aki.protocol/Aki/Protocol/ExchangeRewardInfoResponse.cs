using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ExchangeRewardInfoResponse)]
public sealed class ExchangeRewardInfoResponse : IMessage<ExchangeRewardInfoResponse>, IMessage, IEquatable<ExchangeRewardInfoResponse>, IDeepCloneable<ExchangeRewardInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SharedDictFieldNumber = 13;

	private static readonly Codec<int, int> _map_sharedDict_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 106u);

	private readonly MapField<int, int> sharedDict_ = new MapField<int, int>();

	public const int ExchangeRewardDictFieldNumber = 12;

	private static readonly Codec<int, int> _map_exchangeRewardDict_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 98u);

	private readonly MapField<int, int> exchangeRewardDict_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> SharedDict => sharedDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> ExchangeRewardDict => exchangeRewardDict_;

	public static ExchangeRewardInfoResponse Create()
	{
		return new ExchangeRewardInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExchangeRewardInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExchangeRewardInfoResponse(ExchangeRewardInfoResponse other)
		: this()
	{
		sharedDict_ = other.sharedDict_.Clone();
		exchangeRewardDict_ = other.exchangeRewardDict_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExchangeRewardInfoResponse Clone()
	{
		return new ExchangeRewardInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ExchangeRewardInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExchangeRewardInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!SharedDict.Equals(other.SharedDict))
		{
			return false;
		}
		if (!ExchangeRewardDict.Equals(other.ExchangeRewardDict))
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
		num ^= ((object)SharedDict).GetHashCode();
		num ^= ((object)ExchangeRewardDict).GetHashCode();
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
		exchangeRewardDict_.WriteTo(ref output, _map_exchangeRewardDict_codec);
		sharedDict_.WriteTo(ref output, _map_sharedDict_codec);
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
		num += sharedDict_.CalculateSize(_map_sharedDict_codec);
		num += exchangeRewardDict_.CalculateSize(_map_exchangeRewardDict_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ExchangeRewardInfoResponse other)
	{
		if (other != null)
		{
			sharedDict_.MergeFrom((IDictionary<int, int>)other.sharedDict_);
			exchangeRewardDict_.MergeFrom((IDictionary<int, int>)other.exchangeRewardDict_);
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
			case 98u:
				exchangeRewardDict_.AddEntriesFrom(ref input, _map_exchangeRewardDict_codec);
				break;
			case 106u:
				sharedDict_.AddEntriesFrom(ref input, _map_sharedDict_codec);
				break;
			}
		}
	}
}
