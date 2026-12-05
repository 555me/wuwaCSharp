using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoverRogueResourcesUpdateNotify)]
public sealed class RoverRogueResourcesUpdateNotify : IMessage<RoverRogueResourcesUpdateNotify>, IMessage, IEquatable<RoverRogueResourcesUpdateNotify>, IDeepCloneable<RoverRogueResourcesUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HpMaxFieldNumber = 7;

	private int hpMax_;

	public const int CoinFieldNumber = 4;

	private int coin_;

	public const int TalentPointFieldNumber = 15;

	private int talentPoint_;

	public const int GoldEfficiencyFieldNumber = 9;

	private int goldEfficiency_;

	public const int ItemFieldNumber = 13;

	private static readonly FieldCodec<RoverRogueResourcesItem> _repeated_item_codec = FieldCodec.ForMessage<RoverRogueResourcesItem>(106u, RoverRogueResourcesItem.Parser);

	private readonly RepeatedField<RoverRogueResourcesItem> item_ = new RepeatedField<RoverRogueResourcesItem>();

	public const int EffectIdFieldNumber = 5;

	private int effectId_;

	public const int AttChangeFieldNumber = 8;

	private static readonly FieldCodec<RoverRogueAttChange> _repeated_attChange_codec = FieldCodec.ForMessage<RoverRogueAttChange>(66u, RoverRogueAttChange.Parser);

	private readonly RepeatedField<RoverRogueAttChange> attChange_ = new RepeatedField<RoverRogueAttChange>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HpMax
	{
		get
		{
			return hpMax_;
		}
		set
		{
			hpMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Coin
	{
		get
		{
			return coin_;
		}
		set
		{
			coin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TalentPoint
	{
		get
		{
			return talentPoint_;
		}
		set
		{
			talentPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GoldEfficiency
	{
		get
		{
			return goldEfficiency_;
		}
		set
		{
			goldEfficiency_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueResourcesItem> Item => item_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EffectId
	{
		get
		{
			return effectId_;
		}
		set
		{
			effectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueAttChange> AttChange => attChange_;

	public static RoverRogueResourcesUpdateNotify Create()
	{
		return new RoverRogueResourcesUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueResourcesUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueResourcesUpdateNotify(RoverRogueResourcesUpdateNotify other)
		: this()
	{
		hpMax_ = other.hpMax_;
		coin_ = other.coin_;
		talentPoint_ = other.talentPoint_;
		goldEfficiency_ = other.goldEfficiency_;
		item_ = other.item_.Clone();
		effectId_ = other.effectId_;
		attChange_ = other.attChange_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueResourcesUpdateNotify Clone()
	{
		return new RoverRogueResourcesUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueResourcesUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueResourcesUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HpMax != other.HpMax)
		{
			return false;
		}
		if (Coin != other.Coin)
		{
			return false;
		}
		if (TalentPoint != other.TalentPoint)
		{
			return false;
		}
		if (GoldEfficiency != other.GoldEfficiency)
		{
			return false;
		}
		if (!item_.Equals(other.item_))
		{
			return false;
		}
		if (EffectId != other.EffectId)
		{
			return false;
		}
		if (!attChange_.Equals(other.attChange_))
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
		if (HpMax != 0)
		{
			num ^= HpMax.GetHashCode();
		}
		if (Coin != 0)
		{
			num ^= Coin.GetHashCode();
		}
		if (TalentPoint != 0)
		{
			num ^= TalentPoint.GetHashCode();
		}
		if (GoldEfficiency != 0)
		{
			num ^= GoldEfficiency.GetHashCode();
		}
		num ^= ((object)item_).GetHashCode();
		if (EffectId != 0)
		{
			num ^= EffectId.GetHashCode();
		}
		num ^= ((object)attChange_).GetHashCode();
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
		if (Coin != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Coin);
		}
		if (EffectId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(EffectId);
		}
		if (HpMax != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(HpMax);
		}
		attChange_.WriteTo(ref output, _repeated_attChange_codec);
		if (GoldEfficiency != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(GoldEfficiency);
		}
		item_.WriteTo(ref output, _repeated_item_codec);
		if (TalentPoint != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(TalentPoint);
		}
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
		if (HpMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpMax);
		}
		if (Coin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Coin);
		}
		if (TalentPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalentPoint);
		}
		if (GoldEfficiency != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GoldEfficiency);
		}
		num += item_.CalculateSize(_repeated_item_codec);
		if (EffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectId);
		}
		num += attChange_.CalculateSize(_repeated_attChange_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueResourcesUpdateNotify other)
	{
		if (other != null)
		{
			if (other.HpMax != 0)
			{
				HpMax = other.HpMax;
			}
			if (other.Coin != 0)
			{
				Coin = other.Coin;
			}
			if (other.TalentPoint != 0)
			{
				TalentPoint = other.TalentPoint;
			}
			if (other.GoldEfficiency != 0)
			{
				GoldEfficiency = other.GoldEfficiency;
			}
			item_.Add((IEnumerable<RoverRogueResourcesItem>)other.item_);
			if (other.EffectId != 0)
			{
				EffectId = other.EffectId;
			}
			attChange_.Add((IEnumerable<RoverRogueAttChange>)other.attChange_);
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
			case 32u:
				Coin = input.ReadInt32();
				break;
			case 40u:
				EffectId = input.ReadInt32();
				break;
			case 56u:
				HpMax = input.ReadInt32();
				break;
			case 66u:
				attChange_.AddEntriesFrom(ref input, _repeated_attChange_codec);
				break;
			case 72u:
				GoldEfficiency = input.ReadInt32();
				break;
			case 106u:
				item_.AddEntriesFrom(ref input, _repeated_item_codec);
				break;
			case 120u:
				TalentPoint = input.ReadInt32();
				break;
			}
		}
	}
}
