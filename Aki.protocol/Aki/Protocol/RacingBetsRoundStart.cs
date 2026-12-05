using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsRoundStart : IMessage<RacingBetsRoundStart>, IMessage, IEquatable<RacingBetsRoundStart>, IDeepCloneable<RacingBetsRoundStart>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LegMatchIdFieldNumber = 1;

	private int legMatchId_;

	public const int RoundRankFieldNumber = 2;

	private int roundRank_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LegMatchId
	{
		get
		{
			return legMatchId_;
		}
		set
		{
			legMatchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundRank
	{
		get
		{
			return roundRank_;
		}
		set
		{
			roundRank_ = value;
		}
	}

	public static RacingBetsRoundStart Create()
	{
		return new RacingBetsRoundStart();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsRoundStart()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsRoundStart(RacingBetsRoundStart other)
		: this()
	{
		legMatchId_ = other.legMatchId_;
		roundRank_ = other.roundRank_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsRoundStart Clone()
	{
		return new RacingBetsRoundStart(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsRoundStart);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsRoundStart other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LegMatchId != other.LegMatchId)
		{
			return false;
		}
		if (RoundRank != other.RoundRank)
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
		if (LegMatchId != 0)
		{
			num ^= LegMatchId.GetHashCode();
		}
		if (RoundRank != 0)
		{
			num ^= RoundRank.GetHashCode();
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
		if (LegMatchId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LegMatchId);
		}
		if (RoundRank != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RoundRank);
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
		if (LegMatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LegMatchId);
		}
		if (RoundRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundRank);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsRoundStart other)
	{
		if (other != null)
		{
			if (other.LegMatchId != 0)
			{
				LegMatchId = other.LegMatchId;
			}
			if (other.RoundRank != 0)
			{
				RoundRank = other.RoundRank;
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
				LegMatchId = input.ReadInt32();
				break;
			case 16u:
				RoundRank = input.ReadInt32();
				break;
			}
		}
	}
}
