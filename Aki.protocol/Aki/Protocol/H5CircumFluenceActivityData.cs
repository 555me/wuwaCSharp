using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class H5CircumFluenceActivityData : IMessage<H5CircumFluenceActivityData>, IMessage, IEquatable<H5CircumFluenceActivityData>, IDeepCloneable<H5CircumFluenceActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InviteCodeFieldNumber = 1;

	private string inviteCode_ = "";

	public const int ScoreFieldNumber = 2;

	private int score_;

	public const int RedDotFieldNumber = 3;

	private bool redDot_;

	public const int AllRewardClaimedFieldNumber = 4;

	private bool allRewardClaimed_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string InviteCode
	{
		get
		{
			return inviteCode_;
		}
		set
		{
			inviteCode_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RedDot
	{
		get
		{
			return redDot_;
		}
		set
		{
			redDot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AllRewardClaimed
	{
		get
		{
			return allRewardClaimed_;
		}
		set
		{
			allRewardClaimed_ = value;
		}
	}

	public static H5CircumFluenceActivityData Create()
	{
		return new H5CircumFluenceActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public H5CircumFluenceActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public H5CircumFluenceActivityData(H5CircumFluenceActivityData other)
		: this()
	{
		inviteCode_ = other.inviteCode_;
		score_ = other.score_;
		redDot_ = other.redDot_;
		allRewardClaimed_ = other.allRewardClaimed_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public H5CircumFluenceActivityData Clone()
	{
		return new H5CircumFluenceActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as H5CircumFluenceActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(H5CircumFluenceActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InviteCode != other.InviteCode)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (RedDot != other.RedDot)
		{
			return false;
		}
		if (AllRewardClaimed != other.AllRewardClaimed)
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
		if (InviteCode.Length != 0)
		{
			num ^= InviteCode.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (RedDot)
		{
			num ^= RedDot.GetHashCode();
		}
		if (AllRewardClaimed)
		{
			num ^= AllRewardClaimed.GetHashCode();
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
		if (InviteCode.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(InviteCode);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Score);
		}
		if (RedDot)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(RedDot);
		}
		if (AllRewardClaimed)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(AllRewardClaimed);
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
		if (InviteCode.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InviteCode);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (RedDot)
		{
			num += 2;
		}
		if (AllRewardClaimed)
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
	public void MergeFrom(H5CircumFluenceActivityData other)
	{
		if (other != null)
		{
			if (other.InviteCode.Length != 0)
			{
				InviteCode = other.InviteCode;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.RedDot)
			{
				RedDot = other.RedDot;
			}
			if (other.AllRewardClaimed)
			{
				AllRewardClaimed = other.AllRewardClaimed;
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
			case 10u:
				InviteCode = input.ReadString();
				break;
			case 16u:
				Score = input.ReadInt32();
				break;
			case 24u:
				RedDot = input.ReadBool();
				break;
			case 32u:
				AllRewardClaimed = input.ReadBool();
				break;
			}
		}
	}
}
