using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LevelPlayStateListRequest)]
public sealed class LevelPlayStateListRequest : IMessage<LevelPlayStateListRequest>, IMessage, IEquatable<LevelPlayStateListRequest>, IDeepCloneable<LevelPlayStateListRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstLevelPlayStateReqsFieldNumber = 9;

	private static readonly FieldCodec<InstLevelPlayStateReq> _repeated_instLevelPlayStateReqs_codec = FieldCodec.ForMessage<InstLevelPlayStateReq>(74u, InstLevelPlayStateReq.Parser);

	private readonly RepeatedField<InstLevelPlayStateReq> instLevelPlayStateReqs_ = new RepeatedField<InstLevelPlayStateReq>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<InstLevelPlayStateReq> InstLevelPlayStateReqs => instLevelPlayStateReqs_;

	public static LevelPlayStateListRequest Create()
	{
		return new LevelPlayStateListRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayStateListRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayStateListRequest(LevelPlayStateListRequest other)
		: this()
	{
		instLevelPlayStateReqs_ = other.instLevelPlayStateReqs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayStateListRequest Clone()
	{
		return new LevelPlayStateListRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LevelPlayStateListRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LevelPlayStateListRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!instLevelPlayStateReqs_.Equals(other.instLevelPlayStateReqs_))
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
		num ^= ((object)instLevelPlayStateReqs_).GetHashCode();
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
		instLevelPlayStateReqs_.WriteTo(ref output, _repeated_instLevelPlayStateReqs_codec);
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
		num += instLevelPlayStateReqs_.CalculateSize(_repeated_instLevelPlayStateReqs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LevelPlayStateListRequest other)
	{
		if (other != null)
		{
			instLevelPlayStateReqs_.Add((IEnumerable<InstLevelPlayStateReq>)other.instLevelPlayStateReqs_);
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
			if (num != 74)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				instLevelPlayStateReqs_.AddEntriesFrom(ref input, _repeated_instLevelPlayStateReqs_codec);
			}
		}
	}
}
