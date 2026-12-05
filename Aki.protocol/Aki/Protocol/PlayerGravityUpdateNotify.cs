using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerGravityUpdateNotify)]
public sealed class PlayerGravityUpdateNotify : IMessage<PlayerGravityUpdateNotify>, IMessage, IEquatable<PlayerGravityUpdateNotify>, IDeepCloneable<PlayerGravityUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PreGravityDirectionFieldNumber = 14;

	private Vector preGravityDirection_;

	public const int CurGravityDirectionFieldNumber = 15;

	private Vector curGravityDirection_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector PreGravityDirection
	{
		get
		{
			return preGravityDirection_;
		}
		set
		{
			preGravityDirection_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector CurGravityDirection
	{
		get
		{
			return curGravityDirection_;
		}
		set
		{
			curGravityDirection_ = value;
		}
	}

	public static PlayerGravityUpdateNotify Create()
	{
		return new PlayerGravityUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerGravityUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerGravityUpdateNotify(PlayerGravityUpdateNotify other)
		: this()
	{
		preGravityDirection_ = ((other.preGravityDirection_ != null) ? other.preGravityDirection_.Clone() : null);
		curGravityDirection_ = ((other.curGravityDirection_ != null) ? other.curGravityDirection_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerGravityUpdateNotify Clone()
	{
		return new PlayerGravityUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerGravityUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerGravityUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PreGravityDirection, other.PreGravityDirection))
		{
			return false;
		}
		if (!object.Equals(CurGravityDirection, other.CurGravityDirection))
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
		if (preGravityDirection_ != null)
		{
			num ^= PreGravityDirection.GetHashCode();
		}
		if (curGravityDirection_ != null)
		{
			num ^= CurGravityDirection.GetHashCode();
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
		if (preGravityDirection_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)PreGravityDirection);
		}
		if (curGravityDirection_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)CurGravityDirection);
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
		if (preGravityDirection_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PreGravityDirection);
		}
		if (curGravityDirection_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CurGravityDirection);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerGravityUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.preGravityDirection_ != null)
		{
			if (preGravityDirection_ == null)
			{
				PreGravityDirection = new Vector();
			}
			PreGravityDirection.MergeFrom(other.PreGravityDirection);
		}
		if (other.curGravityDirection_ != null)
		{
			if (curGravityDirection_ == null)
			{
				CurGravityDirection = new Vector();
			}
			CurGravityDirection.MergeFrom(other.CurGravityDirection);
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
			case 114u:
				if (preGravityDirection_ == null)
				{
					PreGravityDirection = new Vector();
				}
				input.ReadMessage((IMessage)(object)PreGravityDirection);
				break;
			case 122u:
				if (curGravityDirection_ == null)
				{
					CurGravityDirection = new Vector();
				}
				input.ReadMessage((IMessage)(object)CurGravityDirection);
				break;
			}
		}
	}
}
