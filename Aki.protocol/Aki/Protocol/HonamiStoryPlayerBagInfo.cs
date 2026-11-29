using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryPlayerBagInfo : IMessage<HonamiStoryPlayerBagInfo>, IMessage, IEquatable<HonamiStoryPlayerBagInfo>, IDeepCloneable<HonamiStoryPlayerBagInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WarehouseFieldNumber = 1;

	private HonamiStoryBagInfo warehouse_;

	public const int EquipRackFieldNumber = 2;

	private HonamiStoryBagInfo equipRack_;

	public const int HonamiStoryRackInfosFieldNumber = 3;

	private static readonly FieldCodec<HonamiStoryRackInfo> _repeated_honamiStoryRackInfos_codec = FieldCodec.ForMessage<HonamiStoryRackInfo>(26u, HonamiStoryRackInfo.Parser);

	private readonly RepeatedField<HonamiStoryRackInfo> honamiStoryRackInfos_ = new RepeatedField<HonamiStoryRackInfo>();

	public const int UnlockWeaponFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_unlockWeapon_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> unlockWeapon_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagInfo Warehouse
	{
		get
		{
			return warehouse_;
		}
		set
		{
			warehouse_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagInfo EquipRack
	{
		get
		{
			return equipRack_;
		}
		set
		{
			equipRack_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryRackInfo> HonamiStoryRackInfos => honamiStoryRackInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockWeapon => unlockWeapon_;

	public static HonamiStoryPlayerBagInfo Create()
	{
		return new HonamiStoryPlayerBagInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryPlayerBagInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryPlayerBagInfo(HonamiStoryPlayerBagInfo other)
		: this()
	{
		warehouse_ = ((other.warehouse_ != null) ? other.warehouse_.Clone() : null);
		equipRack_ = ((other.equipRack_ != null) ? other.equipRack_.Clone() : null);
		honamiStoryRackInfos_ = other.honamiStoryRackInfos_.Clone();
		unlockWeapon_ = other.unlockWeapon_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryPlayerBagInfo Clone()
	{
		return new HonamiStoryPlayerBagInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryPlayerBagInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryPlayerBagInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Warehouse, other.Warehouse))
		{
			return false;
		}
		if (!object.Equals(EquipRack, other.EquipRack))
		{
			return false;
		}
		if (!honamiStoryRackInfos_.Equals(other.honamiStoryRackInfos_))
		{
			return false;
		}
		if (!unlockWeapon_.Equals(other.unlockWeapon_))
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
		if (warehouse_ != null)
		{
			num ^= Warehouse.GetHashCode();
		}
		if (equipRack_ != null)
		{
			num ^= EquipRack.GetHashCode();
		}
		num ^= ((object)honamiStoryRackInfos_).GetHashCode();
		num ^= ((object)unlockWeapon_).GetHashCode();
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
		if (warehouse_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Warehouse);
		}
		if (equipRack_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)EquipRack);
		}
		honamiStoryRackInfos_.WriteTo(ref output, _repeated_honamiStoryRackInfos_codec);
		unlockWeapon_.WriteTo(ref output, _repeated_unlockWeapon_codec);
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
		if (warehouse_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Warehouse);
		}
		if (equipRack_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EquipRack);
		}
		num += honamiStoryRackInfos_.CalculateSize(_repeated_honamiStoryRackInfos_codec);
		num += unlockWeapon_.CalculateSize(_repeated_unlockWeapon_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryPlayerBagInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.warehouse_ != null)
		{
			if (warehouse_ == null)
			{
				Warehouse = new HonamiStoryBagInfo();
			}
			Warehouse.MergeFrom(other.Warehouse);
		}
		if (other.equipRack_ != null)
		{
			if (equipRack_ == null)
			{
				EquipRack = new HonamiStoryBagInfo();
			}
			EquipRack.MergeFrom(other.EquipRack);
		}
		honamiStoryRackInfos_.Add((IEnumerable<HonamiStoryRackInfo>)other.honamiStoryRackInfos_);
		unlockWeapon_.Add((IEnumerable<int>)other.unlockWeapon_);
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
			case 10u:
				if (warehouse_ == null)
				{
					Warehouse = new HonamiStoryBagInfo();
				}
				input.ReadMessage((IMessage)(object)Warehouse);
				break;
			case 18u:
				if (equipRack_ == null)
				{
					EquipRack = new HonamiStoryBagInfo();
				}
				input.ReadMessage((IMessage)(object)EquipRack);
				break;
			case 26u:
				honamiStoryRackInfos_.AddEntriesFrom(ref input, _repeated_honamiStoryRackInfos_codec);
				break;
			case 32u:
			case 34u:
				unlockWeapon_.AddEntriesFrom(ref input, _repeated_unlockWeapon_codec);
				break;
			}
		}
	}
}
