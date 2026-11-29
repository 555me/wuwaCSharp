using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HarvestActivity : IMessage<HarvestActivity>, IMessage, IEquatable<HarvestActivity>, IDeepCloneable<HarvestActivity>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HarvestPointRewardsFieldNumber = 1;

	private static readonly FieldCodec<HarvestPointReward> _repeated_harvestPointRewards_codec = FieldCodec.ForMessage<HarvestPointReward>(10u, HarvestPointReward.Parser);

	private readonly RepeatedField<HarvestPointReward> harvestPointRewards_ = new RepeatedField<HarvestPointReward>();

	public const int HarvestLevelRewardsFieldNumber = 2;

	private static readonly FieldCodec<HarvestLevelReward> _repeated_harvestLevelRewards_codec = FieldCodec.ForMessage<HarvestLevelReward>(18u, HarvestLevelReward.Parser);

	private readonly RepeatedField<HarvestLevelReward> harvestLevelRewards_ = new RepeatedField<HarvestLevelReward>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HarvestPointReward> HarvestPointRewards => harvestPointRewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HarvestLevelReward> HarvestLevelRewards => harvestLevelRewards_;

	public static HarvestActivity Create()
	{
		return new HarvestActivity();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HarvestActivity()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HarvestActivity(HarvestActivity other)
		: this()
	{
		harvestPointRewards_ = other.harvestPointRewards_.Clone();
		harvestLevelRewards_ = other.harvestLevelRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HarvestActivity Clone()
	{
		return new HarvestActivity(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HarvestActivity);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HarvestActivity other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!harvestPointRewards_.Equals(other.harvestPointRewards_))
		{
			return false;
		}
		if (!harvestLevelRewards_.Equals(other.harvestLevelRewards_))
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
		num ^= ((object)harvestPointRewards_).GetHashCode();
		num ^= ((object)harvestLevelRewards_).GetHashCode();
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
		harvestPointRewards_.WriteTo(ref output, _repeated_harvestPointRewards_codec);
		harvestLevelRewards_.WriteTo(ref output, _repeated_harvestLevelRewards_codec);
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
		num += harvestPointRewards_.CalculateSize(_repeated_harvestPointRewards_codec);
		num += harvestLevelRewards_.CalculateSize(_repeated_harvestLevelRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HarvestActivity other)
	{
		if (other != null)
		{
			harvestPointRewards_.Add((IEnumerable<HarvestPointReward>)other.harvestPointRewards_);
			harvestLevelRewards_.Add((IEnumerable<HarvestLevelReward>)other.harvestLevelRewards_);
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
				harvestPointRewards_.AddEntriesFrom(ref input, _repeated_harvestPointRewards_codec);
				break;
			case 18u:
				harvestLevelRewards_.AddEntriesFrom(ref input, _repeated_harvestLevelRewards_codec);
				break;
			}
		}
	}
}
