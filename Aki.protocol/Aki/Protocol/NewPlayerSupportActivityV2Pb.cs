using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewPlayerSupportActivityV2Pb : IMessage<NewPlayerSupportActivityV2Pb>, IMessage, IEquatable<NewPlayerSupportActivityV2Pb>, IDeepCloneable<NewPlayerSupportActivityV2Pb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TrialRoleInfoListFieldNumber = 1;

	private static readonly FieldCodec<NewTrialRoleInfo> _repeated_trialRoleInfoList_codec = FieldCodec.ForMessage<NewTrialRoleInfo>(10u, NewTrialRoleInfo.Parser);

	private readonly RepeatedField<NewTrialRoleInfo> trialRoleInfoList_ = new RepeatedField<NewTrialRoleInfo>();

	public const int CurUseTrialRoleIdFieldNumber = 3;

	private int curUseTrialRoleId_;

	public const int CurUseRoleInfoFieldNumber = 4;

	private roleInfo curUseRoleInfo_;

	public const int DeduplicateGachaRoleIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_deduplicateGachaRoleIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> deduplicateGachaRoleIds_ = new RepeatedField<int>();

	public const int NbWeekCardEndShowTimeFieldNumber = 6;

	private long nbWeekCardEndShowTime_;

	public const int NbGiftPackEndShowTimeFieldNumber = 7;

	private long nbGiftPackEndShowTime_;

	public const int NbGachaEndShowTimeFieldNumber = 8;

	private long nbGachaEndShowTime_;

	public const int NbLivenessEndShowTimeFieldNumber = 9;

	private long nbLivenessEndShowTime_;

	public const int NewPlayerPoolFinalGachaRoleIdFieldNumber = 10;

	private int newPlayerPoolFinalGachaRoleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NewTrialRoleInfo> TrialRoleInfoList => trialRoleInfoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurUseTrialRoleId
	{
		get
		{
			return curUseTrialRoleId_;
		}
		set
		{
			curUseTrialRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public roleInfo CurUseRoleInfo
	{
		get
		{
			return curUseRoleInfo_;
		}
		set
		{
			curUseRoleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DeduplicateGachaRoleIds => deduplicateGachaRoleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NbWeekCardEndShowTime
	{
		get
		{
			return nbWeekCardEndShowTime_;
		}
		set
		{
			nbWeekCardEndShowTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NbGiftPackEndShowTime
	{
		get
		{
			return nbGiftPackEndShowTime_;
		}
		set
		{
			nbGiftPackEndShowTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NbGachaEndShowTime
	{
		get
		{
			return nbGachaEndShowTime_;
		}
		set
		{
			nbGachaEndShowTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NbLivenessEndShowTime
	{
		get
		{
			return nbLivenessEndShowTime_;
		}
		set
		{
			nbLivenessEndShowTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NewPlayerPoolFinalGachaRoleId
	{
		get
		{
			return newPlayerPoolFinalGachaRoleId_;
		}
		set
		{
			newPlayerPoolFinalGachaRoleId_ = value;
		}
	}

	public static NewPlayerSupportActivityV2Pb Create()
	{
		return new NewPlayerSupportActivityV2Pb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportActivityV2Pb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportActivityV2Pb(NewPlayerSupportActivityV2Pb other)
		: this()
	{
		trialRoleInfoList_ = other.trialRoleInfoList_.Clone();
		curUseTrialRoleId_ = other.curUseTrialRoleId_;
		curUseRoleInfo_ = ((other.curUseRoleInfo_ != null) ? other.curUseRoleInfo_.Clone() : null);
		deduplicateGachaRoleIds_ = other.deduplicateGachaRoleIds_.Clone();
		nbWeekCardEndShowTime_ = other.nbWeekCardEndShowTime_;
		nbGiftPackEndShowTime_ = other.nbGiftPackEndShowTime_;
		nbGachaEndShowTime_ = other.nbGachaEndShowTime_;
		nbLivenessEndShowTime_ = other.nbLivenessEndShowTime_;
		newPlayerPoolFinalGachaRoleId_ = other.newPlayerPoolFinalGachaRoleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportActivityV2Pb Clone()
	{
		return new NewPlayerSupportActivityV2Pb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewPlayerSupportActivityV2Pb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewPlayerSupportActivityV2Pb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!trialRoleInfoList_.Equals(other.trialRoleInfoList_))
		{
			return false;
		}
		if (CurUseTrialRoleId != other.CurUseTrialRoleId)
		{
			return false;
		}
		if (!object.Equals(CurUseRoleInfo, other.CurUseRoleInfo))
		{
			return false;
		}
		if (!deduplicateGachaRoleIds_.Equals(other.deduplicateGachaRoleIds_))
		{
			return false;
		}
		if (NbWeekCardEndShowTime != other.NbWeekCardEndShowTime)
		{
			return false;
		}
		if (NbGiftPackEndShowTime != other.NbGiftPackEndShowTime)
		{
			return false;
		}
		if (NbGachaEndShowTime != other.NbGachaEndShowTime)
		{
			return false;
		}
		if (NbLivenessEndShowTime != other.NbLivenessEndShowTime)
		{
			return false;
		}
		if (NewPlayerPoolFinalGachaRoleId != other.NewPlayerPoolFinalGachaRoleId)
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
		num ^= ((object)trialRoleInfoList_).GetHashCode();
		if (CurUseTrialRoleId != 0)
		{
			num ^= CurUseTrialRoleId.GetHashCode();
		}
		if (curUseRoleInfo_ != null)
		{
			num ^= CurUseRoleInfo.GetHashCode();
		}
		num ^= ((object)deduplicateGachaRoleIds_).GetHashCode();
		if (NbWeekCardEndShowTime != 0L)
		{
			num ^= NbWeekCardEndShowTime.GetHashCode();
		}
		if (NbGiftPackEndShowTime != 0L)
		{
			num ^= NbGiftPackEndShowTime.GetHashCode();
		}
		if (NbGachaEndShowTime != 0L)
		{
			num ^= NbGachaEndShowTime.GetHashCode();
		}
		if (NbLivenessEndShowTime != 0L)
		{
			num ^= NbLivenessEndShowTime.GetHashCode();
		}
		if (NewPlayerPoolFinalGachaRoleId != 0)
		{
			num ^= NewPlayerPoolFinalGachaRoleId.GetHashCode();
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
		trialRoleInfoList_.WriteTo(ref output, _repeated_trialRoleInfoList_codec);
		if (CurUseTrialRoleId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CurUseTrialRoleId);
		}
		if (curUseRoleInfo_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)CurUseRoleInfo);
		}
		deduplicateGachaRoleIds_.WriteTo(ref output, _repeated_deduplicateGachaRoleIds_codec);
		if (NbWeekCardEndShowTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(NbWeekCardEndShowTime);
		}
		if (NbGiftPackEndShowTime != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(NbGiftPackEndShowTime);
		}
		if (NbGachaEndShowTime != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(NbGachaEndShowTime);
		}
		if (NbLivenessEndShowTime != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(NbLivenessEndShowTime);
		}
		if (NewPlayerPoolFinalGachaRoleId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(NewPlayerPoolFinalGachaRoleId);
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
		num += trialRoleInfoList_.CalculateSize(_repeated_trialRoleInfoList_codec);
		if (CurUseTrialRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurUseTrialRoleId);
		}
		if (curUseRoleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CurUseRoleInfo);
		}
		num += deduplicateGachaRoleIds_.CalculateSize(_repeated_deduplicateGachaRoleIds_codec);
		if (NbWeekCardEndShowTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NbWeekCardEndShowTime);
		}
		if (NbGiftPackEndShowTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NbGiftPackEndShowTime);
		}
		if (NbGachaEndShowTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NbGachaEndShowTime);
		}
		if (NbLivenessEndShowTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NbLivenessEndShowTime);
		}
		if (NewPlayerPoolFinalGachaRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewPlayerPoolFinalGachaRoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewPlayerSupportActivityV2Pb other)
	{
		if (other == null)
		{
			return;
		}
		trialRoleInfoList_.Add((IEnumerable<NewTrialRoleInfo>)other.trialRoleInfoList_);
		if (other.CurUseTrialRoleId != 0)
		{
			CurUseTrialRoleId = other.CurUseTrialRoleId;
		}
		if (other.curUseRoleInfo_ != null)
		{
			if (curUseRoleInfo_ == null)
			{
				CurUseRoleInfo = new roleInfo();
			}
			CurUseRoleInfo.MergeFrom(other.CurUseRoleInfo);
		}
		deduplicateGachaRoleIds_.Add((IEnumerable<int>)other.deduplicateGachaRoleIds_);
		if (other.NbWeekCardEndShowTime != 0L)
		{
			NbWeekCardEndShowTime = other.NbWeekCardEndShowTime;
		}
		if (other.NbGiftPackEndShowTime != 0L)
		{
			NbGiftPackEndShowTime = other.NbGiftPackEndShowTime;
		}
		if (other.NbGachaEndShowTime != 0L)
		{
			NbGachaEndShowTime = other.NbGachaEndShowTime;
		}
		if (other.NbLivenessEndShowTime != 0L)
		{
			NbLivenessEndShowTime = other.NbLivenessEndShowTime;
		}
		if (other.NewPlayerPoolFinalGachaRoleId != 0)
		{
			NewPlayerPoolFinalGachaRoleId = other.NewPlayerPoolFinalGachaRoleId;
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
				trialRoleInfoList_.AddEntriesFrom(ref input, _repeated_trialRoleInfoList_codec);
				break;
			case 24u:
				CurUseTrialRoleId = input.ReadInt32();
				break;
			case 34u:
				if (curUseRoleInfo_ == null)
				{
					CurUseRoleInfo = new roleInfo();
				}
				input.ReadMessage((IMessage)(object)CurUseRoleInfo);
				break;
			case 40u:
			case 42u:
				deduplicateGachaRoleIds_.AddEntriesFrom(ref input, _repeated_deduplicateGachaRoleIds_codec);
				break;
			case 48u:
				NbWeekCardEndShowTime = input.ReadInt64();
				break;
			case 56u:
				NbGiftPackEndShowTime = input.ReadInt64();
				break;
			case 64u:
				NbGachaEndShowTime = input.ReadInt64();
				break;
			case 72u:
				NbLivenessEndShowTime = input.ReadInt64();
				break;
			case 80u:
				NewPlayerPoolFinalGachaRoleId = input.ReadInt32();
				break;
			}
		}
	}
}
