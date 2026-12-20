using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerTitleUpdateNotify)]
public sealed class PlayerTitleUpdateNotify : IMessage<PlayerTitleUpdateNotify>, IMessage, IEquatable<PlayerTitleUpdateNotify>, IDeepCloneable<PlayerTitleUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerTitleInfosFieldNumber = 4;

	private static readonly FieldCodec<PlayerTitleInfo> _repeated_playerTitleInfos_codec = FieldCodec.ForMessage<PlayerTitleInfo>(34u, PlayerTitleInfo.Parser);

	private readonly RepeatedField<PlayerTitleInfo> playerTitleInfos_ = new RepeatedField<PlayerTitleInfo>();

	public const int RemovedPlayerTitleIdsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_removedPlayerTitleIds_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> removedPlayerTitleIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PlayerTitleInfo> PlayerTitleInfos => playerTitleInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RemovedPlayerTitleIds => removedPlayerTitleIds_;

	public static PlayerTitleUpdateNotify Create()
	{
		return new PlayerTitleUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerTitleUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerTitleUpdateNotify(PlayerTitleUpdateNotify other)
		: this()
	{
		playerTitleInfos_ = other.playerTitleInfos_.Clone();
		removedPlayerTitleIds_ = other.removedPlayerTitleIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerTitleUpdateNotify Clone()
	{
		return new PlayerTitleUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerTitleUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerTitleUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!playerTitleInfos_.Equals(other.playerTitleInfos_))
		{
			return false;
		}
		if (!removedPlayerTitleIds_.Equals(other.removedPlayerTitleIds_))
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
		num ^= ((object)playerTitleInfos_).GetHashCode();
		num ^= ((object)removedPlayerTitleIds_).GetHashCode();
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
		playerTitleInfos_.WriteTo(ref output, _repeated_playerTitleInfos_codec);
		removedPlayerTitleIds_.WriteTo(ref output, _repeated_removedPlayerTitleIds_codec);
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
		num += playerTitleInfos_.CalculateSize(_repeated_playerTitleInfos_codec);
		num += removedPlayerTitleIds_.CalculateSize(_repeated_removedPlayerTitleIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerTitleUpdateNotify other)
	{
		if (other != null)
		{
			playerTitleInfos_.Add((IEnumerable<PlayerTitleInfo>)other.playerTitleInfos_);
			removedPlayerTitleIds_.Add((IEnumerable<int>)other.removedPlayerTitleIds_);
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
			case 34u:
				playerTitleInfos_.AddEntriesFrom(ref input, _repeated_playerTitleInfos_codec);
				break;
			case 112u:
			case 114u:
				removedPlayerTitleIds_.AddEntriesFrom(ref input, _repeated_removedPlayerTitleIds_codec);
				break;
			}
		}
	}
}
