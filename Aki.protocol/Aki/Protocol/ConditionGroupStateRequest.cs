using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ConditionGroupStateRequest)]
public sealed class ConditionGroupStateRequest : IMessage<ConditionGroupStateRequest>, IMessage, IEquatable<ConditionGroupStateRequest>, IDeepCloneable<ConditionGroupStateRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConditionModuleFieldNumber = 7;

	private int conditionModule_;

	public const int ConditionGroupIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_conditionGroupIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> conditionGroupIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConditionModule
	{
		get
		{
			return conditionModule_;
		}
		set
		{
			conditionModule_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ConditionGroupIds => conditionGroupIds_;

	public static ConditionGroupStateRequest Create()
	{
		return new ConditionGroupStateRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionGroupStateRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionGroupStateRequest(ConditionGroupStateRequest other)
		: this()
	{
		conditionModule_ = other.conditionModule_;
		conditionGroupIds_ = other.conditionGroupIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionGroupStateRequest Clone()
	{
		return new ConditionGroupStateRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConditionGroupStateRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConditionGroupStateRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConditionModule != other.ConditionModule)
		{
			return false;
		}
		if (!conditionGroupIds_.Equals(other.conditionGroupIds_))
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
		if (ConditionModule != 0)
		{
			num ^= ConditionModule.GetHashCode();
		}
		num ^= ((object)conditionGroupIds_).GetHashCode();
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
		if (ConditionModule != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ConditionModule);
		}
		conditionGroupIds_.WriteTo(ref output, _repeated_conditionGroupIds_codec);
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
		if (ConditionModule != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConditionModule);
		}
		num += conditionGroupIds_.CalculateSize(_repeated_conditionGroupIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConditionGroupStateRequest other)
	{
		if (other != null)
		{
			if (other.ConditionModule != 0)
			{
				ConditionModule = other.ConditionModule;
			}
			conditionGroupIds_.Add((IEnumerable<int>)other.conditionGroupIds_);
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
				ConditionModule = input.ReadInt32();
				break;
			case 88u:
			case 90u:
				conditionGroupIds_.AddEntriesFrom(ref input, _repeated_conditionGroupIds_codec);
				break;
			}
		}
	}
}
