using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BattleNetEventPush)]
public sealed class BattleNetEventPush : IMessage<BattleNetEventPush>, IMessage, IEquatable<BattleNetEventPush>, IDeepCloneable<BattleNetEventPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EventFieldNumber = 8;

	private BattleNetEventData event_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleNetEventData Event
	{
		get
		{
			return event_;
		}
		set
		{
			event_ = value;
		}
	}

	public static BattleNetEventPush Create()
	{
		return new BattleNetEventPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleNetEventPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleNetEventPush(BattleNetEventPush other)
		: this()
	{
		event_ = ((other.event_ != null) ? other.event_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleNetEventPush Clone()
	{
		return new BattleNetEventPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BattleNetEventPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattleNetEventPush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Event, other.Event))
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
		if (event_ != null)
		{
			num ^= Event.GetHashCode();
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
		if (event_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)Event);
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
		if (event_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Event);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattleNetEventPush other)
	{
		if (other == null)
		{
			return;
		}
		if (other.event_ != null)
		{
			if (event_ == null)
			{
				Event = new BattleNetEventData();
			}
			Event.MergeFrom(other.Event);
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
			if (num != 66)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (event_ == null)
			{
				Event = new BattleNetEventData();
			}
			input.ReadMessage((IMessage)(object)Event);
		}
	}
}
