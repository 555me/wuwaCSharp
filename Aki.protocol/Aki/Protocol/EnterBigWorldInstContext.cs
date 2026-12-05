using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EnterBigWorldInstContext : IMessage<EnterBigWorldInstContext>, IMessage, IEquatable<EnterBigWorldInstContext>, IDeepCloneable<EnterBigWorldInstContext>, IBufferMessage
{
	public enum EnterCtxOneofCase
	{
		None,
		SpringFestivalCtx
	}

	private UnknownFieldSet _unknownFields;

	public const int SpringFestivalCtxFieldNumber = 1;

	private object enterCtx_;

	private EnterCtxOneofCase enterCtxCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalCtx SpringFestivalCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.SpringFestivalCtx)
			{
				return null;
			}
			return (SpringFestivalCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.SpringFestivalCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterCtxOneofCase EnterCtxCase => enterCtxCase_;

	public static EnterBigWorldInstContext Create()
	{
		return new EnterBigWorldInstContext();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterBigWorldInstContext()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterBigWorldInstContext(EnterBigWorldInstContext other)
		: this()
	{
		if (other.EnterCtxCase == EnterCtxOneofCase.SpringFestivalCtx)
		{
			SpringFestivalCtx = other.SpringFestivalCtx.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterBigWorldInstContext Clone()
	{
		return new EnterBigWorldInstContext(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEnterCtx()
	{
		enterCtxCase_ = EnterCtxOneofCase.None;
		enterCtx_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EnterBigWorldInstContext);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnterBigWorldInstContext other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(SpringFestivalCtx, other.SpringFestivalCtx))
		{
			return false;
		}
		if (EnterCtxCase != other.EnterCtxCase)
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
		if (enterCtxCase_ == EnterCtxOneofCase.SpringFestivalCtx)
		{
			num ^= SpringFestivalCtx.GetHashCode();
		}
		num ^= (int)enterCtxCase_;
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
		if (enterCtxCase_ == EnterCtxOneofCase.SpringFestivalCtx)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)SpringFestivalCtx);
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
		if (enterCtxCase_ == EnterCtxOneofCase.SpringFestivalCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SpringFestivalCtx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EnterBigWorldInstContext other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EnterCtxCase == EnterCtxOneofCase.SpringFestivalCtx)
		{
			if (SpringFestivalCtx == null)
			{
				SpringFestivalCtx = new SpringFestivalCtx();
			}
			SpringFestivalCtx.MergeFrom(other.SpringFestivalCtx);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			SpringFestivalCtx springFestivalCtx = new SpringFestivalCtx();
			if (enterCtxCase_ == EnterCtxOneofCase.SpringFestivalCtx)
			{
				springFestivalCtx.MergeFrom(SpringFestivalCtx);
			}
			input.ReadMessage((IMessage)(object)springFestivalCtx);
			SpringFestivalCtx = springFestivalCtx;
		}
	}
}
