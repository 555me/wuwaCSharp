using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SecWorldInfoFlowRequest)]
public sealed class SecWorldInfoFlowRequest : IMessage<SecWorldInfoFlowRequest>, IMessage, IEquatable<SecWorldInfoFlowRequest>, IDeepCloneable<SecWorldInfoFlowRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LogIdFieldNumber = 128;

	private long logId_;

	public const int ClientTimeFieldNumber = 120;

	private string clientTime_ = "";

	public const int SpeedMaxFieldNumber = 24;

	private int speedMax_;

	public const int SpeedMinFieldNumber = 77;

	private int speedMin_;

	public const int SprintMaxFieldNumber = 166;

	private int sprintMax_;

	public const int SprintMinFieldNumber = 21;

	private int sprintMin_;

	public const int SpeedAvgFieldNumber = 245;

	private int speedAvg_;

	public const int PSReplyTotalFieldNumber = 200;

	private int pSReplyTotal_;

	public const int PSCostTotalFieldNumber = 84;

	private int pSCostTotal_;

	public const int PSReplySpeedMaxFieldNumber = 139;

	private int pSReplySpeedMax_;

	public const int PSReplySpeedMinFieldNumber = 188;

	private int pSReplySpeedMin_;

	public const int PSUseCountFieldNumber = 145;

	private int pSUseCount_;

	public const int PSUseNumMaxFieldNumber = 150;

	private int pSUseNumMax_;

	public const int PSUseNumMinFieldNumber = 230;

	private int pSUseNumMin_;

	public const int ItemGetCountFieldNumber = 83;

	private int itemGetCount_;

	public const int ItemGetDistanceMaxFieldNumber = 236;

	private int itemGetDistanceMax_;

	public const int ItemGetDistanceMinFieldNumber = 93;

	private int itemGetDistanceMin_;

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
	public string ClientTime
	{
		get
		{
			return clientTime_;
		}
		set
		{
			clientTime_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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
	public int PSReplyTotal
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
	public int PSCostTotal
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

	public static SecWorldInfoFlowRequest Create()
	{
		return new SecWorldInfoFlowRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecWorldInfoFlowRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecWorldInfoFlowRequest(SecWorldInfoFlowRequest other)
		: this()
	{
		logId_ = other.logId_;
		clientTime_ = other.clientTime_;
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
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecWorldInfoFlowRequest Clone()
	{
		return new SecWorldInfoFlowRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SecWorldInfoFlowRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SecWorldInfoFlowRequest other)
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
		if (ClientTime != other.ClientTime)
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
		if (ClientTime.Length != 0)
		{
			num ^= ClientTime.GetHashCode();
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
		if (PSReplyTotal != 0)
		{
			num ^= PSReplyTotal.GetHashCode();
		}
		if (PSCostTotal != 0)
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
		if (SprintMin != 0)
		{
			output.WriteRawTag((byte)168, (byte)1);
			output.WriteInt32(SprintMin);
		}
		if (SpeedMax != 0)
		{
			output.WriteRawTag((byte)192, (byte)1);
			output.WriteInt32(SpeedMax);
		}
		if (SpeedMin != 0)
		{
			output.WriteRawTag((byte)232, (byte)4);
			output.WriteInt32(SpeedMin);
		}
		if (ItemGetCount != 0)
		{
			output.WriteRawTag((byte)152, (byte)5);
			output.WriteInt32(ItemGetCount);
		}
		if (PSCostTotal != 0)
		{
			output.WriteRawTag((byte)160, (byte)5);
			output.WriteInt32(PSCostTotal);
		}
		if (ItemGetDistanceMin != 0)
		{
			output.WriteRawTag((byte)232, (byte)5);
			output.WriteInt32(ItemGetDistanceMin);
		}
		if (ClientTime.Length != 0)
		{
			output.WriteRawTag((byte)194, (byte)7);
			output.WriteString(ClientTime);
		}
		if (LogId != 0L)
		{
			output.WriteRawTag((byte)128, (byte)8);
			output.WriteInt64(LogId);
		}
		if (PSReplySpeedMax != 0)
		{
			output.WriteRawTag((byte)216, (byte)8);
			output.WriteInt32(PSReplySpeedMax);
		}
		if (PSUseCount != 0)
		{
			output.WriteRawTag((byte)136, (byte)9);
			output.WriteInt32(PSUseCount);
		}
		if (PSUseNumMax != 0)
		{
			output.WriteRawTag((byte)176, (byte)9);
			output.WriteInt32(PSUseNumMax);
		}
		if (SprintMax != 0)
		{
			output.WriteRawTag((byte)176, (byte)10);
			output.WriteInt32(SprintMax);
		}
		if (PSReplySpeedMin != 0)
		{
			output.WriteRawTag((byte)224, (byte)11);
			output.WriteInt32(PSReplySpeedMin);
		}
		if (PSReplyTotal != 0)
		{
			output.WriteRawTag((byte)192, (byte)12);
			output.WriteInt32(PSReplyTotal);
		}
		if (PSUseNumMin != 0)
		{
			output.WriteRawTag((byte)176, (byte)14);
			output.WriteInt32(PSUseNumMin);
		}
		if (ItemGetDistanceMax != 0)
		{
			output.WriteRawTag((byte)224, (byte)14);
			output.WriteInt32(ItemGetDistanceMax);
		}
		if (SpeedAvg != 0)
		{
			output.WriteRawTag((byte)168, (byte)15);
			output.WriteInt32(SpeedAvg);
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
		if (ClientTime.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ClientTime);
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
		if (PSReplyTotal != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PSReplyTotal);
		}
		if (PSCostTotal != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PSCostTotal);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SecWorldInfoFlowRequest other)
	{
		if (other != null)
		{
			if (other.LogId != 0L)
			{
				LogId = other.LogId;
			}
			if (other.ClientTime.Length != 0)
			{
				ClientTime = other.ClientTime;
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
			if (other.PSReplyTotal != 0)
			{
				PSReplyTotal = other.PSReplyTotal;
			}
			if (other.PSCostTotal != 0)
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
			case 168u:
				SprintMin = input.ReadInt32();
				break;
			case 192u:
				SpeedMax = input.ReadInt32();
				break;
			case 616u:
				SpeedMin = input.ReadInt32();
				break;
			case 664u:
				ItemGetCount = input.ReadInt32();
				break;
			case 672u:
				PSCostTotal = input.ReadInt32();
				break;
			case 744u:
				ItemGetDistanceMin = input.ReadInt32();
				break;
			case 962u:
				ClientTime = input.ReadString();
				break;
			case 1024u:
				LogId = input.ReadInt64();
				break;
			case 1112u:
				PSReplySpeedMax = input.ReadInt32();
				break;
			case 1160u:
				PSUseCount = input.ReadInt32();
				break;
			case 1200u:
				PSUseNumMax = input.ReadInt32();
				break;
			case 1328u:
				SprintMax = input.ReadInt32();
				break;
			case 1504u:
				PSReplySpeedMin = input.ReadInt32();
				break;
			case 1600u:
				PSReplyTotal = input.ReadInt32();
				break;
			case 1840u:
				PSUseNumMin = input.ReadInt32();
				break;
			case 1888u:
				ItemGetDistanceMax = input.ReadInt32();
				break;
			case 1960u:
				SpeedAvg = input.ReadInt32();
				break;
			}
		}
	}
}
