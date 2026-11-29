using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class Mp4BackgroundColorPb : IMessage<Mp4BackgroundColorPb>, IMessage, IEquatable<Mp4BackgroundColorPb>, IDeepCloneable<Mp4BackgroundColorPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FadeInFieldNumber = 1;

	private Mp4BackgroundColor fadeIn_;

	public const int FadeOutFieldNumber = 2;

	private Mp4BackgroundColor fadeOut_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mp4BackgroundColor FadeIn
	{
		get
		{
			return fadeIn_;
		}
		set
		{
			fadeIn_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mp4BackgroundColor FadeOut
	{
		get
		{
			return fadeOut_;
		}
		set
		{
			fadeOut_ = value;
		}
	}

	public static Mp4BackgroundColorPb Create()
	{
		return new Mp4BackgroundColorPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mp4BackgroundColorPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mp4BackgroundColorPb(Mp4BackgroundColorPb other)
		: this()
	{
		fadeIn_ = other.fadeIn_;
		fadeOut_ = other.fadeOut_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mp4BackgroundColorPb Clone()
	{
		return new Mp4BackgroundColorPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Mp4BackgroundColorPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Mp4BackgroundColorPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FadeIn != other.FadeIn)
		{
			return false;
		}
		if (FadeOut != other.FadeOut)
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
		if (FadeIn != Mp4BackgroundColor.Black)
		{
			num ^= FadeIn.GetHashCode();
		}
		if (FadeOut != Mp4BackgroundColor.Black)
		{
			num ^= FadeOut.GetHashCode();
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
		if (FadeIn != Mp4BackgroundColor.Black)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)FadeIn);
		}
		if (FadeOut != Mp4BackgroundColor.Black)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)FadeOut);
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
		if (FadeIn != Mp4BackgroundColor.Black)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FadeIn);
		}
		if (FadeOut != Mp4BackgroundColor.Black)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FadeOut);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Mp4BackgroundColorPb other)
	{
		if (other != null)
		{
			if (other.FadeIn != Mp4BackgroundColor.Black)
			{
				FadeIn = other.FadeIn;
			}
			if (other.FadeOut != Mp4BackgroundColor.Black)
			{
				FadeOut = other.FadeOut;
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
			case 8u:
				FadeIn = (Mp4BackgroundColor)input.ReadEnum();
				break;
			case 16u:
				FadeOut = (Mp4BackgroundColor)input.ReadEnum();
				break;
			}
		}
	}
}
