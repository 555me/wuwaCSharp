using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ClientPullResourcePackageResponse)]
public sealed class ClientPullResourcePackageResponse : IMessage<ClientPullResourcePackageResponse>, IMessage, IEquatable<ClientPullResourcePackageResponse>, IDeepCloneable<ClientPullResourcePackageResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorIdFieldNumber = 2;

	private ErrorCode errorId_;

	public const int FinishMp4QuestIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_finishMp4QuestIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> finishMp4QuestIds_ = new RepeatedField<int>();

	public const int NeedConfirmQuestIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_needConfirmQuestIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> needConfirmQuestIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorId
	{
		get
		{
			return errorId_;
		}
		set
		{
			errorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FinishMp4QuestIds => finishMp4QuestIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> NeedConfirmQuestIds => needConfirmQuestIds_;

	public static ClientPullResourcePackageResponse Create()
	{
		return new ClientPullResourcePackageResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientPullResourcePackageResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientPullResourcePackageResponse(ClientPullResourcePackageResponse other)
		: this()
	{
		errorId_ = other.errorId_;
		finishMp4QuestIds_ = other.finishMp4QuestIds_.Clone();
		needConfirmQuestIds_ = other.needConfirmQuestIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientPullResourcePackageResponse Clone()
	{
		return new ClientPullResourcePackageResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ClientPullResourcePackageResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ClientPullResourcePackageResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorId != other.ErrorId)
		{
			return false;
		}
		if (!finishMp4QuestIds_.Equals(other.finishMp4QuestIds_))
		{
			return false;
		}
		if (!needConfirmQuestIds_.Equals(other.needConfirmQuestIds_))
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
		if (ErrorId != ErrorCode.Success)
		{
			num ^= ErrorId.GetHashCode();
		}
		num ^= ((object)finishMp4QuestIds_).GetHashCode();
		num ^= ((object)needConfirmQuestIds_).GetHashCode();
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
		if (ErrorId != ErrorCode.Success)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ErrorId);
		}
		finishMp4QuestIds_.WriteTo(ref output, _repeated_finishMp4QuestIds_codec);
		needConfirmQuestIds_.WriteTo(ref output, _repeated_needConfirmQuestIds_codec);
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
		if (ErrorId != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorId);
		}
		num += finishMp4QuestIds_.CalculateSize(_repeated_finishMp4QuestIds_codec);
		num += needConfirmQuestIds_.CalculateSize(_repeated_needConfirmQuestIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ClientPullResourcePackageResponse other)
	{
		if (other != null)
		{
			if (other.ErrorId != ErrorCode.Success)
			{
				ErrorId = other.ErrorId;
			}
			finishMp4QuestIds_.Add((IEnumerable<int>)other.finishMp4QuestIds_);
			needConfirmQuestIds_.Add((IEnumerable<int>)other.needConfirmQuestIds_);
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
			case 16u:
				ErrorId = (ErrorCode)input.ReadEnum();
				break;
			case 48u:
			case 50u:
				finishMp4QuestIds_.AddEntriesFrom(ref input, _repeated_finishMp4QuestIds_codec);
				break;
			case 120u:
			case 122u:
				needConfirmQuestIds_.AddEntriesFrom(ref input, _repeated_needConfirmQuestIds_codec);
				break;
			}
		}
	}
}
