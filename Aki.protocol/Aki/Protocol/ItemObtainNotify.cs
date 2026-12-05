using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ItemObtainNotify)]
public sealed class ItemObtainNotify : IMessage<ItemObtainNotify>, IMessage, IEquatable<ItemObtainNotify>, IDeepCloneable<ItemObtainNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ReasonFieldNumber = 14;

	private int reason_;

	public const int ItemsFieldNumber = 6;

	private static readonly FieldCodec<AddCountItemInfo> _repeated_items_codec = FieldCodec.ForMessage<AddCountItemInfo>(50u, AddCountItemInfo.Parser);

	private readonly RepeatedField<AddCountItemInfo> items_ = new RepeatedField<AddCountItemInfo>();

	public const int RewardItemPackagesFieldNumber = 10;

	private static readonly FieldCodec<RewardItemPackage> _repeated_rewardItemPackages_codec = FieldCodec.ForMessage<RewardItemPackage>(82u, RewardItemPackage.Parser);

	private readonly RepeatedField<RewardItemPackage> rewardItemPackages_ = new RepeatedField<RewardItemPackage>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RepeatedField<AddCountItemInfo> Items => items_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RewardItemPackage> RewardItemPackages => rewardItemPackages_;

	public static ItemObtainNotify Create()
	{
		return new ItemObtainNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemObtainNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemObtainNotify(ItemObtainNotify other)
		: this()
	{
		reason_ = other.reason_;
		items_ = other.items_.Clone();
		rewardItemPackages_ = other.rewardItemPackages_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemObtainNotify Clone()
	{
		return new ItemObtainNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ItemObtainNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ItemObtainNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Reason != other.Reason)
		{
			return false;
		}
		if (!items_.Equals(other.items_))
		{
			return false;
		}
		if (!rewardItemPackages_.Equals(other.rewardItemPackages_))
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
		if (Reason != 0)
		{
			num ^= Reason.GetHashCode();
		}
		num ^= ((object)items_).GetHashCode();
		num ^= ((object)rewardItemPackages_).GetHashCode();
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
		items_.WriteTo(ref output, _repeated_items_codec);
		rewardItemPackages_.WriteTo(ref output, _repeated_rewardItemPackages_codec);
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
		if (Reason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reason);
		}
		num += items_.CalculateSize(_repeated_items_codec);
		num += rewardItemPackages_.CalculateSize(_repeated_rewardItemPackages_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ItemObtainNotify other)
	{
		if (other != null)
		{
			if (other.Reason != 0)
			{
				Reason = other.Reason;
			}
			items_.Add((IEnumerable<AddCountItemInfo>)other.items_);
			rewardItemPackages_.Add((IEnumerable<RewardItemPackage>)other.rewardItemPackages_);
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
			case 50u:
				items_.AddEntriesFrom(ref input, _repeated_items_codec);
				break;
			case 82u:
				rewardItemPackages_.AddEntriesFrom(ref input, _repeated_rewardItemPackages_codec);
				break;
			case 112u:
				Reason = input.ReadInt32();
				break;
			}
		}
	}
}
