using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SceneStepGroupInfo : IMessage<SceneStepGroupInfo>, IMessage, IEquatable<SceneStepGroupInfo>, IDeepCloneable<SceneStepGroupInfo>, IBufferMessage
{
	private static readonly MessageParser<SceneStepGroupInfo> _parser = new MessageParser<SceneStepGroupInfo>((Func<SceneStepGroupInfo>)(() => new SceneStepGroupInfo()));

	private UnknownFieldSet _unknownFields;

	public const int StepGroupIdFieldNumber = 1;

	private int stepGroupId_;

	public const int StepsFieldNumber = 2;

	private static readonly FieldCodec<SceneStepInfo> _repeated_steps_codec = FieldCodec.ForMessage<SceneStepInfo>(18u, SceneStepInfo.Parser);

	private readonly RepeatedField<SceneStepInfo> steps_ = new RepeatedField<SceneStepInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SceneStepGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StepGroupId
	{
		get
		{
			return stepGroupId_;
		}
		set
		{
			stepGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SceneStepInfo> Steps => steps_;

	public static SceneStepGroupInfo Create()
	{
		return new SceneStepGroupInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepGroupInfo(SceneStepGroupInfo other)
		: this()
	{
		stepGroupId_ = other.stepGroupId_;
		steps_ = other.steps_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepGroupInfo Clone()
	{
		return new SceneStepGroupInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneStepGroupInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneStepGroupInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StepGroupId != other.StepGroupId)
		{
			return false;
		}
		if (!steps_.Equals(other.steps_))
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
		if (StepGroupId != 0)
		{
			num ^= StepGroupId.GetHashCode();
		}
		num ^= ((object)steps_).GetHashCode();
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
		if (StepGroupId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(StepGroupId);
		}
		steps_.WriteTo(ref output, _repeated_steps_codec);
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
		if (StepGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StepGroupId);
		}
		num += steps_.CalculateSize(_repeated_steps_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneStepGroupInfo other)
	{
		if (other != null)
		{
			if (other.StepGroupId != 0)
			{
				StepGroupId = other.StepGroupId;
			}
			steps_.Add((IEnumerable<SceneStepInfo>)other.steps_);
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
				StepGroupId = input.ReadInt32();
				break;
			case 18u:
				steps_.AddEntriesFrom(ref input, _repeated_steps_codec);
				break;
			}
		}
	}
}
