using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PinballInProgressPb : IMessage<PinballInProgressPb>, IMessage, IEquatable<PinballInProgressPb>, IDeepCloneable<PinballInProgressPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int ReviveTimesCostFieldNumber = 2;

	private int reviveTimesCost_;

	public const int MaxReviveTimesFieldNumber = 3;

	private int maxReviveTimes_;

	public const int PinballFormationFieldNumber = 4;

	private static readonly FieldCodec<PinballFormationRolePb> _repeated_pinballFormation_codec = FieldCodec.ForMessage<PinballFormationRolePb>(34u, PinballFormationRolePb.Parser);

	private readonly RepeatedField<PinballFormationRolePb> pinballFormation_ = new RepeatedField<PinballFormationRolePb>();

	public const int StarInfoFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_starInfo_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> starInfo_ = new RepeatedField<int>();

	public const int MonsterAttrRateFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_monsterAttrRate_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> monsterAttrRate_ = new RepeatedField<int>();

	public const int AllyKscBuffIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_allyKscBuffIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> allyKscBuffIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReviveTimesCost
	{
		get
		{
			return reviveTimesCost_;
		}
		set
		{
			reviveTimesCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxReviveTimes
	{
		get
		{
			return maxReviveTimes_;
		}
		set
		{
			maxReviveTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PinballFormationRolePb> PinballFormation => pinballFormation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> StarInfo => starInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MonsterAttrRate => monsterAttrRate_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AllyKscBuffIds => allyKscBuffIds_;

	public static PinballInProgressPb Create()
	{
		return new PinballInProgressPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballInProgressPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballInProgressPb(PinballInProgressPb other)
		: this()
	{
		levelId_ = other.levelId_;
		reviveTimesCost_ = other.reviveTimesCost_;
		maxReviveTimes_ = other.maxReviveTimes_;
		pinballFormation_ = other.pinballFormation_.Clone();
		starInfo_ = other.starInfo_.Clone();
		monsterAttrRate_ = other.monsterAttrRate_.Clone();
		allyKscBuffIds_ = other.allyKscBuffIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballInProgressPb Clone()
	{
		return new PinballInProgressPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballInProgressPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballInProgressPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (ReviveTimesCost != other.ReviveTimesCost)
		{
			return false;
		}
		if (MaxReviveTimes != other.MaxReviveTimes)
		{
			return false;
		}
		if (!pinballFormation_.Equals(other.pinballFormation_))
		{
			return false;
		}
		if (!starInfo_.Equals(other.starInfo_))
		{
			return false;
		}
		if (!monsterAttrRate_.Equals(other.monsterAttrRate_))
		{
			return false;
		}
		if (!allyKscBuffIds_.Equals(other.allyKscBuffIds_))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (ReviveTimesCost != 0)
		{
			num ^= ReviveTimesCost.GetHashCode();
		}
		if (MaxReviveTimes != 0)
		{
			num ^= MaxReviveTimes.GetHashCode();
		}
		num ^= ((object)pinballFormation_).GetHashCode();
		num ^= ((object)starInfo_).GetHashCode();
		num ^= ((object)monsterAttrRate_).GetHashCode();
		num ^= ((object)allyKscBuffIds_).GetHashCode();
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
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelId);
		}
		if (ReviveTimesCost != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ReviveTimesCost);
		}
		if (MaxReviveTimes != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MaxReviveTimes);
		}
		pinballFormation_.WriteTo(ref output, _repeated_pinballFormation_codec);
		starInfo_.WriteTo(ref output, _repeated_starInfo_codec);
		monsterAttrRate_.WriteTo(ref output, _repeated_monsterAttrRate_codec);
		allyKscBuffIds_.WriteTo(ref output, _repeated_allyKscBuffIds_codec);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (ReviveTimesCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReviveTimesCost);
		}
		if (MaxReviveTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxReviveTimes);
		}
		num += pinballFormation_.CalculateSize(_repeated_pinballFormation_codec);
		num += starInfo_.CalculateSize(_repeated_starInfo_codec);
		num += monsterAttrRate_.CalculateSize(_repeated_monsterAttrRate_codec);
		num += allyKscBuffIds_.CalculateSize(_repeated_allyKscBuffIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballInProgressPb other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.ReviveTimesCost != 0)
			{
				ReviveTimesCost = other.ReviveTimesCost;
			}
			if (other.MaxReviveTimes != 0)
			{
				MaxReviveTimes = other.MaxReviveTimes;
			}
			pinballFormation_.Add((IEnumerable<PinballFormationRolePb>)other.pinballFormation_);
			starInfo_.Add((IEnumerable<int>)other.starInfo_);
			monsterAttrRate_.Add((IEnumerable<int>)other.monsterAttrRate_);
			allyKscBuffIds_.Add((IEnumerable<int>)other.allyKscBuffIds_);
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
			case 8u:
				LevelId = input.ReadInt32();
				break;
			case 16u:
				ReviveTimesCost = input.ReadInt32();
				break;
			case 24u:
				MaxReviveTimes = input.ReadInt32();
				break;
			case 34u:
				pinballFormation_.AddEntriesFrom(ref input, _repeated_pinballFormation_codec);
				break;
			case 40u:
			case 42u:
				starInfo_.AddEntriesFrom(ref input, _repeated_starInfo_codec);
				break;
			case 48u:
			case 50u:
				monsterAttrRate_.AddEntriesFrom(ref input, _repeated_monsterAttrRate_codec);
				break;
			case 56u:
			case 58u:
				allyKscBuffIds_.AddEntriesFrom(ref input, _repeated_allyKscBuffIds_codec);
				break;
			}
		}
	}
}
