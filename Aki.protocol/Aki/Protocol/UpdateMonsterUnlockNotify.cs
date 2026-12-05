using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UpdateMonsterUnlockNotify)]
public sealed class UpdateMonsterUnlockNotify : IMessage<UpdateMonsterUnlockNotify>, IMessage, IEquatable<UpdateMonsterUnlockNotify>, IDeepCloneable<UpdateMonsterUnlockNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DetectionUnlocksFieldNumber = 12;

	private DetectionUnlock detectionUnlocks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionUnlock DetectionUnlocks
	{
		get
		{
			return detectionUnlocks_;
		}
		set
		{
			detectionUnlocks_ = value;
		}
	}

	public static UpdateMonsterUnlockNotify Create()
	{
		return new UpdateMonsterUnlockNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateMonsterUnlockNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateMonsterUnlockNotify(UpdateMonsterUnlockNotify other)
		: this()
	{
		detectionUnlocks_ = ((other.detectionUnlocks_ != null) ? other.detectionUnlocks_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateMonsterUnlockNotify Clone()
	{
		return new UpdateMonsterUnlockNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UpdateMonsterUnlockNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UpdateMonsterUnlockNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(DetectionUnlocks, other.DetectionUnlocks))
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
		if (detectionUnlocks_ != null)
		{
			num ^= DetectionUnlocks.GetHashCode();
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
		if (detectionUnlocks_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)DetectionUnlocks);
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
		if (detectionUnlocks_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DetectionUnlocks);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UpdateMonsterUnlockNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.detectionUnlocks_ != null)
		{
			if (detectionUnlocks_ == null)
			{
				DetectionUnlocks = new DetectionUnlock();
			}
			DetectionUnlocks.MergeFrom(other.DetectionUnlocks);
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (detectionUnlocks_ == null)
			{
				DetectionUnlocks = new DetectionUnlock();
			}
			input.ReadMessage((IMessage)(object)DetectionUnlocks);
		}
	}
}
