using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneInfluenceInfo : IMessage<OneInfluenceInfo>, IMessage, IEquatable<OneInfluenceInfo>, IDeepCloneable<OneInfluenceInfo>, IBufferMessage
{
	private static readonly MessageParser<OneInfluenceInfo> _parser = new MessageParser<OneInfluenceInfo>((Func<OneInfluenceInfo>)(() => new OneInfluenceInfo()));

	private UnknownFieldSet _unknownFields;

	public const int InfluenceIdFieldNumber = 1;

	private int influenceId_;

	public const int RewardIndexFieldNumber = 2;

	private int rewardIndex_;

	public const int RelationFieldNumber = 3;

	private int relation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneInfluenceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InfluenceId
	{
		get
		{
			return influenceId_;
		}
		set
		{
			influenceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardIndex
	{
		get
		{
			return rewardIndex_;
		}
		set
		{
			rewardIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Relation
	{
		get
		{
			return relation_;
		}
		set
		{
			relation_ = value;
		}
	}

	public static OneInfluenceInfo Create()
	{
		return new OneInfluenceInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneInfluenceInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneInfluenceInfo(OneInfluenceInfo other)
		: this()
	{
		influenceId_ = other.influenceId_;
		rewardIndex_ = other.rewardIndex_;
		relation_ = other.relation_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneInfluenceInfo Clone()
	{
		return new OneInfluenceInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneInfluenceInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneInfluenceInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InfluenceId != other.InfluenceId)
		{
			return false;
		}
		if (RewardIndex != other.RewardIndex)
		{
			return false;
		}
		if (Relation != other.Relation)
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
		if (InfluenceId != 0)
		{
			num ^= InfluenceId.GetHashCode();
		}
		if (RewardIndex != 0)
		{
			num ^= RewardIndex.GetHashCode();
		}
		if (Relation != 0)
		{
			num ^= Relation.GetHashCode();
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
		if (InfluenceId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(InfluenceId);
		}
		if (RewardIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RewardIndex);
		}
		if (Relation != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Relation);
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
		if (InfluenceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InfluenceId);
		}
		if (RewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardIndex);
		}
		if (Relation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Relation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OneInfluenceInfo other)
	{
		if (other != null)
		{
			if (other.InfluenceId != 0)
			{
				InfluenceId = other.InfluenceId;
			}
			if (other.RewardIndex != 0)
			{
				RewardIndex = other.RewardIndex;
			}
			if (other.Relation != 0)
			{
				Relation = other.Relation;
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
				InfluenceId = input.ReadInt32();
				break;
			case 16u:
				RewardIndex = input.ReadInt32();
				break;
			case 24u:
				Relation = input.ReadInt32();
				break;
			}
		}
	}
}
