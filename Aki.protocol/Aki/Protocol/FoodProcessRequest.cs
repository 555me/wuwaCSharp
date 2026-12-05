using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FoodProcessRequest)]
public sealed class FoodProcessRequest : IMessage<FoodProcessRequest>, IMessage, IEquatable<FoodProcessRequest>, IDeepCloneable<FoodProcessRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 12;

	private int id_;

	public const int PrimaryFoodFieldNumber = 15;

	private static readonly FieldCodec<SingleItemInfo> _repeated_primaryFood_codec = FieldCodec.ForMessage<SingleItemInfo>(122u, SingleItemInfo.Parser);

	private readonly RepeatedField<SingleItemInfo> primaryFood_ = new RepeatedField<SingleItemInfo>();

	public const int CookCountFieldNumber = 4;

	private int cookCount_;

	public const int InteractEntityIdFieldNumber = 3;

	private long interactEntityId_;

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
	public RepeatedField<SingleItemInfo> PrimaryFood => primaryFood_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CookCount
	{
		get
		{
			return cookCount_;
		}
		set
		{
			cookCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long InteractEntityId
	{
		get
		{
			return interactEntityId_;
		}
		set
		{
			interactEntityId_ = value;
		}
	}

	public static FoodProcessRequest Create()
	{
		return new FoodProcessRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoodProcessRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoodProcessRequest(FoodProcessRequest other)
		: this()
	{
		id_ = other.id_;
		primaryFood_ = other.primaryFood_.Clone();
		cookCount_ = other.cookCount_;
		interactEntityId_ = other.interactEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoodProcessRequest Clone()
	{
		return new FoodProcessRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FoodProcessRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FoodProcessRequest other)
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
		if (!primaryFood_.Equals(other.primaryFood_))
		{
			return false;
		}
		if (CookCount != other.CookCount)
		{
			return false;
		}
		if (InteractEntityId != other.InteractEntityId)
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
		num ^= ((object)primaryFood_).GetHashCode();
		if (CookCount != 0)
		{
			num ^= CookCount.GetHashCode();
		}
		if (InteractEntityId != 0L)
		{
			num ^= InteractEntityId.GetHashCode();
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
		if (InteractEntityId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(InteractEntityId);
		}
		if (CookCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CookCount);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Id);
		}
		primaryFood_.WriteTo(ref output, _repeated_primaryFood_codec);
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
		num += primaryFood_.CalculateSize(_repeated_primaryFood_codec);
		if (CookCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CookCount);
		}
		if (InteractEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InteractEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FoodProcessRequest other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			primaryFood_.Add((IEnumerable<SingleItemInfo>)other.primaryFood_);
			if (other.CookCount != 0)
			{
				CookCount = other.CookCount;
			}
			if (other.InteractEntityId != 0L)
			{
				InteractEntityId = other.InteractEntityId;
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
			case 24u:
				InteractEntityId = input.ReadInt64();
				break;
			case 32u:
				CookCount = input.ReadInt32();
				break;
			case 96u:
				Id = input.ReadInt32();
				break;
			case 122u:
				primaryFood_.AddEntriesFrom(ref input, _repeated_primaryFood_codec);
				break;
			}
		}
	}
}
