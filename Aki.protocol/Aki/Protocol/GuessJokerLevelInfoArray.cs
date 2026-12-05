using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GuessJokerLevelInfoArray : IMessage<GuessJokerLevelInfoArray>, IMessage, IEquatable<GuessJokerLevelInfoArray>, IDeepCloneable<GuessJokerLevelInfoArray>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GuessJokerLevelInfosFieldNumber = 1;

	private static readonly FieldCodec<GuessJokerLevelInfo> _repeated_guessJokerLevelInfos_codec = FieldCodec.ForMessage<GuessJokerLevelInfo>(10u, GuessJokerLevelInfo.Parser);

	private readonly RepeatedField<GuessJokerLevelInfo> guessJokerLevelInfos_ = new RepeatedField<GuessJokerLevelInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GuessJokerLevelInfo> GuessJokerLevelInfos => guessJokerLevelInfos_;

	public static GuessJokerLevelInfoArray Create()
	{
		return new GuessJokerLevelInfoArray();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GuessJokerLevelInfoArray()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GuessJokerLevelInfoArray(GuessJokerLevelInfoArray other)
		: this()
	{
		guessJokerLevelInfos_ = other.guessJokerLevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GuessJokerLevelInfoArray Clone()
	{
		return new GuessJokerLevelInfoArray(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GuessJokerLevelInfoArray);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GuessJokerLevelInfoArray other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!guessJokerLevelInfos_.Equals(other.guessJokerLevelInfos_))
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
		num ^= ((object)guessJokerLevelInfos_).GetHashCode();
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
		guessJokerLevelInfos_.WriteTo(ref output, _repeated_guessJokerLevelInfos_codec);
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
		num += guessJokerLevelInfos_.CalculateSize(_repeated_guessJokerLevelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GuessJokerLevelInfoArray other)
	{
		if (other != null)
		{
			guessJokerLevelInfos_.Add((IEnumerable<GuessJokerLevelInfo>)other.guessJokerLevelInfos_);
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
				guessJokerLevelInfos_.AddEntriesFrom(ref input, _repeated_guessJokerLevelInfos_codec);
			}
		}
	}
}
