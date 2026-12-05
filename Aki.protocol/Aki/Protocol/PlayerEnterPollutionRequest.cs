using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerEnterPollutionRequest)]
public sealed class PlayerEnterPollutionRequest : IMessage<PlayerEnterPollutionRequest>, IMessage, IEquatable<PlayerEnterPollutionRequest>, IDeepCloneable<PlayerEnterPollutionRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ManagerEntityIdFieldNumber = 1;

	private long managerEntityId_;

	public const int RangeTypeFieldNumber = 13;

	private PlayEnterOrExitPollutionRangeType rangeType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ManagerEntityId
	{
		get
		{
			return managerEntityId_;
		}
		set
		{
			managerEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayEnterOrExitPollutionRangeType RangeType
	{
		get
		{
			return rangeType_;
		}
		set
		{
			rangeType_ = value;
		}
	}

	public static PlayerEnterPollutionRequest Create()
	{
		return new PlayerEnterPollutionRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerEnterPollutionRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerEnterPollutionRequest(PlayerEnterPollutionRequest other)
		: this()
	{
		managerEntityId_ = other.managerEntityId_;
		rangeType_ = other.rangeType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerEnterPollutionRequest Clone()
	{
		return new PlayerEnterPollutionRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerEnterPollutionRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerEnterPollutionRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ManagerEntityId != other.ManagerEntityId)
		{
			return false;
		}
		if (RangeType != other.RangeType)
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
		if (ManagerEntityId != 0L)
		{
			num ^= ManagerEntityId.GetHashCode();
		}
		if (RangeType != PlayEnterOrExitPollutionRangeType.EnterAction)
		{
			num ^= RangeType.GetHashCode();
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
		if (ManagerEntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(ManagerEntityId);
		}
		if (RangeType != PlayEnterOrExitPollutionRangeType.EnterAction)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)RangeType);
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
		if (ManagerEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ManagerEntityId);
		}
		if (RangeType != PlayEnterOrExitPollutionRangeType.EnterAction)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RangeType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerEnterPollutionRequest other)
	{
		if (other != null)
		{
			if (other.ManagerEntityId != 0L)
			{
				ManagerEntityId = other.ManagerEntityId;
			}
			if (other.RangeType != PlayEnterOrExitPollutionRangeType.EnterAction)
			{
				RangeType = other.RangeType;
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
				ManagerEntityId = input.ReadInt64();
				break;
			case 104u:
				RangeType = (PlayEnterOrExitPollutionRangeType)input.ReadEnum();
				break;
			}
		}
	}
}
