using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GridEventData : IMessage<GridEventData>, IMessage, IEquatable<GridEventData>, IDeepCloneable<GridEventData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GridIndexFieldNumber = 1;

	private int gridIndex_;

	public const int EventIdFieldNumber = 2;

	private int eventId_;

	public const int StateFieldNumber = 3;

	private GridEventState state_;

	public const int IsInjuredFieldNumber = 4;

	private bool isInjured_;

	public const int StepsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_steps_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> steps_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GridIndex
	{
		get
		{
			return gridIndex_;
		}
		set
		{
			gridIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EventId
	{
		get
		{
			return eventId_;
		}
		set
		{
			eventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridEventState State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsInjured
	{
		get
		{
			return isInjured_;
		}
		set
		{
			isInjured_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Steps => steps_;

	public static GridEventData Create()
	{
		return new GridEventData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridEventData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridEventData(GridEventData other)
		: this()
	{
		gridIndex_ = other.gridIndex_;
		eventId_ = other.eventId_;
		state_ = other.state_;
		isInjured_ = other.isInjured_;
		steps_ = other.steps_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridEventData Clone()
	{
		return new GridEventData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GridEventData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GridEventData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GridIndex != other.GridIndex)
		{
			return false;
		}
		if (EventId != other.EventId)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (IsInjured != other.IsInjured)
		{
			return false;
		}
		if (!steps_.Equals(other.steps_))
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
		if (GridIndex != 0)
		{
			num ^= GridIndex.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (State != GridEventState.UnTrigger)
		{
			num ^= State.GetHashCode();
		}
		if (IsInjured)
		{
			num ^= IsInjured.GetHashCode();
		}
		num ^= ((object)steps_).GetHashCode();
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
		if (GridIndex != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(GridIndex);
		}
		if (EventId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(EventId);
		}
		if (State != GridEventState.UnTrigger)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)State);
		}
		if (IsInjured)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsInjured);
		}
		steps_.WriteTo(ref output, _repeated_steps_codec);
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
		if (GridIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridIndex);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (State != GridEventState.UnTrigger)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		if (IsInjured)
		{
			num += 2;
		}
		num += steps_.CalculateSize(_repeated_steps_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GridEventData other)
	{
		if (other != null)
		{
			if (other.GridIndex != 0)
			{
				GridIndex = other.GridIndex;
			}
			if (other.EventId != 0)
			{
				EventId = other.EventId;
			}
			if (other.State != GridEventState.UnTrigger)
			{
				State = other.State;
			}
			if (other.IsInjured)
			{
				IsInjured = other.IsInjured;
			}
			steps_.Add((IEnumerable<int>)other.steps_);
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
				GridIndex = input.ReadInt32();
				break;
			case 16u:
				EventId = input.ReadInt32();
				break;
			case 24u:
				State = (GridEventState)input.ReadEnum();
				break;
			case 32u:
				IsInjured = input.ReadBool();
				break;
			case 40u:
			case 42u:
				steps_.AddEntriesFrom(ref input, _repeated_steps_codec);
				break;
			}
		}
	}
}
