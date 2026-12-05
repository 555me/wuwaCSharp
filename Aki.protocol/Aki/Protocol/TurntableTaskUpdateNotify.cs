using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TurntableTaskUpdateNotify)]
public sealed class TurntableTaskUpdateNotify : IMessage<TurntableTaskUpdateNotify>, IMessage, IEquatable<TurntableTaskUpdateNotify>, IDeepCloneable<TurntableTaskUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TurntableTaskFieldNumber = 13;

	private ActivityTask turntableTask_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityTask TurntableTask
	{
		get
		{
			return turntableTask_;
		}
		set
		{
			turntableTask_ = value;
		}
	}

	public static TurntableTaskUpdateNotify Create()
	{
		return new TurntableTaskUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TurntableTaskUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TurntableTaskUpdateNotify(TurntableTaskUpdateNotify other)
		: this()
	{
		turntableTask_ = ((other.turntableTask_ != null) ? other.turntableTask_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TurntableTaskUpdateNotify Clone()
	{
		return new TurntableTaskUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TurntableTaskUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TurntableTaskUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TurntableTask, other.TurntableTask))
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
		if (turntableTask_ != null)
		{
			num ^= TurntableTask.GetHashCode();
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
		if (turntableTask_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)TurntableTask);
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
		if (turntableTask_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TurntableTask);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TurntableTaskUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.turntableTask_ != null)
		{
			if (turntableTask_ == null)
			{
				TurntableTask = new ActivityTask();
			}
			TurntableTask.MergeFrom(other.TurntableTask);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (turntableTask_ == null)
			{
				TurntableTask = new ActivityTask();
			}
			input.ReadMessage((IMessage)(object)TurntableTask);
		}
	}
}
