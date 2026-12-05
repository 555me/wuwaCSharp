using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CalabashMsg : IMessage<CalabashMsg>, IMessage, IEquatable<CalabashMsg>, IDeepCloneable<CalabashMsg>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int level_;

	public const int ExpFieldNumber = 2;

	private int exp_;

	public const int UnlockedLevelsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockedLevels_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockedLevels_ = new RepeatedField<int>();

	public const int UnlockedDevelopRewardsFieldNumber = 4;

	private static readonly FieldCodec<CalabashDevelopInfo> _repeated_unlockedDevelopRewards_codec = FieldCodec.ForMessage<CalabashDevelopInfo>(34u, CalabashDevelopInfo.Parser);

	private readonly RepeatedField<CalabashDevelopInfo> unlockedDevelopRewards_ = new RepeatedField<CalabashDevelopInfo>();

	public const int IdentifyGuaranteeCountFieldNumber = 5;

	private int identifyGuaranteeCount_;

	public const int LowCostGuaranteeCountFieldNumber = 6;

	private int lowCostGuaranteeCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int Exp
	{
		get
		{
			return exp_;
		}
		set
		{
			exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedLevels => unlockedLevels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CalabashDevelopInfo> UnlockedDevelopRewards => unlockedDevelopRewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IdentifyGuaranteeCount
	{
		get
		{
			return identifyGuaranteeCount_;
		}
		set
		{
			identifyGuaranteeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LowCostGuaranteeCount
	{
		get
		{
			return lowCostGuaranteeCount_;
		}
		set
		{
			lowCostGuaranteeCount_ = value;
		}
	}

	public static CalabashMsg Create()
	{
		return new CalabashMsg();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashMsg()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashMsg(CalabashMsg other)
		: this()
	{
		level_ = other.level_;
		exp_ = other.exp_;
		unlockedLevels_ = other.unlockedLevels_.Clone();
		unlockedDevelopRewards_ = other.unlockedDevelopRewards_.Clone();
		identifyGuaranteeCount_ = other.identifyGuaranteeCount_;
		lowCostGuaranteeCount_ = other.lowCostGuaranteeCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashMsg Clone()
	{
		return new CalabashMsg(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CalabashMsg);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CalabashMsg other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (Exp != other.Exp)
		{
			return false;
		}
		if (!unlockedLevels_.Equals(other.unlockedLevels_))
		{
			return false;
		}
		if (!unlockedDevelopRewards_.Equals(other.unlockedDevelopRewards_))
		{
			return false;
		}
		if (IdentifyGuaranteeCount != other.IdentifyGuaranteeCount)
		{
			return false;
		}
		if (LowCostGuaranteeCount != other.LowCostGuaranteeCount)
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		num ^= ((object)unlockedLevels_).GetHashCode();
		num ^= ((object)unlockedDevelopRewards_).GetHashCode();
		if (IdentifyGuaranteeCount != 0)
		{
			num ^= IdentifyGuaranteeCount.GetHashCode();
		}
		if (LowCostGuaranteeCount != 0)
		{
			num ^= LowCostGuaranteeCount.GetHashCode();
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
		if (Level != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Exp);
		}
		unlockedLevels_.WriteTo(ref output, _repeated_unlockedLevels_codec);
		unlockedDevelopRewards_.WriteTo(ref output, _repeated_unlockedDevelopRewards_codec);
		if (IdentifyGuaranteeCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(IdentifyGuaranteeCount);
		}
		if (LowCostGuaranteeCount != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(LowCostGuaranteeCount);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		num += unlockedLevels_.CalculateSize(_repeated_unlockedLevels_codec);
		num += unlockedDevelopRewards_.CalculateSize(_repeated_unlockedDevelopRewards_codec);
		if (IdentifyGuaranteeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IdentifyGuaranteeCount);
		}
		if (LowCostGuaranteeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LowCostGuaranteeCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CalabashMsg other)
	{
		if (other != null)
		{
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.Exp != 0)
			{
				Exp = other.Exp;
			}
			unlockedLevels_.Add((IEnumerable<int>)other.unlockedLevels_);
			unlockedDevelopRewards_.Add((IEnumerable<CalabashDevelopInfo>)other.unlockedDevelopRewards_);
			if (other.IdentifyGuaranteeCount != 0)
			{
				IdentifyGuaranteeCount = other.IdentifyGuaranteeCount;
			}
			if (other.LowCostGuaranteeCount != 0)
			{
				LowCostGuaranteeCount = other.LowCostGuaranteeCount;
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
				Level = input.ReadInt32();
				break;
			case 16u:
				Exp = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				unlockedLevels_.AddEntriesFrom(ref input, _repeated_unlockedLevels_codec);
				break;
			case 34u:
				unlockedDevelopRewards_.AddEntriesFrom(ref input, _repeated_unlockedDevelopRewards_codec);
				break;
			case 40u:
				IdentifyGuaranteeCount = input.ReadInt32();
				break;
			case 48u:
				LowCostGuaranteeCount = input.ReadInt32();
				break;
			}
		}
	}
}
