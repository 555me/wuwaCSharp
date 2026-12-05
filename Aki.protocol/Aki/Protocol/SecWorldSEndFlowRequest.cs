using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SecWorldSEndFlowRequest)]
public sealed class SecWorldSEndFlowRequest : IMessage<SecWorldSEndFlowRequest>, IMessage, IEquatable<SecWorldSEndFlowRequest>, IDeepCloneable<SecWorldSEndFlowRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LogIdFieldNumber = 121;

	private long logId_;

	public const int ClientEndTimeFieldNumber = 58;

	private string clientEndTime_ = "";

	public const int RoundTimeUseFieldNumber = 23;

	private int roundTimeUse_;

	public const int SpeedMaxFieldNumber = 163;

	private int speedMax_;

	public const int SpeedMinFieldNumber = 110;

	private int speedMin_;

	public const int SprintMaxFieldNumber = 1;

	private int sprintMax_;

	public const int SprintMinFieldNumber = 207;

	private int sprintMin_;

	public const int SpeedAvgFieldNumber = 148;

	private int speedAvg_;

	public const int PSReplyTotalFieldNumber = 135;

	private long pSReplyTotal_;

	public const int PSCostTotalFieldNumber = 147;

	private long pSCostTotal_;

	public const int PSReplySpeedMaxFieldNumber = 180;

	private int pSReplySpeedMax_;

	public const int PSReplySpeedMinFieldNumber = 173;

	private int pSReplySpeedMin_;

	public const int PSUseCountFieldNumber = 124;

	private int pSUseCount_;

	public const int PSUseNumMaxFieldNumber = 93;

	private int pSUseNumMax_;

	public const int PSUseNumMinFieldNumber = 5;

	private int pSUseNumMin_;

	public const int ItemGetCountFieldNumber = 130;

	private int itemGetCount_;

	public const int ItemGetDistanceMaxFieldNumber = 167;

	private int itemGetDistanceMax_;

	public const int ItemGetDistanceMinFieldNumber = 104;

	private int itemGetDistanceMin_;

	public const int ComboMaxFieldNumber = 7;

	private int comboMax_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LogId
	{
		get
		{
			return logId_;
		}
		set
		{
			logId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ClientEndTime
	{
		get
		{
			return clientEndTime_;
		}
		set
		{
			clientEndTime_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundTimeUse
	{
		get
		{
			return roundTimeUse_;
		}
		set
		{
			roundTimeUse_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpeedMax
	{
		get
		{
			return speedMax_;
		}
		set
		{
			speedMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpeedMin
	{
		get
		{
			return speedMin_;
		}
		set
		{
			speedMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SprintMax
	{
		get
		{
			return sprintMax_;
		}
		set
		{
			sprintMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SprintMin
	{
		get
		{
			return sprintMin_;
		}
		set
		{
			sprintMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpeedAvg
	{
		get
		{
			return speedAvg_;
		}
		set
		{
			speedAvg_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PSReplyTotal
	{
		get
		{
			return pSReplyTotal_;
		}
		set
		{
			pSReplyTotal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PSCostTotal
	{
		get
		{
			return pSCostTotal_;
		}
		set
		{
			pSCostTotal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PSReplySpeedMax
	{
		get
		{
			return pSReplySpeedMax_;
		}
		set
		{
			pSReplySpeedMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PSReplySpeedMin
	{
		get
		{
			return pSReplySpeedMin_;
		}
		set
		{
			pSReplySpeedMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PSUseCount
	{
		get
		{
			return pSUseCount_;
		}
		set
		{
			pSUseCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PSUseNumMax
	{
		get
		{
			return pSUseNumMax_;
		}
		set
		{
			pSUseNumMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PSUseNumMin
	{
		get
		{
			return pSUseNumMin_;
		}
		set
		{
			pSUseNumMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemGetCount
	{
		get
		{
			return itemGetCount_;
		}
		set
		{
			itemGetCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemGetDistanceMax
	{
		get
		{
			return itemGetDistanceMax_;
		}
		set
		{
			itemGetDistanceMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemGetDistanceMin
	{
		get
		{
			return itemGetDistanceMin_;
		}
		set
		{
			itemGetDistanceMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ComboMax
	{
		get
		{
			return comboMax_;
		}
		set
		{
			comboMax_ = value;
		}
	}

	public static SecWorldSEndFlowRequest Create()
	{
		return new SecWorldSEndFlowRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecWorldSEndFlowRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecWorldSEndFlowRequest(SecWorldSEndFlowRequest other)
		: this()
	{
		logId_ = other.logId_;
		clientEndTime_ = other.clientEndTime_;
		roundTimeUse_ = other.roundTimeUse_;
		speedMax_ = other.speedMax_;
		speedMin_ = other.speedMin_;
		sprintMax_ = other.sprintMax_;
		sprintMin_ = other.sprintMin_;
		speedAvg_ = other.speedAvg_;
		pSReplyTotal_ = other.pSReplyTotal_;
		pSCostTotal_ = other.pSCostTotal_;
		pSReplySpeedMax_ = other.pSReplySpeedMax_;
		pSReplySpeedMin_ = other.pSReplySpeedMin_;
		pSUseCount_ = other.pSUseCount_;
		pSUseNumMax_ = other.pSUseNumMax_;
		pSUseNumMin_ = other.pSUseNumMin_;
		itemGetCount_ = other.itemGetCount_;
		itemGetDistanceMax_ = other.itemGetDistanceMax_;
		itemGetDistanceMin_ = other.itemGetDistanceMin_;
		comboMax_ = other.comboMax_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecWorldSEndFlowRequest Clone()
	{
		return new SecWorldSEndFlowRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SecWorldSEndFlowRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SecWorldSEndFlowRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LogId != other.LogId)
		{
			return false;
		}
		if (ClientEndTime != other.ClientEndTime)
		{
			return false;
		}
		if (RoundTimeUse != other.RoundTimeUse)
		{
			return false;
		}
		if (SpeedMax != other.SpeedMax)
		{
			return false;
		}
		if (SpeedMin != other.SpeedMin)
		{
			return false;
		}
		if (SprintMax != other.SprintMax)
		{
			return false;
		}
		if (SprintMin != other.SprintMin)
		{
			return false;
		}
		if (SpeedAvg != other.SpeedAvg)
		{
			return false;
		}
		if (PSReplyTotal != other.PSReplyTotal)
		{
			return false;
		}
		if (PSCostTotal != other.PSCostTotal)
		{
			return false;
		}
		if (PSReplySpeedMax != other.PSReplySpeedMax)
		{
			return false;
		}
		if (PSReplySpeedMin != other.PSReplySpeedMin)
		{
			return false;
		}
		if (PSUseCount != other.PSUseCount)
		{
			return false;
		}
		if (PSUseNumMax != other.PSUseNumMax)
		{
			return false;
		}
		if (PSUseNumMin != other.PSUseNumMin)
		{
			return false;
		}
		if (ItemGetCount != other.ItemGetCount)
		{
			return false;
		}
		if (ItemGetDistanceMax != other.ItemGetDistanceMax)
		{
			return false;
		}
		if (ItemGetDistanceMin != other.ItemGetDistanceMin)
		{
			return false;
		}
		if (ComboMax != other.ComboMax)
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
		if (LogId != 0L)
		{
			num ^= LogId.GetHashCode();
		}
		if (ClientEndTime.Length != 0)
		{
			num ^= ClientEndTime.GetHashCode();
		}
		if (RoundTimeUse != 0)
		{
			num ^= RoundTimeUse.GetHashCode();
		}
		if (SpeedMax != 0)
		{
			num ^= SpeedMax.GetHashCode();
		}
		if (SpeedMin != 0)
		{
			num ^= SpeedMin.GetHashCode();
		}
		if (SprintMax != 0)
		{
			num ^= SprintMax.GetHashCode();
		}
		if (SprintMin != 0)
		{
			num ^= SprintMin.GetHashCode();
		}
		if (SpeedAvg != 0)
		{
			num ^= SpeedAvg.GetHashCode();
		}
		if (PSReplyTotal != 0L)
		{
			num ^= PSReplyTotal.GetHashCode();
		}
		if (PSCostTotal != 0L)
		{
			num ^= PSCostTotal.GetHashCode();
		}
		if (PSReplySpeedMax != 0)
		{
			num ^= PSReplySpeedMax.GetHashCode();
		}
		if (PSReplySpeedMin != 0)
		{
			num ^= PSReplySpeedMin.GetHashCode();
		}
		if (PSUseCount != 0)
		{
			num ^= PSUseCount.GetHashCode();
		}
		if (PSUseNumMax != 0)
		{
			num ^= PSUseNumMax.GetHashCode();
		}
		if (PSUseNumMin != 0)
		{
			num ^= PSUseNumMin.GetHashCode();
		}
		if (ItemGetCount != 0)
		{
			num ^= ItemGetCount.GetHashCode();
		}
		if (ItemGetDistanceMax != 0)
		{
			num ^= ItemGetDistanceMax.GetHashCode();
		}
		if (ItemGetDistanceMin != 0)
		{
			num ^= ItemGetDistanceMin.GetHashCode();
		}
		if (ComboMax != 0)
		{
			num ^= ComboMax.GetHashCode();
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
		if (SprintMax != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SprintMax);
		}
		if (PSUseNumMin != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(PSUseNumMin);
		}
		if (ComboMax != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ComboMax);
		}
		if (RoundTimeUse != 0)
		{
			output.WriteRawTag((byte)184, (byte)1);
			output.WriteInt32(RoundTimeUse);
		}
		if (ClientEndTime.Length != 0)
		{
			output.WriteRawTag((byte)210, (byte)3);
			output.WriteString(ClientEndTime);
		}
		if (PSUseNumMax != 0)
		{
			output.WriteRawTag((byte)232, (byte)5);
			output.WriteInt32(PSUseNumMax);
		}
		if (ItemGetDistanceMin != 0)
		{
			output.WriteRawTag((byte)192, (byte)6);
			output.WriteInt32(ItemGetDistanceMin);
		}
		if (SpeedMin != 0)
		{
			output.WriteRawTag((byte)240, (byte)6);
			output.WriteInt32(SpeedMin);
		}
		if (LogId != 0L)
		{
			output.WriteRawTag((byte)200, (byte)7);
			output.WriteInt64(LogId);
		}
		if (PSUseCount != 0)
		{
			output.WriteRawTag((byte)224, (byte)7);
			output.WriteInt32(PSUseCount);
		}
		if (ItemGetCount != 0)
		{
			output.WriteRawTag((byte)144, (byte)8);
			output.WriteInt32(ItemGetCount);
		}
		if (PSReplyTotal != 0L)
		{
			output.WriteRawTag((byte)184, (byte)8);
			output.WriteInt64(PSReplyTotal);
		}
		if (PSCostTotal != 0L)
		{
			output.WriteRawTag((byte)152, (byte)9);
			output.WriteInt64(PSCostTotal);
		}
		if (SpeedAvg != 0)
		{
			output.WriteRawTag((byte)160, (byte)9);
			output.WriteInt32(SpeedAvg);
		}
		if (SpeedMax != 0)
		{
			output.WriteRawTag((byte)152, (byte)10);
			output.WriteInt32(SpeedMax);
		}
		if (ItemGetDistanceMax != 0)
		{
			output.WriteRawTag((byte)184, (byte)10);
			output.WriteInt32(ItemGetDistanceMax);
		}
		if (PSReplySpeedMin != 0)
		{
			output.WriteRawTag((byte)232, (byte)10);
			output.WriteInt32(PSReplySpeedMin);
		}
		if (PSReplySpeedMax != 0)
		{
			output.WriteRawTag((byte)160, (byte)11);
			output.WriteInt32(PSReplySpeedMax);
		}
		if (SprintMin != 0)
		{
			output.WriteRawTag((byte)248, (byte)12);
			output.WriteInt32(SprintMin);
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
		if (LogId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LogId);
		}
		if (ClientEndTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ClientEndTime);
		}
		if (RoundTimeUse != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoundTimeUse);
		}
		if (SpeedMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SpeedMax);
		}
		if (SpeedMin != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SpeedMin);
		}
		if (SprintMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SprintMax);
		}
		if (SprintMin != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SprintMin);
		}
		if (SpeedAvg != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SpeedAvg);
		}
		if (PSReplyTotal != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(PSReplyTotal);
		}
		if (PSCostTotal != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(PSCostTotal);
		}
		if (PSReplySpeedMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PSReplySpeedMax);
		}
		if (PSReplySpeedMin != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PSReplySpeedMin);
		}
		if (PSUseCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PSUseCount);
		}
		if (PSUseNumMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PSUseNumMax);
		}
		if (PSUseNumMin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PSUseNumMin);
		}
		if (ItemGetCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ItemGetCount);
		}
		if (ItemGetDistanceMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ItemGetDistanceMax);
		}
		if (ItemGetDistanceMin != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ItemGetDistanceMin);
		}
		if (ComboMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ComboMax);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SecWorldSEndFlowRequest other)
	{
		if (other != null)
		{
			if (other.LogId != 0L)
			{
				LogId = other.LogId;
			}
			if (other.ClientEndTime.Length != 0)
			{
				ClientEndTime = other.ClientEndTime;
			}
			if (other.RoundTimeUse != 0)
			{
				RoundTimeUse = other.RoundTimeUse;
			}
			if (other.SpeedMax != 0)
			{
				SpeedMax = other.SpeedMax;
			}
			if (other.SpeedMin != 0)
			{
				SpeedMin = other.SpeedMin;
			}
			if (other.SprintMax != 0)
			{
				SprintMax = other.SprintMax;
			}
			if (other.SprintMin != 0)
			{
				SprintMin = other.SprintMin;
			}
			if (other.SpeedAvg != 0)
			{
				SpeedAvg = other.SpeedAvg;
			}
			if (other.PSReplyTotal != 0L)
			{
				PSReplyTotal = other.PSReplyTotal;
			}
			if (other.PSCostTotal != 0L)
			{
				PSCostTotal = other.PSCostTotal;
			}
			if (other.PSReplySpeedMax != 0)
			{
				PSReplySpeedMax = other.PSReplySpeedMax;
			}
			if (other.PSReplySpeedMin != 0)
			{
				PSReplySpeedMin = other.PSReplySpeedMin;
			}
			if (other.PSUseCount != 0)
			{
				PSUseCount = other.PSUseCount;
			}
			if (other.PSUseNumMax != 0)
			{
				PSUseNumMax = other.PSUseNumMax;
			}
			if (other.PSUseNumMin != 0)
			{
				PSUseNumMin = other.PSUseNumMin;
			}
			if (other.ItemGetCount != 0)
			{
				ItemGetCount = other.ItemGetCount;
			}
			if (other.ItemGetDistanceMax != 0)
			{
				ItemGetDistanceMax = other.ItemGetDistanceMax;
			}
			if (other.ItemGetDistanceMin != 0)
			{
				ItemGetDistanceMin = other.ItemGetDistanceMin;
			}
			if (other.ComboMax != 0)
			{
				ComboMax = other.ComboMax;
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
				SprintMax = input.ReadInt32();
				break;
			case 40u:
				PSUseNumMin = input.ReadInt32();
				break;
			case 56u:
				ComboMax = input.ReadInt32();
				break;
			case 184u:
				RoundTimeUse = input.ReadInt32();
				break;
			case 466u:
				ClientEndTime = input.ReadString();
				break;
			case 744u:
				PSUseNumMax = input.ReadInt32();
				break;
			case 832u:
				ItemGetDistanceMin = input.ReadInt32();
				break;
			case 880u:
				SpeedMin = input.ReadInt32();
				break;
			case 968u:
				LogId = input.ReadInt64();
				break;
			case 992u:
				PSUseCount = input.ReadInt32();
				break;
			case 1040u:
				ItemGetCount = input.ReadInt32();
				break;
			case 1080u:
				PSReplyTotal = input.ReadInt64();
				break;
			case 1176u:
				PSCostTotal = input.ReadInt64();
				break;
			case 1184u:
				SpeedAvg = input.ReadInt32();
				break;
			case 1304u:
				SpeedMax = input.ReadInt32();
				break;
			case 1336u:
				ItemGetDistanceMax = input.ReadInt32();
				break;
			case 1384u:
				PSReplySpeedMin = input.ReadInt32();
				break;
			case 1440u:
				PSReplySpeedMax = input.ReadInt32();
				break;
			case 1656u:
				SprintMin = input.ReadInt32();
				break;
			}
		}
	}
}
