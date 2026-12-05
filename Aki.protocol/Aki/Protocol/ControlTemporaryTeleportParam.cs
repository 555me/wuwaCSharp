using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ControlTemporaryTeleportParam : IMessage<ControlTemporaryTeleportParam>, IMessage, IEquatable<ControlTemporaryTeleportParam>, IDeepCloneable<ControlTemporaryTeleportParam>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TemporaryTeleportIdsFieldNumber = 1;

	private static readonly FieldCodec<long> _repeated_temporaryTeleportIds_codec = FieldCodec.ForInt64(10u);

	private readonly RepeatedField<long> temporaryTeleportIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> TemporaryTeleportIds => temporaryTeleportIds_;

	public static ControlTemporaryTeleportParam Create()
	{
		return new ControlTemporaryTeleportParam();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ControlTemporaryTeleportParam()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ControlTemporaryTeleportParam(ControlTemporaryTeleportParam other)
		: this()
	{
		temporaryTeleportIds_ = other.temporaryTeleportIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ControlTemporaryTeleportParam Clone()
	{
		return new ControlTemporaryTeleportParam(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ControlTemporaryTeleportParam);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ControlTemporaryTeleportParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!temporaryTeleportIds_.Equals(other.temporaryTeleportIds_))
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
		num ^= ((object)temporaryTeleportIds_).GetHashCode();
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
		temporaryTeleportIds_.WriteTo(ref output, _repeated_temporaryTeleportIds_codec);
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
		num += temporaryTeleportIds_.CalculateSize(_repeated_temporaryTeleportIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ControlTemporaryTeleportParam other)
	{
		if (other != null)
		{
			temporaryTeleportIds_.Add((IEnumerable<long>)other.temporaryTeleportIds_);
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
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				temporaryTeleportIds_.AddEntriesFrom(ref input, _repeated_temporaryTeleportIds_codec);
			}
		}
	}
}
