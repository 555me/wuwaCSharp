using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingHandInRequest)]
public sealed class FishingHandInRequest : IMessage<FishingHandInRequest>, IMessage, IEquatable<FishingHandInRequest>, IDeepCloneable<FishingHandInRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 15;

	private int id_;

	public const int LeftFishingItemsFieldNumber = 14;

	private static readonly FieldCodec<FishingItemInfo> _repeated_leftFishingItems_codec = FieldCodec.ForMessage<FishingItemInfo>(114u, FishingItemInfo.Parser);

	private readonly RepeatedField<FishingItemInfo> leftFishingItems_ = new RepeatedField<FishingItemInfo>();

	public const int RightFishingItemsFieldNumber = 5;

	private static readonly FieldCodec<FishingItemInfo> _repeated_rightFishingItems_codec = FieldCodec.ForMessage<FishingItemInfo>(42u, FishingItemInfo.Parser);

	private readonly RepeatedField<FishingItemInfo> rightFishingItems_ = new RepeatedField<FishingItemInfo>();

	public const int RemoveIncrIdFieldNumber = 7;

	private int removeIncrId_;

	public const int ActionIncrIdFieldNumber = 2;

	private int actionIncrId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActionIncrId
	{
		get
		{
			return actionIncrId_;
		}
		set
		{
			actionIncrId_ = value;
		}
	}

	public static FishingHandInRequest Create()
	{
		return new FishingHandInRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingHandInRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingHandInRequest(FishingHandInRequest other)
		: this()
	{
		id_ = other.id_;
		leftFishingItems_ = other.leftFishingItems_.Clone();
		rightFishingItems_ = other.rightFishingItems_.Clone();
		removeIncrId_ = other.removeIncrId_;
		actionIncrId_ = other.actionIncrId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingHandInRequest Clone()
	{
		return new FishingHandInRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingHandInRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingHandInRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (ActionIncrId != other.ActionIncrId)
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
		if (ActionIncrId != 0)
		{
			num ^= ActionIncrId.GetHashCode();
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
		if (ActionIncrId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ActionIncrId);
		}
		rightFishingItems_.WriteTo(ref output, _repeated_rightFishingItems_codec);
		if (RemoveIncrId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(RemoveIncrId);
		}
		leftFishingItems_.WriteTo(ref output, _repeated_leftFishingItems_codec);
		if (Id != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(Id);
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
		if (ActionIncrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionIncrId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingHandInRequest other)
	{
		if (other != null)
		{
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
			if (other.ActionIncrId != 0)
			{
				ActionIncrId = other.ActionIncrId;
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
			case 16u:
				ActionIncrId = input.ReadInt32();
				break;
			case 42u:
				rightFishingItems_.AddEntriesFrom(ref input, _repeated_rightFishingItems_codec);
				break;
			case 56u:
				RemoveIncrId = input.ReadInt32();
				break;
			case 114u:
				leftFishingItems_.AddEntriesFrom(ref input, _repeated_leftFishingItems_codec);
				break;
			case 120u:
				Id = input.ReadInt32();
				break;
			}
		}
	}
}
