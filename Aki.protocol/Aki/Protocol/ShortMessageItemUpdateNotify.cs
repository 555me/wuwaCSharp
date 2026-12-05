using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ShortMessageItemUpdateNotify)]
public sealed class ShortMessageItemUpdateNotify : IMessage<ShortMessageItemUpdateNotify>, IMessage, IEquatable<ShortMessageItemUpdateNotify>, IDeepCloneable<ShortMessageItemUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BubbleIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_bubbleIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> bubbleIds_ = new RepeatedField<int>();

	public const int ChatBgIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_chatBgIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> chatBgIds_ = new RepeatedField<int>();

	public const int ChatThemeIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_chatThemeIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> chatThemeIds_ = new RepeatedField<int>();

	public const int ChatCharmIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_chatCharmIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> chatCharmIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BubbleIds => bubbleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ChatBgIds => chatBgIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ChatThemeIds => chatThemeIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ChatCharmIds => chatCharmIds_;

	public static ShortMessageItemUpdateNotify Create()
	{
		return new ShortMessageItemUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageItemUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageItemUpdateNotify(ShortMessageItemUpdateNotify other)
		: this()
	{
		bubbleIds_ = other.bubbleIds_.Clone();
		chatBgIds_ = other.chatBgIds_.Clone();
		chatThemeIds_ = other.chatThemeIds_.Clone();
		chatCharmIds_ = other.chatCharmIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageItemUpdateNotify Clone()
	{
		return new ShortMessageItemUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShortMessageItemUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShortMessageItemUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!bubbleIds_.Equals(other.bubbleIds_))
		{
			return false;
		}
		if (!chatBgIds_.Equals(other.chatBgIds_))
		{
			return false;
		}
		if (!chatThemeIds_.Equals(other.chatThemeIds_))
		{
			return false;
		}
		if (!chatCharmIds_.Equals(other.chatCharmIds_))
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
		num ^= ((object)bubbleIds_).GetHashCode();
		num ^= ((object)chatBgIds_).GetHashCode();
		num ^= ((object)chatThemeIds_).GetHashCode();
		num ^= ((object)chatCharmIds_).GetHashCode();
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
		chatCharmIds_.WriteTo(ref output, _repeated_chatCharmIds_codec);
		chatThemeIds_.WriteTo(ref output, _repeated_chatThemeIds_codec);
		bubbleIds_.WriteTo(ref output, _repeated_bubbleIds_codec);
		chatBgIds_.WriteTo(ref output, _repeated_chatBgIds_codec);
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
		num += bubbleIds_.CalculateSize(_repeated_bubbleIds_codec);
		num += chatBgIds_.CalculateSize(_repeated_chatBgIds_codec);
		num += chatThemeIds_.CalculateSize(_repeated_chatThemeIds_codec);
		num += chatCharmIds_.CalculateSize(_repeated_chatCharmIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShortMessageItemUpdateNotify other)
	{
		if (other != null)
		{
			bubbleIds_.Add((IEnumerable<int>)other.bubbleIds_);
			chatBgIds_.Add((IEnumerable<int>)other.chatBgIds_);
			chatThemeIds_.Add((IEnumerable<int>)other.chatThemeIds_);
			chatCharmIds_.Add((IEnumerable<int>)other.chatCharmIds_);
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
			case 10u:
				chatCharmIds_.AddEntriesFrom(ref input, _repeated_chatCharmIds_codec);
				break;
			case 24u:
			case 26u:
				chatThemeIds_.AddEntriesFrom(ref input, _repeated_chatThemeIds_codec);
				break;
			case 88u:
			case 90u:
				bubbleIds_.AddEntriesFrom(ref input, _repeated_bubbleIds_codec);
				break;
			case 120u:
			case 122u:
				chatBgIds_.AddEntriesFrom(ref input, _repeated_chatBgIds_codec);
				break;
			}
		}
	}
}
