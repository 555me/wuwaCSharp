using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TeleportDungeonActionRequest)]
public sealed class TeleportDungeonActionRequest : IMessage<TeleportDungeonActionRequest>, IMessage, IEquatable<TeleportDungeonActionRequest>, IDeepCloneable<TeleportDungeonActionRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HostPlayerIdFieldNumber = 12;

	private int hostPlayerId_;

	public const int IncIdFieldNumber = 14;

	private int incId_;

	public const int RoleIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	public const int IsConfirmFieldNumber = 8;

	private bool isConfirm_;

	public const int ContinueLastInstFieldNumber = 7;

	private bool continueLastInst_;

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
	public RepeatedField<int> RoleIds => roleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsConfirm
	{
		get
		{
			return isConfirm_;
		}
		set
		{
			isConfirm_ = value;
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

	public static TeleportDungeonActionRequest Create()
	{
		return new TeleportDungeonActionRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportDungeonActionRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportDungeonActionRequest(TeleportDungeonActionRequest other)
		: this()
	{
		hostPlayerId_ = other.hostPlayerId_;
		incId_ = other.incId_;
		roleIds_ = other.roleIds_.Clone();
		isConfirm_ = other.isConfirm_;
		continueLastInst_ = other.continueLastInst_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportDungeonActionRequest Clone()
	{
		return new TeleportDungeonActionRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeleportDungeonActionRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeleportDungeonActionRequest other)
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
		if (!roleIds_.Equals(other.roleIds_))
		{
			return false;
		}
		if (IsConfirm != other.IsConfirm)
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
		if (HostPlayerId != 0)
		{
			num ^= HostPlayerId.GetHashCode();
		}
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		num ^= ((object)roleIds_).GetHashCode();
		if (IsConfirm)
		{
			num ^= IsConfirm.GetHashCode();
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
		roleIds_.WriteTo(ref output, _repeated_roleIds_codec);
		if (ContinueLastInst)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(ContinueLastInst);
		}
		if (IsConfirm)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsConfirm);
		}
		if (HostPlayerId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(HostPlayerId);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(IncId);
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
		num += roleIds_.CalculateSize(_repeated_roleIds_codec);
		if (IsConfirm)
		{
			num += 2;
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
	public void MergeFrom(TeleportDungeonActionRequest other)
	{
		if (other != null)
		{
			if (other.HostPlayerId != 0)
			{
				HostPlayerId = other.HostPlayerId;
			}
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			roleIds_.Add((IEnumerable<int>)other.roleIds_);
			if (other.IsConfirm)
			{
				IsConfirm = other.IsConfirm;
			}
			if (other.ContinueLastInst)
			{
				ContinueLastInst = other.ContinueLastInst;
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
			case 10u:
				roleIds_.AddEntriesFrom(ref input, _repeated_roleIds_codec);
				break;
			case 56u:
				ContinueLastInst = input.ReadBool();
				break;
			case 64u:
				IsConfirm = input.ReadBool();
				break;
			case 96u:
				HostPlayerId = input.ReadInt32();
				break;
			case 112u:
				IncId = input.ReadInt32();
				break;
			}
		}
	}
}
