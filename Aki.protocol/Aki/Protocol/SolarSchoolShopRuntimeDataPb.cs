using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolShopRuntimeDataPb : IMessage<SolarSchoolShopRuntimeDataPb>, IMessage, IEquatable<SolarSchoolShopRuntimeDataPb>, IDeepCloneable<SolarSchoolShopRuntimeDataPb>, IBufferMessage
{
	private static readonly MessageParser<SolarSchoolShopRuntimeDataPb> _parser = new MessageParser<SolarSchoolShopRuntimeDataPb>((Func<SolarSchoolShopRuntimeDataPb>)(() => new SolarSchoolShopRuntimeDataPb()));

	private UnknownFieldSet _unknownFields;

	public const int ShopIdFieldNumber = 1;

	private int shopId_;

	public const int RandomSeedFieldNumber = 2;

	private int randomSeed_;

	public const int RefreshCycleIndexFieldNumber = 3;

	private int refreshCycleIndex_;

	public const int GoodsBuyDataFieldNumber = 4;

	private static readonly FieldCodec<SolarSchoolShopGoodsBuyDataPb> _repeated_goodsBuyData_codec = FieldCodec.ForMessage<SolarSchoolShopGoodsBuyDataPb>(34u, SolarSchoolShopGoodsBuyDataPb.Parser);

	private readonly RepeatedField<SolarSchoolShopGoodsBuyDataPb> goodsBuyData_ = new RepeatedField<SolarSchoolShopGoodsBuyDataPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SolarSchoolShopRuntimeDataPb> Parser => _parser;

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
	public int RandomSeed
	{
		get
		{
			return randomSeed_;
		}
		set
		{
			randomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshCycleIndex
	{
		get
		{
			return refreshCycleIndex_;
		}
		set
		{
			refreshCycleIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolShopGoodsBuyDataPb> GoodsBuyData => goodsBuyData_;

	public static SolarSchoolShopRuntimeDataPb Create()
	{
		return new SolarSchoolShopRuntimeDataPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolShopRuntimeDataPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolShopRuntimeDataPb(SolarSchoolShopRuntimeDataPb other)
		: this()
	{
		shopId_ = other.shopId_;
		randomSeed_ = other.randomSeed_;
		refreshCycleIndex_ = other.refreshCycleIndex_;
		goodsBuyData_ = other.goodsBuyData_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolShopRuntimeDataPb Clone()
	{
		return new SolarSchoolShopRuntimeDataPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolShopRuntimeDataPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolShopRuntimeDataPb other)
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
		if (RandomSeed != other.RandomSeed)
		{
			return false;
		}
		if (RefreshCycleIndex != other.RefreshCycleIndex)
		{
			return false;
		}
		if (!goodsBuyData_.Equals(other.goodsBuyData_))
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
		if (RandomSeed != 0)
		{
			num ^= RandomSeed.GetHashCode();
		}
		if (RefreshCycleIndex != 0)
		{
			num ^= RefreshCycleIndex.GetHashCode();
		}
		num ^= ((object)goodsBuyData_).GetHashCode();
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
		if (RandomSeed != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RandomSeed);
		}
		if (RefreshCycleIndex != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RefreshCycleIndex);
		}
		goodsBuyData_.WriteTo(ref output, _repeated_goodsBuyData_codec);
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
		if (RandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomSeed);
		}
		if (RefreshCycleIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshCycleIndex);
		}
		num += goodsBuyData_.CalculateSize(_repeated_goodsBuyData_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolShopRuntimeDataPb other)
	{
		if (other != null)
		{
			if (other.ShopId != 0)
			{
				ShopId = other.ShopId;
			}
			if (other.RandomSeed != 0)
			{
				RandomSeed = other.RandomSeed;
			}
			if (other.RefreshCycleIndex != 0)
			{
				RefreshCycleIndex = other.RefreshCycleIndex;
			}
			goodsBuyData_.Add((IEnumerable<SolarSchoolShopGoodsBuyDataPb>)other.goodsBuyData_);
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
				RandomSeed = input.ReadInt32();
				break;
			case 24u:
				RefreshCycleIndex = input.ReadInt32();
				break;
			case 34u:
				goodsBuyData_.AddEntriesFrom(ref input, _repeated_goodsBuyData_codec);
				break;
			}
		}
	}
}
