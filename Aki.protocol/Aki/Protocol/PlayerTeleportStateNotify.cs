using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerTeleportStateNotify)]
public sealed class PlayerTeleportStateNotify : IMessage<PlayerTeleportStateNotify>, IMessage, IEquatable<PlayerTeleportStateNotify>, IDeepCloneable<PlayerTeleportStateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 15;

	private int playerId_;

	public const int TeleportStateFieldNumber = 14;

	private EPlayerTeleportState teleportState_;

	public const int CurRolePosInfoFieldNumber = 1;

	private EntitySimplyMoveInfo curRolePosInfo_;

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
	public EPlayerTeleportState TeleportState
	{
		get
		{
			return teleportState_;
		}
		set
		{
			teleportState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntitySimplyMoveInfo CurRolePosInfo
	{
		get
		{
			return curRolePosInfo_;
		}
		set
		{
			curRolePosInfo_ = value;
		}
	}

	public static PlayerTeleportStateNotify Create()
	{
		return new PlayerTeleportStateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerTeleportStateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerTeleportStateNotify(PlayerTeleportStateNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		teleportState_ = other.teleportState_;
		curRolePosInfo_ = ((other.curRolePosInfo_ != null) ? other.curRolePosInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerTeleportStateNotify Clone()
	{
		return new PlayerTeleportStateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerTeleportStateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerTeleportStateNotify other)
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
		if (TeleportState != other.TeleportState)
		{
			return false;
		}
		if (!object.Equals(CurRolePosInfo, other.CurRolePosInfo))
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
		if (TeleportState != EPlayerTeleportState.Default)
		{
			num ^= TeleportState.GetHashCode();
		}
		if (curRolePosInfo_ != null)
		{
			num ^= CurRolePosInfo.GetHashCode();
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
		if (curRolePosInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)CurRolePosInfo);
		}
		if (TeleportState != EPlayerTeleportState.Default)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)TeleportState);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)120);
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
		if (TeleportState != EPlayerTeleportState.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TeleportState);
		}
		if (curRolePosInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CurRolePosInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerTeleportStateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.TeleportState != EPlayerTeleportState.Default)
		{
			TeleportState = other.TeleportState;
		}
		if (other.curRolePosInfo_ != null)
		{
			if (curRolePosInfo_ == null)
			{
				CurRolePosInfo = new EntitySimplyMoveInfo();
			}
			CurRolePosInfo.MergeFrom(other.CurRolePosInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 10u:
				if (curRolePosInfo_ == null)
				{
					CurRolePosInfo = new EntitySimplyMoveInfo();
				}
				input.ReadMessage((IMessage)(object)CurRolePosInfo);
				break;
			case 112u:
				TeleportState = (EPlayerTeleportState)input.ReadEnum();
				break;
			case 120u:
				PlayerId = input.ReadInt32();
				break;
			}
		}
	}
}
