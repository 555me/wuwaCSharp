using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GachaPoolInfo : IMessage<GachaPoolInfo>, IMessage, IEquatable<GachaPoolInfo>, IDeepCloneable<GachaPoolInfo>, IBufferMessage
{
	private static readonly MessageParser<GachaPoolInfo> _parser = new MessageParser<GachaPoolInfo>((Func<GachaPoolInfo>)(() => new GachaPoolInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int BeginTimeFieldNumber = 2;

	private long beginTime_;

	public const int EndTimeFieldNumber = 3;

	private long endTime_;

	public const int TitleFieldNumber = 4;

	private string title_ = "";

	public const int SummaryDescribeFieldNumber = 5;

	private string summaryDescribe_ = "";

	public const int UITypeFieldNumber = 6;

	private int uIType_;

	public const int ThemeColorFieldNumber = 7;

	private string themeColor_ = "";

	public const int ShowIdListFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_showIdList_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> showIdList_ = new RepeatedField<int>();

	public const int UpListFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_upList_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> upList_ = new RepeatedField<int>();

	public const int PreviewIdListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_previewIdList_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> previewIdList_ = new RepeatedField<int>();

	public const int ComplianceDetailFieldNumber = 11;

	private string complianceDetail_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GachaPoolInfo> Parser => _parser;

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
	public string Title
	{
		get
		{
			return title_;
		}
		set
		{
			title_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SummaryDescribe
	{
		get
		{
			return summaryDescribe_;
		}
		set
		{
			summaryDescribe_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UIType
	{
		get
		{
			return uIType_;
		}
		set
		{
			uIType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ThemeColor
	{
		get
		{
			return themeColor_;
		}
		set
		{
			themeColor_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ShowIdList => showIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UpList => upList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PreviewIdList => previewIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ComplianceDetail
	{
		get
		{
			return complianceDetail_;
		}
		set
		{
			complianceDetail_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static GachaPoolInfo Create()
	{
		return new GachaPoolInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaPoolInfo(GachaPoolInfo other)
		: this()
	{
		id_ = other.id_;
		beginTime_ = other.beginTime_;
		endTime_ = other.endTime_;
		title_ = other.title_;
		summaryDescribe_ = other.summaryDescribe_;
		uIType_ = other.uIType_;
		themeColor_ = other.themeColor_;
		showIdList_ = other.showIdList_.Clone();
		upList_ = other.upList_.Clone();
		previewIdList_ = other.previewIdList_.Clone();
		complianceDetail_ = other.complianceDetail_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaPoolInfo Clone()
	{
		return new GachaPoolInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GachaPoolInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GachaPoolInfo other)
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
		if (BeginTime != other.BeginTime)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (Title != other.Title)
		{
			return false;
		}
		if (SummaryDescribe != other.SummaryDescribe)
		{
			return false;
		}
		if (UIType != other.UIType)
		{
			return false;
		}
		if (ThemeColor != other.ThemeColor)
		{
			return false;
		}
		if (!showIdList_.Equals(other.showIdList_))
		{
			return false;
		}
		if (!upList_.Equals(other.upList_))
		{
			return false;
		}
		if (!previewIdList_.Equals(other.previewIdList_))
		{
			return false;
		}
		if (ComplianceDetail != other.ComplianceDetail)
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
		if (BeginTime != 0L)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (Title.Length != 0)
		{
			num ^= Title.GetHashCode();
		}
		if (SummaryDescribe.Length != 0)
		{
			num ^= SummaryDescribe.GetHashCode();
		}
		if (UIType != 0)
		{
			num ^= UIType.GetHashCode();
		}
		if (ThemeColor.Length != 0)
		{
			num ^= ThemeColor.GetHashCode();
		}
		num ^= ((object)showIdList_).GetHashCode();
		num ^= ((object)upList_).GetHashCode();
		num ^= ((object)previewIdList_).GetHashCode();
		if (ComplianceDetail.Length != 0)
		{
			num ^= ComplianceDetail.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (BeginTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(BeginTime);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(EndTime);
		}
		if (Title.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(Title);
		}
		if (SummaryDescribe.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(SummaryDescribe);
		}
		if (UIType != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(UIType);
		}
		if (ThemeColor.Length != 0)
		{
			output.WriteRawTag((byte)58);
			output.WriteString(ThemeColor);
		}
		showIdList_.WriteTo(ref output, _repeated_showIdList_codec);
		upList_.WriteTo(ref output, _repeated_upList_codec);
		previewIdList_.WriteTo(ref output, _repeated_previewIdList_codec);
		if (ComplianceDetail.Length != 0)
		{
			output.WriteRawTag((byte)90);
			output.WriteString(ComplianceDetail);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (BeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (Title.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Title);
		}
		if (SummaryDescribe.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SummaryDescribe);
		}
		if (UIType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UIType);
		}
		if (ThemeColor.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ThemeColor);
		}
		num += showIdList_.CalculateSize(_repeated_showIdList_codec);
		num += upList_.CalculateSize(_repeated_upList_codec);
		num += previewIdList_.CalculateSize(_repeated_previewIdList_codec);
		if (ComplianceDetail.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ComplianceDetail);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GachaPoolInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.BeginTime != 0L)
			{
				BeginTime = other.BeginTime;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			if (other.Title.Length != 0)
			{
				Title = other.Title;
			}
			if (other.SummaryDescribe.Length != 0)
			{
				SummaryDescribe = other.SummaryDescribe;
			}
			if (other.UIType != 0)
			{
				UIType = other.UIType;
			}
			if (other.ThemeColor.Length != 0)
			{
				ThemeColor = other.ThemeColor;
			}
			showIdList_.Add((IEnumerable<int>)other.showIdList_);
			upList_.Add((IEnumerable<int>)other.upList_);
			previewIdList_.Add((IEnumerable<int>)other.previewIdList_);
			if (other.ComplianceDetail.Length != 0)
			{
				ComplianceDetail = other.ComplianceDetail;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				BeginTime = input.ReadInt64();
				break;
			case 24u:
				EndTime = input.ReadInt64();
				break;
			case 34u:
				Title = input.ReadString();
				break;
			case 42u:
				SummaryDescribe = input.ReadString();
				break;
			case 48u:
				UIType = input.ReadInt32();
				break;
			case 58u:
				ThemeColor = input.ReadString();
				break;
			case 64u:
			case 66u:
				showIdList_.AddEntriesFrom(ref input, _repeated_showIdList_codec);
				break;
			case 72u:
			case 74u:
				upList_.AddEntriesFrom(ref input, _repeated_upList_codec);
				break;
			case 80u:
			case 82u:
				previewIdList_.AddEntriesFrom(ref input, _repeated_previewIdList_codec);
				break;
			case 90u:
				ComplianceDetail = input.ReadString();
				break;
			}
		}
	}
}
