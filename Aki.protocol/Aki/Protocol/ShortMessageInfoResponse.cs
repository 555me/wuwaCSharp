using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ShortMessageInfoResponse)]
public sealed class ShortMessageInfoResponse : IMessage<ShortMessageInfoResponse>, IMessage, IEquatable<ShortMessageInfoResponse>, IDeepCloneable<ShortMessageInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ShortMessageInfosFieldNumber = 13;

	private static readonly FieldCodec<ShortMessageInfo> _repeated_shortMessageInfos_codec = FieldCodec.ForMessage<ShortMessageInfo>(106u, ShortMessageInfo.Parser);

	private readonly RepeatedField<ShortMessageInfo> shortMessageInfos_ = new RepeatedField<ShortMessageInfo>();

	public const int BubbleIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_bubbleIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> bubbleIds_ = new RepeatedField<int>();

	public const int BubbleIdFieldNumber = 12;

	private int bubbleId_;

	public const int ChatBgIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_chatBgIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> chatBgIds_ = new RepeatedField<int>();

	public const int ChatBgIdFieldNumber = 2;

	private int chatBgId_;

	public const int ErrCodeFieldNumber = 14;

	private ErrorCode errCode_;

	public const int PartnerChangeFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_partnerChange_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> partnerChange_ = new RepeatedField<int>();

	public const int ChatThemeIdFieldNumber = 6;

	private int chatThemeId_;

	public const int ChatThemeIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_chatThemeIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> chatThemeIds_ = new RepeatedField<int>();

	public const int ChatCharmIdFieldNumber = 11;

	private int chatCharmId_;

	public const int ChatCharmIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_chatCharmIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> chatCharmIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ShortMessageInfo> ShortMessageInfos => shortMessageInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BubbleIds => bubbleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BubbleId
	{
		get
		{
			return bubbleId_;
		}
		set
		{
			bubbleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ChatBgIds => chatBgIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChatBgId
	{
		get
		{
			return chatBgId_;
		}
		set
		{
			chatBgId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PartnerChange => partnerChange_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChatThemeId
	{
		get
		{
			return chatThemeId_;
		}
		set
		{
			chatThemeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ChatThemeIds => chatThemeIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChatCharmId
	{
		get
		{
			return chatCharmId_;
		}
		set
		{
			chatCharmId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ChatCharmIds => chatCharmIds_;

	public static ShortMessageInfoResponse Create()
	{
		return new ShortMessageInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageInfoResponse(ShortMessageInfoResponse other)
		: this()
	{
		shortMessageInfos_ = other.shortMessageInfos_.Clone();
		bubbleIds_ = other.bubbleIds_.Clone();
		bubbleId_ = other.bubbleId_;
		chatBgIds_ = other.chatBgIds_.Clone();
		chatBgId_ = other.chatBgId_;
		errCode_ = other.errCode_;
		partnerChange_ = other.partnerChange_.Clone();
		chatThemeId_ = other.chatThemeId_;
		chatThemeIds_ = other.chatThemeIds_.Clone();
		chatCharmId_ = other.chatCharmId_;
		chatCharmIds_ = other.chatCharmIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageInfoResponse Clone()
	{
		return new ShortMessageInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShortMessageInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShortMessageInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!shortMessageInfos_.Equals(other.shortMessageInfos_))
		{
			return false;
		}
		if (!bubbleIds_.Equals(other.bubbleIds_))
		{
			return false;
		}
		if (BubbleId != other.BubbleId)
		{
			return false;
		}
		if (!chatBgIds_.Equals(other.chatBgIds_))
		{
			return false;
		}
		if (ChatBgId != other.ChatBgId)
		{
			return false;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
		}
		if (!partnerChange_.Equals(other.partnerChange_))
		{
			return false;
		}
		if (ChatThemeId != other.ChatThemeId)
		{
			return false;
		}
		if (!chatThemeIds_.Equals(other.chatThemeIds_))
		{
			return false;
		}
		if (ChatCharmId != other.ChatCharmId)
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
		num ^= ((object)shortMessageInfos_).GetHashCode();
		num ^= ((object)bubbleIds_).GetHashCode();
		if (BubbleId != 0)
		{
			num ^= BubbleId.GetHashCode();
		}
		num ^= ((object)chatBgIds_).GetHashCode();
		if (ChatBgId != 0)
		{
			num ^= ChatBgId.GetHashCode();
		}
		if (ErrCode != ErrorCode.Success)
		{
			num ^= ErrCode.GetHashCode();
		}
		num ^= ((object)partnerChange_).GetHashCode();
		if (ChatThemeId != 0)
		{
			num ^= ChatThemeId.GetHashCode();
		}
		num ^= ((object)chatThemeIds_).GetHashCode();
		if (ChatCharmId != 0)
		{
			num ^= ChatCharmId.GetHashCode();
		}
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
		chatBgIds_.WriteTo(ref output, _repeated_chatBgIds_codec);
		if (ChatBgId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ChatBgId);
		}
		partnerChange_.WriteTo(ref output, _repeated_partnerChange_codec);
		if (ChatThemeId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ChatThemeId);
		}
		bubbleIds_.WriteTo(ref output, _repeated_bubbleIds_codec);
		chatThemeIds_.WriteTo(ref output, _repeated_chatThemeIds_codec);
		if (ChatCharmId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(ChatCharmId);
		}
		if (BubbleId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(BubbleId);
		}
		shortMessageInfos_.WriteTo(ref output, _repeated_shortMessageInfos_codec);
		if (ErrCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)ErrCode);
		}
		chatCharmIds_.WriteTo(ref output, _repeated_chatCharmIds_codec);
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
		num += shortMessageInfos_.CalculateSize(_repeated_shortMessageInfos_codec);
		num += bubbleIds_.CalculateSize(_repeated_bubbleIds_codec);
		if (BubbleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BubbleId);
		}
		num += chatBgIds_.CalculateSize(_repeated_chatBgIds_codec);
		if (ChatBgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChatBgId);
		}
		if (ErrCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrCode);
		}
		num += partnerChange_.CalculateSize(_repeated_partnerChange_codec);
		if (ChatThemeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChatThemeId);
		}
		num += chatThemeIds_.CalculateSize(_repeated_chatThemeIds_codec);
		if (ChatCharmId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChatCharmId);
		}
		num += chatCharmIds_.CalculateSize(_repeated_chatCharmIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShortMessageInfoResponse other)
	{
		if (other != null)
		{
			shortMessageInfos_.Add((IEnumerable<ShortMessageInfo>)other.shortMessageInfos_);
			bubbleIds_.Add((IEnumerable<int>)other.bubbleIds_);
			if (other.BubbleId != 0)
			{
				BubbleId = other.BubbleId;
			}
			chatBgIds_.Add((IEnumerable<int>)other.chatBgIds_);
			if (other.ChatBgId != 0)
			{
				ChatBgId = other.ChatBgId;
			}
			if (other.ErrCode != ErrorCode.Success)
			{
				ErrCode = other.ErrCode;
			}
			partnerChange_.Add((IEnumerable<int>)other.partnerChange_);
			if (other.ChatThemeId != 0)
			{
				ChatThemeId = other.ChatThemeId;
			}
			chatThemeIds_.Add((IEnumerable<int>)other.chatThemeIds_);
			if (other.ChatCharmId != 0)
			{
				ChatCharmId = other.ChatCharmId;
			}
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
				chatBgIds_.AddEntriesFrom(ref input, _repeated_chatBgIds_codec);
				break;
			case 16u:
				ChatBgId = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				partnerChange_.AddEntriesFrom(ref input, _repeated_partnerChange_codec);
				break;
			case 48u:
				ChatThemeId = input.ReadInt32();
				break;
			case 72u:
			case 74u:
				bubbleIds_.AddEntriesFrom(ref input, _repeated_bubbleIds_codec);
				break;
			case 80u:
			case 82u:
				chatThemeIds_.AddEntriesFrom(ref input, _repeated_chatThemeIds_codec);
				break;
			case 88u:
				ChatCharmId = input.ReadInt32();
				break;
			case 96u:
				BubbleId = input.ReadInt32();
				break;
			case 106u:
				shortMessageInfos_.AddEntriesFrom(ref input, _repeated_shortMessageInfos_codec);
				break;
			case 112u:
				ErrCode = (ErrorCode)input.ReadEnum();
				break;
			case 120u:
			case 122u:
				chatCharmIds_.AddEntriesFrom(ref input, _repeated_chatCharmIds_codec);
				break;
			}
		}
	}
}
