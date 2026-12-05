using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ItemRewardNotify)]
public sealed class ItemRewardNotify : IMessage<ItemRewardNotify>, IMessage, IEquatable<ItemRewardNotify>, IDeepCloneable<ItemRewardNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DropIdFieldNumber = 2;

	private int dropId_;

	public const int ReasonFieldNumber = 14;

	private int reason_;

	public const int MagnificationFieldNumber = 4;

	private int magnification_;

	public const int FromFieldNumber = 9;

	private DoubleDropFrom from_;

	public const int RewardItemsFieldNumber = 7;

	private static readonly Codec<int, RewardItemInfoList> _map_rewardItems_codec = new Codec<int, RewardItemInfoList>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<RewardItemInfoList>(18u, RewardItemInfoList.Parser), 58u);

	private readonly MapField<int, RewardItemInfoList> rewardItems_ = new MapField<int, RewardItemInfoList>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DropId
	{
		get
		{
			return dropId_;
		}
		set
		{
			dropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Magnification
	{
		get
		{
			return magnification_;
		}
		set
		{
			magnification_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DoubleDropFrom From
	{
		get
		{
			return from_;
		}
		set
		{
			from_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, RewardItemInfoList> RewardItems => rewardItems_;

	public static ItemRewardNotify Create()
	{
		return new ItemRewardNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemRewardNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemRewardNotify(ItemRewardNotify other)
		: this()
	{
		dropId_ = other.dropId_;
		reason_ = other.reason_;
		magnification_ = other.magnification_;
		from_ = other.from_;
		rewardItems_ = other.rewardItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemRewardNotify Clone()
	{
		return new ItemRewardNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ItemRewardNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ItemRewardNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DropId != other.DropId)
		{
			return false;
		}
		if (Reason != other.Reason)
		{
			return false;
		}
		if (Magnification != other.Magnification)
		{
			return false;
		}
		if (From != other.From)
		{
			return false;
		}
		if (!RewardItems.Equals(other.RewardItems))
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
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (Reason != 0)
		{
			num ^= Reason.GetHashCode();
		}
		if (Magnification != 0)
		{
			num ^= Magnification.GetHashCode();
		}
		if (From != DoubleDropFrom.UnDefineDouble)
		{
			num ^= From.GetHashCode();
		}
		num ^= ((object)RewardItems).GetHashCode();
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
		if (DropId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DropId);
		}
		if (Magnification != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Magnification);
		}
		rewardItems_.WriteTo(ref output, _map_rewardItems_codec);
		if (From != DoubleDropFrom.UnDefineDouble)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)From);
		}
		if (Reason != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(Reason);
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
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (Reason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reason);
		}
		if (Magnification != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Magnification);
		}
		if (From != DoubleDropFrom.UnDefineDouble)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)From);
		}
		num += rewardItems_.CalculateSize(_map_rewardItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ItemRewardNotify other)
	{
		if (other != null)
		{
			if (other.DropId != 0)
			{
				DropId = other.DropId;
			}
			if (other.Reason != 0)
			{
				Reason = other.Reason;
			}
			if (other.Magnification != 0)
			{
				Magnification = other.Magnification;
			}
			if (other.From != DoubleDropFrom.UnDefineDouble)
			{
				From = other.From;
			}
			rewardItems_.MergeFrom((IDictionary<int, RewardItemInfoList>)other.rewardItems_);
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
			case 16u:
				DropId = input.ReadInt32();
				break;
			case 32u:
				Magnification = input.ReadInt32();
				break;
			case 58u:
				rewardItems_.AddEntriesFrom(ref input, _map_rewardItems_codec);
				break;
			case 72u:
				From = (DoubleDropFrom)input.ReadEnum();
				break;
			case 112u:
				Reason = input.ReadInt32();
				break;
			}
		}
	}
}
