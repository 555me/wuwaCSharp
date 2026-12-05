using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleBvBLoadingNotify)]
public sealed class PhantomBattleBvBLoadingNotify : IMessage<PhantomBattleBvBLoadingNotify>, IMessage, IEquatable<PhantomBattleBvBLoadingNotify>, IDeepCloneable<PhantomBattleBvBLoadingNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NpcMonsterEntityIncIdFieldNumber = 15;

	private static readonly Codec<int, long> _map_npcMonsterEntityIncId_codec = new Codec<int, long>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt64(16u, 0L), 122u);

	private readonly MapField<int, long> npcMonsterEntityIncId_ = new MapField<int, long>();

	public const int PlayerMonsterEntityIncIdFieldNumber = 8;

	private static readonly Codec<int, long> _map_playerMonsterEntityIncId_codec = new Codec<int, long>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt64(16u, 0L), 66u);

	private readonly MapField<int, long> playerMonsterEntityIncId_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, long> NpcMonsterEntityIncId => npcMonsterEntityIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, long> PlayerMonsterEntityIncId => playerMonsterEntityIncId_;

	public static PhantomBattleBvBLoadingNotify Create()
	{
		return new PhantomBattleBvBLoadingNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBvBLoadingNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBvBLoadingNotify(PhantomBattleBvBLoadingNotify other)
		: this()
	{
		npcMonsterEntityIncId_ = other.npcMonsterEntityIncId_.Clone();
		playerMonsterEntityIncId_ = other.playerMonsterEntityIncId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBvBLoadingNotify Clone()
	{
		return new PhantomBattleBvBLoadingNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleBvBLoadingNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleBvBLoadingNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!NpcMonsterEntityIncId.Equals(other.NpcMonsterEntityIncId))
		{
			return false;
		}
		if (!PlayerMonsterEntityIncId.Equals(other.PlayerMonsterEntityIncId))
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
		num ^= ((object)NpcMonsterEntityIncId).GetHashCode();
		num ^= ((object)PlayerMonsterEntityIncId).GetHashCode();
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
		playerMonsterEntityIncId_.WriteTo(ref output, _map_playerMonsterEntityIncId_codec);
		npcMonsterEntityIncId_.WriteTo(ref output, _map_npcMonsterEntityIncId_codec);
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
		num += npcMonsterEntityIncId_.CalculateSize(_map_npcMonsterEntityIncId_codec);
		num += playerMonsterEntityIncId_.CalculateSize(_map_playerMonsterEntityIncId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleBvBLoadingNotify other)
	{
		if (other != null)
		{
			npcMonsterEntityIncId_.MergeFrom((IDictionary<int, long>)other.npcMonsterEntityIncId_);
			playerMonsterEntityIncId_.MergeFrom((IDictionary<int, long>)other.playerMonsterEntityIncId_);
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
				playerMonsterEntityIncId_.AddEntriesFrom(ref input, _map_playerMonsterEntityIncId_codec);
				break;
			case 122u:
				npcMonsterEntityIncId_.AddEntriesFrom(ref input, _map_npcMonsterEntityIncId_codec);
				break;
			}
		}
	}
}
