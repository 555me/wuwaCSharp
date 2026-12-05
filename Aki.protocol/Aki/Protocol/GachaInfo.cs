using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GachaInfo : IMessage<GachaInfo>, IMessage, IEquatable<GachaInfo>, IDeepCloneable<GachaInfo>, IBufferMessage
{
	private static readonly MessageParser<GachaInfo> _parser = new MessageParser<GachaInfo>((Func<GachaInfo>)(() => new GachaInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int TodayTimesFieldNumber = 2;

	private int todayTimes_;

	public const int TotalTimesFieldNumber = 3;

	private int totalTimes_;

	public const int ItemIdFieldNumber = 4;

	private int itemId_;

	public const int GachaConsumesFieldNumber = 5;

	private static readonly FieldCodec<GachaConsume> _repeated_gachaConsumes_codec = FieldCodec.ForMessage<GachaConsume>(42u, GachaConsume.Parser);

	private readonly RepeatedField<GachaConsume> gachaConsumes_ = new RepeatedField<GachaConsume>();

	public const int UsePoolIdFieldNumber = 6;

	private int usePoolId_;

	public const int PoolsFieldNumber = 7;

	private static readonly FieldCodec<GachaPoolInfo> _repeated_pools_codec = FieldCodec.ForMessage<GachaPoolInfo>(58u, GachaPoolInfo.Parser);

	private readonly RepeatedField<GachaPoolInfo> pools_ = new RepeatedField<GachaPoolInfo>();

	public const int BeginTimeFieldNumber = 8;

	private long beginTime_;

	public const int EndTimeFieldNumber = 9;

	private long endTime_;

	public const int DailyLimitTimesFieldNumber = 10;

	private int dailyLimitTimes_;

	public const int TotalLimitTimesFieldNumber = 11;

	private int totalLimitTimes_;

	public const int ResourcesIdFieldNumber = 12;

	private string resourcesId_ = "";

	public const int GachaAccumulateIdFieldNumber = 13;

	private int gachaAccumulateId_;

	public const int GachaDiscountInfosFieldNumber = 14;

	private static readonly FieldCodec<GachaDiscountInfo> _repeated_gachaDiscountInfos_codec = FieldCodec.ForMessage<GachaDiscountInfo>(114u, GachaDiscountInfo.Parser);

	private readonly RepeatedField<GachaDiscountInfo> gachaDiscountInfos_ = new RepeatedField<GachaDiscountInfo>();

	public const int OnlyViewDiscountFieldNumber = 15;

	private bool onlyViewDiscount_;

	public const int IsShowProgressFieldNumber = 16;

	private bool isShowProgress_;

	public const int DiscountTagDetailsFieldNumber = 17;

	private static readonly Codec<int, string> _map_discountTagDetails_codec = new Codec<int, string>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForString(18u, ""), 138u);

	private readonly MapField<int, string> discountTagDetails_ = new MapField<int, string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GachaInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TodayTimes
	{
		get
		{
			return todayTimes_;
		}
		set
		{
			todayTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalTimes
	{
		get
		{
			return totalTimes_;
		}
		set
		{
			totalTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemId
	{
		get
		{
			return itemId_;
		}
		set
		{
			itemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GachaConsume> GachaConsumes => gachaConsumes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UsePoolId
	{
		get
		{
			return usePoolId_;
		}
		set
		{
			usePoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GachaPoolInfo> Pools => pools_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeginTime
	{
		get
		{
			return beginTime_;
		}
		set
		{
			beginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DailyLimitTimes
	{
		get
		{
			return dailyLimitTimes_;
		}
		set
		{
			dailyLimitTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalLimitTimes
	{
		get
		{
			return totalLimitTimes_;
		}
		set
		{
			totalLimitTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ResourcesId
	{
		get
		{
			return resourcesId_;
		}
		set
		{
			resourcesId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GachaAccumulateId
	{
		get
		{
			return gachaAccumulateId_;
		}
		set
		{
			gachaAccumulateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GachaDiscountInfo> GachaDiscountInfos => gachaDiscountInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OnlyViewDiscount
	{
		get
		{
			return onlyViewDiscount_;
		}
		set
		{
			onlyViewDiscount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsShowProgress
	{
		get
		{
			return isShowProgress_;
		}
		set
		{
			isShowProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, string> DiscountTagDetails => discountTagDetails_;

	public static GachaInfo Create()
	{
		return new GachaInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaInfo(GachaInfo other)
		: this()
	{
		id_ = other.id_;
		todayTimes_ = other.todayTimes_;
		totalTimes_ = other.totalTimes_;
		itemId_ = other.itemId_;
		gachaConsumes_ = other.gachaConsumes_.Clone();
		usePoolId_ = other.usePoolId_;
		pools_ = other.pools_.Clone();
		beginTime_ = other.beginTime_;
		endTime_ = other.endTime_;
		dailyLimitTimes_ = other.dailyLimitTimes_;
		totalLimitTimes_ = other.totalLimitTimes_;
		resourcesId_ = other.resourcesId_;
		gachaAccumulateId_ = other.gachaAccumulateId_;
		gachaDiscountInfos_ = other.gachaDiscountInfos_.Clone();
		onlyViewDiscount_ = other.onlyViewDiscount_;
		isShowProgress_ = other.isShowProgress_;
		discountTagDetails_ = other.discountTagDetails_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaInfo Clone()
	{
		return new GachaInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GachaInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GachaInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (TodayTimes != other.TodayTimes)
		{
			return false;
		}
		if (TotalTimes != other.TotalTimes)
		{
			return false;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (!gachaConsumes_.Equals(other.gachaConsumes_))
		{
			return false;
		}
		if (UsePoolId != other.UsePoolId)
		{
			return false;
		}
		if (!pools_.Equals(other.pools_))
		{
			return false;
		}
		if (BeginTime != other.BeginTime)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (DailyLimitTimes != other.DailyLimitTimes)
		{
			return false;
		}
		if (TotalLimitTimes != other.TotalLimitTimes)
		{
			return false;
		}
		if (ResourcesId != other.ResourcesId)
		{
			return false;
		}
		if (GachaAccumulateId != other.GachaAccumulateId)
		{
			return false;
		}
		if (!gachaDiscountInfos_.Equals(other.gachaDiscountInfos_))
		{
			return false;
		}
		if (OnlyViewDiscount != other.OnlyViewDiscount)
		{
			return false;
		}
		if (IsShowProgress != other.IsShowProgress)
		{
			return false;
		}
		if (!DiscountTagDetails.Equals(other.DiscountTagDetails))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (TodayTimes != 0)
		{
			num ^= TodayTimes.GetHashCode();
		}
		if (TotalTimes != 0)
		{
			num ^= TotalTimes.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		num ^= ((object)gachaConsumes_).GetHashCode();
		if (UsePoolId != 0)
		{
			num ^= UsePoolId.GetHashCode();
		}
		num ^= ((object)pools_).GetHashCode();
		if (BeginTime != 0L)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (DailyLimitTimes != 0)
		{
			num ^= DailyLimitTimes.GetHashCode();
		}
		if (TotalLimitTimes != 0)
		{
			num ^= TotalLimitTimes.GetHashCode();
		}
		if (ResourcesId.Length != 0)
		{
			num ^= ResourcesId.GetHashCode();
		}
		if (GachaAccumulateId != 0)
		{
			num ^= GachaAccumulateId.GetHashCode();
		}
		num ^= ((object)gachaDiscountInfos_).GetHashCode();
		if (OnlyViewDiscount)
		{
			num ^= OnlyViewDiscount.GetHashCode();
		}
		if (IsShowProgress)
		{
			num ^= IsShowProgress.GetHashCode();
		}
		num ^= ((object)DiscountTagDetails).GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (TodayTimes != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TodayTimes);
		}
		if (TotalTimes != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TotalTimes);
		}
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ItemId);
		}
		gachaConsumes_.WriteTo(ref output, _repeated_gachaConsumes_codec);
		if (UsePoolId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(UsePoolId);
		}
		pools_.WriteTo(ref output, _repeated_pools_codec);
		if (BeginTime != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(BeginTime);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(EndTime);
		}
		if (DailyLimitTimes != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(DailyLimitTimes);
		}
		if (TotalLimitTimes != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(TotalLimitTimes);
		}
		if (ResourcesId.Length != 0)
		{
			output.WriteRawTag((byte)98);
			output.WriteString(ResourcesId);
		}
		if (GachaAccumulateId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(GachaAccumulateId);
		}
		gachaDiscountInfos_.WriteTo(ref output, _repeated_gachaDiscountInfos_codec);
		if (OnlyViewDiscount)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(OnlyViewDiscount);
		}
		if (IsShowProgress)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteBool(IsShowProgress);
		}
		discountTagDetails_.WriteTo(ref output, _map_discountTagDetails_codec);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (TodayTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TodayTimes);
		}
		if (TotalTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalTimes);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		num += gachaConsumes_.CalculateSize(_repeated_gachaConsumes_codec);
		if (UsePoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UsePoolId);
		}
		num += pools_.CalculateSize(_repeated_pools_codec);
		if (BeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (DailyLimitTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyLimitTimes);
		}
		if (TotalLimitTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalLimitTimes);
		}
		if (ResourcesId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResourcesId);
		}
		if (GachaAccumulateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GachaAccumulateId);
		}
		num += gachaDiscountInfos_.CalculateSize(_repeated_gachaDiscountInfos_codec);
		if (OnlyViewDiscount)
		{
			num += 2;
		}
		if (IsShowProgress)
		{
			num += 3;
		}
		num += discountTagDetails_.CalculateSize(_map_discountTagDetails_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GachaInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.TodayTimes != 0)
			{
				TodayTimes = other.TodayTimes;
			}
			if (other.TotalTimes != 0)
			{
				TotalTimes = other.TotalTimes;
			}
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			gachaConsumes_.Add((IEnumerable<GachaConsume>)other.gachaConsumes_);
			if (other.UsePoolId != 0)
			{
				UsePoolId = other.UsePoolId;
			}
			pools_.Add((IEnumerable<GachaPoolInfo>)other.pools_);
			if (other.BeginTime != 0L)
			{
				BeginTime = other.BeginTime;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			if (other.DailyLimitTimes != 0)
			{
				DailyLimitTimes = other.DailyLimitTimes;
			}
			if (other.TotalLimitTimes != 0)
			{
				TotalLimitTimes = other.TotalLimitTimes;
			}
			if (other.ResourcesId.Length != 0)
			{
				ResourcesId = other.ResourcesId;
			}
			if (other.GachaAccumulateId != 0)
			{
				GachaAccumulateId = other.GachaAccumulateId;
			}
			gachaDiscountInfos_.Add((IEnumerable<GachaDiscountInfo>)other.gachaDiscountInfos_);
			if (other.OnlyViewDiscount)
			{
				OnlyViewDiscount = other.OnlyViewDiscount;
			}
			if (other.IsShowProgress)
			{
				IsShowProgress = other.IsShowProgress;
			}
			discountTagDetails_.MergeFrom((IDictionary<int, string>)other.discountTagDetails_);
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
				Id = input.ReadInt32();
				break;
			case 16u:
				TodayTimes = input.ReadInt32();
				break;
			case 24u:
				TotalTimes = input.ReadInt32();
				break;
			case 32u:
				ItemId = input.ReadInt32();
				break;
			case 42u:
				gachaConsumes_.AddEntriesFrom(ref input, _repeated_gachaConsumes_codec);
				break;
			case 48u:
				UsePoolId = input.ReadInt32();
				break;
			case 58u:
				pools_.AddEntriesFrom(ref input, _repeated_pools_codec);
				break;
			case 64u:
				BeginTime = input.ReadInt64();
				break;
			case 72u:
				EndTime = input.ReadInt64();
				break;
			case 80u:
				DailyLimitTimes = input.ReadInt32();
				break;
			case 88u:
				TotalLimitTimes = input.ReadInt32();
				break;
			case 98u:
				ResourcesId = input.ReadString();
				break;
			case 104u:
				GachaAccumulateId = input.ReadInt32();
				break;
			case 114u:
				gachaDiscountInfos_.AddEntriesFrom(ref input, _repeated_gachaDiscountInfos_codec);
				break;
			case 120u:
				OnlyViewDiscount = input.ReadBool();
				break;
			case 128u:
				IsShowProgress = input.ReadBool();
				break;
			case 138u:
				discountTagDetails_.AddEntriesFrom(ref input, _map_discountTagDetails_codec);
				break;
			}
		}
	}
}
