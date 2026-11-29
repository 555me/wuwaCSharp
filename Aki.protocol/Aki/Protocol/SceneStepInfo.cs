using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SceneStepInfo : IMessage<SceneStepInfo>, IMessage, IEquatable<SceneStepInfo>, IDeepCloneable<SceneStepInfo>, IBufferMessage
{
	private static readonly MessageParser<SceneStepInfo> _parser = new MessageParser<SceneStepInfo>((Func<SceneStepInfo>)(() => new SceneStepInfo()));

	private UnknownFieldSet _unknownFields;

	public const int StepIdFieldNumber = 1;

	private int stepId_;

	public const int StatusFieldNumber = 2;

	private SceneStepStatus status_;

	public const int ProgressFieldNumber = 3;

	private static readonly FieldCodec<SceneStepConditionProgress> _repeated_progress_codec = FieldCodec.ForMessage<SceneStepConditionProgress>(26u, SceneStepConditionProgress.Parser);

	private readonly RepeatedField<SceneStepConditionProgress> progress_ = new RepeatedField<SceneStepConditionProgress>();

	public const int MultiPlayerProgressFieldNumber = 4;

	private static readonly FieldCodec<SceneStepPlayerProgress> _repeated_multiPlayerProgress_codec = FieldCodec.ForMessage<SceneStepPlayerProgress>(34u, SceneStepPlayerProgress.Parser);

	private readonly RepeatedField<SceneStepPlayerProgress> multiPlayerProgress_ = new RepeatedField<SceneStepPlayerProgress>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SceneStepInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StepId
	{
		get
		{
			return stepId_;
		}
		set
		{
			stepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepStatus Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SceneStepConditionProgress> Progress => progress_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SceneStepPlayerProgress> MultiPlayerProgress => multiPlayerProgress_;

	public static SceneStepInfo Create()
	{
		return new SceneStepInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepInfo(SceneStepInfo other)
		: this()
	{
		stepId_ = other.stepId_;
		status_ = other.status_;
		progress_ = other.progress_.Clone();
		multiPlayerProgress_ = other.multiPlayerProgress_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepInfo Clone()
	{
		return new SceneStepInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneStepInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneStepInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StepId != other.StepId)
		{
			return false;
		}
		if (Status != other.Status)
		{
			return false;
		}
		if (!progress_.Equals(other.progress_))
		{
			return false;
		}
		if (!multiPlayerProgress_.Equals(other.multiPlayerProgress_))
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
		if (StepId != 0)
		{
			num ^= StepId.GetHashCode();
		}
		if (Status != SceneStepStatus.Accepted)
		{
			num ^= Status.GetHashCode();
		}
		num ^= ((object)progress_).GetHashCode();
		num ^= ((object)multiPlayerProgress_).GetHashCode();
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
		if (StepId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(StepId);
		}
		if (Status != SceneStepStatus.Accepted)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Status);
		}
		progress_.WriteTo(ref output, _repeated_progress_codec);
		multiPlayerProgress_.WriteTo(ref output, _repeated_multiPlayerProgress_codec);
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
		if (StepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StepId);
		}
		if (Status != SceneStepStatus.Accepted)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Status);
		}
		num += progress_.CalculateSize(_repeated_progress_codec);
		num += multiPlayerProgress_.CalculateSize(_repeated_multiPlayerProgress_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneStepInfo other)
	{
		if (other != null)
		{
			if (other.StepId != 0)
			{
				StepId = other.StepId;
			}
			if (other.Status != SceneStepStatus.Accepted)
			{
				Status = other.Status;
			}
			progress_.Add((IEnumerable<SceneStepConditionProgress>)other.progress_);
			multiPlayerProgress_.Add((IEnumerable<SceneStepPlayerProgress>)other.multiPlayerProgress_);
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
				StepId = input.ReadInt32();
				break;
			case 16u:
				Status = (SceneStepStatus)input.ReadEnum();
				break;
			case 26u:
				progress_.AddEntriesFrom(ref input, _repeated_progress_codec);
				break;
			case 34u:
				multiPlayerProgress_.AddEntriesFrom(ref input, _repeated_multiPlayerProgress_codec);
				break;
			}
		}
	}
}
