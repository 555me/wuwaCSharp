using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseShopPanelInfo : IMessage<TrapDefenseShopPanelInfo>, IMessage, IEquatable<TrapDefenseShopPanelInfo>, IDeepCloneable<TrapDefenseShopPanelInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RemainRefreshTimesFieldNumber = 1;

	private int remainRefreshTimes_;

	public const int TotalRefreshTimesFieldNumber = 2;

	private int totalRefreshTimes_;

	public const int RefreshCostFieldNumber = 3;

	private int refreshCost_;

	public const int ShopProductPbInfosFieldNumber = 4;

	private static readonly FieldCodec<TrapDefenseShopProductPbInfo> _repeated_shopProductPbInfos_codec = FieldCodec.ForMessage<TrapDefenseShopProductPbInfo>(34u, TrapDefenseShopProductPbInfo.Parser);

	private readonly RepeatedField<TrapDefenseShopProductPbInfo> shopProductPbInfos_ = new RepeatedField<TrapDefenseShopProductPbInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RemainRefreshTimes
	{
		get
		{
			return remainRefreshTimes_;
		}
		set
		{
			remainRefreshTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalRefreshTimes
	{
		get
		{
			return totalRefreshTimes_;
		}
		set
		{
			totalRefreshTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshCost
	{
		get
		{
			return refreshCost_;
		}
		set
		{
			refreshCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseShopProductPbInfo> ShopProductPbInfos => shopProductPbInfos_;

	public static TrapDefenseShopPanelInfo Create()
	{
		return new TrapDefenseShopPanelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopPanelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopPanelInfo(TrapDefenseShopPanelInfo other)
		: this()
	{
		remainRefreshTimes_ = other.remainRefreshTimes_;
		totalRefreshTimes_ = other.totalRefreshTimes_;
		refreshCost_ = other.refreshCost_;
		shopProductPbInfos_ = other.shopProductPbInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopPanelInfo Clone()
	{
		return new TrapDefenseShopPanelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseShopPanelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseShopPanelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RemainRefreshTimes != other.RemainRefreshTimes)
		{
			return false;
		}
		if (TotalRefreshTimes != other.TotalRefreshTimes)
		{
			return false;
		}
		if (RefreshCost != other.RefreshCost)
		{
			return false;
		}
		if (!shopProductPbInfos_.Equals(other.shopProductPbInfos_))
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
		if (RemainRefreshTimes != 0)
		{
			num ^= RemainRefreshTimes.GetHashCode();
		}
		if (TotalRefreshTimes != 0)
		{
			num ^= TotalRefreshTimes.GetHashCode();
		}
		if (RefreshCost != 0)
		{
			num ^= RefreshCost.GetHashCode();
		}
		num ^= ((object)shopProductPbInfos_).GetHashCode();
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
		if (RemainRefreshTimes != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RemainRefreshTimes);
		}
		if (TotalRefreshTimes != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TotalRefreshTimes);
		}
		if (RefreshCost != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RefreshCost);
		}
		shopProductPbInfos_.WriteTo(ref output, _repeated_shopProductPbInfos_codec);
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
		if (RemainRefreshTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemainRefreshTimes);
		}
		if (TotalRefreshTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalRefreshTimes);
		}
		if (RefreshCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshCost);
		}
		num += shopProductPbInfos_.CalculateSize(_repeated_shopProductPbInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseShopPanelInfo other)
	{
		if (other != null)
		{
			if (other.RemainRefreshTimes != 0)
			{
				RemainRefreshTimes = other.RemainRefreshTimes;
			}
			if (other.TotalRefreshTimes != 0)
			{
				TotalRefreshTimes = other.TotalRefreshTimes;
			}
			if (other.RefreshCost != 0)
			{
				RefreshCost = other.RefreshCost;
			}
			shopProductPbInfos_.Add((IEnumerable<TrapDefenseShopProductPbInfo>)other.shopProductPbInfos_);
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
				RemainRefreshTimes = input.ReadInt32();
				break;
			case 16u:
				TotalRefreshTimes = input.ReadInt32();
				break;
			case 24u:
				RefreshCost = input.ReadInt32();
				break;
			case 34u:
				shopProductPbInfos_.AddEntriesFrom(ref input, _repeated_shopProductPbInfos_codec);
				break;
			}
		}
	}
}
