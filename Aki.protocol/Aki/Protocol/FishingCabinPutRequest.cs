using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingCabinPutRequest)]
public sealed class FishingCabinPutRequest : IMessage<FishingCabinPutRequest>, IMessage, IEquatable<FishingCabinPutRequest>, IDeepCloneable<FishingCabinPutRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CabinTypeFieldNumber = 12;

	private CabinType cabinType_;

	public const int IdFieldNumber = 13;

	private int id_;

	public const int LeftFishingItemsFieldNumber = 15;

	private static readonly FieldCodec<FishingItemInfo> _repeated_leftFishingItems_codec = FieldCodec.ForMessage<FishingItemInfo>(122u, FishingItemInfo.Parser);

	private readonly RepeatedField<FishingItemInfo> leftFishingItems_ = new RepeatedField<FishingItemInfo>();

	public const int RightFishingItemsFieldNumber = 7;

	private static readonly FieldCodec<FishingItemInfo> _repeated_rightFishingItems_codec = FieldCodec.ForMessage<FishingItemInfo>(58u, FishingItemInfo.Parser);

	private readonly RepeatedField<FishingItemInfo> rightFishingItems_ = new RepeatedField<FishingItemInfo>();

	public const int RemoveIncrIdFieldNumber = 5;

	private int removeIncrId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CabinType CabinType
	{
		get
		{
			return cabinType_;
		}
		set
		{
			cabinType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingItemInfo> LeftFishingItems => leftFishingItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingItemInfo> RightFishingItems => rightFishingItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RemoveIncrId
	{
		get
		{
			return removeIncrId_;
		}
		set
		{
			removeIncrId_ = value;
		}
	}

	public static FishingCabinPutRequest Create()
	{
		return new FishingCabinPutRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingCabinPutRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingCabinPutRequest(FishingCabinPutRequest other)
		: this()
	{
		cabinType_ = other.cabinType_;
		id_ = other.id_;
		leftFishingItems_ = other.leftFishingItems_.Clone();
		rightFishingItems_ = other.rightFishingItems_.Clone();
		removeIncrId_ = other.removeIncrId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingCabinPutRequest Clone()
	{
		return new FishingCabinPutRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingCabinPutRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingCabinPutRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CabinType != other.CabinType)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (!leftFishingItems_.Equals(other.leftFishingItems_))
		{
			return false;
		}
		if (!rightFishingItems_.Equals(other.rightFishingItems_))
		{
			return false;
		}
		if (RemoveIncrId != other.RemoveIncrId)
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
		if (CabinType != CabinType.ShipCabin)
		{
			num ^= CabinType.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= ((object)leftFishingItems_).GetHashCode();
		num ^= ((object)rightFishingItems_).GetHashCode();
		if (RemoveIncrId != 0)
		{
			num ^= RemoveIncrId.GetHashCode();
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
		if (RemoveIncrId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(RemoveIncrId);
		}
		rightFishingItems_.WriteTo(ref output, _repeated_rightFishingItems_codec);
		if (CabinType != CabinType.ShipCabin)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)CabinType);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(Id);
		}
		leftFishingItems_.WriteTo(ref output, _repeated_leftFishingItems_codec);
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
		if (CabinType != CabinType.ShipCabin)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CabinType);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += leftFishingItems_.CalculateSize(_repeated_leftFishingItems_codec);
		num += rightFishingItems_.CalculateSize(_repeated_rightFishingItems_codec);
		if (RemoveIncrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemoveIncrId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingCabinPutRequest other)
	{
		if (other != null)
		{
			if (other.CabinType != CabinType.ShipCabin)
			{
				CabinType = other.CabinType;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			leftFishingItems_.Add((IEnumerable<FishingItemInfo>)other.leftFishingItems_);
			rightFishingItems_.Add((IEnumerable<FishingItemInfo>)other.rightFishingItems_);
			if (other.RemoveIncrId != 0)
			{
				RemoveIncrId = other.RemoveIncrId;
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
			case 40u:
				RemoveIncrId = input.ReadInt32();
				break;
			case 58u:
				rightFishingItems_.AddEntriesFrom(ref input, _repeated_rightFishingItems_codec);
				break;
			case 96u:
				CabinType = (CabinType)input.ReadEnum();
				break;
			case 104u:
				Id = input.ReadInt32();
				break;
			case 122u:
				leftFishingItems_.AddEntriesFrom(ref input, _repeated_leftFishingItems_codec);
				break;
			}
		}
	}
}
