using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerTitleInfoUpdateNotify)]
public sealed class PlayerTitleInfoUpdateNotify : IMessage<PlayerTitleInfoUpdateNotify>, IMessage, IEquatable<PlayerTitleInfoUpdateNotify>, IDeepCloneable<PlayerTitleInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerTitleInfoFieldNumber = 11;

	private static readonly FieldCodec<PlayerTitleInfo> _repeated_playerTitleInfo_codec = FieldCodec.ForMessage<PlayerTitleInfo>(90u, Aki.Protocol.PlayerTitleInfo.Parser);

	private readonly RepeatedField<PlayerTitleInfo> playerTitleInfo_ = new RepeatedField<PlayerTitleInfo>();

	public const int PlayerTitleLimitInfosFieldNumber = 3;

	private static readonly FieldCodec<PlayerTitleLimitInfo> _repeated_playerTitleLimitInfos_codec = FieldCodec.ForMessage<PlayerTitleLimitInfo>(26u, PlayerTitleLimitInfo.Parser);

	private readonly RepeatedField<PlayerTitleLimitInfo> playerTitleLimitInfos_ = new RepeatedField<PlayerTitleLimitInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PlayerTitleInfo> PlayerTitleInfo => playerTitleInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PlayerTitleLimitInfo> PlayerTitleLimitInfos => playerTitleLimitInfos_;

	public static PlayerTitleInfoUpdateNotify Create()
	{
		return new PlayerTitleInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerTitleInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerTitleInfoUpdateNotify(PlayerTitleInfoUpdateNotify other)
		: this()
	{
		playerTitleInfo_ = other.playerTitleInfo_.Clone();
		playerTitleLimitInfos_ = other.playerTitleLimitInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerTitleInfoUpdateNotify Clone()
	{
		return new PlayerTitleInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerTitleInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerTitleInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!playerTitleInfo_.Equals(other.playerTitleInfo_))
		{
			return false;
		}
		if (!playerTitleLimitInfos_.Equals(other.playerTitleLimitInfos_))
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
		num ^= ((object)playerTitleInfo_).GetHashCode();
		num ^= ((object)playerTitleLimitInfos_).GetHashCode();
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
		playerTitleLimitInfos_.WriteTo(ref output, _repeated_playerTitleLimitInfos_codec);
		playerTitleInfo_.WriteTo(ref output, _repeated_playerTitleInfo_codec);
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
		num += playerTitleInfo_.CalculateSize(_repeated_playerTitleInfo_codec);
		num += playerTitleLimitInfos_.CalculateSize(_repeated_playerTitleLimitInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerTitleInfoUpdateNotify other)
	{
		if (other != null)
		{
			playerTitleInfo_.Add((IEnumerable<PlayerTitleInfo>)other.playerTitleInfo_);
			playerTitleLimitInfos_.Add((IEnumerable<PlayerTitleLimitInfo>)other.playerTitleLimitInfos_);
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
			case 26u:
				playerTitleLimitInfos_.AddEntriesFrom(ref input, _repeated_playerTitleLimitInfos_codec);
				break;
			case 90u:
				playerTitleInfo_.AddEntriesFrom(ref input, _repeated_playerTitleInfo_codec);
				break;
			}
		}
	}
}
