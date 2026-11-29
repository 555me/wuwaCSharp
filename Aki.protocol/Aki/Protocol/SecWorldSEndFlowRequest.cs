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

	public const int LogIdFieldNumber = 92;

	private long logId_;

	public const int ClientEndTimeFieldNumber = 42;

	private string clientEndTime_ = "";

	public const int RoundTimeUseFieldNumber = 250;

	private int roundTimeUse_;

	public const int SpeedMaxFieldNumber = 34;

	private int speedMax_;

	public const int SpeedMinFieldNumber = 55;

	private int speedMin_;

	public const int SprintMaxFieldNumber = 199;

	private int sprintMax_;

	public const int SprintMinFieldNumber = 60;

	private int sprintMin_;

	public const int SpeedAvgFieldNumber = 198;

	private int speedAvg_;

	public const int PSReplyTotalFieldNumber = 1;

	private long pSReplyTotal_;

	public const int PSCostTotalFieldNumber = 50;

	private long pSCostTotal_;

	public const int PSReplySpeedMaxFieldNumber = 33;

	private int pSReplySpeedMax_;

	public const int PSReplySpeedMinFieldNumber = 62;

	private int pSReplySpeedMin_;

	public const int PSUseCountFieldNumber = 242;

	private int pSUseCount_;

	public const int PSUseNumMaxFieldNumber = 169;

	private int pSUseNumMax_;

	public const int PSUseNumMinFieldNumber = 160;

	private int pSUseNumMin_;

	public const int ItemGetCountFieldNumber = 10;

	private int itemGetCount_;

	public const int ItemGetDistanceMaxFieldNumber = 124;

	private int itemGetDistanceMax_;

	public const int ItemGetDistanceMinFieldNumber = 213;

	private int itemGetDistanceMin_;

	public const int ComboMaxFieldNumber = 80;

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
		if (PSReplyTotal != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(PSReplyTotal);
		}
		if (ItemGetCount != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(ItemGetCount);
		}
		if (PSReplySpeedMax != 0)
		{
			output.WriteRawTag((byte)136, (byte)2);
			output.WriteInt32(PSReplySpeedMax);
		}
		if (SpeedMax != 0)
		{
			output.WriteRawTag((byte)144, (byte)2);
			output.WriteInt32(SpeedMax);
		}
		if (ClientEndTime.Length != 0)
		{
			output.WriteRawTag((byte)210, (byte)2);
			output.WriteString(ClientEndTime);
		}
		if (PSCostTotal != 0L)
		{
			output.WriteRawTag((byte)144, (byte)3);
			output.WriteInt64(PSCostTotal);
		}
		if (SpeedMin != 0)
		{
			output.WriteRawTag((byte)184, (byte)3);
			output.WriteInt32(SpeedMin);
		}
		if (SprintMin != 0)
		{
			output.WriteRawTag((byte)224, (byte)3);
			output.WriteInt32(SprintMin);
		}
		if (PSReplySpeedMin != 0)
		{
			output.WriteRawTag((byte)240, (byte)3);
			output.WriteInt32(PSReplySpeedMin);
		}
		if (ComboMax != 0)
		{
			output.WriteRawTag((byte)128, (byte)5);
			output.WriteInt32(ComboMax);
		}
		if (LogId != 0L)
		{
			output.WriteRawTag((byte)224, (byte)5);
			output.WriteInt64(LogId);
		}
		if (ItemGetDistanceMax != 0)
		{
			output.WriteRawTag((byte)224, (byte)7);
			output.WriteInt32(ItemGetDistanceMax);
		}
		if (PSUseNumMin != 0)
		{
			output.WriteRawTag((byte)128, (byte)10);
			output.WriteInt32(PSUseNumMin);
		}
		if (PSUseNumMax != 0)
		{
			output.WriteRawTag((byte)200, (byte)10);
			output.WriteInt32(PSUseNumMax);
		}
		if (SpeedAvg != 0)
		{
			output.WriteRawTag((byte)176, (byte)12);
			output.WriteInt32(SpeedAvg);
		}
		if (SprintMax != 0)
		{
			output.WriteRawTag((byte)184, (byte)12);
			output.WriteInt32(SprintMax);
		}
		if (ItemGetDistanceMin != 0)
		{
			output.WriteRawTag((byte)168, (byte)13);
			output.WriteInt32(ItemGetDistanceMin);
		}
		if (PSUseCount != 0)
		{
			output.WriteRawTag((byte)144, (byte)15);
			output.WriteInt32(PSUseCount);
		}
		if (RoundTimeUse != 0)
		{
			output.WriteRawTag((byte)208, (byte)15);
			output.WriteInt32(RoundTimeUse);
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
			num += 2 + CodedOutputStream.ComputeInt32Size(SprintMax);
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
			num += 1 + CodedOutputStream.ComputeInt64Size(PSReplyTotal);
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
			num += 2 + CodedOutputStream.ComputeInt32Size(PSUseNumMin);
		}
		if (ItemGetCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemGetCount);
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
			num += 2 + CodedOutputStream.ComputeInt32Size(ComboMax);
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
				PSReplyTotal = input.ReadInt64();
				break;
			case 80u:
				ItemGetCount = input.ReadInt32();
				break;
			case 264u:
				PSReplySpeedMax = input.ReadInt32();
				break;
			case 272u:
				SpeedMax = input.ReadInt32();
				break;
			case 338u:
				ClientEndTime = input.ReadString();
				break;
			case 400u:
				PSCostTotal = input.ReadInt64();
				break;
			case 440u:
				SpeedMin = input.ReadInt32();
				break;
			case 480u:
				SprintMin = input.ReadInt32();
				break;
			case 496u:
				PSReplySpeedMin = input.ReadInt32();
				break;
			case 640u:
				ComboMax = input.ReadInt32();
				break;
			case 736u:
				LogId = input.ReadInt64();
				break;
			case 992u:
				ItemGetDistanceMax = input.ReadInt32();
				break;
			case 1280u:
				PSUseNumMin = input.ReadInt32();
				break;
			case 1352u:
				PSUseNumMax = input.ReadInt32();
				break;
			case 1584u:
				SpeedAvg = input.ReadInt32();
				break;
			case 1592u:
				SprintMax = input.ReadInt32();
				break;
			case 1704u:
				ItemGetDistanceMin = input.ReadInt32();
				break;
			case 1936u:
				PSUseCount = input.ReadInt32();
				break;
			case 2000u:
				RoundTimeUse = input.ReadInt32();
				break;
			}
		}
	}
}
