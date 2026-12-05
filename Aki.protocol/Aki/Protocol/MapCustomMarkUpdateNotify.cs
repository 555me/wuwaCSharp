using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MapCustomMarkUpdateNotify)]
public sealed class MapCustomMarkUpdateNotify : IMessage<MapCustomMarkUpdateNotify>, IMessage, IEquatable<MapCustomMarkUpdateNotify>, IDeepCloneable<MapCustomMarkUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MarkIdFieldNumber = 10;

	private int markId_;

	public const int IsDisableFieldNumber = 12;

	private bool isDisable_;

	public const int StateFieldNumber = 13;

	private MarkState state_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MarkId
	{
		get
		{
			return markId_;
		}
		set
		{
			markId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsDisable
	{
		get
		{
			return isDisable_;
		}
		set
		{
			isDisable_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MarkState State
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

	public static MapCustomMarkUpdateNotify Create()
	{
		return new MapCustomMarkUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapCustomMarkUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapCustomMarkUpdateNotify(MapCustomMarkUpdateNotify other)
		: this()
	{
		markId_ = other.markId_;
		isDisable_ = other.isDisable_;
		state_ = other.state_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapCustomMarkUpdateNotify Clone()
	{
		return new MapCustomMarkUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MapCustomMarkUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MapCustomMarkUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MarkId != other.MarkId)
		{
			return false;
		}
		if (IsDisable != other.IsDisable)
		{
			return false;
		}
		if (State != other.State)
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
		if (MarkId != 0)
		{
			num ^= MarkId.GetHashCode();
		}
		if (IsDisable)
		{
			num ^= IsDisable.GetHashCode();
		}
		if (State != MarkState.MarkNormal)
		{
			num ^= State.GetHashCode();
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
		if (MarkId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(MarkId);
		}
		if (IsDisable)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsDisable);
		}
		if (State != MarkState.MarkNormal)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)State);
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
		if (MarkId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MarkId);
		}
		if (IsDisable)
		{
			num += 2;
		}
		if (State != MarkState.MarkNormal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MapCustomMarkUpdateNotify other)
	{
		if (other != null)
		{
			if (other.MarkId != 0)
			{
				MarkId = other.MarkId;
			}
			if (other.IsDisable)
			{
				IsDisable = other.IsDisable;
			}
			if (other.State != MarkState.MarkNormal)
			{
				State = other.State;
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
			case 80u:
				MarkId = input.ReadInt32();
				break;
			case 96u:
				IsDisable = input.ReadBool();
				break;
			case 104u:
				State = (MarkState)input.ReadEnum();
				break;
			}
		}
	}
}
