using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UpdateInstanceTimerNotify)]
public sealed class UpdateInstanceTimerNotify : IMessage<UpdateInstanceTimerNotify>, IMessage, IEquatable<UpdateInstanceTimerNotify>, IDeepCloneable<UpdateInstanceTimerNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstanceTimersFieldNumber = 15;

	private static readonly Codec<int, InstanceTimer> _map_instanceTimers_codec = new Codec<int, InstanceTimer>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<InstanceTimer>(18u, InstanceTimer.Parser), 122u);

	private readonly MapField<int, InstanceTimer> instanceTimers_ = new MapField<int, InstanceTimer>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, InstanceTimer> InstanceTimers => instanceTimers_;

	public static UpdateInstanceTimerNotify Create()
	{
		return new UpdateInstanceTimerNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateInstanceTimerNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateInstanceTimerNotify(UpdateInstanceTimerNotify other)
		: this()
	{
		instanceTimers_ = other.instanceTimers_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateInstanceTimerNotify Clone()
	{
		return new UpdateInstanceTimerNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UpdateInstanceTimerNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UpdateInstanceTimerNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!InstanceTimers.Equals(other.InstanceTimers))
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
		num ^= ((object)InstanceTimers).GetHashCode();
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
		instanceTimers_.WriteTo(ref output, _map_instanceTimers_codec);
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
		num += instanceTimers_.CalculateSize(_map_instanceTimers_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UpdateInstanceTimerNotify other)
	{
		if (other != null)
		{
			instanceTimers_.MergeFrom((IDictionary<int, InstanceTimer>)other.instanceTimers_);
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
			if (num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				instanceTimers_.AddEntriesFrom(ref input, _map_instanceTimers_codec);
			}
		}
	}
}
