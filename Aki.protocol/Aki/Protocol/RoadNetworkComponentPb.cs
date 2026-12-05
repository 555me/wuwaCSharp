using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoadNetworkComponentPb : IMessage<RoadNetworkComponentPb>, IMessage, IEquatable<RoadNetworkComponentPb>, IDeepCloneable<RoadNetworkComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DestRoadIdFieldNumber = 1;

	private int destRoadId_;

	public const int DestIndexFieldNumber = 2;

	private int destIndex_;

	public const int GenRoadIdFieldNumber = 3;

	private int genRoadId_;

	public const int GenRoadIndexFieldNumber = 4;

	private int genRoadIndex_;

	public const int NavMoveDataFieldNumber = 5;

	private RoadNavMoveData navMoveData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DestRoadId
	{
		get
		{
			return destRoadId_;
		}
		set
		{
			destRoadId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DestIndex
	{
		get
		{
			return destIndex_;
		}
		set
		{
			destIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GenRoadId
	{
		get
		{
			return genRoadId_;
		}
		set
		{
			genRoadId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GenRoadIndex
	{
		get
		{
			return genRoadIndex_;
		}
		set
		{
			genRoadIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadNavMoveData NavMoveData
	{
		get
		{
			return navMoveData_;
		}
		set
		{
			navMoveData_ = value;
		}
	}

	public static RoadNetworkComponentPb Create()
	{
		return new RoadNetworkComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadNetworkComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadNetworkComponentPb(RoadNetworkComponentPb other)
		: this()
	{
		destRoadId_ = other.destRoadId_;
		destIndex_ = other.destIndex_;
		genRoadId_ = other.genRoadId_;
		genRoadIndex_ = other.genRoadIndex_;
		navMoveData_ = ((other.navMoveData_ != null) ? other.navMoveData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadNetworkComponentPb Clone()
	{
		return new RoadNetworkComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoadNetworkComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoadNetworkComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DestRoadId != other.DestRoadId)
		{
			return false;
		}
		if (DestIndex != other.DestIndex)
		{
			return false;
		}
		if (GenRoadId != other.GenRoadId)
		{
			return false;
		}
		if (GenRoadIndex != other.GenRoadIndex)
		{
			return false;
		}
		if (!object.Equals(NavMoveData, other.NavMoveData))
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
		if (DestRoadId != 0)
		{
			num ^= DestRoadId.GetHashCode();
		}
		if (DestIndex != 0)
		{
			num ^= DestIndex.GetHashCode();
		}
		if (GenRoadId != 0)
		{
			num ^= GenRoadId.GetHashCode();
		}
		if (GenRoadIndex != 0)
		{
			num ^= GenRoadIndex.GetHashCode();
		}
		if (navMoveData_ != null)
		{
			num ^= NavMoveData.GetHashCode();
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
		if (DestRoadId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(DestRoadId);
		}
		if (DestIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DestIndex);
		}
		if (GenRoadId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(GenRoadId);
		}
		if (GenRoadIndex != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(GenRoadIndex);
		}
		if (navMoveData_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)NavMoveData);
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
		if (DestRoadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DestRoadId);
		}
		if (DestIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DestIndex);
		}
		if (GenRoadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GenRoadId);
		}
		if (GenRoadIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GenRoadIndex);
		}
		if (navMoveData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NavMoveData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoadNetworkComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.DestRoadId != 0)
		{
			DestRoadId = other.DestRoadId;
		}
		if (other.DestIndex != 0)
		{
			DestIndex = other.DestIndex;
		}
		if (other.GenRoadId != 0)
		{
			GenRoadId = other.GenRoadId;
		}
		if (other.GenRoadIndex != 0)
		{
			GenRoadIndex = other.GenRoadIndex;
		}
		if (other.navMoveData_ != null)
		{
			if (navMoveData_ == null)
			{
				NavMoveData = new RoadNavMoveData();
			}
			NavMoveData.MergeFrom(other.NavMoveData);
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
				DestRoadId = input.ReadInt32();
				break;
			case 16u:
				DestIndex = input.ReadInt32();
				break;
			case 24u:
				GenRoadId = input.ReadInt32();
				break;
			case 32u:
				GenRoadIndex = input.ReadInt32();
				break;
			case 42u:
				if (navMoveData_ == null)
				{
					NavMoveData = new RoadNavMoveData();
				}
				input.ReadMessage((IMessage)(object)NavMoveData);
				break;
			}
		}
	}
}
