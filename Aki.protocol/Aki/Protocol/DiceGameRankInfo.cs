using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameRankInfo : IMessage<DiceGameRankInfo>, IMessage, IEquatable<DiceGameRankInfo>, IDeepCloneable<DiceGameRankInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RankLevelFieldNumber = 1;

	private int rankLevel_;

	public const int IsMaxFieldNumber = 2;

	private bool isMax_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RankLevel
	{
		get
		{
			return rankLevel_;
		}
		set
		{
			rankLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsMax
	{
		get
		{
			return isMax_;
		}
		set
		{
			isMax_ = value;
		}
	}

	public static DiceGameRankInfo Create()
	{
		return new DiceGameRankInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameRankInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameRankInfo(DiceGameRankInfo other)
		: this()
	{
		rankLevel_ = other.rankLevel_;
		isMax_ = other.isMax_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameRankInfo Clone()
	{
		return new DiceGameRankInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameRankInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameRankInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RankLevel != other.RankLevel)
		{
			return false;
		}
		if (IsMax != other.IsMax)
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
		if (RankLevel != 0)
		{
			num ^= RankLevel.GetHashCode();
		}
		if (IsMax)
		{
			num ^= IsMax.GetHashCode();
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
		if (RankLevel != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RankLevel);
		}
		if (IsMax)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsMax);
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
		if (RankLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankLevel);
		}
		if (IsMax)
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
	public void MergeFrom(DiceGameRankInfo other)
	{
		if (other != null)
		{
			if (other.RankLevel != 0)
			{
				RankLevel = other.RankLevel;
			}
			if (other.IsMax)
			{
				IsMax = other.IsMax;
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
				RankLevel = input.ReadInt32();
				break;
			case 16u:
				IsMax = input.ReadBool();
				break;
			}
		}
	}
}
