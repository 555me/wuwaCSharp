using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GiantEcoInfoPb : IMessage<GiantEcoInfoPb>, IMessage, IEquatable<GiantEcoInfoPb>, IDeepCloneable<GiantEcoInfoPb>, IBufferMessage
{
	private static readonly MessageParser<GiantEcoInfoPb> _parser = new MessageParser<GiantEcoInfoPb>((Func<GiantEcoInfoPb>)(() => new GiantEcoInfoPb()));

	private UnknownFieldSet _unknownFields;

	public const int GiantEcoTypeFieldNumber = 1;

	private GiantEcoNetType giantEcoType_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int StableValueFieldNumber = 3;

	private int stableValue_;

	public const int StatusFieldNumber = 4;

	private GiantEcoNetStatus status_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GiantEcoInfoPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantEcoNetType GiantEcoType
	{
		get
		{
			return giantEcoType_;
		}
		set
		{
			giantEcoType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StableValue
	{
		get
		{
			return stableValue_;
		}
		set
		{
			stableValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantEcoNetStatus Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	public static GiantEcoInfoPb Create()
	{
		return new GiantEcoInfoPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantEcoInfoPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantEcoInfoPb(GiantEcoInfoPb other)
		: this()
	{
		giantEcoType_ = other.giantEcoType_;
		level_ = other.level_;
		stableValue_ = other.stableValue_;
		status_ = other.status_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantEcoInfoPb Clone()
	{
		return new GiantEcoInfoPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GiantEcoInfoPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GiantEcoInfoPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GiantEcoType != other.GiantEcoType)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (StableValue != other.StableValue)
		{
			return false;
		}
		if (Status != other.Status)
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
		if (GiantEcoType != GiantEcoNetType.Fire)
		{
			num ^= GiantEcoType.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (StableValue != 0)
		{
			num ^= StableValue.GetHashCode();
		}
		if (Status != GiantEcoNetStatus.Lock)
		{
			num ^= Status.GetHashCode();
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
		if (GiantEcoType != GiantEcoNetType.Fire)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)GiantEcoType);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Level);
		}
		if (StableValue != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(StableValue);
		}
		if (Status != GiantEcoNetStatus.Lock)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)Status);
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
		if (GiantEcoType != GiantEcoNetType.Fire)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GiantEcoType);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (StableValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StableValue);
		}
		if (Status != GiantEcoNetStatus.Lock)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Status);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GiantEcoInfoPb other)
	{
		if (other != null)
		{
			if (other.GiantEcoType != GiantEcoNetType.Fire)
			{
				GiantEcoType = other.GiantEcoType;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.StableValue != 0)
			{
				StableValue = other.StableValue;
			}
			if (other.Status != GiantEcoNetStatus.Lock)
			{
				Status = other.Status;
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
				GiantEcoType = (GiantEcoNetType)input.ReadEnum();
				break;
			case 16u:
				Level = input.ReadInt32();
				break;
			case 24u:
				StableValue = input.ReadInt32();
				break;
			case 32u:
				Status = (GiantEcoNetStatus)input.ReadEnum();
				break;
			}
		}
	}
}
