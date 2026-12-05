using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GiantItemAccessProgressChangeNotify)]
public sealed class GiantItemAccessProgressChangeNotify : IMessage<GiantItemAccessProgressChangeNotify>, IMessage, IEquatable<GiantItemAccessProgressChangeNotify>, IDeepCloneable<GiantItemAccessProgressChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GiantItemAccessPbFieldNumber = 10;

	private GiantItemAccessPb giantItemAccessPb_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantItemAccessPb GiantItemAccessPb
	{
		get
		{
			return giantItemAccessPb_;
		}
		set
		{
			giantItemAccessPb_ = value;
		}
	}

	public static GiantItemAccessProgressChangeNotify Create()
	{
		return new GiantItemAccessProgressChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantItemAccessProgressChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantItemAccessProgressChangeNotify(GiantItemAccessProgressChangeNotify other)
		: this()
	{
		giantItemAccessPb_ = ((other.giantItemAccessPb_ != null) ? other.giantItemAccessPb_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantItemAccessProgressChangeNotify Clone()
	{
		return new GiantItemAccessProgressChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GiantItemAccessProgressChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GiantItemAccessProgressChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(GiantItemAccessPb, other.GiantItemAccessPb))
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
		if (giantItemAccessPb_ != null)
		{
			num ^= GiantItemAccessPb.GetHashCode();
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
		if (giantItemAccessPb_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)GiantItemAccessPb);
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
		if (giantItemAccessPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GiantItemAccessPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GiantItemAccessProgressChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.giantItemAccessPb_ != null)
		{
			if (giantItemAccessPb_ == null)
			{
				GiantItemAccessPb = new GiantItemAccessPb();
			}
			GiantItemAccessPb.MergeFrom(other.GiantItemAccessPb);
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
			if (num != 82)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (giantItemAccessPb_ == null)
			{
				GiantItemAccessPb = new GiantItemAccessPb();
			}
			input.ReadMessage((IMessage)(object)GiantItemAccessPb);
		}
	}
}
