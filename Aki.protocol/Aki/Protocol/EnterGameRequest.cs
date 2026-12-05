using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EnterGameRequest)]
public sealed class EnterGameRequest : IMessage<EnterGameRequest>, IMessage, IEquatable<EnterGameRequest>, IDeepCloneable<EnterGameRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SingleInstanceIdFieldNumber = 1;

	private int singleInstanceId_;

	public const int MultiInstanceIdFieldNumber = 2;

	private int multiInstanceId_;

	public const int ModeFieldNumber = 3;

	private int mode_;

	public const int PosFieldNumber = 4;

	private Vector pos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SingleInstanceId
	{
		get
		{
			return singleInstanceId_;
		}
		set
		{
			singleInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MultiInstanceId
	{
		get
		{
			return multiInstanceId_;
		}
		set
		{
			multiInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Mode
	{
		get
		{
			return mode_;
		}
		set
		{
			mode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Pos
	{
		get
		{
			return pos_;
		}
		set
		{
			pos_ = value;
		}
	}

	public static EnterGameRequest Create()
	{
		return new EnterGameRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterGameRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterGameRequest(EnterGameRequest other)
		: this()
	{
		singleInstanceId_ = other.singleInstanceId_;
		multiInstanceId_ = other.multiInstanceId_;
		mode_ = other.mode_;
		pos_ = ((other.pos_ != null) ? other.pos_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterGameRequest Clone()
	{
		return new EnterGameRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EnterGameRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnterGameRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SingleInstanceId != other.SingleInstanceId)
		{
			return false;
		}
		if (MultiInstanceId != other.MultiInstanceId)
		{
			return false;
		}
		if (Mode != other.Mode)
		{
			return false;
		}
		if (!object.Equals(Pos, other.Pos))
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
		if (SingleInstanceId != 0)
		{
			num ^= SingleInstanceId.GetHashCode();
		}
		if (MultiInstanceId != 0)
		{
			num ^= MultiInstanceId.GetHashCode();
		}
		if (Mode != 0)
		{
			num ^= Mode.GetHashCode();
		}
		if (pos_ != null)
		{
			num ^= Pos.GetHashCode();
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
		if (SingleInstanceId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SingleInstanceId);
		}
		if (MultiInstanceId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MultiInstanceId);
		}
		if (Mode != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Mode);
		}
		if (pos_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Pos);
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
		if (SingleInstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SingleInstanceId);
		}
		if (MultiInstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MultiInstanceId);
		}
		if (Mode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Mode);
		}
		if (pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Pos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EnterGameRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SingleInstanceId != 0)
		{
			SingleInstanceId = other.SingleInstanceId;
		}
		if (other.MultiInstanceId != 0)
		{
			MultiInstanceId = other.MultiInstanceId;
		}
		if (other.Mode != 0)
		{
			Mode = other.Mode;
		}
		if (other.pos_ != null)
		{
			if (pos_ == null)
			{
				Pos = new Vector();
			}
			Pos.MergeFrom(other.Pos);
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
			case 8u:
				SingleInstanceId = input.ReadInt32();
				break;
			case 16u:
				MultiInstanceId = input.ReadInt32();
				break;
			case 24u:
				Mode = input.ReadInt32();
				break;
			case 34u:
				if (pos_ == null)
				{
					Pos = new Vector();
				}
				input.ReadMessage((IMessage)(object)Pos);
				break;
			}
		}
	}
}
