using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RecentlyTeamInfo : IMessage<RecentlyTeamInfo>, IMessage, IEquatable<RecentlyTeamInfo>, IDeepCloneable<RecentlyTeamInfo>, IBufferMessage
{
	private static readonly MessageParser<RecentlyTeamInfo> _parser = new MessageParser<RecentlyTeamInfo>((Func<RecentlyTeamInfo>)(() => new RecentlyTeamInfo()));

	private UnknownFieldSet _unknownFields;

	public const int InfoFieldNumber = 1;

	private PlayerDetails info_;

	public const int TeamTimeFieldNumber = 2;

	private long teamTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RecentlyTeamInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerDetails Info
	{
		get
		{
			return info_;
		}
		set
		{
			info_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TeamTime
	{
		get
		{
			return teamTime_;
		}
		set
		{
			teamTime_ = value;
		}
	}

	public static RecentlyTeamInfo Create()
	{
		return new RecentlyTeamInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecentlyTeamInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecentlyTeamInfo(RecentlyTeamInfo other)
		: this()
	{
		info_ = ((other.info_ != null) ? other.info_.Clone() : null);
		teamTime_ = other.teamTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecentlyTeamInfo Clone()
	{
		return new RecentlyTeamInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecentlyTeamInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecentlyTeamInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Info, other.Info))
		{
			return false;
		}
		if (TeamTime != other.TeamTime)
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
		if (info_ != null)
		{
			num ^= Info.GetHashCode();
		}
		if (TeamTime != 0L)
		{
			num ^= TeamTime.GetHashCode();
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
		if (info_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Info);
		}
		if (TeamTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(TeamTime);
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
		if (info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Info);
		}
		if (TeamTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TeamTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RecentlyTeamInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.info_ != null)
		{
			if (info_ == null)
			{
				Info = new PlayerDetails();
			}
			Info.MergeFrom(other.Info);
		}
		if (other.TeamTime != 0L)
		{
			TeamTime = other.TeamTime;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				if (info_ == null)
				{
					Info = new PlayerDetails();
				}
				input.ReadMessage((IMessage)(object)Info);
				break;
			case 16u:
				TeamTime = input.ReadInt64();
				break;
			}
		}
	}
}
