using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneFishPointInfo : IMessage<OneFishPointInfo>, IMessage, IEquatable<OneFishPointInfo>, IDeepCloneable<OneFishPointInfo>, IBufferMessage
{
	private static readonly MessageParser<OneFishPointInfo> _parser = new MessageParser<OneFishPointInfo>((Func<OneFishPointInfo>)(() => new OneFishPointInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 5;

	private int id_;

	public const int EntityConfigIdFieldNumber = 1;

	private int entityConfigId_;

	public const int CurCountFieldNumber = 2;

	private int curCount_;

	public const int MaxCountFieldNumber = 3;

	private int maxCount_;

	public const int LastUpdateTimeFieldNumber = 4;

	private long lastUpdateTime_;

	public const int NextUpdateTimeFieldNumber = 6;

	private long nextUpdateTime_;

	public const int RefreshTimeFieldNumber = 7;

	private int refreshTime_;

	public const int GamePlayIdFieldNumber = 8;

	private int gamePlayId_;

	public const int InteractedFieldNumber = 9;

	private bool interacted_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneFishPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityConfigId
	{
		get
		{
			return entityConfigId_;
		}
		set
		{
			entityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurCount
	{
		get
		{
			return curCount_;
		}
		set
		{
			curCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxCount
	{
		get
		{
			return maxCount_;
		}
		set
		{
			maxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LastUpdateTime
	{
		get
		{
			return lastUpdateTime_;
		}
		set
		{
			lastUpdateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NextUpdateTime
	{
		get
		{
			return nextUpdateTime_;
		}
		set
		{
			nextUpdateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshTime
	{
		get
		{
			return refreshTime_;
		}
		set
		{
			refreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GamePlayId
	{
		get
		{
			return gamePlayId_;
		}
		set
		{
			gamePlayId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Interacted
	{
		get
		{
			return interacted_;
		}
		set
		{
			interacted_ = value;
		}
	}

	public static OneFishPointInfo Create()
	{
		return new OneFishPointInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneFishPointInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneFishPointInfo(OneFishPointInfo other)
		: this()
	{
		id_ = other.id_;
		entityConfigId_ = other.entityConfigId_;
		curCount_ = other.curCount_;
		maxCount_ = other.maxCount_;
		lastUpdateTime_ = other.lastUpdateTime_;
		nextUpdateTime_ = other.nextUpdateTime_;
		refreshTime_ = other.refreshTime_;
		gamePlayId_ = other.gamePlayId_;
		interacted_ = other.interacted_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneFishPointInfo Clone()
	{
		return new OneFishPointInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneFishPointInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneFishPointInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (EntityConfigId != other.EntityConfigId)
		{
			return false;
		}
		if (CurCount != other.CurCount)
		{
			return false;
		}
		if (MaxCount != other.MaxCount)
		{
			return false;
		}
		if (LastUpdateTime != other.LastUpdateTime)
		{
			return false;
		}
		if (NextUpdateTime != other.NextUpdateTime)
		{
			return false;
		}
		if (RefreshTime != other.RefreshTime)
		{
			return false;
		}
		if (GamePlayId != other.GamePlayId)
		{
			return false;
		}
		if (Interacted != other.Interacted)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (EntityConfigId != 0)
		{
			num ^= EntityConfigId.GetHashCode();
		}
		if (CurCount != 0)
		{
			num ^= CurCount.GetHashCode();
		}
		if (MaxCount != 0)
		{
			num ^= MaxCount.GetHashCode();
		}
		if (LastUpdateTime != 0L)
		{
			num ^= LastUpdateTime.GetHashCode();
		}
		if (NextUpdateTime != 0L)
		{
			num ^= NextUpdateTime.GetHashCode();
		}
		if (RefreshTime != 0)
		{
			num ^= RefreshTime.GetHashCode();
		}
		if (GamePlayId != 0)
		{
			num ^= GamePlayId.GetHashCode();
		}
		if (Interacted)
		{
			num ^= Interacted.GetHashCode();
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
		if (EntityConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(EntityConfigId);
		}
		if (CurCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurCount);
		}
		if (MaxCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MaxCount);
		}
		if (LastUpdateTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(LastUpdateTime);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Id);
		}
		if (NextUpdateTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(NextUpdateTime);
		}
		if (RefreshTime != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(RefreshTime);
		}
		if (GamePlayId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(GamePlayId);
		}
		if (Interacted)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(Interacted);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (EntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityConfigId);
		}
		if (CurCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurCount);
		}
		if (MaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxCount);
		}
		if (LastUpdateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastUpdateTime);
		}
		if (NextUpdateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextUpdateTime);
		}
		if (RefreshTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshTime);
		}
		if (GamePlayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GamePlayId);
		}
		if (Interacted)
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
	public void MergeFrom(OneFishPointInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.EntityConfigId != 0)
			{
				EntityConfigId = other.EntityConfigId;
			}
			if (other.CurCount != 0)
			{
				CurCount = other.CurCount;
			}
			if (other.MaxCount != 0)
			{
				MaxCount = other.MaxCount;
			}
			if (other.LastUpdateTime != 0L)
			{
				LastUpdateTime = other.LastUpdateTime;
			}
			if (other.NextUpdateTime != 0L)
			{
				NextUpdateTime = other.NextUpdateTime;
			}
			if (other.RefreshTime != 0)
			{
				RefreshTime = other.RefreshTime;
			}
			if (other.GamePlayId != 0)
			{
				GamePlayId = other.GamePlayId;
			}
			if (other.Interacted)
			{
				Interacted = other.Interacted;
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
				EntityConfigId = input.ReadInt32();
				break;
			case 16u:
				CurCount = input.ReadInt32();
				break;
			case 24u:
				MaxCount = input.ReadInt32();
				break;
			case 32u:
				LastUpdateTime = input.ReadInt64();
				break;
			case 40u:
				Id = input.ReadInt32();
				break;
			case 48u:
				NextUpdateTime = input.ReadInt64();
				break;
			case 56u:
				RefreshTime = input.ReadInt32();
				break;
			case 64u:
				GamePlayId = input.ReadInt32();
				break;
			case 72u:
				Interacted = input.ReadBool();
				break;
			}
		}
	}
}
