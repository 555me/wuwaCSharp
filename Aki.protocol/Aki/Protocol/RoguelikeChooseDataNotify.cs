using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoguelikeChooseDataNotify)]
public sealed class RoguelikeChooseDataNotify : IMessage<RoguelikeChooseDataNotify>, IMessage, IEquatable<RoguelikeChooseDataNotify>, IDeepCloneable<RoguelikeChooseDataNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoguelikeChooseDataListFieldNumber = 11;

	private static readonly FieldCodec<RoguelikeChooseData> _repeated_roguelikeChooseDataList_codec = FieldCodec.ForMessage<RoguelikeChooseData>(90u, RoguelikeChooseData.Parser);

	private readonly RepeatedField<RoguelikeChooseData> roguelikeChooseDataList_ = new RepeatedField<RoguelikeChooseData>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoguelikeChooseData> RoguelikeChooseDataList => roguelikeChooseDataList_;

	public static RoguelikeChooseDataNotify Create()
	{
		return new RoguelikeChooseDataNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeChooseDataNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeChooseDataNotify(RoguelikeChooseDataNotify other)
		: this()
	{
		roguelikeChooseDataList_ = other.roguelikeChooseDataList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeChooseDataNotify Clone()
	{
		return new RoguelikeChooseDataNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeChooseDataNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeChooseDataNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roguelikeChooseDataList_.Equals(other.roguelikeChooseDataList_))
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
		num ^= ((object)roguelikeChooseDataList_).GetHashCode();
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
		roguelikeChooseDataList_.WriteTo(ref output, _repeated_roguelikeChooseDataList_codec);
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
		num += roguelikeChooseDataList_.CalculateSize(_repeated_roguelikeChooseDataList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeChooseDataNotify other)
	{
		if (other != null)
		{
			roguelikeChooseDataList_.Add((IEnumerable<RoguelikeChooseData>)other.roguelikeChooseDataList_);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				roguelikeChooseDataList_.AddEntriesFrom(ref input, _repeated_roguelikeChooseDataList_codec);
			}
		}
	}
}
