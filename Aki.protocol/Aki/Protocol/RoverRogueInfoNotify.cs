using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoverRogueInfoNotify)]
public sealed class RoverRogueInfoNotify : IMessage<RoverRogueInfoNotify>, IMessage, IEquatable<RoverRogueInfoNotify>, IDeepCloneable<RoverRogueInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 3;

	private int activityId_;

	public const int InstStateFieldNumber = 189;

	private RoverRogueInstState instState_;

	public const int InstIdFieldNumber = 233;

	private int instId_;

	public const int BlessFieldNumber = 10;

	private static readonly FieldCodec<RoverRogueGainEntry> _repeated_bless_codec = FieldCodec.ForMessage<RoverRogueGainEntry>(82u, RoverRogueGainEntry.Parser);

	private readonly RepeatedField<RoverRogueGainEntry> bless_ = new RepeatedField<RoverRogueGainEntry>();

	public const int RoleEnhanceFieldNumber = 163;

	private static readonly FieldCodec<RoverRogueGainEntry> _repeated_roleEnhance_codec = FieldCodec.ForMessage<RoverRogueGainEntry>(1306u, RoverRogueGainEntry.Parser);

	private readonly RepeatedField<RoverRogueGainEntry> roleEnhance_ = new RepeatedField<RoverRogueGainEntry>();

	public const int LootItemFieldNumber = 229;

	private static readonly FieldCodec<RoverRogueGainEntry> _repeated_lootItem_codec = FieldCodec.ForMessage<RoverRogueGainEntry>(1834u, RoverRogueGainEntry.Parser);

	private readonly RepeatedField<RoverRogueGainEntry> lootItem_ = new RepeatedField<RoverRogueGainEntry>();

	public const int ItemFieldNumber = 183;

	private static readonly FieldCodec<RoverRogueGainEntry> _repeated_item_codec = FieldCodec.ForMessage<RoverRogueGainEntry>(1466u, RoverRogueGainEntry.Parser);

	private readonly RepeatedField<RoverRogueGainEntry> item_ = new RepeatedField<RoverRogueGainEntry>();

	public const int GoldFieldNumber = 136;

	private int gold_;

	public const int TalentPointFieldNumber = 99;

	private int talentPoint_;

	public const int ResurrectionRestFieldNumber = 122;

	private int resurrectionRest_;

	public const int ResurrectionMaxFieldNumber = 160;

	private int resurrectionMax_;

	public const int RoverHpFieldNumber = 140;

	private int roverHp_;

	public const int RoverMaxHpFieldNumber = 56;

	private int roverMaxHp_;

	public const int RoverEnergyFieldNumber = 109;

	private int roverEnergy_;

	public const int LootDictFieldNumber = 51;

	private static readonly FieldCodec<RoverRogueLootEntry> _repeated_lootDict_codec = FieldCodec.ForMessage<RoverRogueLootEntry>(410u, RoverRogueLootEntry.Parser);

	private readonly RepeatedField<RoverRogueLootEntry> lootDict_ = new RepeatedField<RoverRogueLootEntry>();

	public const int ItemDataFieldNumber = 213;

	private static readonly FieldCodec<RoverRogueItemCurrencyData> _repeated_itemData_codec = FieldCodec.ForMessage<RoverRogueItemCurrencyData>(1706u, RoverRogueItemCurrencyData.Parser);

	private readonly RepeatedField<RoverRogueItemCurrencyData> itemData_ = new RepeatedField<RoverRogueItemCurrencyData>();

	public const int RoverRogueRoadTypeFieldNumber = 29;

	private int roverRogueRoadType_;

	public const int RoverRogueCoinIdFieldNumber = 185;

	private int roverRogueCoinId_;

	public const int RoverTypeFieldNumber = 106;

	private int roverType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueInstState InstState
	{
		get
		{
			return instState_;
		}
		set
		{
			instState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGainEntry> Bless => bless_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGainEntry> RoleEnhance => roleEnhance_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGainEntry> LootItem => lootItem_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGainEntry> Item => item_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Gold
	{
		get
		{
			return gold_;
		}
		set
		{
			gold_ = value;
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
	public int ResurrectionRest
	{
		get
		{
			return resurrectionRest_;
		}
		set
		{
			resurrectionRest_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ResurrectionMax
	{
		get
		{
			return resurrectionMax_;
		}
		set
		{
			resurrectionMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoverHp
	{
		get
		{
			return roverHp_;
		}
		set
		{
			roverHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoverMaxHp
	{
		get
		{
			return roverMaxHp_;
		}
		set
		{
			roverMaxHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoverEnergy
	{
		get
		{
			return roverEnergy_;
		}
		set
		{
			roverEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueLootEntry> LootDict => lootDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueItemCurrencyData> ItemData => itemData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoverRogueRoadType
	{
		get
		{
			return roverRogueRoadType_;
		}
		set
		{
			roverRogueRoadType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoverRogueCoinId
	{
		get
		{
			return roverRogueCoinId_;
		}
		set
		{
			roverRogueCoinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoverType
	{
		get
		{
			return roverType_;
		}
		set
		{
			roverType_ = value;
		}
	}

	public static RoverRogueInfoNotify Create()
	{
		return new RoverRogueInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueInfoNotify(RoverRogueInfoNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		instState_ = other.instState_;
		instId_ = other.instId_;
		bless_ = other.bless_.Clone();
		roleEnhance_ = other.roleEnhance_.Clone();
		lootItem_ = other.lootItem_.Clone();
		item_ = other.item_.Clone();
		gold_ = other.gold_;
		talentPoint_ = other.talentPoint_;
		resurrectionRest_ = other.resurrectionRest_;
		resurrectionMax_ = other.resurrectionMax_;
		roverHp_ = other.roverHp_;
		roverMaxHp_ = other.roverMaxHp_;
		roverEnergy_ = other.roverEnergy_;
		lootDict_ = other.lootDict_.Clone();
		itemData_ = other.itemData_.Clone();
		roverRogueRoadType_ = other.roverRogueRoadType_;
		roverRogueCoinId_ = other.roverRogueCoinId_;
		roverType_ = other.roverType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueInfoNotify Clone()
	{
		return new RoverRogueInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (InstState != other.InstState)
		{
			return false;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (!bless_.Equals(other.bless_))
		{
			return false;
		}
		if (!roleEnhance_.Equals(other.roleEnhance_))
		{
			return false;
		}
		if (!lootItem_.Equals(other.lootItem_))
		{
			return false;
		}
		if (!item_.Equals(other.item_))
		{
			return false;
		}
		if (Gold != other.Gold)
		{
			return false;
		}
		if (TalentPoint != other.TalentPoint)
		{
			return false;
		}
		if (ResurrectionRest != other.ResurrectionRest)
		{
			return false;
		}
		if (ResurrectionMax != other.ResurrectionMax)
		{
			return false;
		}
		if (RoverHp != other.RoverHp)
		{
			return false;
		}
		if (RoverMaxHp != other.RoverMaxHp)
		{
			return false;
		}
		if (RoverEnergy != other.RoverEnergy)
		{
			return false;
		}
		if (!lootDict_.Equals(other.lootDict_))
		{
			return false;
		}
		if (!itemData_.Equals(other.itemData_))
		{
			return false;
		}
		if (RoverRogueRoadType != other.RoverRogueRoadType)
		{
			return false;
		}
		if (RoverRogueCoinId != other.RoverRogueCoinId)
		{
			return false;
		}
		if (RoverType != other.RoverType)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (InstState != RoverRogueInstState.RoverRogueInstNotStart)
		{
			num ^= InstState.GetHashCode();
		}
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		num ^= ((object)bless_).GetHashCode();
		num ^= ((object)roleEnhance_).GetHashCode();
		num ^= ((object)lootItem_).GetHashCode();
		num ^= ((object)item_).GetHashCode();
		if (Gold != 0)
		{
			num ^= Gold.GetHashCode();
		}
		if (TalentPoint != 0)
		{
			num ^= TalentPoint.GetHashCode();
		}
		if (ResurrectionRest != 0)
		{
			num ^= ResurrectionRest.GetHashCode();
		}
		if (ResurrectionMax != 0)
		{
			num ^= ResurrectionMax.GetHashCode();
		}
		if (RoverHp != 0)
		{
			num ^= RoverHp.GetHashCode();
		}
		if (RoverMaxHp != 0)
		{
			num ^= RoverMaxHp.GetHashCode();
		}
		if (RoverEnergy != 0)
		{
			num ^= RoverEnergy.GetHashCode();
		}
		num ^= ((object)lootDict_).GetHashCode();
		num ^= ((object)itemData_).GetHashCode();
		if (RoverRogueRoadType != 0)
		{
			num ^= RoverRogueRoadType.GetHashCode();
		}
		if (RoverRogueCoinId != 0)
		{
			num ^= RoverRogueCoinId.GetHashCode();
		}
		if (RoverType != 0)
		{
			num ^= RoverType.GetHashCode();
		}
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ActivityId);
		}
		bless_.WriteTo(ref output, _repeated_bless_codec);
		if (RoverRogueRoadType != 0)
		{
			output.WriteRawTag((byte)232, (byte)1);
			output.WriteInt32(RoverRogueRoadType);
		}
		lootDict_.WriteTo(ref output, _repeated_lootDict_codec);
		if (RoverMaxHp != 0)
		{
			output.WriteRawTag((byte)192, (byte)3);
			output.WriteInt32(RoverMaxHp);
		}
		if (TalentPoint != 0)
		{
			output.WriteRawTag((byte)152, (byte)6);
			output.WriteInt32(TalentPoint);
		}
		if (RoverType != 0)
		{
			output.WriteRawTag((byte)208, (byte)6);
			output.WriteInt32(RoverType);
		}
		if (RoverEnergy != 0)
		{
			output.WriteRawTag((byte)232, (byte)6);
			output.WriteInt32(RoverEnergy);
		}
		if (ResurrectionRest != 0)
		{
			output.WriteRawTag((byte)208, (byte)7);
			output.WriteInt32(ResurrectionRest);
		}
		if (Gold != 0)
		{
			output.WriteRawTag((byte)192, (byte)8);
			output.WriteInt32(Gold);
		}
		if (RoverHp != 0)
		{
			output.WriteRawTag((byte)224, (byte)8);
			output.WriteInt32(RoverHp);
		}
		if (ResurrectionMax != 0)
		{
			output.WriteRawTag((byte)128, (byte)10);
			output.WriteInt32(ResurrectionMax);
		}
		roleEnhance_.WriteTo(ref output, _repeated_roleEnhance_codec);
		item_.WriteTo(ref output, _repeated_item_codec);
		if (RoverRogueCoinId != 0)
		{
			output.WriteRawTag((byte)200, (byte)11);
			output.WriteInt32(RoverRogueCoinId);
		}
		if (InstState != RoverRogueInstState.RoverRogueInstNotStart)
		{
			output.WriteRawTag((byte)232, (byte)11);
			output.WriteEnum((int)InstState);
		}
		itemData_.WriteTo(ref output, _repeated_itemData_codec);
		lootItem_.WriteTo(ref output, _repeated_lootItem_codec);
		if (InstId != 0)
		{
			output.WriteRawTag((byte)200, (byte)14);
			output.WriteInt32(InstId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (InstState != RoverRogueInstState.RoverRogueInstNotStart)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)InstState);
		}
		if (InstId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		num += bless_.CalculateSize(_repeated_bless_codec);
		num += roleEnhance_.CalculateSize(_repeated_roleEnhance_codec);
		num += lootItem_.CalculateSize(_repeated_lootItem_codec);
		num += item_.CalculateSize(_repeated_item_codec);
		if (Gold != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Gold);
		}
		if (TalentPoint != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TalentPoint);
		}
		if (ResurrectionRest != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ResurrectionRest);
		}
		if (ResurrectionMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ResurrectionMax);
		}
		if (RoverHp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoverHp);
		}
		if (RoverMaxHp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoverMaxHp);
		}
		if (RoverEnergy != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoverEnergy);
		}
		num += lootDict_.CalculateSize(_repeated_lootDict_codec);
		num += itemData_.CalculateSize(_repeated_itemData_codec);
		if (RoverRogueRoadType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoverRogueRoadType);
		}
		if (RoverRogueCoinId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoverRogueCoinId);
		}
		if (RoverType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoverType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueInfoNotify other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.InstState != RoverRogueInstState.RoverRogueInstNotStart)
			{
				InstState = other.InstState;
			}
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			bless_.Add((IEnumerable<RoverRogueGainEntry>)other.bless_);
			roleEnhance_.Add((IEnumerable<RoverRogueGainEntry>)other.roleEnhance_);
			lootItem_.Add((IEnumerable<RoverRogueGainEntry>)other.lootItem_);
			item_.Add((IEnumerable<RoverRogueGainEntry>)other.item_);
			if (other.Gold != 0)
			{
				Gold = other.Gold;
			}
			if (other.TalentPoint != 0)
			{
				TalentPoint = other.TalentPoint;
			}
			if (other.ResurrectionRest != 0)
			{
				ResurrectionRest = other.ResurrectionRest;
			}
			if (other.ResurrectionMax != 0)
			{
				ResurrectionMax = other.ResurrectionMax;
			}
			if (other.RoverHp != 0)
			{
				RoverHp = other.RoverHp;
			}
			if (other.RoverMaxHp != 0)
			{
				RoverMaxHp = other.RoverMaxHp;
			}
			if (other.RoverEnergy != 0)
			{
				RoverEnergy = other.RoverEnergy;
			}
			lootDict_.Add((IEnumerable<RoverRogueLootEntry>)other.lootDict_);
			itemData_.Add((IEnumerable<RoverRogueItemCurrencyData>)other.itemData_);
			if (other.RoverRogueRoadType != 0)
			{
				RoverRogueRoadType = other.RoverRogueRoadType;
			}
			if (other.RoverRogueCoinId != 0)
			{
				RoverRogueCoinId = other.RoverRogueCoinId;
			}
			if (other.RoverType != 0)
			{
				RoverType = other.RoverType;
			}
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
			case 24u:
				ActivityId = input.ReadInt32();
				break;
			case 82u:
				bless_.AddEntriesFrom(ref input, _repeated_bless_codec);
				break;
			case 232u:
				RoverRogueRoadType = input.ReadInt32();
				break;
			case 410u:
				lootDict_.AddEntriesFrom(ref input, _repeated_lootDict_codec);
				break;
			case 448u:
				RoverMaxHp = input.ReadInt32();
				break;
			case 792u:
				TalentPoint = input.ReadInt32();
				break;
			case 848u:
				RoverType = input.ReadInt32();
				break;
			case 872u:
				RoverEnergy = input.ReadInt32();
				break;
			case 976u:
				ResurrectionRest = input.ReadInt32();
				break;
			case 1088u:
				Gold = input.ReadInt32();
				break;
			case 1120u:
				RoverHp = input.ReadInt32();
				break;
			case 1280u:
				ResurrectionMax = input.ReadInt32();
				break;
			case 1306u:
				roleEnhance_.AddEntriesFrom(ref input, _repeated_roleEnhance_codec);
				break;
			case 1466u:
				item_.AddEntriesFrom(ref input, _repeated_item_codec);
				break;
			case 1480u:
				RoverRogueCoinId = input.ReadInt32();
				break;
			case 1512u:
				InstState = (RoverRogueInstState)input.ReadEnum();
				break;
			case 1706u:
				itemData_.AddEntriesFrom(ref input, _repeated_itemData_codec);
				break;
			case 1834u:
				lootItem_.AddEntriesFrom(ref input, _repeated_lootItem_codec);
				break;
			case 1864u:
				InstId = input.ReadInt32();
				break;
			}
		}
	}
}
