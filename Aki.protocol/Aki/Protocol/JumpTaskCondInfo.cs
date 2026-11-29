using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class JumpTaskCondInfo : IMessage<JumpTaskCondInfo>, IMessage, IEquatable<JumpTaskCondInfo>, IDeepCloneable<JumpTaskCondInfo>, IBufferMessage
{
	private static readonly MessageParser<JumpTaskCondInfo> _parser = new MessageParser<JumpTaskCondInfo>((Func<JumpTaskCondInfo>)(() => new JumpTaskCondInfo()));

	private UnknownFieldSet _unknownFields;

	public const int JumpTaskIdFieldNumber = 1;

	private int jumpTaskId_;

	public const int ConditionGroupIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_conditionGroupIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> conditionGroupIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JumpTaskCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JumpTaskId
	{
		get
		{
			return jumpTaskId_;
		}
		set
		{
			jumpTaskId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ConditionGroupIds => conditionGroupIds_;

	public static JumpTaskCondInfo Create()
	{
		return new JumpTaskCondInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JumpTaskCondInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JumpTaskCondInfo(JumpTaskCondInfo other)
		: this()
	{
		jumpTaskId_ = other.jumpTaskId_;
		conditionGroupIds_ = other.conditionGroupIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JumpTaskCondInfo Clone()
	{
		return new JumpTaskCondInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JumpTaskCondInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JumpTaskCondInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (JumpTaskId != other.JumpTaskId)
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
		if (JumpTaskId != 0)
		{
			num ^= JumpTaskId.GetHashCode();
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
		if (JumpTaskId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(JumpTaskId);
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
		if (JumpTaskId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JumpTaskId);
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
	public void MergeFrom(JumpTaskCondInfo other)
	{
		if (other != null)
		{
			if (other.JumpTaskId != 0)
			{
				JumpTaskId = other.JumpTaskId;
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
			case 8u:
				JumpTaskId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				conditionGroupIds_.AddEntriesFrom(ref input, _repeated_conditionGroupIds_codec);
				break;
			}
		}
	}
}
