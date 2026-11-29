using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SunSpiritTakeUpPb : IMessage<SunSpiritTakeUpPb>, IMessage, IEquatable<SunSpiritTakeUpPb>, IDeepCloneable<SunSpiritTakeUpPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TrapEntityConfigIdFieldNumber = 1;

	private int trapEntityConfigId_;

	public const int IndexFieldNumber = 2;

	private int index_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TrapEntityConfigId
	{
		get
		{
			return trapEntityConfigId_;
		}
		set
		{
			trapEntityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	public static SunSpiritTakeUpPb Create()
	{
		return new SunSpiritTakeUpPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SunSpiritTakeUpPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SunSpiritTakeUpPb(SunSpiritTakeUpPb other)
		: this()
	{
		trapEntityConfigId_ = other.trapEntityConfigId_;
		index_ = other.index_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SunSpiritTakeUpPb Clone()
	{
		return new SunSpiritTakeUpPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SunSpiritTakeUpPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SunSpiritTakeUpPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TrapEntityConfigId != other.TrapEntityConfigId)
		{
			return false;
		}
		if (Index != other.Index)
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
		if (TrapEntityConfigId != 0)
		{
			num ^= TrapEntityConfigId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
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
		if (TrapEntityConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TrapEntityConfigId);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Index);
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
		if (TrapEntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrapEntityConfigId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SunSpiritTakeUpPb other)
	{
		if (other != null)
		{
			if (other.TrapEntityConfigId != 0)
			{
				TrapEntityConfigId = other.TrapEntityConfigId;
			}
			if (other.Index != 0)
			{
				Index = other.Index;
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
				TrapEntityConfigId = input.ReadInt32();
				break;
			case 16u:
				Index = input.ReadInt32();
				break;
			}
		}
	}
}
