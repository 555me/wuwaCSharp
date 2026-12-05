using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.JoinWorldTeamNotify)]
public sealed class JoinWorldTeamNotify : IMessage<JoinWorldTeamNotify>, IMessage, IEquatable<JoinWorldTeamNotify>, IDeepCloneable<JoinWorldTeamNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OwnerIdFieldNumber = 13;

	private int ownerId_;

	public const int PlayerInfosFieldNumber = 6;

	private static readonly FieldCodec<WorldTeamPlayerInfo> _repeated_playerInfos_codec = FieldCodec.ForMessage<WorldTeamPlayerInfo>(50u, WorldTeamPlayerInfo.Parser);

	private readonly RepeatedField<WorldTeamPlayerInfo> playerInfos_ = new RepeatedField<WorldTeamPlayerInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OwnerId
	{
		get
		{
			return ownerId_;
		}
		set
		{
			ownerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WorldTeamPlayerInfo> PlayerInfos => playerInfos_;

	public static JoinWorldTeamNotify Create()
	{
		return new JoinWorldTeamNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JoinWorldTeamNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JoinWorldTeamNotify(JoinWorldTeamNotify other)
		: this()
	{
		ownerId_ = other.ownerId_;
		playerInfos_ = other.playerInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JoinWorldTeamNotify Clone()
	{
		return new JoinWorldTeamNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JoinWorldTeamNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JoinWorldTeamNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OwnerId != other.OwnerId)
		{
			return false;
		}
		if (!playerInfos_.Equals(other.playerInfos_))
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
		if (OwnerId != 0)
		{
			num ^= OwnerId.GetHashCode();
		}
		num ^= ((object)playerInfos_).GetHashCode();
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
		playerInfos_.WriteTo(ref output, _repeated_playerInfos_codec);
		if (OwnerId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(OwnerId);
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
		if (OwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OwnerId);
		}
		num += playerInfos_.CalculateSize(_repeated_playerInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JoinWorldTeamNotify other)
	{
		if (other != null)
		{
			if (other.OwnerId != 0)
			{
				OwnerId = other.OwnerId;
			}
			playerInfos_.Add((IEnumerable<WorldTeamPlayerInfo>)other.playerInfos_);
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
			case 50u:
				playerInfos_.AddEntriesFrom(ref input, _repeated_playerInfos_codec);
				break;
			case 104u:
				OwnerId = input.ReadInt32();
				break;
			}
		}
	}
}
