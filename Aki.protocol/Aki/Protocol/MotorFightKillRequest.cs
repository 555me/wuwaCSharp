using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightKillRequest)]
public sealed class MotorFightKillRequest : IMessage<MotorFightKillRequest>, IMessage, IEquatable<MotorFightKillRequest>, IDeepCloneable<MotorFightKillRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WaveGroupIndexFieldNumber = 12;

	private int waveGroupIndex_;

	public const int EntityIdFieldNumber = 11;

	private int entityId_;

	public const int IsBossFieldNumber = 2;

	private bool isBoss_;

	public const int IsKilledFieldNumber = 15;

	private bool isKilled_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WaveGroupIndex
	{
		get
		{
			return waveGroupIndex_;
		}
		set
		{
			waveGroupIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityId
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
	public bool IsBoss
	{
		get
		{
			return isBoss_;
		}
		set
		{
			isBoss_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsKilled
	{
		get
		{
			return isKilled_;
		}
		set
		{
			isKilled_ = value;
		}
	}

	public static MotorFightKillRequest Create()
	{
		return new MotorFightKillRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightKillRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightKillRequest(MotorFightKillRequest other)
		: this()
	{
		waveGroupIndex_ = other.waveGroupIndex_;
		entityId_ = other.entityId_;
		isBoss_ = other.isBoss_;
		isKilled_ = other.isKilled_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightKillRequest Clone()
	{
		return new MotorFightKillRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightKillRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightKillRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WaveGroupIndex != other.WaveGroupIndex)
		{
			return false;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (IsBoss != other.IsBoss)
		{
			return false;
		}
		if (IsKilled != other.IsKilled)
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
		if (WaveGroupIndex != 0)
		{
			num ^= WaveGroupIndex.GetHashCode();
		}
		if (EntityId != 0)
		{
			num ^= EntityId.GetHashCode();
		}
		if (IsBoss)
		{
			num ^= IsBoss.GetHashCode();
		}
		if (IsKilled)
		{
			num ^= IsKilled.GetHashCode();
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
		if (IsBoss)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsBoss);
		}
		if (EntityId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(EntityId);
		}
		if (WaveGroupIndex != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(WaveGroupIndex);
		}
		if (IsKilled)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(IsKilled);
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
		if (WaveGroupIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveGroupIndex);
		}
		if (EntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityId);
		}
		if (IsBoss)
		{
			num += 2;
		}
		if (IsKilled)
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
	public void MergeFrom(MotorFightKillRequest other)
	{
		if (other != null)
		{
			if (other.WaveGroupIndex != 0)
			{
				WaveGroupIndex = other.WaveGroupIndex;
			}
			if (other.EntityId != 0)
			{
				EntityId = other.EntityId;
			}
			if (other.IsBoss)
			{
				IsBoss = other.IsBoss;
			}
			if (other.IsKilled)
			{
				IsKilled = other.IsKilled;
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
			case 16u:
				IsBoss = input.ReadBool();
				break;
			case 88u:
				EntityId = input.ReadInt32();
				break;
			case 96u:
				WaveGroupIndex = input.ReadInt32();
				break;
			case 120u:
				IsKilled = input.ReadBool();
				break;
			}
		}
	}
}
