using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolSummaryDataPb : IMessage<SolarSchoolSummaryDataPb>, IMessage, IEquatable<SolarSchoolSummaryDataPb>, IDeepCloneable<SolarSchoolSummaryDataPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AttrFieldNumber = 1;

	private static readonly FieldCodec<SolarSchoolAttrPb> _repeated_attr_codec = FieldCodec.ForMessage<SolarSchoolAttrPb>(10u, SolarSchoolAttrPb.Parser);

	private readonly RepeatedField<SolarSchoolAttrPb> attr_ = new RepeatedField<SolarSchoolAttrPb>();

	public const int CompletedNoticeCountFieldNumber = 2;

	private int completedNoticeCount_;

	public const int ManualPurchaseCountFieldNumber = 3;

	private int manualPurchaseCount_;

	public const int GainedMoneyFieldNumber = 4;

	private int gainedMoney_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolAttrPb> Attr => attr_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CompletedNoticeCount
	{
		get
		{
			return completedNoticeCount_;
		}
		set
		{
			completedNoticeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ManualPurchaseCount
	{
		get
		{
			return manualPurchaseCount_;
		}
		set
		{
			manualPurchaseCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GainedMoney
	{
		get
		{
			return gainedMoney_;
		}
		set
		{
			gainedMoney_ = value;
		}
	}

	public static SolarSchoolSummaryDataPb Create()
	{
		return new SolarSchoolSummaryDataPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSummaryDataPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSummaryDataPb(SolarSchoolSummaryDataPb other)
		: this()
	{
		attr_ = other.attr_.Clone();
		completedNoticeCount_ = other.completedNoticeCount_;
		manualPurchaseCount_ = other.manualPurchaseCount_;
		gainedMoney_ = other.gainedMoney_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSummaryDataPb Clone()
	{
		return new SolarSchoolSummaryDataPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolSummaryDataPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolSummaryDataPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!attr_.Equals(other.attr_))
		{
			return false;
		}
		if (CompletedNoticeCount != other.CompletedNoticeCount)
		{
			return false;
		}
		if (ManualPurchaseCount != other.ManualPurchaseCount)
		{
			return false;
		}
		if (GainedMoney != other.GainedMoney)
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
		num ^= ((object)attr_).GetHashCode();
		if (CompletedNoticeCount != 0)
		{
			num ^= CompletedNoticeCount.GetHashCode();
		}
		if (ManualPurchaseCount != 0)
		{
			num ^= ManualPurchaseCount.GetHashCode();
		}
		if (GainedMoney != 0)
		{
			num ^= GainedMoney.GetHashCode();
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
		attr_.WriteTo(ref output, _repeated_attr_codec);
		if (CompletedNoticeCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CompletedNoticeCount);
		}
		if (ManualPurchaseCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ManualPurchaseCount);
		}
		if (GainedMoney != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(GainedMoney);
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
		num += attr_.CalculateSize(_repeated_attr_codec);
		if (CompletedNoticeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompletedNoticeCount);
		}
		if (ManualPurchaseCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ManualPurchaseCount);
		}
		if (GainedMoney != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GainedMoney);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolSummaryDataPb other)
	{
		if (other != null)
		{
			attr_.Add((IEnumerable<SolarSchoolAttrPb>)other.attr_);
			if (other.CompletedNoticeCount != 0)
			{
				CompletedNoticeCount = other.CompletedNoticeCount;
			}
			if (other.ManualPurchaseCount != 0)
			{
				ManualPurchaseCount = other.ManualPurchaseCount;
			}
			if (other.GainedMoney != 0)
			{
				GainedMoney = other.GainedMoney;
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
				attr_.AddEntriesFrom(ref input, _repeated_attr_codec);
				break;
			case 16u:
				CompletedNoticeCount = input.ReadInt32();
				break;
			case 24u:
				ManualPurchaseCount = input.ReadInt32();
				break;
			case 32u:
				GainedMoney = input.ReadInt32();
				break;
			}
		}
	}
}
