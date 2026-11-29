using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneBlockSplitHumanChangleNotify)]
public sealed class SceneBlockSplitHumanChangleNotify : IMessage<SceneBlockSplitHumanChangleNotify>, IMessage, IEquatable<SceneBlockSplitHumanChangleNotify>, IDeepCloneable<SceneBlockSplitHumanChangleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 14;

	private int playerId_;

	public const int DownloadBlockIdFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_downloadBlockId_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> downloadBlockId_ = new RepeatedField<int>();

	public const int DeleteBlockIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_deleteBlockId_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> deleteBlockId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DownloadBlockId => downloadBlockId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DeleteBlockId => deleteBlockId_;

	public static SceneBlockSplitHumanChangleNotify Create()
	{
		return new SceneBlockSplitHumanChangleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockSplitHumanChangleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockSplitHumanChangleNotify(SceneBlockSplitHumanChangleNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		downloadBlockId_ = other.downloadBlockId_.Clone();
		deleteBlockId_ = other.deleteBlockId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneBlockSplitHumanChangleNotify Clone()
	{
		return new SceneBlockSplitHumanChangleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneBlockSplitHumanChangleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneBlockSplitHumanChangleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (!downloadBlockId_.Equals(other.downloadBlockId_))
		{
			return false;
		}
		if (!deleteBlockId_.Equals(other.deleteBlockId_))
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		num ^= ((object)downloadBlockId_).GetHashCode();
		num ^= ((object)deleteBlockId_).GetHashCode();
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
		deleteBlockId_.WriteTo(ref output, _repeated_deleteBlockId_codec);
		downloadBlockId_.WriteTo(ref output, _repeated_downloadBlockId_codec);
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(PlayerId);
		}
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		num += downloadBlockId_.CalculateSize(_repeated_downloadBlockId_codec);
		num += deleteBlockId_.CalculateSize(_repeated_deleteBlockId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneBlockSplitHumanChangleNotify other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			downloadBlockId_.Add((IEnumerable<int>)other.downloadBlockId_);
			deleteBlockId_.Add((IEnumerable<int>)other.deleteBlockId_);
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
			case 24u:
			case 26u:
				deleteBlockId_.AddEntriesFrom(ref input, _repeated_deleteBlockId_codec);
				break;
			case 104u:
			case 106u:
				downloadBlockId_.AddEntriesFrom(ref input, _repeated_downloadBlockId_codec);
				break;
			case 112u:
				PlayerId = input.ReadInt32();
				break;
			}
		}
	}
}
