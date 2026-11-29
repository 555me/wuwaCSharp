using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolNpcPb : IMessage<SolarSchoolNpcPb>, IMessage, IEquatable<SolarSchoolNpcPb>, IDeepCloneable<SolarSchoolNpcPb>, IBufferMessage
{
	private static readonly MessageParser<SolarSchoolNpcPb> _parser = new MessageParser<SolarSchoolNpcPb>((Func<SolarSchoolNpcPb>)(() => new SolarSchoolNpcPb()));

	private UnknownFieldSet _unknownFields;

	public const int NpcIdFieldNumber = 1;

	private int npcId_;

	public const int FavorLevelFieldNumber = 2;

	private int favorLevel_;

	public const int FavorFieldNumber = 3;

	private int favor_;

	public const int MaxFavorReachedOrderFieldNumber = 4;

	private int maxFavorReachedOrder_;

	public const int GiftReceivedCountFieldNumber = 5;

	private int giftReceivedCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SolarSchoolNpcPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NpcId
	{
		get
		{
			return npcId_;
		}
		set
		{
			npcId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FavorLevel
	{
		get
		{
			return favorLevel_;
		}
		set
		{
			favorLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Favor
	{
		get
		{
			return favor_;
		}
		set
		{
			favor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxFavorReachedOrder
	{
		get
		{
			return maxFavorReachedOrder_;
		}
		set
		{
			maxFavorReachedOrder_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GiftReceivedCount
	{
		get
		{
			return giftReceivedCount_;
		}
		set
		{
			giftReceivedCount_ = value;
		}
	}

	public static SolarSchoolNpcPb Create()
	{
		return new SolarSchoolNpcPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolNpcPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolNpcPb(SolarSchoolNpcPb other)
		: this()
	{
		npcId_ = other.npcId_;
		favorLevel_ = other.favorLevel_;
		favor_ = other.favor_;
		maxFavorReachedOrder_ = other.maxFavorReachedOrder_;
		giftReceivedCount_ = other.giftReceivedCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolNpcPb Clone()
	{
		return new SolarSchoolNpcPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolNpcPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolNpcPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NpcId != other.NpcId)
		{
			return false;
		}
		if (FavorLevel != other.FavorLevel)
		{
			return false;
		}
		if (Favor != other.Favor)
		{
			return false;
		}
		if (MaxFavorReachedOrder != other.MaxFavorReachedOrder)
		{
			return false;
		}
		if (GiftReceivedCount != other.GiftReceivedCount)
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
		if (NpcId != 0)
		{
			num ^= NpcId.GetHashCode();
		}
		if (FavorLevel != 0)
		{
			num ^= FavorLevel.GetHashCode();
		}
		if (Favor != 0)
		{
			num ^= Favor.GetHashCode();
		}
		if (MaxFavorReachedOrder != 0)
		{
			num ^= MaxFavorReachedOrder.GetHashCode();
		}
		if (GiftReceivedCount != 0)
		{
			num ^= GiftReceivedCount.GetHashCode();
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
		if (NpcId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(NpcId);
		}
		if (FavorLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FavorLevel);
		}
		if (Favor != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Favor);
		}
		if (MaxFavorReachedOrder != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MaxFavorReachedOrder);
		}
		if (GiftReceivedCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(GiftReceivedCount);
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
		if (NpcId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NpcId);
		}
		if (FavorLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FavorLevel);
		}
		if (Favor != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Favor);
		}
		if (MaxFavorReachedOrder != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxFavorReachedOrder);
		}
		if (GiftReceivedCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiftReceivedCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolNpcPb other)
	{
		if (other != null)
		{
			if (other.NpcId != 0)
			{
				NpcId = other.NpcId;
			}
			if (other.FavorLevel != 0)
			{
				FavorLevel = other.FavorLevel;
			}
			if (other.Favor != 0)
			{
				Favor = other.Favor;
			}
			if (other.MaxFavorReachedOrder != 0)
			{
				MaxFavorReachedOrder = other.MaxFavorReachedOrder;
			}
			if (other.GiftReceivedCount != 0)
			{
				GiftReceivedCount = other.GiftReceivedCount;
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
				NpcId = input.ReadInt32();
				break;
			case 16u:
				FavorLevel = input.ReadInt32();
				break;
			case 24u:
				Favor = input.ReadInt32();
				break;
			case 32u:
				MaxFavorReachedOrder = input.ReadInt32();
				break;
			case 40u:
				GiftReceivedCount = input.ReadInt32();
				break;
			}
		}
	}
}
