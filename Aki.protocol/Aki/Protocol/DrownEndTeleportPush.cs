using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DrownEndTeleportPush)]
public sealed class DrownEndTeleportPush : IMessage<DrownEndTeleportPush>, IMessage, IEquatable<DrownEndTeleportPush>, IDeepCloneable<DrownEndTeleportPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TeleportPosFieldNumber = 7;

	private Vector teleportPos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector TeleportPos
	{
		get
		{
			return teleportPos_;
		}
		set
		{
			teleportPos_ = value;
		}
	}

	public static DrownEndTeleportPush Create()
	{
		return new DrownEndTeleportPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrownEndTeleportPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrownEndTeleportPush(DrownEndTeleportPush other)
		: this()
	{
		teleportPos_ = ((other.teleportPos_ != null) ? other.teleportPos_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrownEndTeleportPush Clone()
	{
		return new DrownEndTeleportPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DrownEndTeleportPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DrownEndTeleportPush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TeleportPos, other.TeleportPos))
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
		if (teleportPos_ != null)
		{
			num ^= TeleportPos.GetHashCode();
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
		if (teleportPos_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)TeleportPos);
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
		if (teleportPos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TeleportPos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DrownEndTeleportPush other)
	{
		if (other == null)
		{
			return;
		}
		if (other.teleportPos_ != null)
		{
			if (teleportPos_ == null)
			{
				TeleportPos = new Vector();
			}
			TeleportPos.MergeFrom(other.TeleportPos);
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
			if (num != 58)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (teleportPos_ == null)
			{
				TeleportPos = new Vector();
			}
			input.ReadMessage((IMessage)(object)TeleportPos);
		}
	}
}
