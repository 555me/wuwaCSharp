using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GetLevelPlayRewardsRequest)]
public sealed class GetLevelPlayRewardsRequest : IMessage<GetLevelPlayRewardsRequest>, IMessage, IEquatable<GetLevelPlayRewardsRequest>, IDeepCloneable<GetLevelPlayRewardsRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 15;

	private int instId_;

	public const int LevelPlayIdFieldNumber = 9;

	private int levelPlayId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelPlayId
	{
		get
		{
			return levelPlayId_;
		}
		set
		{
			levelPlayId_ = value;
		}
	}

	public static GetLevelPlayRewardsRequest Create()
	{
		return new GetLevelPlayRewardsRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetLevelPlayRewardsRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetLevelPlayRewardsRequest(GetLevelPlayRewardsRequest other)
		: this()
	{
		instId_ = other.instId_;
		levelPlayId_ = other.levelPlayId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetLevelPlayRewardsRequest Clone()
	{
		return new GetLevelPlayRewardsRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GetLevelPlayRewardsRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GetLevelPlayRewardsRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (LevelPlayId != other.LevelPlayId)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (LevelPlayId != 0)
		{
			num ^= LevelPlayId.GetHashCode();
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
		if (LevelPlayId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(LevelPlayId);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(InstId);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (LevelPlayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelPlayId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GetLevelPlayRewardsRequest other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.LevelPlayId != 0)
			{
				LevelPlayId = other.LevelPlayId;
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
			case 72u:
				LevelPlayId = input.ReadInt32();
				break;
			case 120u:
				InstId = input.ReadInt32();
				break;
			}
		}
	}
}
