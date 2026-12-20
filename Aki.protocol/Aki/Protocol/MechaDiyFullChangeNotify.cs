using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaDiyFullChangeNotify)]
public sealed class MechaDiyFullChangeNotify : IMessage<MechaDiyFullChangeNotify>, IMessage, IEquatable<MechaDiyFullChangeNotify>, IDeepCloneable<MechaDiyFullChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MechaDiyFieldNumber = 4;

	private MechaDiyPb mechaDiy_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaDiyPb MechaDiy
	{
		get
		{
			return mechaDiy_;
		}
		set
		{
			mechaDiy_ = value;
		}
	}

	public static MechaDiyFullChangeNotify Create()
	{
		return new MechaDiyFullChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaDiyFullChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaDiyFullChangeNotify(MechaDiyFullChangeNotify other)
		: this()
	{
		mechaDiy_ = ((other.mechaDiy_ != null) ? other.mechaDiy_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaDiyFullChangeNotify Clone()
	{
		return new MechaDiyFullChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaDiyFullChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaDiyFullChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MechaDiy, other.MechaDiy))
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
		if (mechaDiy_ != null)
		{
			num ^= MechaDiy.GetHashCode();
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
		if (mechaDiy_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)MechaDiy);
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
		if (mechaDiy_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MechaDiy);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaDiyFullChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.mechaDiy_ != null)
		{
			if (mechaDiy_ == null)
			{
				MechaDiy = new MechaDiyPb();
			}
			MechaDiy.MergeFrom(other.MechaDiy);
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
			if (num != 34)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (mechaDiy_ == null)
			{
				MechaDiy = new MechaDiyPb();
			}
			input.ReadMessage((IMessage)(object)MechaDiy);
		}
	}
}
