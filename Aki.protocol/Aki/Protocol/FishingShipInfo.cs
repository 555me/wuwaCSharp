using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FishingShipInfo : IMessage<FishingShipInfo>, IMessage, IEquatable<FishingShipInfo>, IDeepCloneable<FishingShipInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkinIdFieldNumber = 1;

	private int skinId_;

	public const int SailingTimeFieldNumber = 6;

	private long sailingTime_;

	public const int IsSailingFieldNumber = 7;

	private bool isSailing_;

	public const int CabinInfoFieldNumber = 8;

	private CabinInfo cabinInfo_;

	public const int EntityIdFieldNumber = 10;

	private long entityId_;

	public const int IsInPortFieldNumber = 11;

	private bool isInPort_;

	public const int PortIdFieldNumber = 12;

	private int portId_;

	public const int LastPortIdFieldNumber = 13;

	private int lastPortId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkinId
	{
		get
		{
			return skinId_;
		}
		set
		{
			skinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SailingTime
	{
		get
		{
			return sailingTime_;
		}
		set
		{
			sailingTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSailing
	{
		get
		{
			return isSailing_;
		}
		set
		{
			isSailing_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CabinInfo CabinInfo
	{
		get
		{
			return cabinInfo_;
		}
		set
		{
			cabinInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsInPort
	{
		get
		{
			return isInPort_;
		}
		set
		{
			isInPort_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PortId
	{
		get
		{
			return portId_;
		}
		set
		{
			portId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastPortId
	{
		get
		{
			return lastPortId_;
		}
		set
		{
			lastPortId_ = value;
		}
	}

	public static FishingShipInfo Create()
	{
		return new FishingShipInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingShipInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingShipInfo(FishingShipInfo other)
		: this()
	{
		skinId_ = other.skinId_;
		sailingTime_ = other.sailingTime_;
		isSailing_ = other.isSailing_;
		cabinInfo_ = ((other.cabinInfo_ != null) ? other.cabinInfo_.Clone() : null);
		entityId_ = other.entityId_;
		isInPort_ = other.isInPort_;
		portId_ = other.portId_;
		lastPortId_ = other.lastPortId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingShipInfo Clone()
	{
		return new FishingShipInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingShipInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingShipInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SkinId != other.SkinId)
		{
			return false;
		}
		if (SailingTime != other.SailingTime)
		{
			return false;
		}
		if (IsSailing != other.IsSailing)
		{
			return false;
		}
		if (!object.Equals(CabinInfo, other.CabinInfo))
		{
			return false;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (IsInPort != other.IsInPort)
		{
			return false;
		}
		if (PortId != other.PortId)
		{
			return false;
		}
		if (LastPortId != other.LastPortId)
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
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (SailingTime != 0L)
		{
			num ^= SailingTime.GetHashCode();
		}
		if (IsSailing)
		{
			num ^= IsSailing.GetHashCode();
		}
		if (cabinInfo_ != null)
		{
			num ^= CabinInfo.GetHashCode();
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (IsInPort)
		{
			num ^= IsInPort.GetHashCode();
		}
		if (PortId != 0)
		{
			num ^= PortId.GetHashCode();
		}
		if (LastPortId != 0)
		{
			num ^= LastPortId.GetHashCode();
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
		if (SkinId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SkinId);
		}
		if (SailingTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(SailingTime);
		}
		if (IsSailing)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsSailing);
		}
		if (cabinInfo_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)CabinInfo);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(EntityId);
		}
		if (IsInPort)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsInPort);
		}
		if (PortId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(PortId);
		}
		if (LastPortId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(LastPortId);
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
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (SailingTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SailingTime);
		}
		if (IsSailing)
		{
			num += 2;
		}
		if (cabinInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CabinInfo);
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (IsInPort)
		{
			num += 2;
		}
		if (PortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PortId);
		}
		if (LastPortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastPortId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingShipInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SkinId != 0)
		{
			SkinId = other.SkinId;
		}
		if (other.SailingTime != 0L)
		{
			SailingTime = other.SailingTime;
		}
		if (other.IsSailing)
		{
			IsSailing = other.IsSailing;
		}
		if (other.cabinInfo_ != null)
		{
			if (cabinInfo_ == null)
			{
				CabinInfo = new CabinInfo();
			}
			CabinInfo.MergeFrom(other.CabinInfo);
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.IsInPort)
		{
			IsInPort = other.IsInPort;
		}
		if (other.PortId != 0)
		{
			PortId = other.PortId;
		}
		if (other.LastPortId != 0)
		{
			LastPortId = other.LastPortId;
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
				SkinId = input.ReadInt32();
				break;
			case 48u:
				SailingTime = input.ReadInt64();
				break;
			case 56u:
				IsSailing = input.ReadBool();
				break;
			case 66u:
				if (cabinInfo_ == null)
				{
					CabinInfo = new CabinInfo();
				}
				input.ReadMessage((IMessage)(object)CabinInfo);
				break;
			case 80u:
				EntityId = input.ReadInt64();
				break;
			case 88u:
				IsInPort = input.ReadBool();
				break;
			case 96u:
				PortId = input.ReadInt32();
				break;
			case 104u:
				LastPortId = input.ReadInt32();
				break;
			}
		}
	}
}
