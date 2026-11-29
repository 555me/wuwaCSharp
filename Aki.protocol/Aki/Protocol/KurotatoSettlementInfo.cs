using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KurotatoSettlementInfo : IMessage<KurotatoSettlementInfo>, IMessage, IEquatable<KurotatoSettlementInfo>, IDeepCloneable<KurotatoSettlementInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsPassFieldNumber = 2;

	private bool isPass_;

	public const int CompletionTimeFieldNumber = 3;

	private int completionTime_;

	public const int ItemPanelPbDataFieldNumber = 4;

	private KurotatoItemPanelPbData itemPanelPbData_;

	public const int WeaponPanelPbDataFieldNumber = 5;

	private KurotatoWeaponPanelPbData weaponPanelPbData_;

	public const int PassWaveCountFieldNumber = 7;

	private int passWaveCount_;

	public const int CumulativeKillsFieldNumber = 8;

	private int cumulativeKills_;

	public const int PropertyMapFieldNumber = 9;

	private static readonly Codec<int, int> _map_propertyMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 74u);

	private readonly MapField<int, int> propertyMap_ = new MapField<int, int>();

	public const int UnlockWeaponsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_unlockWeapons_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> unlockWeapons_ = new RepeatedField<int>();

	public const int UnlockItemsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_unlockItems_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> unlockItems_ = new RepeatedField<int>();

	public const int UnlockRolesFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_unlockRoles_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> unlockRoles_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPass
	{
		get
		{
			return isPass_;
		}
		set
		{
			isPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CompletionTime
	{
		get
		{
			return completionTime_;
		}
		set
		{
			completionTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoItemPanelPbData ItemPanelPbData
	{
		get
		{
			return itemPanelPbData_;
		}
		set
		{
			itemPanelPbData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoWeaponPanelPbData WeaponPanelPbData
	{
		get
		{
			return weaponPanelPbData_;
		}
		set
		{
			weaponPanelPbData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PassWaveCount
	{
		get
		{
			return passWaveCount_;
		}
		set
		{
			passWaveCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CumulativeKills
	{
		get
		{
			return cumulativeKills_;
		}
		set
		{
			cumulativeKills_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> PropertyMap => propertyMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockWeapons => unlockWeapons_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockItems => unlockItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockRoles => unlockRoles_;

	public static KurotatoSettlementInfo Create()
	{
		return new KurotatoSettlementInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoSettlementInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoSettlementInfo(KurotatoSettlementInfo other)
		: this()
	{
		isPass_ = other.isPass_;
		completionTime_ = other.completionTime_;
		itemPanelPbData_ = ((other.itemPanelPbData_ != null) ? other.itemPanelPbData_.Clone() : null);
		weaponPanelPbData_ = ((other.weaponPanelPbData_ != null) ? other.weaponPanelPbData_.Clone() : null);
		passWaveCount_ = other.passWaveCount_;
		cumulativeKills_ = other.cumulativeKills_;
		propertyMap_ = other.propertyMap_.Clone();
		unlockWeapons_ = other.unlockWeapons_.Clone();
		unlockItems_ = other.unlockItems_.Clone();
		unlockRoles_ = other.unlockRoles_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoSettlementInfo Clone()
	{
		return new KurotatoSettlementInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoSettlementInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoSettlementInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsPass != other.IsPass)
		{
			return false;
		}
		if (CompletionTime != other.CompletionTime)
		{
			return false;
		}
		if (!object.Equals(ItemPanelPbData, other.ItemPanelPbData))
		{
			return false;
		}
		if (!object.Equals(WeaponPanelPbData, other.WeaponPanelPbData))
		{
			return false;
		}
		if (PassWaveCount != other.PassWaveCount)
		{
			return false;
		}
		if (CumulativeKills != other.CumulativeKills)
		{
			return false;
		}
		if (!PropertyMap.Equals(other.PropertyMap))
		{
			return false;
		}
		if (!unlockWeapons_.Equals(other.unlockWeapons_))
		{
			return false;
		}
		if (!unlockItems_.Equals(other.unlockItems_))
		{
			return false;
		}
		if (!unlockRoles_.Equals(other.unlockRoles_))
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
		if (IsPass)
		{
			num ^= IsPass.GetHashCode();
		}
		if (CompletionTime != 0)
		{
			num ^= CompletionTime.GetHashCode();
		}
		if (itemPanelPbData_ != null)
		{
			num ^= ItemPanelPbData.GetHashCode();
		}
		if (weaponPanelPbData_ != null)
		{
			num ^= WeaponPanelPbData.GetHashCode();
		}
		if (PassWaveCount != 0)
		{
			num ^= PassWaveCount.GetHashCode();
		}
		if (CumulativeKills != 0)
		{
			num ^= CumulativeKills.GetHashCode();
		}
		num ^= ((object)PropertyMap).GetHashCode();
		num ^= ((object)unlockWeapons_).GetHashCode();
		num ^= ((object)unlockItems_).GetHashCode();
		num ^= ((object)unlockRoles_).GetHashCode();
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
		if (IsPass)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsPass);
		}
		if (CompletionTime != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CompletionTime);
		}
		if (itemPanelPbData_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)ItemPanelPbData);
		}
		if (weaponPanelPbData_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)WeaponPanelPbData);
		}
		if (PassWaveCount != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(PassWaveCount);
		}
		if (CumulativeKills != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(CumulativeKills);
		}
		propertyMap_.WriteTo(ref output, _map_propertyMap_codec);
		unlockWeapons_.WriteTo(ref output, _repeated_unlockWeapons_codec);
		unlockItems_.WriteTo(ref output, _repeated_unlockItems_codec);
		unlockRoles_.WriteTo(ref output, _repeated_unlockRoles_codec);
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
		if (IsPass)
		{
			num += 2;
		}
		if (CompletionTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompletionTime);
		}
		if (itemPanelPbData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ItemPanelPbData);
		}
		if (weaponPanelPbData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)WeaponPanelPbData);
		}
		if (PassWaveCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassWaveCount);
		}
		if (CumulativeKills != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CumulativeKills);
		}
		num += propertyMap_.CalculateSize(_map_propertyMap_codec);
		num += unlockWeapons_.CalculateSize(_repeated_unlockWeapons_codec);
		num += unlockItems_.CalculateSize(_repeated_unlockItems_codec);
		num += unlockRoles_.CalculateSize(_repeated_unlockRoles_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoSettlementInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IsPass)
		{
			IsPass = other.IsPass;
		}
		if (other.CompletionTime != 0)
		{
			CompletionTime = other.CompletionTime;
		}
		if (other.itemPanelPbData_ != null)
		{
			if (itemPanelPbData_ == null)
			{
				ItemPanelPbData = new KurotatoItemPanelPbData();
			}
			ItemPanelPbData.MergeFrom(other.ItemPanelPbData);
		}
		if (other.weaponPanelPbData_ != null)
		{
			if (weaponPanelPbData_ == null)
			{
				WeaponPanelPbData = new KurotatoWeaponPanelPbData();
			}
			WeaponPanelPbData.MergeFrom(other.WeaponPanelPbData);
		}
		if (other.PassWaveCount != 0)
		{
			PassWaveCount = other.PassWaveCount;
		}
		if (other.CumulativeKills != 0)
		{
			CumulativeKills = other.CumulativeKills;
		}
		propertyMap_.MergeFrom((IDictionary<int, int>)other.propertyMap_);
		unlockWeapons_.Add((IEnumerable<int>)other.unlockWeapons_);
		unlockItems_.Add((IEnumerable<int>)other.unlockItems_);
		unlockRoles_.Add((IEnumerable<int>)other.unlockRoles_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 16u:
				IsPass = input.ReadBool();
				break;
			case 24u:
				CompletionTime = input.ReadInt32();
				break;
			case 34u:
				if (itemPanelPbData_ == null)
				{
					ItemPanelPbData = new KurotatoItemPanelPbData();
				}
				input.ReadMessage((IMessage)(object)ItemPanelPbData);
				break;
			case 42u:
				if (weaponPanelPbData_ == null)
				{
					WeaponPanelPbData = new KurotatoWeaponPanelPbData();
				}
				input.ReadMessage((IMessage)(object)WeaponPanelPbData);
				break;
			case 56u:
				PassWaveCount = input.ReadInt32();
				break;
			case 64u:
				CumulativeKills = input.ReadInt32();
				break;
			case 74u:
				propertyMap_.AddEntriesFrom(ref input, _map_propertyMap_codec);
				break;
			case 80u:
			case 82u:
				unlockWeapons_.AddEntriesFrom(ref input, _repeated_unlockWeapons_codec);
				break;
			case 88u:
			case 90u:
				unlockItems_.AddEntriesFrom(ref input, _repeated_unlockItems_codec);
				break;
			case 96u:
			case 98u:
				unlockRoles_.AddEntriesFrom(ref input, _repeated_unlockRoles_codec);
				break;
			}
		}
	}
}
