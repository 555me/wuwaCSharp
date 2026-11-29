using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class UnlimitedScoreInfo : IMessage<UnlimitedScoreInfo>, IMessage, IEquatable<UnlimitedScoreInfo>, IDeepCloneable<UnlimitedScoreInfo>, IBufferMessage
{
	private static readonly MessageParser<UnlimitedScoreInfo> _parser = new MessageParser<UnlimitedScoreInfo>((Func<UnlimitedScoreInfo>)(() => new UnlimitedScoreInfo()));

	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 1;

	private int entityId_;

	public const int HighestScoreFieldNumber = 2;

	private int highestScore_;

	public const int AccumulatedScoreFieldNumber = 3;

	private int accumulatedScore_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<UnlimitedScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int HighestScore
	{
		get
		{
			return highestScore_;
		}
		set
		{
			highestScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AccumulatedScore
	{
		get
		{
			return accumulatedScore_;
		}
		set
		{
			accumulatedScore_ = value;
		}
	}

	public static UnlimitedScoreInfo Create()
	{
		return new UnlimitedScoreInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlimitedScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlimitedScoreInfo(UnlimitedScoreInfo other)
		: this()
	{
		entityId_ = other.entityId_;
		highestScore_ = other.highestScore_;
		accumulatedScore_ = other.accumulatedScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlimitedScoreInfo Clone()
	{
		return new UnlimitedScoreInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UnlimitedScoreInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UnlimitedScoreInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (HighestScore != other.HighestScore)
		{
			return false;
		}
		if (AccumulatedScore != other.AccumulatedScore)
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
		if (EntityId != 0)
		{
			num ^= EntityId.GetHashCode();
		}
		if (HighestScore != 0)
		{
			num ^= HighestScore.GetHashCode();
		}
		if (AccumulatedScore != 0)
		{
			num ^= AccumulatedScore.GetHashCode();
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
		if (EntityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(EntityId);
		}
		if (HighestScore != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(HighestScore);
		}
		if (AccumulatedScore != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(AccumulatedScore);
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
		if (EntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityId);
		}
		if (HighestScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighestScore);
		}
		if (AccumulatedScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccumulatedScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UnlimitedScoreInfo other)
	{
		if (other != null)
		{
			if (other.EntityId != 0)
			{
				EntityId = other.EntityId;
			}
			if (other.HighestScore != 0)
			{
				HighestScore = other.HighestScore;
			}
			if (other.AccumulatedScore != 0)
			{
				AccumulatedScore = other.AccumulatedScore;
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
				EntityId = input.ReadInt32();
				break;
			case 16u:
				HighestScore = input.ReadInt32();
				break;
			case 24u:
				AccumulatedScore = input.ReadInt32();
				break;
			}
		}
	}
}
