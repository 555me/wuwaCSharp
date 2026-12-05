using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CabinInfo : IMessage<CabinInfo>, IMessage, IEquatable<CabinInfo>, IDeepCloneable<CabinInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FishingItemsFieldNumber = 1;

	private static readonly FieldCodec<FishingItemInfo> _repeated_fishingItems_codec = FieldCodec.ForMessage<FishingItemInfo>(10u, FishingItemInfo.Parser);

	private readonly RepeatedField<FishingItemInfo> fishingItems_ = new RepeatedField<FishingItemInfo>();

	public const int CabinShapeFieldNumber = 2;

	private int cabinShape_;

	public const int QuickSellShapeFieldNumber = 3;

	private int quickSellShape_;

	public const int NetCabinItemsFieldNumber = 4;

	private static readonly FieldCodec<FishingItemInfo> _repeated_netCabinItems_codec = FieldCodec.ForMessage<FishingItemInfo>(34u, FishingItemInfo.Parser);

	private readonly RepeatedField<FishingItemInfo> netCabinItems_ = new RepeatedField<FishingItemInfo>();

	public const int TempCabinItemsFieldNumber = 5;

	private static readonly FieldCodec<FishingItemInfo> _repeated_tempCabinItems_codec = FieldCodec.ForMessage<FishingItemInfo>(42u, FishingItemInfo.Parser);

	private readonly RepeatedField<FishingItemInfo> tempCabinItems_ = new RepeatedField<FishingItemInfo>();

	public const int QuickSellRatioFieldNumber = 6;

	private int quickSellRatio_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingItemInfo> FishingItems => fishingItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CabinShape
	{
		get
		{
			return cabinShape_;
		}
		set
		{
			cabinShape_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QuickSellShape
	{
		get
		{
			return quickSellShape_;
		}
		set
		{
			quickSellShape_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingItemInfo> NetCabinItems => netCabinItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingItemInfo> TempCabinItems => tempCabinItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QuickSellRatio
	{
		get
		{
			return quickSellRatio_;
		}
		set
		{
			quickSellRatio_ = value;
		}
	}

	public static CabinInfo Create()
	{
		return new CabinInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CabinInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CabinInfo(CabinInfo other)
		: this()
	{
		fishingItems_ = other.fishingItems_.Clone();
		cabinShape_ = other.cabinShape_;
		quickSellShape_ = other.quickSellShape_;
		netCabinItems_ = other.netCabinItems_.Clone();
		tempCabinItems_ = other.tempCabinItems_.Clone();
		quickSellRatio_ = other.quickSellRatio_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CabinInfo Clone()
	{
		return new CabinInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CabinInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CabinInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!fishingItems_.Equals(other.fishingItems_))
		{
			return false;
		}
		if (CabinShape != other.CabinShape)
		{
			return false;
		}
		if (QuickSellShape != other.QuickSellShape)
		{
			return false;
		}
		if (!netCabinItems_.Equals(other.netCabinItems_))
		{
			return false;
		}
		if (!tempCabinItems_.Equals(other.tempCabinItems_))
		{
			return false;
		}
		if (QuickSellRatio != other.QuickSellRatio)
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
		num ^= ((object)fishingItems_).GetHashCode();
		if (CabinShape != 0)
		{
			num ^= CabinShape.GetHashCode();
		}
		if (QuickSellShape != 0)
		{
			num ^= QuickSellShape.GetHashCode();
		}
		num ^= ((object)netCabinItems_).GetHashCode();
		num ^= ((object)tempCabinItems_).GetHashCode();
		if (QuickSellRatio != 0)
		{
			num ^= QuickSellRatio.GetHashCode();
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
		fishingItems_.WriteTo(ref output, _repeated_fishingItems_codec);
		if (CabinShape != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CabinShape);
		}
		if (QuickSellShape != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(QuickSellShape);
		}
		netCabinItems_.WriteTo(ref output, _repeated_netCabinItems_codec);
		tempCabinItems_.WriteTo(ref output, _repeated_tempCabinItems_codec);
		if (QuickSellRatio != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(QuickSellRatio);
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
		num += fishingItems_.CalculateSize(_repeated_fishingItems_codec);
		if (CabinShape != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CabinShape);
		}
		if (QuickSellShape != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuickSellShape);
		}
		num += netCabinItems_.CalculateSize(_repeated_netCabinItems_codec);
		num += tempCabinItems_.CalculateSize(_repeated_tempCabinItems_codec);
		if (QuickSellRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuickSellRatio);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CabinInfo other)
	{
		if (other != null)
		{
			fishingItems_.Add((IEnumerable<FishingItemInfo>)other.fishingItems_);
			if (other.CabinShape != 0)
			{
				CabinShape = other.CabinShape;
			}
			if (other.QuickSellShape != 0)
			{
				QuickSellShape = other.QuickSellShape;
			}
			netCabinItems_.Add((IEnumerable<FishingItemInfo>)other.netCabinItems_);
			tempCabinItems_.Add((IEnumerable<FishingItemInfo>)other.tempCabinItems_);
			if (other.QuickSellRatio != 0)
			{
				QuickSellRatio = other.QuickSellRatio;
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
			case 10u:
				fishingItems_.AddEntriesFrom(ref input, _repeated_fishingItems_codec);
				break;
			case 16u:
				CabinShape = input.ReadInt32();
				break;
			case 24u:
				QuickSellShape = input.ReadInt32();
				break;
			case 34u:
				netCabinItems_.AddEntriesFrom(ref input, _repeated_netCabinItems_codec);
				break;
			case 42u:
				tempCabinItems_.AddEntriesFrom(ref input, _repeated_tempCabinItems_codec);
				break;
			case 48u:
				QuickSellRatio = input.ReadInt32();
				break;
			}
		}
	}
}
