using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Ai;

[NetMessage(EMessageId.AiBlackboardCdRequest)]
public sealed class AiBlackboardCdRequest : IMessage<AiBlackboardCdRequest>, IMessage, IEquatable<AiBlackboardCdRequest>, IDeepCloneable<AiBlackboardCdRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AiBlackboardCdModifyFieldNumber = 7;

	private static readonly FieldCodec<Int2Long> _repeated_aiBlackboardCdModify_codec = FieldCodec.ForMessage<Int2Long>(58u, Int2Long.Parser);

	private readonly RepeatedField<Int2Long> aiBlackboardCdModify_ = new RepeatedField<Int2Long>();

	public const int AiBlackboardCdCompleteFieldNumber = 13;

	private static readonly FieldCodec<Int2Bool> _repeated_aiBlackboardCdComplete_codec = FieldCodec.ForMessage<Int2Bool>(106u, Int2Bool.Parser);

	private readonly RepeatedField<Int2Bool> aiBlackboardCdComplete_ = new RepeatedField<Int2Bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Int2Long> AiBlackboardCdModify => aiBlackboardCdModify_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Int2Bool> AiBlackboardCdComplete => aiBlackboardCdComplete_;

	public static AiBlackboardCdRequest Create()
	{
		return new AiBlackboardCdRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiBlackboardCdRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiBlackboardCdRequest(AiBlackboardCdRequest other)
		: this()
	{
		aiBlackboardCdModify_ = other.aiBlackboardCdModify_.Clone();
		aiBlackboardCdComplete_ = other.aiBlackboardCdComplete_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiBlackboardCdRequest Clone()
	{
		return new AiBlackboardCdRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AiBlackboardCdRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AiBlackboardCdRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!aiBlackboardCdModify_.Equals(other.aiBlackboardCdModify_))
		{
			return false;
		}
		if (!aiBlackboardCdComplete_.Equals(other.aiBlackboardCdComplete_))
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
		num ^= ((object)aiBlackboardCdModify_).GetHashCode();
		num ^= ((object)aiBlackboardCdComplete_).GetHashCode();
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
		aiBlackboardCdModify_.WriteTo(ref output, _repeated_aiBlackboardCdModify_codec);
		aiBlackboardCdComplete_.WriteTo(ref output, _repeated_aiBlackboardCdComplete_codec);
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
		num += aiBlackboardCdModify_.CalculateSize(_repeated_aiBlackboardCdModify_codec);
		num += aiBlackboardCdComplete_.CalculateSize(_repeated_aiBlackboardCdComplete_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AiBlackboardCdRequest other)
	{
		if (other != null)
		{
			aiBlackboardCdModify_.Add((IEnumerable<Int2Long>)other.aiBlackboardCdModify_);
			aiBlackboardCdComplete_.Add((IEnumerable<Int2Bool>)other.aiBlackboardCdComplete_);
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
			case 58u:
				aiBlackboardCdModify_.AddEntriesFrom(ref input, _repeated_aiBlackboardCdModify_codec);
				break;
			case 106u:
				aiBlackboardCdComplete_.AddEntriesFrom(ref input, _repeated_aiBlackboardCdComplete_codec);
				break;
			}
		}
	}
}
