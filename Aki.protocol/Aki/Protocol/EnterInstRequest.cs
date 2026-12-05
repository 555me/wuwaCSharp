using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EnterInstRequest)]
public sealed class EnterInstRequest : IMessage<EnterInstRequest>, IMessage, IEquatable<EnterInstRequest>, IDeepCloneable<EnterInstRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 12;

	private int instanceId_;

	public const int RoleIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	public const int EntranceIdFieldNumber = 6;

	private int entranceId_;

	public const int PosEntityIdFieldNumber = 13;

	private int posEntityId_;

	public const int TransitionOptionFieldNumber = 15;

	private TransitionOptionPb transitionOption_;

	public const int TowerDefencePhantomIdFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_towerDefencePhantomId_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> towerDefencePhantomId_ = new RepeatedField<int>();

	public const int EnterInstContextFieldNumber = 7;

	private EnterInstContext enterInstContext_;

	public const int ContinueLastInstFieldNumber = 2;

	private bool continueLastInst_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstanceId
	{
		get
		{
			return instanceId_;
		}
		set
		{
			instanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleIds => roleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntranceId
	{
		get
		{
			return entranceId_;
		}
		set
		{
			entranceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PosEntityId
	{
		get
		{
			return posEntityId_;
		}
		set
		{
			posEntityId_ = value;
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
	public RepeatedField<int> TowerDefencePhantomId => towerDefencePhantomId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterInstContext EnterInstContext
	{
		get
		{
			return enterInstContext_;
		}
		set
		{
			enterInstContext_ = value;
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

	public static EnterInstRequest Create()
	{
		return new EnterInstRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterInstRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterInstRequest(EnterInstRequest other)
		: this()
	{
		instanceId_ = other.instanceId_;
		roleIds_ = other.roleIds_.Clone();
		entranceId_ = other.entranceId_;
		posEntityId_ = other.posEntityId_;
		transitionOption_ = ((other.transitionOption_ != null) ? other.transitionOption_.Clone() : null);
		towerDefencePhantomId_ = other.towerDefencePhantomId_.Clone();
		enterInstContext_ = ((other.enterInstContext_ != null) ? other.enterInstContext_.Clone() : null);
		continueLastInst_ = other.continueLastInst_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterInstRequest Clone()
	{
		return new EnterInstRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EnterInstRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnterInstRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstanceId != other.InstanceId)
		{
			return false;
		}
		if (!roleIds_.Equals(other.roleIds_))
		{
			return false;
		}
		if (EntranceId != other.EntranceId)
		{
			return false;
		}
		if (PosEntityId != other.PosEntityId)
		{
			return false;
		}
		if (!object.Equals(TransitionOption, other.TransitionOption))
		{
			return false;
		}
		if (!towerDefencePhantomId_.Equals(other.towerDefencePhantomId_))
		{
			return false;
		}
		if (!object.Equals(EnterInstContext, other.EnterInstContext))
		{
			return false;
		}
		if (ContinueLastInst != other.ContinueLastInst)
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
		if (InstanceId != 0)
		{
			num ^= InstanceId.GetHashCode();
		}
		num ^= ((object)roleIds_).GetHashCode();
		if (EntranceId != 0)
		{
			num ^= EntranceId.GetHashCode();
		}
		if (PosEntityId != 0)
		{
			num ^= PosEntityId.GetHashCode();
		}
		if (transitionOption_ != null)
		{
			num ^= TransitionOption.GetHashCode();
		}
		num ^= ((object)towerDefencePhantomId_).GetHashCode();
		if (enterInstContext_ != null)
		{
			num ^= EnterInstContext.GetHashCode();
		}
		if (ContinueLastInst)
		{
			num ^= ContinueLastInst.GetHashCode();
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
		if (ContinueLastInst)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(ContinueLastInst);
		}
		roleIds_.WriteTo(ref output, _repeated_roleIds_codec);
		if (EntranceId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(EntranceId);
		}
		if (enterInstContext_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)EnterInstContext);
		}
		if (InstanceId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(InstanceId);
		}
		if (PosEntityId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(PosEntityId);
		}
		towerDefencePhantomId_.WriteTo(ref output, _repeated_towerDefencePhantomId_codec);
		if (transitionOption_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)TransitionOption);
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
		if (InstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstanceId);
		}
		num += roleIds_.CalculateSize(_repeated_roleIds_codec);
		if (EntranceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntranceId);
		}
		if (PosEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PosEntityId);
		}
		if (transitionOption_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransitionOption);
		}
		num += towerDefencePhantomId_.CalculateSize(_repeated_towerDefencePhantomId_codec);
		if (enterInstContext_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EnterInstContext);
		}
		if (ContinueLastInst)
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
	public void MergeFrom(EnterInstRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.InstanceId != 0)
		{
			InstanceId = other.InstanceId;
		}
		roleIds_.Add((IEnumerable<int>)other.roleIds_);
		if (other.EntranceId != 0)
		{
			EntranceId = other.EntranceId;
		}
		if (other.PosEntityId != 0)
		{
			PosEntityId = other.PosEntityId;
		}
		if (other.transitionOption_ != null)
		{
			if (transitionOption_ == null)
			{
				TransitionOption = new TransitionOptionPb();
			}
			TransitionOption.MergeFrom(other.TransitionOption);
		}
		towerDefencePhantomId_.Add((IEnumerable<int>)other.towerDefencePhantomId_);
		if (other.enterInstContext_ != null)
		{
			if (enterInstContext_ == null)
			{
				EnterInstContext = new EnterInstContext();
			}
			EnterInstContext.MergeFrom(other.EnterInstContext);
		}
		if (other.ContinueLastInst)
		{
			ContinueLastInst = other.ContinueLastInst;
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
			case 16u:
				ContinueLastInst = input.ReadBool();
				break;
			case 40u:
			case 42u:
				roleIds_.AddEntriesFrom(ref input, _repeated_roleIds_codec);
				break;
			case 48u:
				EntranceId = input.ReadInt32();
				break;
			case 58u:
				if (enterInstContext_ == null)
				{
					EnterInstContext = new EnterInstContext();
				}
				input.ReadMessage((IMessage)(object)EnterInstContext);
				break;
			case 96u:
				InstanceId = input.ReadInt32();
				break;
			case 104u:
				PosEntityId = input.ReadInt32();
				break;
			case 112u:
			case 114u:
				towerDefencePhantomId_.AddEntriesFrom(ref input, _repeated_towerDefencePhantomId_codec);
				break;
			case 122u:
				if (transitionOption_ == null)
				{
					TransitionOption = new TransitionOptionPb();
				}
				input.ReadMessage((IMessage)(object)TransitionOption);
				break;
			}
		}
	}
}
