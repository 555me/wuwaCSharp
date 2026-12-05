using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SunSpiritCollectNotify)]
public sealed class SunSpiritCollectNotify : IMessage<SunSpiritCollectNotify>, IMessage, IEquatable<SunSpiritCollectNotify>, IDeepCloneable<SunSpiritCollectNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SpiritInfoFieldNumber = 11;

	private SunSpiritPb spiritInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SunSpiritPb SpiritInfo
	{
		get
		{
			return spiritInfo_;
		}
		set
		{
			spiritInfo_ = value;
		}
	}

	public static SunSpiritCollectNotify Create()
	{
		return new SunSpiritCollectNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SunSpiritCollectNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SunSpiritCollectNotify(SunSpiritCollectNotify other)
		: this()
	{
		spiritInfo_ = ((other.spiritInfo_ != null) ? other.spiritInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SunSpiritCollectNotify Clone()
	{
		return new SunSpiritCollectNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SunSpiritCollectNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SunSpiritCollectNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(SpiritInfo, other.SpiritInfo))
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
		if (spiritInfo_ != null)
		{
			num ^= SpiritInfo.GetHashCode();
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
		if (spiritInfo_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)SpiritInfo);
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
		if (spiritInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SpiritInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SunSpiritCollectNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.spiritInfo_ != null)
		{
			if (spiritInfo_ == null)
			{
				SpiritInfo = new SunSpiritPb();
			}
			SpiritInfo.MergeFrom(other.SpiritInfo);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (spiritInfo_ == null)
			{
				SpiritInfo = new SunSpiritPb();
			}
			input.ReadMessage((IMessage)(object)SpiritInfo);
		}
	}
}
