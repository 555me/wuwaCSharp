using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BehaveSyncDataPb : IMessage<BehaveSyncDataPb>, IMessage, IEquatable<BehaveSyncDataPb>, IDeepCloneable<BehaveSyncDataPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BehaviorIdFieldNumber = 1;

	private int behaviorId_;

	public const int IsSuccessFieldNumber = 2;

	private bool isSuccess_;

	public const int SpecialStateFieldNumber = 4;

	private int specialState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BehaviorId
	{
		get
		{
			return behaviorId_;
		}
		set
		{
			behaviorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSuccess
	{
		get
		{
			return isSuccess_;
		}
		set
		{
			isSuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpecialState
	{
		get
		{
			return specialState_;
		}
		set
		{
			specialState_ = value;
		}
	}

	public static BehaveSyncDataPb Create()
	{
		return new BehaveSyncDataPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BehaveSyncDataPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BehaveSyncDataPb(BehaveSyncDataPb other)
		: this()
	{
		behaviorId_ = other.behaviorId_;
		isSuccess_ = other.isSuccess_;
		specialState_ = other.specialState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BehaveSyncDataPb Clone()
	{
		return new BehaveSyncDataPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BehaveSyncDataPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BehaveSyncDataPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BehaviorId != other.BehaviorId)
		{
			return false;
		}
		if (IsSuccess != other.IsSuccess)
		{
			return false;
		}
		if (SpecialState != other.SpecialState)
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
		if (BehaviorId != 0)
		{
			num ^= BehaviorId.GetHashCode();
		}
		if (IsSuccess)
		{
			num ^= IsSuccess.GetHashCode();
		}
		if (SpecialState != 0)
		{
			num ^= SpecialState.GetHashCode();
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
		if (BehaviorId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BehaviorId);
		}
		if (IsSuccess)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsSuccess);
		}
		if (SpecialState != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(SpecialState);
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
		if (BehaviorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BehaviorId);
		}
		if (IsSuccess)
		{
			num += 2;
		}
		if (SpecialState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpecialState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BehaveSyncDataPb other)
	{
		if (other != null)
		{
			if (other.BehaviorId != 0)
			{
				BehaviorId = other.BehaviorId;
			}
			if (other.IsSuccess)
			{
				IsSuccess = other.IsSuccess;
			}
			if (other.SpecialState != 0)
			{
				SpecialState = other.SpecialState;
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
				BehaviorId = input.ReadInt32();
				break;
			case 16u:
				IsSuccess = input.ReadBool();
				break;
			case 32u:
				SpecialState = input.ReadInt32();
				break;
			}
		}
	}
}
