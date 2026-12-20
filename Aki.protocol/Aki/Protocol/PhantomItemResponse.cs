using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomItemResponse)]
public sealed class PhantomItemResponse : IMessage<PhantomItemResponse>, IMessage, IEquatable<PhantomItemResponse>, IDeepCloneable<PhantomItemResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomItemListFieldNumber = 6;

	private static readonly FieldCodec<PhantomItem> _repeated_phantomItemList_codec = FieldCodec.ForMessage<PhantomItem>(50u, PhantomItem.Parser);

	private readonly RepeatedField<PhantomItem> phantomItemList_ = new RepeatedField<PhantomItem>();

	public const int EquipInfoFieldNumber = 3;

	private static readonly FieldCodec<RolePhantomEquipInfo> _repeated_equipInfo_codec = FieldCodec.ForMessage<RolePhantomEquipInfo>(26u, RolePhantomEquipInfo.Parser);

	private readonly RepeatedField<RolePhantomEquipInfo> equipInfo_ = new RepeatedField<RolePhantomEquipInfo>();

	public const int PropInfoFieldNumber = 12;

	private static readonly FieldCodec<RolePhantomPropInfo> _repeated_propInfo_codec = FieldCodec.ForMessage<RolePhantomPropInfo>(98u, RolePhantomPropInfo.Parser);

	private readonly RepeatedField<RolePhantomPropInfo> propInfo_ = new RepeatedField<RolePhantomPropInfo>();

	public const int TotalCostFieldNumber = 1;

	private int totalCost_;

	public const int UnlockSkinsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_unlockSkins_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> unlockSkins_ = new RepeatedField<int>();

	public const int DirectRefineWeekTimesFieldNumber = 15;

	private int directRefineWeekTimes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomItem> PhantomItemList => phantomItemList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RolePhantomEquipInfo> EquipInfo => equipInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RolePhantomPropInfo> PropInfo => propInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalCost
	{
		get
		{
			return totalCost_;
		}
		set
		{
			totalCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockSkins => unlockSkins_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DirectRefineWeekTimes
	{
		get
		{
			return directRefineWeekTimes_;
		}
		set
		{
			directRefineWeekTimes_ = value;
		}
	}

	public static PhantomItemResponse Create()
	{
		return new PhantomItemResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomItemResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomItemResponse(PhantomItemResponse other)
		: this()
	{
		phantomItemList_ = other.phantomItemList_.Clone();
		equipInfo_ = other.equipInfo_.Clone();
		propInfo_ = other.propInfo_.Clone();
		totalCost_ = other.totalCost_;
		unlockSkins_ = other.unlockSkins_.Clone();
		directRefineWeekTimes_ = other.directRefineWeekTimes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomItemResponse Clone()
	{
		return new PhantomItemResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomItemResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomItemResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantomItemList_.Equals(other.phantomItemList_))
		{
			return false;
		}
		if (!equipInfo_.Equals(other.equipInfo_))
		{
			return false;
		}
		if (!propInfo_.Equals(other.propInfo_))
		{
			return false;
		}
		if (TotalCost != other.TotalCost)
		{
			return false;
		}
		if (!unlockSkins_.Equals(other.unlockSkins_))
		{
			return false;
		}
		if (DirectRefineWeekTimes != other.DirectRefineWeekTimes)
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
		num ^= ((object)phantomItemList_).GetHashCode();
		num ^= ((object)equipInfo_).GetHashCode();
		num ^= ((object)propInfo_).GetHashCode();
		if (TotalCost != 0)
		{
			num ^= TotalCost.GetHashCode();
		}
		num ^= ((object)unlockSkins_).GetHashCode();
		if (DirectRefineWeekTimes != 0)
		{
			num ^= DirectRefineWeekTimes.GetHashCode();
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
		if (TotalCost != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TotalCost);
		}
		equipInfo_.WriteTo(ref output, _repeated_equipInfo_codec);
		unlockSkins_.WriteTo(ref output, _repeated_unlockSkins_codec);
		phantomItemList_.WriteTo(ref output, _repeated_phantomItemList_codec);
		propInfo_.WriteTo(ref output, _repeated_propInfo_codec);
		if (DirectRefineWeekTimes != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(DirectRefineWeekTimes);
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
		num += phantomItemList_.CalculateSize(_repeated_phantomItemList_codec);
		num += equipInfo_.CalculateSize(_repeated_equipInfo_codec);
		num += propInfo_.CalculateSize(_repeated_propInfo_codec);
		if (TotalCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCost);
		}
		num += unlockSkins_.CalculateSize(_repeated_unlockSkins_codec);
		if (DirectRefineWeekTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DirectRefineWeekTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomItemResponse other)
	{
		if (other != null)
		{
			phantomItemList_.Add((IEnumerable<PhantomItem>)other.phantomItemList_);
			equipInfo_.Add((IEnumerable<RolePhantomEquipInfo>)other.equipInfo_);
			propInfo_.Add((IEnumerable<RolePhantomPropInfo>)other.propInfo_);
			if (other.TotalCost != 0)
			{
				TotalCost = other.TotalCost;
			}
			unlockSkins_.Add((IEnumerable<int>)other.unlockSkins_);
			if (other.DirectRefineWeekTimes != 0)
			{
				DirectRefineWeekTimes = other.DirectRefineWeekTimes;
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
			case 8u:
				TotalCost = input.ReadInt32();
				break;
			case 26u:
				equipInfo_.AddEntriesFrom(ref input, _repeated_equipInfo_codec);
				break;
			case 40u:
			case 42u:
				unlockSkins_.AddEntriesFrom(ref input, _repeated_unlockSkins_codec);
				break;
			case 50u:
				phantomItemList_.AddEntriesFrom(ref input, _repeated_phantomItemList_codec);
				break;
			case 98u:
				propInfo_.AddEntriesFrom(ref input, _repeated_propInfo_codec);
				break;
			case 120u:
				DirectRefineWeekTimes = input.ReadInt32();
				break;
			}
		}
	}
}
