using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EdgeRunnerPreUnlockAvailableNotify)]
public sealed class EdgeRunnerPreUnlockAvailableNotify : IMessage<EdgeRunnerPreUnlockAvailableNotify>, IMessage, IEquatable<EdgeRunnerPreUnlockAvailableNotify>, IDeepCloneable<EdgeRunnerPreUnlockAvailableNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PreUnlockIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_preUnlockIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> preUnlockIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PreUnlockIds => preUnlockIds_;

	public static EdgeRunnerPreUnlockAvailableNotify Create()
	{
		return new EdgeRunnerPreUnlockAvailableNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerPreUnlockAvailableNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerPreUnlockAvailableNotify(EdgeRunnerPreUnlockAvailableNotify other)
		: this()
	{
		preUnlockIds_ = other.preUnlockIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerPreUnlockAvailableNotify Clone()
	{
		return new EdgeRunnerPreUnlockAvailableNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EdgeRunnerPreUnlockAvailableNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EdgeRunnerPreUnlockAvailableNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!preUnlockIds_.Equals(other.preUnlockIds_))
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
		num ^= ((object)preUnlockIds_).GetHashCode();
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
		preUnlockIds_.WriteTo(ref output, _repeated_preUnlockIds_codec);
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
		num += preUnlockIds_.CalculateSize(_repeated_preUnlockIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EdgeRunnerPreUnlockAvailableNotify other)
	{
		if (other != null)
		{
			preUnlockIds_.Add((IEnumerable<int>)other.preUnlockIds_);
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
			if (num != 88 && num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				preUnlockIds_.AddEntriesFrom(ref input, _repeated_preUnlockIds_codec);
			}
		}
	}
}
