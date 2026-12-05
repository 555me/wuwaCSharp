using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneStepGroupInfoNotify)]
public sealed class SceneStepGroupInfoNotify : IMessage<SceneStepGroupInfoNotify>, IMessage, IEquatable<SceneStepGroupInfoNotify>, IDeepCloneable<SceneStepGroupInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StepGroupInfoFieldNumber = 13;

	private static readonly FieldCodec<SceneStepGroupInfo> _repeated_stepGroupInfo_codec = FieldCodec.ForMessage<SceneStepGroupInfo>(106u, SceneStepGroupInfo.Parser);

	private readonly RepeatedField<SceneStepGroupInfo> stepGroupInfo_ = new RepeatedField<SceneStepGroupInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SceneStepGroupInfo> StepGroupInfo => stepGroupInfo_;

	public static SceneStepGroupInfoNotify Create()
	{
		return new SceneStepGroupInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepGroupInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepGroupInfoNotify(SceneStepGroupInfoNotify other)
		: this()
	{
		stepGroupInfo_ = other.stepGroupInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneStepGroupInfoNotify Clone()
	{
		return new SceneStepGroupInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneStepGroupInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneStepGroupInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!stepGroupInfo_.Equals(other.stepGroupInfo_))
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
		num ^= ((object)stepGroupInfo_).GetHashCode();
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
		stepGroupInfo_.WriteTo(ref output, _repeated_stepGroupInfo_codec);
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
		num += stepGroupInfo_.CalculateSize(_repeated_stepGroupInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneStepGroupInfoNotify other)
	{
		if (other != null)
		{
			stepGroupInfo_.Add((IEnumerable<SceneStepGroupInfo>)other.stepGroupInfo_);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				stepGroupInfo_.AddEntriesFrom(ref input, _repeated_stepGroupInfo_codec);
			}
		}
	}
}
