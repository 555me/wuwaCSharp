using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DailyLevel : IMessage<DailyLevel>, IMessage, IEquatable<DailyLevel>, IDeepCloneable<DailyLevel>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RandomLevelIdFieldNumber = 1;

	private int randomLevelId_;

	public const int RewardFieldNumber = 2;

	private bool reward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RandomLevelId
	{
		get
		{
			return randomLevelId_;
		}
		set
		{
			randomLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Reward
	{
		get
		{
			return reward_;
		}
		set
		{
			reward_ = value;
		}
	}

	public static DailyLevel Create()
	{
		return new DailyLevel();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyLevel()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyLevel(DailyLevel other)
		: this()
	{
		randomLevelId_ = other.randomLevelId_;
		reward_ = other.reward_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyLevel Clone()
	{
		return new DailyLevel(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DailyLevel);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DailyLevel other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RandomLevelId != other.RandomLevelId)
		{
			return false;
		}
		if (Reward != other.Reward)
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
		if (RandomLevelId != 0)
		{
			num ^= RandomLevelId.GetHashCode();
		}
		if (Reward)
		{
			num ^= Reward.GetHashCode();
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
		if (RandomLevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RandomLevelId);
		}
		if (Reward)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Reward);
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
		if (RandomLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomLevelId);
		}
		if (Reward)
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
	public void MergeFrom(DailyLevel other)
	{
		if (other != null)
		{
			if (other.RandomLevelId != 0)
			{
				RandomLevelId = other.RandomLevelId;
			}
			if (other.Reward)
			{
				Reward = other.Reward;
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
				RandomLevelId = input.ReadInt32();
				break;
			case 16u:
				Reward = input.ReadBool();
				break;
			}
		}
	}
}
