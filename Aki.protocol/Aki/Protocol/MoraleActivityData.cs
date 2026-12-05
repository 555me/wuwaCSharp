using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MoraleActivityData : IMessage<MoraleActivityData>, IMessage, IEquatable<MoraleActivityData>, IDeepCloneable<MoraleActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MoraleAreaInfosFieldNumber = 1;

	private static readonly FieldCodec<MoraleAreaInfo> _repeated_moraleAreaInfos_codec = FieldCodec.ForMessage<MoraleAreaInfo>(10u, MoraleAreaInfo.Parser);

	private readonly RepeatedField<MoraleAreaInfo> moraleAreaInfos_ = new RepeatedField<MoraleAreaInfo>();

	public const int RewardedIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_rewardedIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> rewardedIds_ = new RepeatedField<int>();

	public const int FlagToBoxInfosFieldNumber = 4;

	private static readonly FieldCodec<FlagToBoxInfo> _repeated_flagToBoxInfos_codec = FieldCodec.ForMessage<FlagToBoxInfo>(34u, FlagToBoxInfo.Parser);

	private readonly RepeatedField<FlagToBoxInfo> flagToBoxInfos_ = new RepeatedField<FlagToBoxInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MoraleAreaInfo> MoraleAreaInfos => moraleAreaInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardedIds => rewardedIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FlagToBoxInfo> FlagToBoxInfos => flagToBoxInfos_;

	public static MoraleActivityData Create()
	{
		return new MoraleActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoraleActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoraleActivityData(MoraleActivityData other)
		: this()
	{
		moraleAreaInfos_ = other.moraleAreaInfos_.Clone();
		rewardedIds_ = other.rewardedIds_.Clone();
		flagToBoxInfos_ = other.flagToBoxInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoraleActivityData Clone()
	{
		return new MoraleActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MoraleActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MoraleActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!moraleAreaInfos_.Equals(other.moraleAreaInfos_))
		{
			return false;
		}
		if (!rewardedIds_.Equals(other.rewardedIds_))
		{
			return false;
		}
		if (!flagToBoxInfos_.Equals(other.flagToBoxInfos_))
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
		num ^= ((object)moraleAreaInfos_).GetHashCode();
		num ^= ((object)rewardedIds_).GetHashCode();
		num ^= ((object)flagToBoxInfos_).GetHashCode();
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
		moraleAreaInfos_.WriteTo(ref output, _repeated_moraleAreaInfos_codec);
		rewardedIds_.WriteTo(ref output, _repeated_rewardedIds_codec);
		flagToBoxInfos_.WriteTo(ref output, _repeated_flagToBoxInfos_codec);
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
		num += moraleAreaInfos_.CalculateSize(_repeated_moraleAreaInfos_codec);
		num += rewardedIds_.CalculateSize(_repeated_rewardedIds_codec);
		num += flagToBoxInfos_.CalculateSize(_repeated_flagToBoxInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MoraleActivityData other)
	{
		if (other != null)
		{
			moraleAreaInfos_.Add((IEnumerable<MoraleAreaInfo>)other.moraleAreaInfos_);
			rewardedIds_.Add((IEnumerable<int>)other.rewardedIds_);
			flagToBoxInfos_.Add((IEnumerable<FlagToBoxInfo>)other.flagToBoxInfos_);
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
			case 10u:
				moraleAreaInfos_.AddEntriesFrom(ref input, _repeated_moraleAreaInfos_codec);
				break;
			case 16u:
			case 18u:
				rewardedIds_.AddEntriesFrom(ref input, _repeated_rewardedIds_codec);
				break;
			case 34u:
				flagToBoxInfos_.AddEntriesFrom(ref input, _repeated_flagToBoxInfos_codec);
				break;
			}
		}
	}
}
