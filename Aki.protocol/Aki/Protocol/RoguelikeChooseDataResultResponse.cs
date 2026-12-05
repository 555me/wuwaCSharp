using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoguelikeChooseDataResultResponse)]
public sealed class RoguelikeChooseDataResultResponse : IMessage<RoguelikeChooseDataResultResponse>, IMessage, IEquatable<RoguelikeChooseDataResultResponse>, IDeepCloneable<RoguelikeChooseDataResultResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 15;

	private ErrorCode errorCode_;

	public const int ErrorParamsFieldNumber = 8;

	private static readonly FieldCodec<string> _repeated_errorParams_codec = FieldCodec.ForString(66u);

	private readonly RepeatedField<string> errorParams_ = new RepeatedField<string>();

	public const int RoguelikeChooseDataNotifyFieldNumber = 14;

	private RoguelikeChooseDataNotify roguelikeChooseDataNotify_;

	public const int RogueGainEntryListFieldNumber = 13;

	private static readonly FieldCodec<RogueGainEntry> _repeated_rogueGainEntryList_codec = FieldCodec.ForMessage<RogueGainEntry>(106u, RogueGainEntry.Parser);

	private readonly RepeatedField<RogueGainEntry> rogueGainEntryList_ = new RepeatedField<RogueGainEntry>();

	public const int IsSelectFieldNumber = 2;

	private bool isSelect_;

	public const int ExtraRogueGainEntrysFieldNumber = 1;

	private static readonly FieldCodec<RogueGainEntry> _repeated_extraRogueGainEntrys_codec = FieldCodec.ForMessage<RogueGainEntry>(10u, RogueGainEntry.Parser);

	private readonly RepeatedField<RogueGainEntry> extraRogueGainEntrys_ = new RepeatedField<RogueGainEntry>();

	public const int RogueViewPackageFieldNumber = 6;

	private RogueViewPackage rogueViewPackage_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> ErrorParams => errorParams_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeChooseDataNotify RoguelikeChooseDataNotify
	{
		get
		{
			return roguelikeChooseDataNotify_;
		}
		set
		{
			roguelikeChooseDataNotify_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueGainEntry> RogueGainEntryList => rogueGainEntryList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSelect
	{
		get
		{
			return isSelect_;
		}
		set
		{
			isSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueGainEntry> ExtraRogueGainEntrys => extraRogueGainEntrys_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueViewPackage RogueViewPackage
	{
		get
		{
			return rogueViewPackage_;
		}
		set
		{
			rogueViewPackage_ = value;
		}
	}

	public static RoguelikeChooseDataResultResponse Create()
	{
		return new RoguelikeChooseDataResultResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeChooseDataResultResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeChooseDataResultResponse(RoguelikeChooseDataResultResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		errorParams_ = other.errorParams_.Clone();
		roguelikeChooseDataNotify_ = ((other.roguelikeChooseDataNotify_ != null) ? other.roguelikeChooseDataNotify_.Clone() : null);
		rogueGainEntryList_ = other.rogueGainEntryList_.Clone();
		isSelect_ = other.isSelect_;
		extraRogueGainEntrys_ = other.extraRogueGainEntrys_.Clone();
		rogueViewPackage_ = ((other.rogueViewPackage_ != null) ? other.rogueViewPackage_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeChooseDataResultResponse Clone()
	{
		return new RoguelikeChooseDataResultResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeChooseDataResultResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeChooseDataResultResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!errorParams_.Equals(other.errorParams_))
		{
			return false;
		}
		if (!object.Equals(RoguelikeChooseDataNotify, other.RoguelikeChooseDataNotify))
		{
			return false;
		}
		if (!rogueGainEntryList_.Equals(other.rogueGainEntryList_))
		{
			return false;
		}
		if (IsSelect != other.IsSelect)
		{
			return false;
		}
		if (!extraRogueGainEntrys_.Equals(other.extraRogueGainEntrys_))
		{
			return false;
		}
		if (!object.Equals(RogueViewPackage, other.RogueViewPackage))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= ((object)errorParams_).GetHashCode();
		if (roguelikeChooseDataNotify_ != null)
		{
			num ^= RoguelikeChooseDataNotify.GetHashCode();
		}
		num ^= ((object)rogueGainEntryList_).GetHashCode();
		if (IsSelect)
		{
			num ^= IsSelect.GetHashCode();
		}
		num ^= ((object)extraRogueGainEntrys_).GetHashCode();
		if (rogueViewPackage_ != null)
		{
			num ^= RogueViewPackage.GetHashCode();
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
		extraRogueGainEntrys_.WriteTo(ref output, _repeated_extraRogueGainEntrys_codec);
		if (IsSelect)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsSelect);
		}
		if (rogueViewPackage_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)RogueViewPackage);
		}
		errorParams_.WriteTo(ref output, _repeated_errorParams_codec);
		rogueGainEntryList_.WriteTo(ref output, _repeated_rogueGainEntryList_codec);
		if (roguelikeChooseDataNotify_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)RoguelikeChooseDataNotify);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)ErrorCode);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		num += errorParams_.CalculateSize(_repeated_errorParams_codec);
		if (roguelikeChooseDataNotify_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoguelikeChooseDataNotify);
		}
		num += rogueGainEntryList_.CalculateSize(_repeated_rogueGainEntryList_codec);
		if (IsSelect)
		{
			num += 2;
		}
		num += extraRogueGainEntrys_.CalculateSize(_repeated_extraRogueGainEntrys_codec);
		if (rogueViewPackage_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueViewPackage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeChooseDataResultResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		errorParams_.Add((IEnumerable<string>)other.errorParams_);
		if (other.roguelikeChooseDataNotify_ != null)
		{
			if (roguelikeChooseDataNotify_ == null)
			{
				RoguelikeChooseDataNotify = new RoguelikeChooseDataNotify();
			}
			RoguelikeChooseDataNotify.MergeFrom(other.RoguelikeChooseDataNotify);
		}
		rogueGainEntryList_.Add((IEnumerable<RogueGainEntry>)other.rogueGainEntryList_);
		if (other.IsSelect)
		{
			IsSelect = other.IsSelect;
		}
		extraRogueGainEntrys_.Add((IEnumerable<RogueGainEntry>)other.extraRogueGainEntrys_);
		if (other.rogueViewPackage_ != null)
		{
			if (rogueViewPackage_ == null)
			{
				RogueViewPackage = new RogueViewPackage();
			}
			RogueViewPackage.MergeFrom(other.RogueViewPackage);
		}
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
			case 10u:
				extraRogueGainEntrys_.AddEntriesFrom(ref input, _repeated_extraRogueGainEntrys_codec);
				break;
			case 16u:
				IsSelect = input.ReadBool();
				break;
			case 50u:
				if (rogueViewPackage_ == null)
				{
					RogueViewPackage = new RogueViewPackage();
				}
				input.ReadMessage((IMessage)(object)RogueViewPackage);
				break;
			case 66u:
				errorParams_.AddEntriesFrom(ref input, _repeated_errorParams_codec);
				break;
			case 106u:
				rogueGainEntryList_.AddEntriesFrom(ref input, _repeated_rogueGainEntryList_codec);
				break;
			case 114u:
				if (roguelikeChooseDataNotify_ == null)
				{
					RoguelikeChooseDataNotify = new RoguelikeChooseDataNotify();
				}
				input.ReadMessage((IMessage)(object)RoguelikeChooseDataNotify);
				break;
			case 120u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
