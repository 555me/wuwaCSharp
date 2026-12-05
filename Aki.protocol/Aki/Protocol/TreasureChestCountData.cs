using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TreasureChestCountData : IMessage<TreasureChestCountData>, IMessage, IEquatable<TreasureChestCountData>, IDeepCloneable<TreasureChestCountData>, IBufferMessage
{
	private static readonly MessageParser<TreasureChestCountData> _parser = new MessageParser<TreasureChestCountData>((Func<TreasureChestCountData>)(() => new TreasureChestCountData()));

	private UnknownFieldSet _unknownFields;

	public const int TargetTypeFieldNumber = 1;

	private TreasureChestCountTargetType targetType_;

	public const int TargetIdFieldNumber = 2;

	private int targetId_;

	public const int StatTypeFieldNumber = 3;

	private TreasureChestStatType statType_;

	public const int CurrentCountFieldNumber = 4;

	private int currentCount_;

	public const int TotalCountFieldNumber = 5;

	private int totalCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TreasureChestCountData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureChestCountTargetType TargetType
	{
		get
		{
			return targetType_;
		}
		set
		{
			targetType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetId
	{
		get
		{
			return targetId_;
		}
		set
		{
			targetId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureChestStatType StatType
	{
		get
		{
			return statType_;
		}
		set
		{
			statType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrentCount
	{
		get
		{
			return currentCount_;
		}
		set
		{
			currentCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalCount
	{
		get
		{
			return totalCount_;
		}
		set
		{
			totalCount_ = value;
		}
	}

	public static TreasureChestCountData Create()
	{
		return new TreasureChestCountData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureChestCountData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureChestCountData(TreasureChestCountData other)
		: this()
	{
		targetType_ = other.targetType_;
		targetId_ = other.targetId_;
		statType_ = other.statType_;
		currentCount_ = other.currentCount_;
		totalCount_ = other.totalCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureChestCountData Clone()
	{
		return new TreasureChestCountData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TreasureChestCountData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TreasureChestCountData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetType != other.TargetType)
		{
			return false;
		}
		if (TargetId != other.TargetId)
		{
			return false;
		}
		if (StatType != other.StatType)
		{
			return false;
		}
		if (CurrentCount != other.CurrentCount)
		{
			return false;
		}
		if (TotalCount != other.TotalCount)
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
		if (TargetType != TreasureChestCountTargetType.Instance)
		{
			num ^= TargetType.GetHashCode();
		}
		if (TargetId != 0)
		{
			num ^= TargetId.GetHashCode();
		}
		if (StatType != TreasureChestStatType.OneTime)
		{
			num ^= StatType.GetHashCode();
		}
		if (CurrentCount != 0)
		{
			num ^= CurrentCount.GetHashCode();
		}
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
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
		if (TargetType != TreasureChestCountTargetType.Instance)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)TargetType);
		}
		if (TargetId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TargetId);
		}
		if (StatType != TreasureChestStatType.OneTime)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)StatType);
		}
		if (CurrentCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CurrentCount);
		}
		if (TotalCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(TotalCount);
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
		if (TargetType != TreasureChestCountTargetType.Instance)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TargetType);
		}
		if (TargetId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetId);
		}
		if (StatType != TreasureChestStatType.OneTime)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StatType);
		}
		if (CurrentCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentCount);
		}
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TreasureChestCountData other)
	{
		if (other != null)
		{
			if (other.TargetType != TreasureChestCountTargetType.Instance)
			{
				TargetType = other.TargetType;
			}
			if (other.TargetId != 0)
			{
				TargetId = other.TargetId;
			}
			if (other.StatType != TreasureChestStatType.OneTime)
			{
				StatType = other.StatType;
			}
			if (other.CurrentCount != 0)
			{
				CurrentCount = other.CurrentCount;
			}
			if (other.TotalCount != 0)
			{
				TotalCount = other.TotalCount;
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
				TargetType = (TreasureChestCountTargetType)input.ReadEnum();
				break;
			case 16u:
				TargetId = input.ReadInt32();
				break;
			case 24u:
				StatType = (TreasureChestStatType)input.ReadEnum();
				break;
			case 32u:
				CurrentCount = input.ReadInt32();
				break;
			case 40u:
				TotalCount = input.ReadInt32();
				break;
			}
		}
	}
}
