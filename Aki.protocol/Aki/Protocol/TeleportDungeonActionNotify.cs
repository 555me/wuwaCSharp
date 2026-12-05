using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TeleportDungeonActionNotify)]
public sealed class TeleportDungeonActionNotify : IMessage<TeleportDungeonActionNotify>, IMessage, IEquatable<TeleportDungeonActionNotify>, IDeepCloneable<TeleportDungeonActionNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HostPlayerIdFieldNumber = 1;

	private int hostPlayerId_;

	public const int IncIdFieldNumber = 11;

	private int incId_;

	public const int DungeonIdFieldNumber = 12;

	private int dungeonId_;

	public const int IsRegroupFieldNumber = 10;

	private bool isRegroup_;

	public const int IsNeedSecondaryConfirmationFieldNumber = 6;

	private bool isNeedSecondaryConfirmation_;

	public const int ContinueLastInstFieldNumber = 15;

	private bool continueLastInst_;

	public const int TransitionOptionFieldNumber = 13;

	private TransitionOptionPb transitionOption_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HostPlayerId
	{
		get
		{
			return hostPlayerId_;
		}
		set
		{
			hostPlayerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DungeonId
	{
		get
		{
			return dungeonId_;
		}
		set
		{
			dungeonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRegroup
	{
		get
		{
			return isRegroup_;
		}
		set
		{
			isRegroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNeedSecondaryConfirmation
	{
		get
		{
			return isNeedSecondaryConfirmation_;
		}
		set
		{
			isNeedSecondaryConfirmation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ContinueLastInst
	{
		get
		{
			return continueLastInst_;
		}
		set
		{
			continueLastInst_ = value;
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

	public static TeleportDungeonActionNotify Create()
	{
		return new TeleportDungeonActionNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportDungeonActionNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportDungeonActionNotify(TeleportDungeonActionNotify other)
		: this()
	{
		hostPlayerId_ = other.hostPlayerId_;
		incId_ = other.incId_;
		dungeonId_ = other.dungeonId_;
		isRegroup_ = other.isRegroup_;
		isNeedSecondaryConfirmation_ = other.isNeedSecondaryConfirmation_;
		continueLastInst_ = other.continueLastInst_;
		transitionOption_ = ((other.transitionOption_ != null) ? other.transitionOption_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportDungeonActionNotify Clone()
	{
		return new TeleportDungeonActionNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeleportDungeonActionNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeleportDungeonActionNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HostPlayerId != other.HostPlayerId)
		{
			return false;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (DungeonId != other.DungeonId)
		{
			return false;
		}
		if (IsRegroup != other.IsRegroup)
		{
			return false;
		}
		if (IsNeedSecondaryConfirmation != other.IsNeedSecondaryConfirmation)
		{
			return false;
		}
		if (ContinueLastInst != other.ContinueLastInst)
		{
			return false;
		}
		if (!object.Equals(TransitionOption, other.TransitionOption))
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
		if (HostPlayerId != 0)
		{
			num ^= HostPlayerId.GetHashCode();
		}
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (DungeonId != 0)
		{
			num ^= DungeonId.GetHashCode();
		}
		if (IsRegroup)
		{
			num ^= IsRegroup.GetHashCode();
		}
		if (IsNeedSecondaryConfirmation)
		{
			num ^= IsNeedSecondaryConfirmation.GetHashCode();
		}
		if (ContinueLastInst)
		{
			num ^= ContinueLastInst.GetHashCode();
		}
		if (transitionOption_ != null)
		{
			num ^= TransitionOption.GetHashCode();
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
		if (HostPlayerId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(HostPlayerId);
		}
		if (IsNeedSecondaryConfirmation)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsNeedSecondaryConfirmation);
		}
		if (IsRegroup)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsRegroup);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(IncId);
		}
		if (DungeonId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(DungeonId);
		}
		if (transitionOption_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)TransitionOption);
		}
		if (ContinueLastInst)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(ContinueLastInst);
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
		if (HostPlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HostPlayerId);
		}
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (DungeonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DungeonId);
		}
		if (IsRegroup)
		{
			num += 2;
		}
		if (IsNeedSecondaryConfirmation)
		{
			num += 2;
		}
		if (ContinueLastInst)
		{
			num += 2;
		}
		if (transitionOption_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransitionOption);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TeleportDungeonActionNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HostPlayerId != 0)
		{
			HostPlayerId = other.HostPlayerId;
		}
		if (other.IncId != 0)
		{
			IncId = other.IncId;
		}
		if (other.DungeonId != 0)
		{
			DungeonId = other.DungeonId;
		}
		if (other.IsRegroup)
		{
			IsRegroup = other.IsRegroup;
		}
		if (other.IsNeedSecondaryConfirmation)
		{
			IsNeedSecondaryConfirmation = other.IsNeedSecondaryConfirmation;
		}
		if (other.ContinueLastInst)
		{
			ContinueLastInst = other.ContinueLastInst;
		}
		if (other.transitionOption_ != null)
		{
			if (transitionOption_ == null)
			{
				TransitionOption = new TransitionOptionPb();
			}
			TransitionOption.MergeFrom(other.TransitionOption);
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
			case 8u:
				HostPlayerId = input.ReadInt32();
				break;
			case 48u:
				IsNeedSecondaryConfirmation = input.ReadBool();
				break;
			case 80u:
				IsRegroup = input.ReadBool();
				break;
			case 88u:
				IncId = input.ReadInt32();
				break;
			case 96u:
				DungeonId = input.ReadInt32();
				break;
			case 106u:
				if (transitionOption_ == null)
				{
					TransitionOption = new TransitionOptionPb();
				}
				input.ReadMessage((IMessage)(object)TransitionOption);
				break;
			case 120u:
				ContinueLastInst = input.ReadBool();
				break;
			}
		}
	}
}
