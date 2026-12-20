using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FloroRanchSettleResponse)]
public sealed class FloroRanchSettleResponse : IMessage<FloroRanchSettleResponse>, IMessage, IEquatable<FloroRanchSettleResponse>, IDeepCloneable<FloroRanchSettleResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 7;

	private ErrorCode errorCode_;

	public const int TechNumFieldNumber = 12;

	private int techNum_;

	public const int AllowedTechUpFieldNumber = 6;

	private bool allowedTechUp_;

	public const int TotalDaysFieldNumber = 10;

	private int totalDays_;

	public const int IsNewMaxDaysFieldNumber = 9;

	private bool isNewMaxDays_;

	public const int TotalCoinFieldNumber = 14;

	private long totalCoin_;

	public const int IsNewMaxCoinFieldNumber = 3;

	private bool isNewMaxCoin_;

	public const int MaxDayCoinFieldNumber = 11;

	private long maxDayCoin_;

	public const int ChampionConfigIdFieldNumber = 1;

	private int championConfigId_;

	public const int ChampionTotalCoinNumFieldNumber = 13;

	private long championTotalCoinNum_;

	public const int WinFieldNumber = 4;

	private bool win_;

	public const int IsUnlimitedFieldNumber = 2;

	private bool isUnlimited_;

	public const int RewardFieldNumber = 5;

	private static readonly FieldCodec<FloroRanchSubInsSettleReward> _repeated_reward_codec = FieldCodec.ForMessage<FloroRanchSubInsSettleReward>(42u, FloroRanchSubInsSettleReward.Parser);

	private readonly RepeatedField<FloroRanchSubInsSettleReward> reward_ = new RepeatedField<FloroRanchSubInsSettleReward>();

	public const int SettleDataFieldNumber = 15;

	private FloroRanchPlaySettleData settleData_;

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
	public int TechNum
	{
		get
		{
			return techNum_;
		}
		set
		{
			techNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AllowedTechUp
	{
		get
		{
			return allowedTechUp_;
		}
		set
		{
			allowedTechUp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalDays
	{
		get
		{
			return totalDays_;
		}
		set
		{
			totalDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNewMaxDays
	{
		get
		{
			return isNewMaxDays_;
		}
		set
		{
			isNewMaxDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TotalCoin
	{
		get
		{
			return totalCoin_;
		}
		set
		{
			totalCoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNewMaxCoin
	{
		get
		{
			return isNewMaxCoin_;
		}
		set
		{
			isNewMaxCoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MaxDayCoin
	{
		get
		{
			return maxDayCoin_;
		}
		set
		{
			maxDayCoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChampionConfigId
	{
		get
		{
			return championConfigId_;
		}
		set
		{
			championConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ChampionTotalCoinNum
	{
		get
		{
			return championTotalCoinNum_;
		}
		set
		{
			championTotalCoinNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Win
	{
		get
		{
			return win_;
		}
		set
		{
			win_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUnlimited
	{
		get
		{
			return isUnlimited_;
		}
		set
		{
			isUnlimited_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroRanchSubInsSettleReward> Reward => reward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlaySettleData SettleData
	{
		get
		{
			return settleData_;
		}
		set
		{
			settleData_ = value;
		}
	}

	public static FloroRanchSettleResponse Create()
	{
		return new FloroRanchSettleResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchSettleResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchSettleResponse(FloroRanchSettleResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		techNum_ = other.techNum_;
		allowedTechUp_ = other.allowedTechUp_;
		totalDays_ = other.totalDays_;
		isNewMaxDays_ = other.isNewMaxDays_;
		totalCoin_ = other.totalCoin_;
		isNewMaxCoin_ = other.isNewMaxCoin_;
		maxDayCoin_ = other.maxDayCoin_;
		championConfigId_ = other.championConfigId_;
		championTotalCoinNum_ = other.championTotalCoinNum_;
		win_ = other.win_;
		isUnlimited_ = other.isUnlimited_;
		reward_ = other.reward_.Clone();
		settleData_ = ((other.settleData_ != null) ? other.settleData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchSettleResponse Clone()
	{
		return new FloroRanchSettleResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchSettleResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchSettleResponse other)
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
		if (TechNum != other.TechNum)
		{
			return false;
		}
		if (AllowedTechUp != other.AllowedTechUp)
		{
			return false;
		}
		if (TotalDays != other.TotalDays)
		{
			return false;
		}
		if (IsNewMaxDays != other.IsNewMaxDays)
		{
			return false;
		}
		if (TotalCoin != other.TotalCoin)
		{
			return false;
		}
		if (IsNewMaxCoin != other.IsNewMaxCoin)
		{
			return false;
		}
		if (MaxDayCoin != other.MaxDayCoin)
		{
			return false;
		}
		if (ChampionConfigId != other.ChampionConfigId)
		{
			return false;
		}
		if (ChampionTotalCoinNum != other.ChampionTotalCoinNum)
		{
			return false;
		}
		if (Win != other.Win)
		{
			return false;
		}
		if (IsUnlimited != other.IsUnlimited)
		{
			return false;
		}
		if (!reward_.Equals(other.reward_))
		{
			return false;
		}
		if (!object.Equals(SettleData, other.SettleData))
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
		if (TechNum != 0)
		{
			num ^= TechNum.GetHashCode();
		}
		if (AllowedTechUp)
		{
			num ^= AllowedTechUp.GetHashCode();
		}
		if (TotalDays != 0)
		{
			num ^= TotalDays.GetHashCode();
		}
		if (IsNewMaxDays)
		{
			num ^= IsNewMaxDays.GetHashCode();
		}
		if (TotalCoin != 0L)
		{
			num ^= TotalCoin.GetHashCode();
		}
		if (IsNewMaxCoin)
		{
			num ^= IsNewMaxCoin.GetHashCode();
		}
		if (MaxDayCoin != 0L)
		{
			num ^= MaxDayCoin.GetHashCode();
		}
		if (ChampionConfigId != 0)
		{
			num ^= ChampionConfigId.GetHashCode();
		}
		if (ChampionTotalCoinNum != 0L)
		{
			num ^= ChampionTotalCoinNum.GetHashCode();
		}
		if (Win)
		{
			num ^= Win.GetHashCode();
		}
		if (IsUnlimited)
		{
			num ^= IsUnlimited.GetHashCode();
		}
		num ^= ((object)reward_).GetHashCode();
		if (settleData_ != null)
		{
			num ^= SettleData.GetHashCode();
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
		if (ChampionConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ChampionConfigId);
		}
		if (IsUnlimited)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsUnlimited);
		}
		if (IsNewMaxCoin)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsNewMaxCoin);
		}
		if (Win)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(Win);
		}
		reward_.WriteTo(ref output, _repeated_reward_codec);
		if (AllowedTechUp)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(AllowedTechUp);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)ErrorCode);
		}
		if (IsNewMaxDays)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsNewMaxDays);
		}
		if (TotalDays != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(TotalDays);
		}
		if (MaxDayCoin != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(MaxDayCoin);
		}
		if (TechNum != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(TechNum);
		}
		if (ChampionTotalCoinNum != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(ChampionTotalCoinNum);
		}
		if (TotalCoin != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(TotalCoin);
		}
		if (settleData_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)SettleData);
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
		if (TechNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TechNum);
		}
		if (AllowedTechUp)
		{
			num += 2;
		}
		if (TotalDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalDays);
		}
		if (IsNewMaxDays)
		{
			num += 2;
		}
		if (TotalCoin != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotalCoin);
		}
		if (IsNewMaxCoin)
		{
			num += 2;
		}
		if (MaxDayCoin != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MaxDayCoin);
		}
		if (ChampionConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChampionConfigId);
		}
		if (ChampionTotalCoinNum != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ChampionTotalCoinNum);
		}
		if (Win)
		{
			num += 2;
		}
		if (IsUnlimited)
		{
			num += 2;
		}
		num += reward_.CalculateSize(_repeated_reward_codec);
		if (settleData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SettleData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchSettleResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.TechNum != 0)
		{
			TechNum = other.TechNum;
		}
		if (other.AllowedTechUp)
		{
			AllowedTechUp = other.AllowedTechUp;
		}
		if (other.TotalDays != 0)
		{
			TotalDays = other.TotalDays;
		}
		if (other.IsNewMaxDays)
		{
			IsNewMaxDays = other.IsNewMaxDays;
		}
		if (other.TotalCoin != 0L)
		{
			TotalCoin = other.TotalCoin;
		}
		if (other.IsNewMaxCoin)
		{
			IsNewMaxCoin = other.IsNewMaxCoin;
		}
		if (other.MaxDayCoin != 0L)
		{
			MaxDayCoin = other.MaxDayCoin;
		}
		if (other.ChampionConfigId != 0)
		{
			ChampionConfigId = other.ChampionConfigId;
		}
		if (other.ChampionTotalCoinNum != 0L)
		{
			ChampionTotalCoinNum = other.ChampionTotalCoinNum;
		}
		if (other.Win)
		{
			Win = other.Win;
		}
		if (other.IsUnlimited)
		{
			IsUnlimited = other.IsUnlimited;
		}
		reward_.Add((IEnumerable<FloroRanchSubInsSettleReward>)other.reward_);
		if (other.settleData_ != null)
		{
			if (settleData_ == null)
			{
				SettleData = new FloroRanchPlaySettleData();
			}
			SettleData.MergeFrom(other.SettleData);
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
			case 8u:
				ChampionConfigId = input.ReadInt32();
				break;
			case 16u:
				IsUnlimited = input.ReadBool();
				break;
			case 24u:
				IsNewMaxCoin = input.ReadBool();
				break;
			case 32u:
				Win = input.ReadBool();
				break;
			case 42u:
				reward_.AddEntriesFrom(ref input, _repeated_reward_codec);
				break;
			case 48u:
				AllowedTechUp = input.ReadBool();
				break;
			case 56u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 72u:
				IsNewMaxDays = input.ReadBool();
				break;
			case 80u:
				TotalDays = input.ReadInt32();
				break;
			case 88u:
				MaxDayCoin = input.ReadInt64();
				break;
			case 96u:
				TechNum = input.ReadInt32();
				break;
			case 104u:
				ChampionTotalCoinNum = input.ReadInt64();
				break;
			case 112u:
				TotalCoin = input.ReadInt64();
				break;
			case 122u:
				if (settleData_ == null)
				{
					SettleData = new FloroRanchPlaySettleData();
				}
				input.ReadMessage((IMessage)(object)SettleData);
				break;
			}
		}
	}
}
