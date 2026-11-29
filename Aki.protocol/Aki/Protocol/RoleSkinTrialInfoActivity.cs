using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleSkinTrialInfoActivity : IMessage<RoleSkinTrialInfoActivity>, IMessage, IEquatable<RoleSkinTrialInfoActivity>, IDeepCloneable<RoleSkinTrialInfoActivity>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleSkinTrialTaskFieldNumber = 1;

	private static readonly FieldCodec<RoleSkinTrialTask> _repeated_roleSkinTrialTask_codec = FieldCodec.ForMessage<RoleSkinTrialTask>(10u, Aki.Protocol.RoleSkinTrialTask.Parser);

	private readonly RepeatedField<RoleSkinTrialTask> roleSkinTrialTask_ = new RepeatedField<RoleSkinTrialTask>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleSkinTrialTask> RoleSkinTrialTask => roleSkinTrialTask_;

	public static RoleSkinTrialInfoActivity Create()
	{
		return new RoleSkinTrialInfoActivity();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinTrialInfoActivity()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinTrialInfoActivity(RoleSkinTrialInfoActivity other)
		: this()
	{
		roleSkinTrialTask_ = other.roleSkinTrialTask_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinTrialInfoActivity Clone()
	{
		return new RoleSkinTrialInfoActivity(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleSkinTrialInfoActivity);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleSkinTrialInfoActivity other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roleSkinTrialTask_.Equals(other.roleSkinTrialTask_))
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
		num ^= ((object)roleSkinTrialTask_).GetHashCode();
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
		roleSkinTrialTask_.WriteTo(ref output, _repeated_roleSkinTrialTask_codec);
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
		num += roleSkinTrialTask_.CalculateSize(_repeated_roleSkinTrialTask_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleSkinTrialInfoActivity other)
	{
		if (other != null)
		{
			roleSkinTrialTask_.Add((IEnumerable<RoleSkinTrialTask>)other.roleSkinTrialTask_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				roleSkinTrialTask_.AddEntriesFrom(ref input, _repeated_roleSkinTrialTask_codec);
			}
		}
	}
}
