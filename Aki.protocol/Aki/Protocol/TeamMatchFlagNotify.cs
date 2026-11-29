using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TeamMatchFlagNotify)]
public sealed class TeamMatchFlagNotify : IMessage<TeamMatchFlagNotify>, IMessage, IEquatable<TeamMatchFlagNotify>, IDeepCloneable<TeamMatchFlagNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MatchFlagFieldNumber = 13;

	private bool matchFlag_;

	public const int InstIdFieldNumber = 14;

	private int instId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MatchFlag
	{
		get
		{
			return matchFlag_;
		}
		set
		{
			matchFlag_ = value;
		}
	}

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

	public static TeamMatchFlagNotify Create()
	{
		return new TeamMatchFlagNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamMatchFlagNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamMatchFlagNotify(TeamMatchFlagNotify other)
		: this()
	{
		matchFlag_ = other.matchFlag_;
		instId_ = other.instId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamMatchFlagNotify Clone()
	{
		return new TeamMatchFlagNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeamMatchFlagNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeamMatchFlagNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MatchFlag != other.MatchFlag)
		{
			return false;
		}
		if (InstId != other.InstId)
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
		if (MatchFlag)
		{
			num ^= MatchFlag.GetHashCode();
		}
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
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
		if (MatchFlag)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(MatchFlag);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)112);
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
		if (MatchFlag)
		{
			num += 2;
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TeamMatchFlagNotify other)
	{
		if (other != null)
		{
			if (other.MatchFlag)
			{
				MatchFlag = other.MatchFlag;
			}
			if (other.InstId != 0)
			{
				InstId = other.InstId;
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
			case 104u:
				MatchFlag = input.ReadBool();
				break;
			case 112u:
				InstId = input.ReadInt32();
				break;
			}
		}
	}
}
