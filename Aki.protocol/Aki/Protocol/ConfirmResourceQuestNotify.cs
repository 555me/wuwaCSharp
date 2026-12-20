using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ConfirmResourceQuestNotify)]
public sealed class ConfirmResourceQuestNotify : IMessage<ConfirmResourceQuestNotify>, IMessage, IEquatable<ConfirmResourceQuestNotify>, IDeepCloneable<ConfirmResourceQuestNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int QuestIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_questIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> questIds_ = new RepeatedField<int>();

	public const int SceneInfoFieldNumber = 8;

	private static readonly FieldCodec<ConfirmResourceSceneInfo> _repeated_sceneInfo_codec = FieldCodec.ForMessage<ConfirmResourceSceneInfo>(66u, ConfirmResourceSceneInfo.Parser);

	private readonly RepeatedField<ConfirmResourceSceneInfo> sceneInfo_ = new RepeatedField<ConfirmResourceSceneInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> QuestIds => questIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConfirmResourceSceneInfo> SceneInfo => sceneInfo_;

	public static ConfirmResourceQuestNotify Create()
	{
		return new ConfirmResourceQuestNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConfirmResourceQuestNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConfirmResourceQuestNotify(ConfirmResourceQuestNotify other)
		: this()
	{
		questIds_ = other.questIds_.Clone();
		sceneInfo_ = other.sceneInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConfirmResourceQuestNotify Clone()
	{
		return new ConfirmResourceQuestNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConfirmResourceQuestNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConfirmResourceQuestNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!questIds_.Equals(other.questIds_))
		{
			return false;
		}
		if (!sceneInfo_.Equals(other.sceneInfo_))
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
		num ^= ((object)questIds_).GetHashCode();
		num ^= ((object)sceneInfo_).GetHashCode();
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
		sceneInfo_.WriteTo(ref output, _repeated_sceneInfo_codec);
		questIds_.WriteTo(ref output, _repeated_questIds_codec);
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
		num += questIds_.CalculateSize(_repeated_questIds_codec);
		num += sceneInfo_.CalculateSize(_repeated_sceneInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConfirmResourceQuestNotify other)
	{
		if (other != null)
		{
			questIds_.Add((IEnumerable<int>)other.questIds_);
			sceneInfo_.Add((IEnumerable<ConfirmResourceSceneInfo>)other.sceneInfo_);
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
			case 66u:
				sceneInfo_.AddEntriesFrom(ref input, _repeated_sceneInfo_codec);
				break;
			case 120u:
			case 122u:
				questIds_.AddEntriesFrom(ref input, _repeated_questIds_codec);
				break;
			}
		}
	}
}
