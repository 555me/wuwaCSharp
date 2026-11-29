using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DetectionTarget : IMessage<DetectionTarget>, IMessage, IEquatable<DetectionTarget>, IDeepCloneable<DetectionTarget>, IBufferMessage
{
	private static readonly MessageParser<DetectionTarget> _parser = new MessageParser<DetectionTarget>((Func<DetectionTarget>)(() => new DetectionTarget()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int TypeFieldNumber = 2;

	private DetectionType type_;

	public const int UnlockStateFieldNumber = 3;

	private bool unlockState_;

	public const int RefresherTimeFieldNumber = 4;

	private long refresherTime_;

	public const int DetectionIdFieldNumber = 5;

	private int detectionId_;

	public const int MapIdFieldNumber = 6;

	private int mapId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DetectionTarget> Parser => _parser;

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
	public DetectionType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UnlockState
	{
		get
		{
			return unlockState_;
		}
		set
		{
			unlockState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RefresherTime
	{
		get
		{
			return refresherTime_;
		}
		set
		{
			refresherTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DetectionId
	{
		get
		{
			return detectionId_;
		}
		set
		{
			detectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MapId
	{
		get
		{
			return mapId_;
		}
		set
		{
			mapId_ = value;
		}
	}

	public static DetectionTarget Create()
	{
		return new DetectionTarget();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionTarget()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionTarget(DetectionTarget other)
		: this()
	{
		id_ = other.id_;
		type_ = other.type_;
		unlockState_ = other.unlockState_;
		refresherTime_ = other.refresherTime_;
		detectionId_ = other.detectionId_;
		mapId_ = other.mapId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionTarget Clone()
	{
		return new DetectionTarget(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DetectionTarget);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DetectionTarget other)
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
		if (Type != other.Type)
		{
			return false;
		}
		if (UnlockState != other.UnlockState)
		{
			return false;
		}
		if (RefresherTime != other.RefresherTime)
		{
			return false;
		}
		if (DetectionId != other.DetectionId)
		{
			return false;
		}
		if (MapId != other.MapId)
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
		if (Type != DetectionType.NormalMonster)
		{
			num ^= Type.GetHashCode();
		}
		if (UnlockState)
		{
			num ^= UnlockState.GetHashCode();
		}
		if (RefresherTime != 0L)
		{
			num ^= RefresherTime.GetHashCode();
		}
		if (DetectionId != 0)
		{
			num ^= DetectionId.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (Type != DetectionType.NormalMonster)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (UnlockState)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(UnlockState);
		}
		if (RefresherTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(RefresherTime);
		}
		if (DetectionId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(DetectionId);
		}
		if (MapId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(MapId);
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
		if (Type != DetectionType.NormalMonster)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (UnlockState)
		{
			num += 2;
		}
		if (RefresherTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RefresherTime);
		}
		if (DetectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DetectionId);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DetectionTarget other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.Type != DetectionType.NormalMonster)
			{
				Type = other.Type;
			}
			if (other.UnlockState)
			{
				UnlockState = other.UnlockState;
			}
			if (other.RefresherTime != 0L)
			{
				RefresherTime = other.RefresherTime;
			}
			if (other.DetectionId != 0)
			{
				DetectionId = other.DetectionId;
			}
			if (other.MapId != 0)
			{
				MapId = other.MapId;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				Type = (DetectionType)input.ReadEnum();
				break;
			case 24u:
				UnlockState = input.ReadBool();
				break;
			case 32u:
				RefresherTime = input.ReadInt64();
				break;
			case 40u:
				DetectionId = input.ReadInt32();
				break;
			case 48u:
				MapId = input.ReadInt32();
				break;
			}
		}
	}
}
