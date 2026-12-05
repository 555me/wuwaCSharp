using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InfrFireAddNotify)]
public sealed class InfrFireAddNotify : IMessage<InfrFireAddNotify>, IMessage, IEquatable<InfrFireAddNotify>, IDeepCloneable<InfrFireAddNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FireInfoFieldNumber = 14;

	private InfrFirePb fireInfo_;

	public const int AddFieldNumber = 12;

	private int add_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrFirePb FireInfo
	{
		get
		{
			return fireInfo_;
		}
		set
		{
			fireInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Add
	{
		get
		{
			return add_;
		}
		set
		{
			add_ = value;
		}
	}

	public static InfrFireAddNotify Create()
	{
		return new InfrFireAddNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrFireAddNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrFireAddNotify(InfrFireAddNotify other)
		: this()
	{
		fireInfo_ = ((other.fireInfo_ != null) ? other.fireInfo_.Clone() : null);
		add_ = other.add_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrFireAddNotify Clone()
	{
		return new InfrFireAddNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfrFireAddNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfrFireAddNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(FireInfo, other.FireInfo))
		{
			return false;
		}
		if (Add != other.Add)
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
		if (fireInfo_ != null)
		{
			num ^= FireInfo.GetHashCode();
		}
		if (Add != 0)
		{
			num ^= Add.GetHashCode();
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
		if (Add != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Add);
		}
		if (fireInfo_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)FireInfo);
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
		if (fireInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FireInfo);
		}
		if (Add != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Add);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfrFireAddNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.fireInfo_ != null)
		{
			if (fireInfo_ == null)
			{
				FireInfo = new InfrFirePb();
			}
			FireInfo.MergeFrom(other.FireInfo);
		}
		if (other.Add != 0)
		{
			Add = other.Add;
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
			case 96u:
				Add = input.ReadInt32();
				break;
			case 114u:
				if (fireInfo_ == null)
				{
					FireInfo = new InfrFirePb();
				}
				input.ReadMessage((IMessage)(object)FireInfo);
				break;
			}
		}
	}
}
