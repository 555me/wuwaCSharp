using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LongPressInteractTeleportPb : IMessage<LongPressInteractTeleportPb>, IMessage, IEquatable<LongPressInteractTeleportPb>, IDeepCloneable<LongPressInteractTeleportPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActionCtxFieldNumber = 1;

	private GameCtxPb actionCtx_;

	public const int IndexFieldNumber = 2;

	private int index_;

	public const int StreamingSourceConditionIndexFieldNumber = 3;

	private int streamingSourceConditionIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameCtxPb ActionCtx
	{
		get
		{
			return actionCtx_;
		}
		set
		{
			actionCtx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StreamingSourceConditionIndex
	{
		get
		{
			return streamingSourceConditionIndex_;
		}
		set
		{
			streamingSourceConditionIndex_ = value;
		}
	}

	public static LongPressInteractTeleportPb Create()
	{
		return new LongPressInteractTeleportPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongPressInteractTeleportPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongPressInteractTeleportPb(LongPressInteractTeleportPb other)
		: this()
	{
		actionCtx_ = ((other.actionCtx_ != null) ? other.actionCtx_.Clone() : null);
		index_ = other.index_;
		streamingSourceConditionIndex_ = other.streamingSourceConditionIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongPressInteractTeleportPb Clone()
	{
		return new LongPressInteractTeleportPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LongPressInteractTeleportPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LongPressInteractTeleportPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ActionCtx, other.ActionCtx))
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (StreamingSourceConditionIndex != other.StreamingSourceConditionIndex)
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
		if (actionCtx_ != null)
		{
			num ^= ActionCtx.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (StreamingSourceConditionIndex != 0)
		{
			num ^= StreamingSourceConditionIndex.GetHashCode();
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
		if (actionCtx_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)ActionCtx);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Index);
		}
		if (StreamingSourceConditionIndex != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(StreamingSourceConditionIndex);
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
		if (actionCtx_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActionCtx);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (StreamingSourceConditionIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StreamingSourceConditionIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LongPressInteractTeleportPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.actionCtx_ != null)
		{
			if (actionCtx_ == null)
			{
				ActionCtx = new GameCtxPb();
			}
			ActionCtx.MergeFrom(other.ActionCtx);
		}
		if (other.Index != 0)
		{
			Index = other.Index;
		}
		if (other.StreamingSourceConditionIndex != 0)
		{
			StreamingSourceConditionIndex = other.StreamingSourceConditionIndex;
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
				if (actionCtx_ == null)
				{
					ActionCtx = new GameCtxPb();
				}
				input.ReadMessage((IMessage)(object)ActionCtx);
				break;
			case 16u:
				Index = input.ReadInt32();
				break;
			case 24u:
				StreamingSourceConditionIndex = input.ReadInt32();
				break;
			}
		}
	}
}
