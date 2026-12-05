using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueShopSnapshot : IMessage<RoverRogueShopSnapshot>, IMessage, IEquatable<RoverRogueShopSnapshot>, IDeepCloneable<RoverRogueShopSnapshot>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ShopConfigIdFieldNumber = 1;

	private int shopConfigId_;

	public const int GoodsFieldNumber = 2;

	private static readonly FieldCodec<RoverRogueShopGood> _repeated_goods_codec = FieldCodec.ForMessage<RoverRogueShopGood>(18u, RoverRogueShopGood.Parser);

	private readonly RepeatedField<RoverRogueShopGood> goods_ = new RepeatedField<RoverRogueShopGood>();

	public const int BoughtIncIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_boughtIncIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> boughtIncIds_ = new RepeatedField<int>();

	public const int RefreshCountFieldNumber = 4;

	private int refreshCount_;

	public const int NextRefreshCostFieldNumber = 5;

	private int nextRefreshCost_;

	public const int MaxRefreshCountFieldNumber = 6;

	private int maxRefreshCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShopConfigId
	{
		get
		{
			return shopConfigId_;
		}
		set
		{
			shopConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueShopGood> Goods => goods_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BoughtIncIds => boughtIncIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshCount
	{
		get
		{
			return refreshCount_;
		}
		set
		{
			refreshCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NextRefreshCost
	{
		get
		{
			return nextRefreshCost_;
		}
		set
		{
			nextRefreshCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxRefreshCount
	{
		get
		{
			return maxRefreshCount_;
		}
		set
		{
			maxRefreshCount_ = value;
		}
	}

	public static RoverRogueShopSnapshot Create()
	{
		return new RoverRogueShopSnapshot();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueShopSnapshot()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueShopSnapshot(RoverRogueShopSnapshot other)
		: this()
	{
		shopConfigId_ = other.shopConfigId_;
		goods_ = other.goods_.Clone();
		boughtIncIds_ = other.boughtIncIds_.Clone();
		refreshCount_ = other.refreshCount_;
		nextRefreshCost_ = other.nextRefreshCost_;
		maxRefreshCount_ = other.maxRefreshCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueShopSnapshot Clone()
	{
		return new RoverRogueShopSnapshot(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueShopSnapshot);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueShopSnapshot other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ShopConfigId != other.ShopConfigId)
		{
			return false;
		}
		if (!goods_.Equals(other.goods_))
		{
			return false;
		}
		if (!boughtIncIds_.Equals(other.boughtIncIds_))
		{
			return false;
		}
		if (RefreshCount != other.RefreshCount)
		{
			return false;
		}
		if (NextRefreshCost != other.NextRefreshCost)
		{
			return false;
		}
		if (MaxRefreshCount != other.MaxRefreshCount)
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
		if (ShopConfigId != 0)
		{
			num ^= ShopConfigId.GetHashCode();
		}
		num ^= ((object)goods_).GetHashCode();
		num ^= ((object)boughtIncIds_).GetHashCode();
		if (RefreshCount != 0)
		{
			num ^= RefreshCount.GetHashCode();
		}
		if (NextRefreshCost != 0)
		{
			num ^= NextRefreshCost.GetHashCode();
		}
		if (MaxRefreshCount != 0)
		{
			num ^= MaxRefreshCount.GetHashCode();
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
		if (ShopConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ShopConfigId);
		}
		goods_.WriteTo(ref output, _repeated_goods_codec);
		boughtIncIds_.WriteTo(ref output, _repeated_boughtIncIds_codec);
		if (RefreshCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RefreshCount);
		}
		if (NextRefreshCost != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(NextRefreshCost);
		}
		if (MaxRefreshCount != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(MaxRefreshCount);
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
		if (ShopConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShopConfigId);
		}
		num += goods_.CalculateSize(_repeated_goods_codec);
		num += boughtIncIds_.CalculateSize(_repeated_boughtIncIds_codec);
		if (RefreshCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshCount);
		}
		if (NextRefreshCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextRefreshCost);
		}
		if (MaxRefreshCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxRefreshCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueShopSnapshot other)
	{
		if (other != null)
		{
			if (other.ShopConfigId != 0)
			{
				ShopConfigId = other.ShopConfigId;
			}
			goods_.Add((IEnumerable<RoverRogueShopGood>)other.goods_);
			boughtIncIds_.Add((IEnumerable<int>)other.boughtIncIds_);
			if (other.RefreshCount != 0)
			{
				RefreshCount = other.RefreshCount;
			}
			if (other.NextRefreshCost != 0)
			{
				NextRefreshCost = other.NextRefreshCost;
			}
			if (other.MaxRefreshCount != 0)
			{
				MaxRefreshCount = other.MaxRefreshCount;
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
				ShopConfigId = input.ReadInt32();
				break;
			case 18u:
				goods_.AddEntriesFrom(ref input, _repeated_goods_codec);
				break;
			case 24u:
			case 26u:
				boughtIncIds_.AddEntriesFrom(ref input, _repeated_boughtIncIds_codec);
				break;
			case 32u:
				RefreshCount = input.ReadInt32();
				break;
			case 40u:
				NextRefreshCost = input.ReadInt32();
				break;
			case 48u:
				MaxRefreshCount = input.ReadInt32();
				break;
			}
		}
	}
}
