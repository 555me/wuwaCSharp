using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WaitQuestConfirmResourceNotify)]
public sealed class WaitQuestConfirmResourceNotify : IMessage<WaitQuestConfirmResourceNotify>, IMessage, IEquatable<WaitQuestConfirmResourceNotify>, IDeepCloneable<WaitQuestConfirmResourceNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LackResourceQuestIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_lackResourceQuestIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> lackResourceQuestIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LackResourceQuestIds => lackResourceQuestIds_;

	public static WaitQuestConfirmResourceNotify Create()
	{
		return new WaitQuestConfirmResourceNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WaitQuestConfirmResourceNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WaitQuestConfirmResourceNotify(WaitQuestConfirmResourceNotify other)
		: this()
	{
		lackResourceQuestIds_ = other.lackResourceQuestIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WaitQuestConfirmResourceNotify Clone()
	{
		return new WaitQuestConfirmResourceNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WaitQuestConfirmResourceNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WaitQuestConfirmResourceNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!lackResourceQuestIds_.Equals(other.lackResourceQuestIds_))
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
		num ^= ((object)lackResourceQuestIds_).GetHashCode();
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
		lackResourceQuestIds_.WriteTo(ref output, _repeated_lackResourceQuestIds_codec);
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
		num += lackResourceQuestIds_.CalculateSize(_repeated_lackResourceQuestIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WaitQuestConfirmResourceNotify other)
	{
		if (other != null)
		{
			lackResourceQuestIds_.Add((IEnumerable<int>)other.lackResourceQuestIds_);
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
			if (num != 120 && num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				lackResourceQuestIds_.AddEntriesFrom(ref input, _repeated_lackResourceQuestIds_codec);
			}
		}
	}
}
