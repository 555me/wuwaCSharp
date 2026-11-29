using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GachaPoolDetail : IMessage<GachaPoolDetail>, IMessage, IEquatable<GachaPoolDetail>, IDeepCloneable<GachaPoolDetail>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DetailFieldNumber = 1;

	private string detail_ = "";

	public const int FiveStarRoleListFieldNumber = 2;

	private static readonly FieldCodec<GachaPoolDrop> _repeated_fiveStarRoleList_codec = FieldCodec.ForMessage<GachaPoolDrop>(18u, GachaPoolDrop.Parser);

	private readonly RepeatedField<GachaPoolDrop> fiveStarRoleList_ = new RepeatedField<GachaPoolDrop>();

	public const int FiveStarWeaponListFieldNumber = 3;

	private static readonly FieldCodec<GachaPoolDrop> _repeated_fiveStarWeaponList_codec = FieldCodec.ForMessage<GachaPoolDrop>(26u, GachaPoolDrop.Parser);

	private readonly RepeatedField<GachaPoolDrop> fiveStarWeaponList_ = new RepeatedField<GachaPoolDrop>();

	public const int FourStarRoleListFieldNumber = 4;

	private static readonly FieldCodec<GachaPoolDrop> _repeated_fourStarRoleList_codec = FieldCodec.ForMessage<GachaPoolDrop>(34u, GachaPoolDrop.Parser);

	private readonly RepeatedField<GachaPoolDrop> fourStarRoleList_ = new RepeatedField<GachaPoolDrop>();

	public const int FourStarWeaponListFieldNumber = 5;

	private static readonly FieldCodec<GachaPoolDrop> _repeated_fourStarWeaponList_codec = FieldCodec.ForMessage<GachaPoolDrop>(42u, GachaPoolDrop.Parser);

	private readonly RepeatedField<GachaPoolDrop> fourStarWeaponList_ = new RepeatedField<GachaPoolDrop>();

	public const int ThreeStarWeaponListFieldNumber = 6;

	private static readonly FieldCodec<GachaPoolDrop> _repeated_threeStarWeaponList_codec = FieldCodec.ForMessage<GachaPoolDrop>(50u, GachaPoolDrop.Parser);

	private readonly RepeatedField<GachaPoolDrop> threeStarWeaponList_ = new RepeatedField<GachaPoolDrop>();

	public const int FiveStarTitleFieldNumber = 7;

	private string fiveStarTitle_ = "";

	public const int FiveStarDetailFieldNumber = 8;

	private string fiveStarDetail_ = "";

	public const int FourStarTitleFieldNumber = 9;

	private string fourStarTitle_ = "";

	public const int FourStarDetailFieldNumber = 10;

	private string fourStarDetail_ = "";

	public const int ThreeStarTitleFieldNumber = 11;

	private string threeStarTitle_ = "";

	public const int ThreeStarDetailFieldNumber = 12;

	private string threeStarDetail_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Detail
	{
		get
		{
			return detail_;
		}
		set
		{
			detail_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GachaPoolDrop> FiveStarRoleList => fiveStarRoleList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GachaPoolDrop> FiveStarWeaponList => fiveStarWeaponList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GachaPoolDrop> FourStarRoleList => fourStarRoleList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GachaPoolDrop> FourStarWeaponList => fourStarWeaponList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GachaPoolDrop> ThreeStarWeaponList => threeStarWeaponList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FiveStarTitle
	{
		get
		{
			return fiveStarTitle_;
		}
		set
		{
			fiveStarTitle_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FiveStarDetail
	{
		get
		{
			return fiveStarDetail_;
		}
		set
		{
			fiveStarDetail_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FourStarTitle
	{
		get
		{
			return fourStarTitle_;
		}
		set
		{
			fourStarTitle_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FourStarDetail
	{
		get
		{
			return fourStarDetail_;
		}
		set
		{
			fourStarDetail_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ThreeStarTitle
	{
		get
		{
			return threeStarTitle_;
		}
		set
		{
			threeStarTitle_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ThreeStarDetail
	{
		get
		{
			return threeStarDetail_;
		}
		set
		{
			threeStarDetail_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static GachaPoolDetail Create()
	{
		return new GachaPoolDetail();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaPoolDetail()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaPoolDetail(GachaPoolDetail other)
		: this()
	{
		detail_ = other.detail_;
		fiveStarRoleList_ = other.fiveStarRoleList_.Clone();
		fiveStarWeaponList_ = other.fiveStarWeaponList_.Clone();
		fourStarRoleList_ = other.fourStarRoleList_.Clone();
		fourStarWeaponList_ = other.fourStarWeaponList_.Clone();
		threeStarWeaponList_ = other.threeStarWeaponList_.Clone();
		fiveStarTitle_ = other.fiveStarTitle_;
		fiveStarDetail_ = other.fiveStarDetail_;
		fourStarTitle_ = other.fourStarTitle_;
		fourStarDetail_ = other.fourStarDetail_;
		threeStarTitle_ = other.threeStarTitle_;
		threeStarDetail_ = other.threeStarDetail_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaPoolDetail Clone()
	{
		return new GachaPoolDetail(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GachaPoolDetail);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GachaPoolDetail other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Detail != other.Detail)
		{
			return false;
		}
		if (!fiveStarRoleList_.Equals(other.fiveStarRoleList_))
		{
			return false;
		}
		if (!fiveStarWeaponList_.Equals(other.fiveStarWeaponList_))
		{
			return false;
		}
		if (!fourStarRoleList_.Equals(other.fourStarRoleList_))
		{
			return false;
		}
		if (!fourStarWeaponList_.Equals(other.fourStarWeaponList_))
		{
			return false;
		}
		if (!threeStarWeaponList_.Equals(other.threeStarWeaponList_))
		{
			return false;
		}
		if (FiveStarTitle != other.FiveStarTitle)
		{
			return false;
		}
		if (FiveStarDetail != other.FiveStarDetail)
		{
			return false;
		}
		if (FourStarTitle != other.FourStarTitle)
		{
			return false;
		}
		if (FourStarDetail != other.FourStarDetail)
		{
			return false;
		}
		if (ThreeStarTitle != other.ThreeStarTitle)
		{
			return false;
		}
		if (ThreeStarDetail != other.ThreeStarDetail)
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
		if (Detail.Length != 0)
		{
			num ^= Detail.GetHashCode();
		}
		num ^= ((object)fiveStarRoleList_).GetHashCode();
		num ^= ((object)fiveStarWeaponList_).GetHashCode();
		num ^= ((object)fourStarRoleList_).GetHashCode();
		num ^= ((object)fourStarWeaponList_).GetHashCode();
		num ^= ((object)threeStarWeaponList_).GetHashCode();
		if (FiveStarTitle.Length != 0)
		{
			num ^= FiveStarTitle.GetHashCode();
		}
		if (FiveStarDetail.Length != 0)
		{
			num ^= FiveStarDetail.GetHashCode();
		}
		if (FourStarTitle.Length != 0)
		{
			num ^= FourStarTitle.GetHashCode();
		}
		if (FourStarDetail.Length != 0)
		{
			num ^= FourStarDetail.GetHashCode();
		}
		if (ThreeStarTitle.Length != 0)
		{
			num ^= ThreeStarTitle.GetHashCode();
		}
		if (ThreeStarDetail.Length != 0)
		{
			num ^= ThreeStarDetail.GetHashCode();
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
		if (Detail.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(Detail);
		}
		fiveStarRoleList_.WriteTo(ref output, _repeated_fiveStarRoleList_codec);
		fiveStarWeaponList_.WriteTo(ref output, _repeated_fiveStarWeaponList_codec);
		fourStarRoleList_.WriteTo(ref output, _repeated_fourStarRoleList_codec);
		fourStarWeaponList_.WriteTo(ref output, _repeated_fourStarWeaponList_codec);
		threeStarWeaponList_.WriteTo(ref output, _repeated_threeStarWeaponList_codec);
		if (FiveStarTitle.Length != 0)
		{
			output.WriteRawTag((byte)58);
			output.WriteString(FiveStarTitle);
		}
		if (FiveStarDetail.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(FiveStarDetail);
		}
		if (FourStarTitle.Length != 0)
		{
			output.WriteRawTag((byte)74);
			output.WriteString(FourStarTitle);
		}
		if (FourStarDetail.Length != 0)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(FourStarDetail);
		}
		if (ThreeStarTitle.Length != 0)
		{
			output.WriteRawTag((byte)90);
			output.WriteString(ThreeStarTitle);
		}
		if (ThreeStarDetail.Length != 0)
		{
			output.WriteRawTag((byte)98);
			output.WriteString(ThreeStarDetail);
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
		if (Detail.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Detail);
		}
		num += fiveStarRoleList_.CalculateSize(_repeated_fiveStarRoleList_codec);
		num += fiveStarWeaponList_.CalculateSize(_repeated_fiveStarWeaponList_codec);
		num += fourStarRoleList_.CalculateSize(_repeated_fourStarRoleList_codec);
		num += fourStarWeaponList_.CalculateSize(_repeated_fourStarWeaponList_codec);
		num += threeStarWeaponList_.CalculateSize(_repeated_threeStarWeaponList_codec);
		if (FiveStarTitle.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FiveStarTitle);
		}
		if (FiveStarDetail.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FiveStarDetail);
		}
		if (FourStarTitle.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FourStarTitle);
		}
		if (FourStarDetail.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FourStarDetail);
		}
		if (ThreeStarTitle.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ThreeStarTitle);
		}
		if (ThreeStarDetail.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ThreeStarDetail);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GachaPoolDetail other)
	{
		if (other != null)
		{
			if (other.Detail.Length != 0)
			{
				Detail = other.Detail;
			}
			fiveStarRoleList_.Add((IEnumerable<GachaPoolDrop>)other.fiveStarRoleList_);
			fiveStarWeaponList_.Add((IEnumerable<GachaPoolDrop>)other.fiveStarWeaponList_);
			fourStarRoleList_.Add((IEnumerable<GachaPoolDrop>)other.fourStarRoleList_);
			fourStarWeaponList_.Add((IEnumerable<GachaPoolDrop>)other.fourStarWeaponList_);
			threeStarWeaponList_.Add((IEnumerable<GachaPoolDrop>)other.threeStarWeaponList_);
			if (other.FiveStarTitle.Length != 0)
			{
				FiveStarTitle = other.FiveStarTitle;
			}
			if (other.FiveStarDetail.Length != 0)
			{
				FiveStarDetail = other.FiveStarDetail;
			}
			if (other.FourStarTitle.Length != 0)
			{
				FourStarTitle = other.FourStarTitle;
			}
			if (other.FourStarDetail.Length != 0)
			{
				FourStarDetail = other.FourStarDetail;
			}
			if (other.ThreeStarTitle.Length != 0)
			{
				ThreeStarTitle = other.ThreeStarTitle;
			}
			if (other.ThreeStarDetail.Length != 0)
			{
				ThreeStarDetail = other.ThreeStarDetail;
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
				Detail = input.ReadString();
				break;
			case 18u:
				fiveStarRoleList_.AddEntriesFrom(ref input, _repeated_fiveStarRoleList_codec);
				break;
			case 26u:
				fiveStarWeaponList_.AddEntriesFrom(ref input, _repeated_fiveStarWeaponList_codec);
				break;
			case 34u:
				fourStarRoleList_.AddEntriesFrom(ref input, _repeated_fourStarRoleList_codec);
				break;
			case 42u:
				fourStarWeaponList_.AddEntriesFrom(ref input, _repeated_fourStarWeaponList_codec);
				break;
			case 50u:
				threeStarWeaponList_.AddEntriesFrom(ref input, _repeated_threeStarWeaponList_codec);
				break;
			case 58u:
				FiveStarTitle = input.ReadString();
				break;
			case 66u:
				FiveStarDetail = input.ReadString();
				break;
			case 74u:
				FourStarTitle = input.ReadString();
				break;
			case 82u:
				FourStarDetail = input.ReadString();
				break;
			case 90u:
				ThreeStarTitle = input.ReadString();
				break;
			case 98u:
				ThreeStarDetail = input.ReadString();
				break;
			}
		}
	}
}
