using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrapDefenseTechPointUpdateNotify)]
public sealed class TrapDefenseTechPointUpdateNotify : IMessage<TrapDefenseTechPointUpdateNotify>, IMessage, IEquatable<TrapDefenseTechPointUpdateNotify>, IDeepCloneable<TrapDefenseTechPointUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TotalTechPointFieldNumber = 15;

	private int totalTechPoint_;

	public const int LeftTechPointFieldNumber = 8;

	private int leftTechPoint_;

	public const int LeftLevelUpPointFieldNumber = 2;

	private int leftLevelUpPoint_;

	public const int TotalLevelUpPointFieldNumber = 14;

	private int totalLevelUpPoint_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalTechPoint
	{
		get
		{
			return totalTechPoint_;
		}
		set
		{
			totalTechPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LeftTechPoint
	{
		get
		{
			return leftTechPoint_;
		}
		set
		{
			leftTechPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LeftLevelUpPoint
	{
		get
		{
			return leftLevelUpPoint_;
		}
		set
		{
			leftLevelUpPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalLevelUpPoint
	{
		get
		{
			return totalLevelUpPoint_;
		}
		set
		{
			totalLevelUpPoint_ = value;
		}
	}

	public static TrapDefenseTechPointUpdateNotify Create()
	{
		return new TrapDefenseTechPointUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseTechPointUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseTechPointUpdateNotify(TrapDefenseTechPointUpdateNotify other)
		: this()
	{
		totalTechPoint_ = other.totalTechPoint_;
		leftTechPoint_ = other.leftTechPoint_;
		leftLevelUpPoint_ = other.leftLevelUpPoint_;
		totalLevelUpPoint_ = other.totalLevelUpPoint_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseTechPointUpdateNotify Clone()
	{
		return new TrapDefenseTechPointUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseTechPointUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseTechPointUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TotalTechPoint != other.TotalTechPoint)
		{
			return false;
		}
		if (LeftTechPoint != other.LeftTechPoint)
		{
			return false;
		}
		if (LeftLevelUpPoint != other.LeftLevelUpPoint)
		{
			return false;
		}
		if (TotalLevelUpPoint != other.TotalLevelUpPoint)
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
		if (TotalTechPoint != 0)
		{
			num ^= TotalTechPoint.GetHashCode();
		}
		if (LeftTechPoint != 0)
		{
			num ^= LeftTechPoint.GetHashCode();
		}
		if (LeftLevelUpPoint != 0)
		{
			num ^= LeftLevelUpPoint.GetHashCode();
		}
		if (TotalLevelUpPoint != 0)
		{
			num ^= TotalLevelUpPoint.GetHashCode();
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
		if (LeftLevelUpPoint != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LeftLevelUpPoint);
		}
		if (LeftTechPoint != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(LeftTechPoint);
		}
		if (TotalLevelUpPoint != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(TotalLevelUpPoint);
		}
		if (TotalTechPoint != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(TotalTechPoint);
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
		if (TotalTechPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalTechPoint);
		}
		if (LeftTechPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftTechPoint);
		}
		if (LeftLevelUpPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftLevelUpPoint);
		}
		if (TotalLevelUpPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalLevelUpPoint);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseTechPointUpdateNotify other)
	{
		if (other != null)
		{
			if (other.TotalTechPoint != 0)
			{
				TotalTechPoint = other.TotalTechPoint;
			}
			if (other.LeftTechPoint != 0)
			{
				LeftTechPoint = other.LeftTechPoint;
			}
			if (other.LeftLevelUpPoint != 0)
			{
				LeftLevelUpPoint = other.LeftLevelUpPoint;
			}
			if (other.TotalLevelUpPoint != 0)
			{
				TotalLevelUpPoint = other.TotalLevelUpPoint;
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
				LeftLevelUpPoint = input.ReadInt32();
				break;
			case 64u:
				LeftTechPoint = input.ReadInt32();
				break;
			case 112u:
				TotalLevelUpPoint = input.ReadInt32();
				break;
			case 120u:
				TotalTechPoint = input.ReadInt32();
				break;
			}
		}
	}
}
