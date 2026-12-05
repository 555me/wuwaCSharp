using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EnergyInfo : IMessage<EnergyInfo>, IMessage, IEquatable<EnergyInfo>, IDeepCloneable<EnergyInfo>, IBufferMessage
{
	private static readonly MessageParser<EnergyInfo> _parser = new MessageParser<EnergyInfo>((Func<EnergyInfo>)(() => new EnergyInfo()));

	private UnknownFieldSet _unknownFields;

	public const int EnergyCountFieldNumber = 1;

	private int energyCount_;

	public const int LastRenewEnergyTimeFieldNumber = 2;

	private int lastRenewEnergyTime_;

	public const int IdFieldNumber = 3;

	private int id_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EnergyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EnergyCount
	{
		get
		{
			return energyCount_;
		}
		set
		{
			energyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastRenewEnergyTime
	{
		get
		{
			return lastRenewEnergyTime_;
		}
		set
		{
			lastRenewEnergyTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	public static EnergyInfo Create()
	{
		return new EnergyInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnergyInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnergyInfo(EnergyInfo other)
		: this()
	{
		energyCount_ = other.energyCount_;
		lastRenewEnergyTime_ = other.lastRenewEnergyTime_;
		id_ = other.id_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnergyInfo Clone()
	{
		return new EnergyInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EnergyInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnergyInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EnergyCount != other.EnergyCount)
		{
			return false;
		}
		if (LastRenewEnergyTime != other.LastRenewEnergyTime)
		{
			return false;
		}
		if (Id != other.Id)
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
		if (EnergyCount != 0)
		{
			num ^= EnergyCount.GetHashCode();
		}
		if (LastRenewEnergyTime != 0)
		{
			num ^= LastRenewEnergyTime.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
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
		if (EnergyCount != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(EnergyCount);
		}
		if (LastRenewEnergyTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LastRenewEnergyTime);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Id);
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
		if (EnergyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyCount);
		}
		if (LastRenewEnergyTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastRenewEnergyTime);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EnergyInfo other)
	{
		if (other != null)
		{
			if (other.EnergyCount != 0)
			{
				EnergyCount = other.EnergyCount;
			}
			if (other.LastRenewEnergyTime != 0)
			{
				LastRenewEnergyTime = other.LastRenewEnergyTime;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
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
				EnergyCount = input.ReadInt32();
				break;
			case 16u:
				LastRenewEnergyTime = input.ReadInt32();
				break;
			case 24u:
				Id = input.ReadInt32();
				break;
			}
		}
	}
}
