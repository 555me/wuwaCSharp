using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BulletContext : IMessage<BulletContext>, IMessage, IEquatable<BulletContext>, IDeepCloneable<BulletContext>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HandleFieldNumber = 1;

	private ActiveBulletHandle handle_;

	public const int ContextIdFieldNumber = 2;

	private long contextId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActiveBulletHandle Handle
	{
		get
		{
			return handle_;
		}
		set
		{
			handle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ContextId
	{
		get
		{
			return contextId_;
		}
		set
		{
			contextId_ = value;
		}
	}

	public static BulletContext Create()
	{
		return new BulletContext();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BulletContext()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BulletContext(BulletContext other)
		: this()
	{
		handle_ = ((other.handle_ != null) ? other.handle_.Clone() : null);
		contextId_ = other.contextId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BulletContext Clone()
	{
		return new BulletContext(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BulletContext);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BulletContext other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Handle, other.Handle))
		{
			return false;
		}
		if (ContextId != other.ContextId)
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
		if (handle_ != null)
		{
			num ^= Handle.GetHashCode();
		}
		if (ContextId != 0L)
		{
			num ^= ContextId.GetHashCode();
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
		if (handle_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Handle);
		}
		if (ContextId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(ContextId);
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
		if (handle_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Handle);
		}
		if (ContextId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ContextId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BulletContext other)
	{
		if (other == null)
		{
			return;
		}
		if (other.handle_ != null)
		{
			if (handle_ == null)
			{
				Handle = new ActiveBulletHandle();
			}
			Handle.MergeFrom(other.Handle);
		}
		if (other.ContextId != 0L)
		{
			ContextId = other.ContextId;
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
				if (handle_ == null)
				{
					Handle = new ActiveBulletHandle();
				}
				input.ReadMessage((IMessage)(object)Handle);
				break;
			case 16u:
				ContextId = input.ReadInt64();
				break;
			}
		}
	}
}
