using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PayShopInfoNotify)]
public sealed class PayShopInfoNotify : IMessage<PayShopInfoNotify>, IMessage, IEquatable<PayShopInfoNotify>, IDeepCloneable<PayShopInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InfosFieldNumber = 9;

	private static readonly FieldCodec<PayShopInfo> _repeated_infos_codec = FieldCodec.ForMessage<PayShopInfo>(74u, PayShopInfo.Parser);

	private readonly RepeatedField<PayShopInfo> infos_ = new RepeatedField<PayShopInfo>();

	public const int VersionFieldNumber = 13;

	private string version_ = "";

	public const int PayGiftShopInfoFieldNumber = 3;

	private PayGiftShopInfo payGiftShopInfo_;

	public const int PayShopTabConfigsFieldNumber = 12;

	private static readonly FieldCodec<PayShopTabConfigInfo> _repeated_payShopTabConfigs_codec = FieldCodec.ForMessage<PayShopTabConfigInfo>(98u, PayShopTabConfigInfo.Parser);

	private readonly RepeatedField<PayShopTabConfigInfo> payShopTabConfigs_ = new RepeatedField<PayShopTabConfigInfo>();

	public const int PayShopRecommendsFieldNumber = 2;

	private static readonly FieldCodec<PayShopRecommendConfigInfo> _repeated_payShopRecommends_codec = FieldCodec.ForMessage<PayShopRecommendConfigInfo>(18u, PayShopRecommendConfigInfo.Parser);

	private readonly RepeatedField<PayShopRecommendConfigInfo> payShopRecommends_ = new RepeatedField<PayShopRecommendConfigInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PayShopInfo> Infos => infos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Version
	{
		get
		{
			return version_;
		}
		set
		{
			version_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayGiftShopInfo PayGiftShopInfo
	{
		get
		{
			return payGiftShopInfo_;
		}
		set
		{
			payGiftShopInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PayShopTabConfigInfo> PayShopTabConfigs => payShopTabConfigs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PayShopRecommendConfigInfo> PayShopRecommends => payShopRecommends_;

	public static PayShopInfoNotify Create()
	{
		return new PayShopInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopInfoNotify(PayShopInfoNotify other)
		: this()
	{
		infos_ = other.infos_.Clone();
		version_ = other.version_;
		payGiftShopInfo_ = ((other.payGiftShopInfo_ != null) ? other.payGiftShopInfo_.Clone() : null);
		payShopTabConfigs_ = other.payShopTabConfigs_.Clone();
		payShopRecommends_ = other.payShopRecommends_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopInfoNotify Clone()
	{
		return new PayShopInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PayShopInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PayShopInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!infos_.Equals(other.infos_))
		{
			return false;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (!object.Equals(PayGiftShopInfo, other.PayGiftShopInfo))
		{
			return false;
		}
		if (!payShopTabConfigs_.Equals(other.payShopTabConfigs_))
		{
			return false;
		}
		if (!payShopRecommends_.Equals(other.payShopRecommends_))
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
		num ^= ((object)infos_).GetHashCode();
		if (Version.Length != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (payGiftShopInfo_ != null)
		{
			num ^= PayGiftShopInfo.GetHashCode();
		}
		num ^= ((object)payShopTabConfigs_).GetHashCode();
		num ^= ((object)payShopRecommends_).GetHashCode();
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
		payShopRecommends_.WriteTo(ref output, _repeated_payShopRecommends_codec);
		if (payGiftShopInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)PayGiftShopInfo);
		}
		infos_.WriteTo(ref output, _repeated_infos_codec);
		payShopTabConfigs_.WriteTo(ref output, _repeated_payShopTabConfigs_codec);
		if (Version.Length != 0)
		{
			output.WriteRawTag((byte)106);
			output.WriteString(Version);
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
		num += infos_.CalculateSize(_repeated_infos_codec);
		if (Version.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Version);
		}
		if (payGiftShopInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PayGiftShopInfo);
		}
		num += payShopTabConfigs_.CalculateSize(_repeated_payShopTabConfigs_codec);
		num += payShopRecommends_.CalculateSize(_repeated_payShopRecommends_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PayShopInfoNotify other)
	{
		if (other == null)
		{
			return;
		}
		infos_.Add((IEnumerable<PayShopInfo>)other.infos_);
		if (other.Version.Length != 0)
		{
			Version = other.Version;
		}
		if (other.payGiftShopInfo_ != null)
		{
			if (payGiftShopInfo_ == null)
			{
				PayGiftShopInfo = new PayGiftShopInfo();
			}
			PayGiftShopInfo.MergeFrom(other.PayGiftShopInfo);
		}
		payShopTabConfigs_.Add((IEnumerable<PayShopTabConfigInfo>)other.payShopTabConfigs_);
		payShopRecommends_.Add((IEnumerable<PayShopRecommendConfigInfo>)other.payShopRecommends_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 18u:
				payShopRecommends_.AddEntriesFrom(ref input, _repeated_payShopRecommends_codec);
				break;
			case 26u:
				if (payGiftShopInfo_ == null)
				{
					PayGiftShopInfo = new PayGiftShopInfo();
				}
				input.ReadMessage((IMessage)(object)PayGiftShopInfo);
				break;
			case 74u:
				infos_.AddEntriesFrom(ref input, _repeated_infos_codec);
				break;
			case 98u:
				payShopTabConfigs_.AddEntriesFrom(ref input, _repeated_payShopTabConfigs_codec);
				break;
			case 106u:
				Version = input.ReadString();
				break;
			}
		}
	}
}
