using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FoodProcessResponse)]
public sealed class FoodProcessResponse : IMessage<FoodProcessResponse>, IMessage, IEquatable<FoodProcessResponse>, IDeepCloneable<FoodProcessResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 1;

	private ErrorCode code_;

	public const int IdFieldNumber = 15;

	private int id_;

	public const int FinalFoodFieldNumber = 12;

	private static readonly FieldCodec<SingleItemInfo> _repeated_finalFood_codec = FieldCodec.ForMessage<SingleItemInfo>(98u, SingleItemInfo.Parser);

	private readonly RepeatedField<SingleItemInfo> finalFood_ = new RepeatedField<SingleItemInfo>();

	public const int LockStateFieldNumber = 11;

	private bool lockState_;

	public const int UnlockParamFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_unlockParam_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> unlockParam_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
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
	public RepeatedField<SingleItemInfo> FinalFood => finalFood_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LockState
	{
		get
		{
			return lockState_;
		}
		set
		{
			lockState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockParam => unlockParam_;

	public static FoodProcessResponse Create()
	{
		return new FoodProcessResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoodProcessResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoodProcessResponse(FoodProcessResponse other)
		: this()
	{
		code_ = other.code_;
		id_ = other.id_;
		finalFood_ = other.finalFood_.Clone();
		lockState_ = other.lockState_;
		unlockParam_ = other.unlockParam_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoodProcessResponse Clone()
	{
		return new FoodProcessResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FoodProcessResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FoodProcessResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (!finalFood_.Equals(other.finalFood_))
		{
			return false;
		}
		if (LockState != other.LockState)
		{
			return false;
		}
		if (!unlockParam_.Equals(other.unlockParam_))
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= ((object)finalFood_).GetHashCode();
		if (LockState)
		{
			num ^= LockState.GetHashCode();
		}
		num ^= ((object)unlockParam_).GetHashCode();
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
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Code);
		}
		if (LockState)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(LockState);
		}
		finalFood_.WriteTo(ref output, _repeated_finalFood_codec);
		unlockParam_.WriteTo(ref output, _repeated_unlockParam_codec);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += finalFood_.CalculateSize(_repeated_finalFood_codec);
		if (LockState)
		{
			num += 2;
		}
		num += unlockParam_.CalculateSize(_repeated_unlockParam_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FoodProcessResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			finalFood_.Add((IEnumerable<SingleItemInfo>)other.finalFood_);
			if (other.LockState)
			{
				LockState = other.LockState;
			}
			unlockParam_.Add((IEnumerable<int>)other.unlockParam_);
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
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 88u:
				LockState = input.ReadBool();
				break;
			case 98u:
				finalFood_.AddEntriesFrom(ref input, _repeated_finalFood_codec);
				break;
			case 112u:
			case 114u:
				unlockParam_.AddEntriesFrom(ref input, _repeated_unlockParam_codec);
				break;
			case 120u:
				Id = input.ReadInt32();
				break;
			}
		}
	}
}
