using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CharacterMoveToPointNotify)]
public sealed class CharacterMoveToPointNotify : IMessage<CharacterMoveToPointNotify>, IMessage, IEquatable<CharacterMoveToPointNotify>, IDeepCloneable<CharacterMoveToPointNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 13;

	private int playerId_;

	public const int EntityIdFieldNumber = 15;

	private long entityId_;

	public const int ConfigFieldNumber = 10;

	private CharacterMoveToPointConfig config_;

	public const int MoveStatusFieldNumber = 7;

	private MoveStatus moveStatus_;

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
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterMoveToPointConfig Config
	{
		get
		{
			return config_;
		}
		set
		{
			config_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveStatus MoveStatus
	{
		get
		{
			return moveStatus_;
		}
		set
		{
			moveStatus_ = value;
		}
	}

	public static CharacterMoveToPointNotify Create()
	{
		return new CharacterMoveToPointNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterMoveToPointNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterMoveToPointNotify(CharacterMoveToPointNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		entityId_ = other.entityId_;
		config_ = ((other.config_ != null) ? other.config_.Clone() : null);
		moveStatus_ = other.moveStatus_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterMoveToPointNotify Clone()
	{
		return new CharacterMoveToPointNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CharacterMoveToPointNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CharacterMoveToPointNotify other)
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
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (!object.Equals(Config, other.Config))
		{
			return false;
		}
		if (MoveStatus != other.MoveStatus)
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (config_ != null)
		{
			num ^= Config.GetHashCode();
		}
		if (MoveStatus != MoveStatus.Stop)
		{
			num ^= MoveStatus.GetHashCode();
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
		if (MoveStatus != MoveStatus.Stop)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)MoveStatus);
		}
		if (config_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)Config);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(PlayerId);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(EntityId);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (config_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Config);
		}
		if (MoveStatus != MoveStatus.Stop)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MoveStatus);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CharacterMoveToPointNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.config_ != null)
		{
			if (config_ == null)
			{
				Config = new CharacterMoveToPointConfig();
			}
			Config.MergeFrom(other.Config);
		}
		if (other.MoveStatus != MoveStatus.Stop)
		{
			MoveStatus = other.MoveStatus;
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
			case 56u:
				MoveStatus = (MoveStatus)input.ReadEnum();
				break;
			case 82u:
				if (config_ == null)
				{
					Config = new CharacterMoveToPointConfig();
				}
				input.ReadMessage((IMessage)(object)Config);
				break;
			case 104u:
				PlayerId = input.ReadInt32();
				break;
			case 120u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
