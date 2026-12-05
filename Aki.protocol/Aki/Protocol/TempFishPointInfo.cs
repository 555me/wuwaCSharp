using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TempFishPointInfo : IMessage<TempFishPointInfo>, IMessage, IEquatable<TempFishPointInfo>, IDeepCloneable<TempFishPointInfo>, IBufferMessage
{
	private static readonly MessageParser<TempFishPointInfo> _parser = new MessageParser<TempFishPointInfo>((Func<TempFishPointInfo>)(() => new TempFishPointInfo()));

	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 1;

	private long entityId_;

	public const int CurCountFieldNumber = 2;

	private int curCount_;

	public const int MaxCountFieldNumber = 3;

	private int maxCount_;

	public const int ConfigIdFieldNumber = 4;

	private int configId_;

	public const int GamePlayIdFieldNumber = 5;

	private int gamePlayId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TempFishPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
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
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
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

	public static TempFishPointInfo Create()
	{
		return new TempFishPointInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TempFishPointInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TempFishPointInfo(TempFishPointInfo other)
		: this()
	{
		entityId_ = other.entityId_;
		curCount_ = other.curCount_;
		maxCount_ = other.maxCount_;
		configId_ = other.configId_;
		gamePlayId_ = other.gamePlayId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TempFishPointInfo Clone()
	{
		return new TempFishPointInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TempFishPointInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TempFishPointInfo other)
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
		if (CurCount != other.CurCount)
		{
			return false;
		}
		if (MaxCount != other.MaxCount)
		{
			return false;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (GamePlayId != other.GamePlayId)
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (CurCount != 0)
		{
			num ^= CurCount.GetHashCode();
		}
		if (MaxCount != 0)
		{
			num ^= MaxCount.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (GamePlayId != 0)
		{
			num ^= GamePlayId.GetHashCode();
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
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(EntityId);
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
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ConfigId);
		}
		if (GamePlayId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(GamePlayId);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (CurCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurCount);
		}
		if (MaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxCount);
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (GamePlayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GamePlayId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TempFishPointInfo other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.CurCount != 0)
			{
				CurCount = other.CurCount;
			}
			if (other.MaxCount != 0)
			{
				MaxCount = other.MaxCount;
			}
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.GamePlayId != 0)
			{
				GamePlayId = other.GamePlayId;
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
				EntityId = input.ReadInt64();
				break;
			case 16u:
				CurCount = input.ReadInt32();
				break;
			case 24u:
				MaxCount = input.ReadInt32();
				break;
			case 32u:
				ConfigId = input.ReadInt32();
				break;
			case 40u:
				GamePlayId = input.ReadInt32();
				break;
			}
		}
	}
}
