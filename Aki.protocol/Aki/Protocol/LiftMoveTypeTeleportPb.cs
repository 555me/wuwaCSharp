using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LiftMoveTypeTeleportPb : IMessage<LiftMoveTypeTeleportPb>, IMessage, IEquatable<LiftMoveTypeTeleportPb>, IDeepCloneable<LiftMoveTypeTeleportPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StartTeleportOffsetDistanceFieldNumber = 1;

	private float startTeleportOffsetDistance_;

	public const int EndTeleportOffsetDistanceFieldNumber = 2;

	private float endTeleportOffsetDistance_;

	public const int SendTeleportEventFieldNumber = 3;

	private bool sendTeleportEvent_;

	public const int TeleportStartEventOffsetDistanceFieldNumber = 4;

	private float teleportStartEventOffsetDistance_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float StartTeleportOffsetDistance
	{
		get
		{
			return startTeleportOffsetDistance_;
		}
		set
		{
			startTeleportOffsetDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float EndTeleportOffsetDistance
	{
		get
		{
			return endTeleportOffsetDistance_;
		}
		set
		{
			endTeleportOffsetDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SendTeleportEvent
	{
		get
		{
			return sendTeleportEvent_;
		}
		set
		{
			sendTeleportEvent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float TeleportStartEventOffsetDistance
	{
		get
		{
			return teleportStartEventOffsetDistance_;
		}
		set
		{
			teleportStartEventOffsetDistance_ = value;
		}
	}

	public static LiftMoveTypeTeleportPb Create()
	{
		return new LiftMoveTypeTeleportPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveTypeTeleportPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveTypeTeleportPb(LiftMoveTypeTeleportPb other)
		: this()
	{
		startTeleportOffsetDistance_ = other.startTeleportOffsetDistance_;
		endTeleportOffsetDistance_ = other.endTeleportOffsetDistance_;
		sendTeleportEvent_ = other.sendTeleportEvent_;
		teleportStartEventOffsetDistance_ = other.teleportStartEventOffsetDistance_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveTypeTeleportPb Clone()
	{
		return new LiftMoveTypeTeleportPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LiftMoveTypeTeleportPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LiftMoveTypeTeleportPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StartTeleportOffsetDistance, other.StartTeleportOffsetDistance))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(EndTeleportOffsetDistance, other.EndTeleportOffsetDistance))
		{
			return false;
		}
		if (SendTeleportEvent != other.SendTeleportEvent)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TeleportStartEventOffsetDistance, other.TeleportStartEventOffsetDistance))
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
		if (StartTeleportOffsetDistance != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StartTeleportOffsetDistance);
		}
		if (EndTeleportOffsetDistance != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(EndTeleportOffsetDistance);
		}
		if (SendTeleportEvent)
		{
			num ^= SendTeleportEvent.GetHashCode();
		}
		if (TeleportStartEventOffsetDistance != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TeleportStartEventOffsetDistance);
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
		if (StartTeleportOffsetDistance != 0f)
		{
			output.WriteRawTag((byte)13);
			output.WriteFloat(StartTeleportOffsetDistance);
		}
		if (EndTeleportOffsetDistance != 0f)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(EndTeleportOffsetDistance);
		}
		if (SendTeleportEvent)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(SendTeleportEvent);
		}
		if (TeleportStartEventOffsetDistance != 0f)
		{
			output.WriteRawTag((byte)37);
			output.WriteFloat(TeleportStartEventOffsetDistance);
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
		if (StartTeleportOffsetDistance != 0f)
		{
			num += 5;
		}
		if (EndTeleportOffsetDistance != 0f)
		{
			num += 5;
		}
		if (SendTeleportEvent)
		{
			num += 2;
		}
		if (TeleportStartEventOffsetDistance != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LiftMoveTypeTeleportPb other)
	{
		if (other != null)
		{
			if (other.StartTeleportOffsetDistance != 0f)
			{
				StartTeleportOffsetDistance = other.StartTeleportOffsetDistance;
			}
			if (other.EndTeleportOffsetDistance != 0f)
			{
				EndTeleportOffsetDistance = other.EndTeleportOffsetDistance;
			}
			if (other.SendTeleportEvent)
			{
				SendTeleportEvent = other.SendTeleportEvent;
			}
			if (other.TeleportStartEventOffsetDistance != 0f)
			{
				TeleportStartEventOffsetDistance = other.TeleportStartEventOffsetDistance;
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
			case 13u:
				StartTeleportOffsetDistance = input.ReadFloat();
				break;
			case 21u:
				EndTeleportOffsetDistance = input.ReadFloat();
				break;
			case 24u:
				SendTeleportEvent = input.ReadBool();
				break;
			case 37u:
				TeleportStartEventOffsetDistance = input.ReadFloat();
				break;
			}
		}
	}
}
