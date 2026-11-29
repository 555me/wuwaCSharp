using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LevelPlayGainRewardInfoNotify)]
public sealed class LevelPlayGainRewardInfoNotify : IMessage<LevelPlayGainRewardInfoNotify>, IMessage, IEquatable<LevelPlayGainRewardInfoNotify>, IDeepCloneable<LevelPlayGainRewardInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GainRewardInfoDictFieldNumber = 15;

	private static readonly Codec<int, LevelPlayGainRewardInfo> _map_gainRewardInfoDict_codec = new Codec<int, LevelPlayGainRewardInfo>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<LevelPlayGainRewardInfo>(18u, LevelPlayGainRewardInfo.Parser), 122u);

	private readonly MapField<int, LevelPlayGainRewardInfo> gainRewardInfoDict_ = new MapField<int, LevelPlayGainRewardInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, LevelPlayGainRewardInfo> GainRewardInfoDict => gainRewardInfoDict_;

	public static LevelPlayGainRewardInfoNotify Create()
	{
		return new LevelPlayGainRewardInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayGainRewardInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayGainRewardInfoNotify(LevelPlayGainRewardInfoNotify other)
		: this()
	{
		gainRewardInfoDict_ = other.gainRewardInfoDict_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayGainRewardInfoNotify Clone()
	{
		return new LevelPlayGainRewardInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LevelPlayGainRewardInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LevelPlayGainRewardInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!GainRewardInfoDict.Equals(other.GainRewardInfoDict))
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
		num ^= ((object)GainRewardInfoDict).GetHashCode();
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
		gainRewardInfoDict_.WriteTo(ref output, _map_gainRewardInfoDict_codec);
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
		num += gainRewardInfoDict_.CalculateSize(_map_gainRewardInfoDict_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LevelPlayGainRewardInfoNotify other)
	{
		if (other != null)
		{
			gainRewardInfoDict_.MergeFrom((IDictionary<int, LevelPlayGainRewardInfo>)other.gainRewardInfoDict_);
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
				gainRewardInfoDict_.AddEntriesFrom(ref input, _map_gainRewardInfoDict_codec);
			}
		}
	}
}
