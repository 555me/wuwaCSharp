using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ShopInfo : IMessage<ShopInfo>, IMessage, IEquatable<ShopInfo>, IDeepCloneable<ShopInfo>, IBufferMessage
{
	private static readonly MessageParser<ShopInfo> _parser = new MessageParser<ShopInfo>((Func<ShopInfo>)(() => new ShopInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ShopIdFieldNumber = 1;

	private int shopId_;

	public const int UpdateTimeFieldNumber = 2;

	private uint updateTime_;

	public const int ItemInfoListFieldNumber = 3;

	private static readonly FieldCodec<ShopItemInfoNew> _repeated_itemInfoList_codec = FieldCodec.ForMessage<ShopItemInfoNew>(26u, ShopItemInfoNew.Parser);

	private readonly RepeatedField<ShopItemInfoNew> itemInfoList_ = new RepeatedField<ShopItemInfoNew>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ShopInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShopId
	{
		get
		{
			return shopId_;
		}
		set
		{
			shopId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint UpdateTime
	{
		get
		{
			return updateTime_;
		}
		set
		{
			updateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ShopItemInfoNew> ItemInfoList => itemInfoList_;

	public static ShopInfo Create()
	{
		return new ShopInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopInfo(ShopInfo other)
		: this()
	{
		shopId_ = other.shopId_;
		updateTime_ = other.updateTime_;
		itemInfoList_ = other.itemInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopInfo Clone()
	{
		return new ShopInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShopInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShopInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ShopId != other.ShopId)
		{
			return false;
		}
		if (UpdateTime != other.UpdateTime)
		{
			return false;
		}
		if (!itemInfoList_.Equals(other.itemInfoList_))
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
		if (ShopId != 0)
		{
			num ^= ShopId.GetHashCode();
		}
		if (UpdateTime != 0)
		{
			num ^= UpdateTime.GetHashCode();
		}
		num ^= ((object)itemInfoList_).GetHashCode();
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
		if (ShopId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ShopId);
		}
		if (UpdateTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteUInt32(UpdateTime);
		}
		itemInfoList_.WriteTo(ref output, _repeated_itemInfoList_codec);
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
		if (ShopId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShopId);
		}
		if (UpdateTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UpdateTime);
		}
		num += itemInfoList_.CalculateSize(_repeated_itemInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShopInfo other)
	{
		if (other != null)
		{
			if (other.ShopId != 0)
			{
				ShopId = other.ShopId;
			}
			if (other.UpdateTime != 0)
			{
				UpdateTime = other.UpdateTime;
			}
			itemInfoList_.Add((IEnumerable<ShopItemInfoNew>)other.itemInfoList_);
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
				ShopId = input.ReadInt32();
				break;
			case 16u:
				UpdateTime = input.ReadUInt32();
				break;
			case 26u:
				itemInfoList_.AddEntriesFrom(ref input, _repeated_itemInfoList_codec);
				break;
			}
		}
	}
}
