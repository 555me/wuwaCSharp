using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SingleProcessedFoodFormulaInfo : IMessage<SingleProcessedFoodFormulaInfo>, IMessage, IEquatable<SingleProcessedFoodFormulaInfo>, IDeepCloneable<SingleProcessedFoodFormulaInfo>, IBufferMessage
{
	private static readonly MessageParser<SingleProcessedFoodFormulaInfo> _parser = new MessageParser<SingleProcessedFoodFormulaInfo>((Func<SingleProcessedFoodFormulaInfo>)(() => new SingleProcessedFoodFormulaInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int LockStateFieldNumber = 2;

	private bool lockState_;

	public const int InterationsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_interations_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> interations_ = new RepeatedField<int>();

	public const int UnlockParamsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_unlockParams_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> unlockParams_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SingleProcessedFoodFormulaInfo> Parser => _parser;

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
	public RepeatedField<int> Interations => interations_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockParams => unlockParams_;

	public static SingleProcessedFoodFormulaInfo Create()
	{
		return new SingleProcessedFoodFormulaInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SingleProcessedFoodFormulaInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SingleProcessedFoodFormulaInfo(SingleProcessedFoodFormulaInfo other)
		: this()
	{
		id_ = other.id_;
		lockState_ = other.lockState_;
		interations_ = other.interations_.Clone();
		unlockParams_ = other.unlockParams_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SingleProcessedFoodFormulaInfo Clone()
	{
		return new SingleProcessedFoodFormulaInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SingleProcessedFoodFormulaInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SingleProcessedFoodFormulaInfo other)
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
		if (LockState != other.LockState)
		{
			return false;
		}
		if (!interations_.Equals(other.interations_))
		{
			return false;
		}
		if (!unlockParams_.Equals(other.unlockParams_))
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
		if (LockState)
		{
			num ^= LockState.GetHashCode();
		}
		num ^= ((object)interations_).GetHashCode();
		num ^= ((object)unlockParams_).GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (LockState)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(LockState);
		}
		interations_.WriteTo(ref output, _repeated_interations_codec);
		unlockParams_.WriteTo(ref output, _repeated_unlockParams_codec);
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
		if (LockState)
		{
			num += 2;
		}
		num += interations_.CalculateSize(_repeated_interations_codec);
		num += unlockParams_.CalculateSize(_repeated_unlockParams_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SingleProcessedFoodFormulaInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.LockState)
			{
				LockState = other.LockState;
			}
			interations_.Add((IEnumerable<int>)other.interations_);
			unlockParams_.Add((IEnumerable<int>)other.unlockParams_);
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
				Id = input.ReadInt32();
				break;
			case 16u:
				LockState = input.ReadBool();
				break;
			case 24u:
			case 26u:
				interations_.AddEntriesFrom(ref input, _repeated_interations_codec);
				break;
			case 32u:
			case 34u:
				unlockParams_.AddEntriesFrom(ref input, _repeated_unlockParams_codec);
				break;
			}
		}
	}
}
