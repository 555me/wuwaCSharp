using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TeleportNotify)]
public sealed class TeleportNotify : IMessage<TeleportNotify>, IMessage, IEquatable<TeleportNotify>, IDeepCloneable<TeleportNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MapIdFieldNumber = 5;

	private int mapId_;

	public const int PositionFieldNumber = 7;

	private Vector position_;

	public const int RotationFieldNumber = 13;

	private Vector rotation_;

	public const int GravityDirectionFieldNumber = 6;

	private Vector gravityDirection_;

	public const int ReasonFieldNumber = 14;

	private TeleportReason reason_;

	public const int GameCtxFieldNumber = 4;

	private GameCtxPb gameCtx_;

	public const int TransitionOptionFieldNumber = 9;

	private TransitionOptionPb transitionOption_;

	public const int DisableAutoFadeInScreenFieldNumber = 8;

	private bool disableAutoFadeInScreen_;

	public const int TransferEffectIdFieldNumber = 15;

	private static readonly int TransferEffectIdDefaultValue;

	private int transferEffectId_;

	public const int IsBanMapSoundFieldNumber = 10;

	private bool isBanMapSound_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MapId
	{
		get
		{
			return mapId_;
		}
		set
		{
			mapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Position
	{
		get
		{
			return position_;
		}
		set
		{
			position_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Rotation
	{
		get
		{
			return rotation_;
		}
		set
		{
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector GravityDirection
	{
		get
		{
			return gravityDirection_;
		}
		set
		{
			gravityDirection_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportReason Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameCtxPb GameCtx
	{
		get
		{
			return gameCtx_;
		}
		set
		{
			gameCtx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionOptionPb TransitionOption
	{
		get
		{
			return transitionOption_;
		}
		set
		{
			transitionOption_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DisableAutoFadeInScreen
	{
		get
		{
			return disableAutoFadeInScreen_;
		}
		set
		{
			disableAutoFadeInScreen_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TransferEffectId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return transferEffectId_;
			}
			return TransferEffectIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			transferEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTransferEffectId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsBanMapSound
	{
		get
		{
			return isBanMapSound_;
		}
		set
		{
			isBanMapSound_ = value;
		}
	}

	public static TeleportNotify Create()
	{
		return new TeleportNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportNotify(TeleportNotify other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		mapId_ = other.mapId_;
		position_ = ((other.position_ != null) ? other.position_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		gravityDirection_ = ((other.gravityDirection_ != null) ? other.gravityDirection_.Clone() : null);
		reason_ = other.reason_;
		gameCtx_ = ((other.gameCtx_ != null) ? other.gameCtx_.Clone() : null);
		transitionOption_ = ((other.transitionOption_ != null) ? other.transitionOption_.Clone() : null);
		disableAutoFadeInScreen_ = other.disableAutoFadeInScreen_;
		transferEffectId_ = other.transferEffectId_;
		isBanMapSound_ = other.isBanMapSound_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportNotify Clone()
	{
		return new TeleportNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTransferEffectId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeleportNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeleportNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MapId != other.MapId)
		{
			return false;
		}
		if (!object.Equals(Position, other.Position))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (!object.Equals(GravityDirection, other.GravityDirection))
		{
			return false;
		}
		if (Reason != other.Reason)
		{
			return false;
		}
		if (!object.Equals(GameCtx, other.GameCtx))
		{
			return false;
		}
		if (!object.Equals(TransitionOption, other.TransitionOption))
		{
			return false;
		}
		if (DisableAutoFadeInScreen != other.DisableAutoFadeInScreen)
		{
			return false;
		}
		if (TransferEffectId != other.TransferEffectId)
		{
			return false;
		}
		if (IsBanMapSound != other.IsBanMapSound)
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
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (position_ != null)
		{
			num ^= Position.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
		}
		if (gravityDirection_ != null)
		{
			num ^= GravityDirection.GetHashCode();
		}
		if (Reason != TeleportReason.Transfer)
		{
			num ^= Reason.GetHashCode();
		}
		if (gameCtx_ != null)
		{
			num ^= GameCtx.GetHashCode();
		}
		if (transitionOption_ != null)
		{
			num ^= TransitionOption.GetHashCode();
		}
		if (DisableAutoFadeInScreen)
		{
			num ^= DisableAutoFadeInScreen.GetHashCode();
		}
		if (HasTransferEffectId)
		{
			num ^= TransferEffectId.GetHashCode();
		}
		if (IsBanMapSound)
		{
			num ^= IsBanMapSound.GetHashCode();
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
		if (gameCtx_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)GameCtx);
		}
		if (MapId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(MapId);
		}
		if (gravityDirection_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)GravityDirection);
		}
		if (position_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)Position);
		}
		if (DisableAutoFadeInScreen)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(DisableAutoFadeInScreen);
		}
		if (transitionOption_ != null)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)TransitionOption);
		}
		if (IsBanMapSound)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsBanMapSound);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (Reason != TeleportReason.Transfer)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)Reason);
		}
		if (HasTransferEffectId)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(TransferEffectId);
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
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (position_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Position);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (gravityDirection_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GravityDirection);
		}
		if (Reason != TeleportReason.Transfer)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (gameCtx_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GameCtx);
		}
		if (transitionOption_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransitionOption);
		}
		if (DisableAutoFadeInScreen)
		{
			num += 2;
		}
		if (HasTransferEffectId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TransferEffectId);
		}
		if (IsBanMapSound)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TeleportNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.MapId != 0)
		{
			MapId = other.MapId;
		}
		if (other.position_ != null)
		{
			if (position_ == null)
			{
				Position = new Vector();
			}
			Position.MergeFrom(other.Position);
		}
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Vector();
			}
			Rotation.MergeFrom(other.Rotation);
		}
		if (other.gravityDirection_ != null)
		{
			if (gravityDirection_ == null)
			{
				GravityDirection = new Vector();
			}
			GravityDirection.MergeFrom(other.GravityDirection);
		}
		if (other.Reason != TeleportReason.Transfer)
		{
			Reason = other.Reason;
		}
		if (other.gameCtx_ != null)
		{
			if (gameCtx_ == null)
			{
				GameCtx = new GameCtxPb();
			}
			GameCtx.MergeFrom(other.GameCtx);
		}
		if (other.transitionOption_ != null)
		{
			if (transitionOption_ == null)
			{
				TransitionOption = new TransitionOptionPb();
			}
			TransitionOption.MergeFrom(other.TransitionOption);
		}
		if (other.DisableAutoFadeInScreen)
		{
			DisableAutoFadeInScreen = other.DisableAutoFadeInScreen;
		}
		if (other.HasTransferEffectId)
		{
			TransferEffectId = other.TransferEffectId;
		}
		if (other.IsBanMapSound)
		{
			IsBanMapSound = other.IsBanMapSound;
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
			case 34u:
				if (gameCtx_ == null)
				{
					GameCtx = new GameCtxPb();
				}
				input.ReadMessage((IMessage)(object)GameCtx);
				break;
			case 40u:
				MapId = input.ReadInt32();
				break;
			case 50u:
				if (gravityDirection_ == null)
				{
					GravityDirection = new Vector();
				}
				input.ReadMessage((IMessage)(object)GravityDirection);
				break;
			case 58u:
				if (position_ == null)
				{
					Position = new Vector();
				}
				input.ReadMessage((IMessage)(object)Position);
				break;
			case 64u:
				DisableAutoFadeInScreen = input.ReadBool();
				break;
			case 74u:
				if (transitionOption_ == null)
				{
					TransitionOption = new TransitionOptionPb();
				}
				input.ReadMessage((IMessage)(object)TransitionOption);
				break;
			case 80u:
				IsBanMapSound = input.ReadBool();
				break;
			case 106u:
				if (rotation_ == null)
				{
					Rotation = new Vector();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 112u:
				Reason = (TeleportReason)input.ReadEnum();
				break;
			case 120u:
				TransferEffectId = input.ReadInt32();
				break;
			}
		}
	}
}
