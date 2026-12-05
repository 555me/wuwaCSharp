using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FriendApplyHandleRequest)]
public sealed class FriendApplyHandleRequest : IMessage<FriendApplyHandleRequest>, IMessage, IEquatable<FriendApplyHandleRequest>, IDeepCloneable<FriendApplyHandleRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ids_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> ids_ = new RepeatedField<int>();

	public const int OperatorFieldNumber = 13;

	private FriendApplyOperator operator_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Ids => ids_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendApplyOperator Operator
	{
		get
		{
			return operator_;
		}
		set
		{
			operator_ = value;
		}
	}

	public static FriendApplyHandleRequest Create()
	{
		return new FriendApplyHandleRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendApplyHandleRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendApplyHandleRequest(FriendApplyHandleRequest other)
		: this()
	{
		ids_ = other.ids_.Clone();
		operator_ = other.operator_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendApplyHandleRequest Clone()
	{
		return new FriendApplyHandleRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FriendApplyHandleRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FriendApplyHandleRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ids_.Equals(other.ids_))
		{
			return false;
		}
		if (Operator != other.Operator)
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
		num ^= ((object)ids_).GetHashCode();
		if (Operator != FriendApplyOperator.Approve)
		{
			num ^= Operator.GetHashCode();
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
		ids_.WriteTo(ref output, _repeated_ids_codec);
		if (Operator != FriendApplyOperator.Approve)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)Operator);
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
		num += ids_.CalculateSize(_repeated_ids_codec);
		if (Operator != FriendApplyOperator.Approve)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Operator);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FriendApplyHandleRequest other)
	{
		if (other != null)
		{
			ids_.Add((IEnumerable<int>)other.ids_);
			if (other.Operator != FriendApplyOperator.Approve)
			{
				Operator = other.Operator;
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
			case 56u:
			case 58u:
				ids_.AddEntriesFrom(ref input, _repeated_ids_codec);
				break;
			case 104u:
				Operator = (FriendApplyOperator)input.ReadEnum();
				break;
			}
		}
	}
}
