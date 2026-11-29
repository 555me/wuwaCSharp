using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ConditionExtraParams : IMessage<ConditionExtraParams>, IMessage, IEquatable<ConditionExtraParams>, IDeepCloneable<ConditionExtraParams>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int RogueSeasonIdFieldNumber = 2;

	private int rogueSeasonId_;

	public const int InstRogueRoomInfoFieldNumber = 3;

	private RogueRoomInfo instRogueRoomInfo_;

	public const int SeasonRogueRoomInfoFieldNumber = 4;

	private RogueRoomInfo seasonRogueRoomInfo_;

	public const int MiracleCreationIdFieldNumber = 5;

	private int miracleCreationId_;

	public const int PhantomLevelFieldNumber = 6;

	private int phantomLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RogueSeasonId
	{
		get
		{
			return rogueSeasonId_;
		}
		set
		{
			rogueSeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueRoomInfo InstRogueRoomInfo
	{
		get
		{
			return instRogueRoomInfo_;
		}
		set
		{
			instRogueRoomInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueRoomInfo SeasonRogueRoomInfo
	{
		get
		{
			return seasonRogueRoomInfo_;
		}
		set
		{
			seasonRogueRoomInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MiracleCreationId
	{
		get
		{
			return miracleCreationId_;
		}
		set
		{
			miracleCreationId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomLevel
	{
		get
		{
			return phantomLevel_;
		}
		set
		{
			phantomLevel_ = value;
		}
	}

	public static ConditionExtraParams Create()
	{
		return new ConditionExtraParams();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionExtraParams()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionExtraParams(ConditionExtraParams other)
		: this()
	{
		roleId_ = other.roleId_;
		rogueSeasonId_ = other.rogueSeasonId_;
		instRogueRoomInfo_ = ((other.instRogueRoomInfo_ != null) ? other.instRogueRoomInfo_.Clone() : null);
		seasonRogueRoomInfo_ = ((other.seasonRogueRoomInfo_ != null) ? other.seasonRogueRoomInfo_.Clone() : null);
		miracleCreationId_ = other.miracleCreationId_;
		phantomLevel_ = other.phantomLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionExtraParams Clone()
	{
		return new ConditionExtraParams(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConditionExtraParams);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConditionExtraParams other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (RogueSeasonId != other.RogueSeasonId)
		{
			return false;
		}
		if (!object.Equals(InstRogueRoomInfo, other.InstRogueRoomInfo))
		{
			return false;
		}
		if (!object.Equals(SeasonRogueRoomInfo, other.SeasonRogueRoomInfo))
		{
			return false;
		}
		if (MiracleCreationId != other.MiracleCreationId)
		{
			return false;
		}
		if (PhantomLevel != other.PhantomLevel)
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (RogueSeasonId != 0)
		{
			num ^= RogueSeasonId.GetHashCode();
		}
		if (instRogueRoomInfo_ != null)
		{
			num ^= InstRogueRoomInfo.GetHashCode();
		}
		if (seasonRogueRoomInfo_ != null)
		{
			num ^= SeasonRogueRoomInfo.GetHashCode();
		}
		if (MiracleCreationId != 0)
		{
			num ^= MiracleCreationId.GetHashCode();
		}
		if (PhantomLevel != 0)
		{
			num ^= PhantomLevel.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleId);
		}
		if (RogueSeasonId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RogueSeasonId);
		}
		if (instRogueRoomInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)InstRogueRoomInfo);
		}
		if (seasonRogueRoomInfo_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)SeasonRogueRoomInfo);
		}
		if (MiracleCreationId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(MiracleCreationId);
		}
		if (PhantomLevel != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(PhantomLevel);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (RogueSeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RogueSeasonId);
		}
		if (instRogueRoomInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InstRogueRoomInfo);
		}
		if (seasonRogueRoomInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SeasonRogueRoomInfo);
		}
		if (MiracleCreationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MiracleCreationId);
		}
		if (PhantomLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConditionExtraParams other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoleId != 0)
		{
			RoleId = other.RoleId;
		}
		if (other.RogueSeasonId != 0)
		{
			RogueSeasonId = other.RogueSeasonId;
		}
		if (other.instRogueRoomInfo_ != null)
		{
			if (instRogueRoomInfo_ == null)
			{
				InstRogueRoomInfo = new RogueRoomInfo();
			}
			InstRogueRoomInfo.MergeFrom(other.InstRogueRoomInfo);
		}
		if (other.seasonRogueRoomInfo_ != null)
		{
			if (seasonRogueRoomInfo_ == null)
			{
				SeasonRogueRoomInfo = new RogueRoomInfo();
			}
			SeasonRogueRoomInfo.MergeFrom(other.SeasonRogueRoomInfo);
		}
		if (other.MiracleCreationId != 0)
		{
			MiracleCreationId = other.MiracleCreationId;
		}
		if (other.PhantomLevel != 0)
		{
			PhantomLevel = other.PhantomLevel;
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
			case 8u:
				RoleId = input.ReadInt32();
				break;
			case 16u:
				RogueSeasonId = input.ReadInt32();
				break;
			case 26u:
				if (instRogueRoomInfo_ == null)
				{
					InstRogueRoomInfo = new RogueRoomInfo();
				}
				input.ReadMessage((IMessage)(object)InstRogueRoomInfo);
				break;
			case 34u:
				if (seasonRogueRoomInfo_ == null)
				{
					SeasonRogueRoomInfo = new RogueRoomInfo();
				}
				input.ReadMessage((IMessage)(object)SeasonRogueRoomInfo);
				break;
			case 40u:
				MiracleCreationId = input.ReadInt32();
				break;
			case 48u:
				PhantomLevel = input.ReadInt32();
				break;
			}
		}
	}
}
