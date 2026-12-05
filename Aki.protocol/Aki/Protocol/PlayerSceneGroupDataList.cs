using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PlayerSceneGroupDataList : IMessage<PlayerSceneGroupDataList>, IMessage, IEquatable<PlayerSceneGroupDataList>, IDeepCloneable<PlayerSceneGroupDataList>, IBufferMessage
{
	private static readonly MessageParser<PlayerSceneGroupDataList> _parser = new MessageParser<PlayerSceneGroupDataList>((Func<PlayerSceneGroupDataList>)(() => new PlayerSceneGroupDataList()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private int playerId_;

	public const int PlayerSceneGroupDataFieldNumber = 2;

	private static readonly FieldCodec<PlayerSceneGroupData> _repeated_playerSceneGroupData_codec = FieldCodec.ForMessage<PlayerSceneGroupData>(18u, Aki.Protocol.PlayerSceneGroupData.Parser);

	private readonly RepeatedField<PlayerSceneGroupData> playerSceneGroupData_ = new RepeatedField<PlayerSceneGroupData>();

	public const int CurrentGroupFieldNumber = 3;

	private int currentGroup_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PlayerSceneGroupDataList> Parser => _parser;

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
	public RepeatedField<PlayerSceneGroupData> PlayerSceneGroupData => playerSceneGroupData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrentGroup
	{
		get
		{
			return currentGroup_;
		}
		set
		{
			currentGroup_ = value;
		}
	}

	public static PlayerSceneGroupDataList Create()
	{
		return new PlayerSceneGroupDataList();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSceneGroupDataList()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSceneGroupDataList(PlayerSceneGroupDataList other)
		: this()
	{
		playerId_ = other.playerId_;
		playerSceneGroupData_ = other.playerSceneGroupData_.Clone();
		currentGroup_ = other.currentGroup_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSceneGroupDataList Clone()
	{
		return new PlayerSceneGroupDataList(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerSceneGroupDataList);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerSceneGroupDataList other)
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
		if (!playerSceneGroupData_.Equals(other.playerSceneGroupData_))
		{
			return false;
		}
		if (CurrentGroup != other.CurrentGroup)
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
		num ^= ((object)playerSceneGroupData_).GetHashCode();
		if (CurrentGroup != 0)
		{
			num ^= CurrentGroup.GetHashCode();
		}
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
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PlayerId);
		}
		playerSceneGroupData_.WriteTo(ref output, _repeated_playerSceneGroupData_codec);
		if (CurrentGroup != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CurrentGroup);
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
		num += playerSceneGroupData_.CalculateSize(_repeated_playerSceneGroupData_codec);
		if (CurrentGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentGroup);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerSceneGroupDataList other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			playerSceneGroupData_.Add((IEnumerable<PlayerSceneGroupData>)other.playerSceneGroupData_);
			if (other.CurrentGroup != 0)
			{
				CurrentGroup = other.CurrentGroup;
			}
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
				PlayerId = input.ReadInt32();
				break;
			case 18u:
				playerSceneGroupData_.AddEntriesFrom(ref input, _repeated_playerSceneGroupData_codec);
				break;
			case 24u:
				CurrentGroup = input.ReadInt32();
				break;
			}
		}
	}
}
