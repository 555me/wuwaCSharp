using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TransitionWithSpecialCustomLoadingPb : IMessage<TransitionWithSpecialCustomLoadingPb>, IMessage, IEquatable<TransitionWithSpecialCustomLoadingPb>, IDeepCloneable<TransitionWithSpecialCustomLoadingPb>, IBufferMessage
{
	public enum LoadingTypeOneofCase
	{
		None,
		HonamiStoryCustomLoadingPb
	}

	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryCustomLoadingPbFieldNumber = 1;

	private object loadingType_;

	private LoadingTypeOneofCase loadingTypeCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryCustomLoadingPb HonamiStoryCustomLoadingPb
	{
		get
		{
			if (loadingTypeCase_ != LoadingTypeOneofCase.HonamiStoryCustomLoadingPb)
			{
				return null;
			}
			return (HonamiStoryCustomLoadingPb)loadingType_;
		}
		set
		{
			loadingType_ = value;
			loadingTypeCase_ = ((value != null) ? LoadingTypeOneofCase.HonamiStoryCustomLoadingPb : LoadingTypeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadingTypeOneofCase LoadingTypeCase => loadingTypeCase_;

	public static TransitionWithSpecialCustomLoadingPb Create()
	{
		return new TransitionWithSpecialCustomLoadingPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionWithSpecialCustomLoadingPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionWithSpecialCustomLoadingPb(TransitionWithSpecialCustomLoadingPb other)
		: this()
	{
		if (other.LoadingTypeCase == LoadingTypeOneofCase.HonamiStoryCustomLoadingPb)
		{
			HonamiStoryCustomLoadingPb = other.HonamiStoryCustomLoadingPb.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionWithSpecialCustomLoadingPb Clone()
	{
		return new TransitionWithSpecialCustomLoadingPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLoadingType()
	{
		loadingTypeCase_ = LoadingTypeOneofCase.None;
		loadingType_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TransitionWithSpecialCustomLoadingPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TransitionWithSpecialCustomLoadingPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(HonamiStoryCustomLoadingPb, other.HonamiStoryCustomLoadingPb))
		{
			return false;
		}
		if (LoadingTypeCase != other.LoadingTypeCase)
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
		if (loadingTypeCase_ == LoadingTypeOneofCase.HonamiStoryCustomLoadingPb)
		{
			num ^= HonamiStoryCustomLoadingPb.GetHashCode();
		}
		num ^= (int)loadingTypeCase_;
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
		if (loadingTypeCase_ == LoadingTypeOneofCase.HonamiStoryCustomLoadingPb)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)HonamiStoryCustomLoadingPb);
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
		if (loadingTypeCase_ == LoadingTypeOneofCase.HonamiStoryCustomLoadingPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryCustomLoadingPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TransitionWithSpecialCustomLoadingPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.LoadingTypeCase == LoadingTypeOneofCase.HonamiStoryCustomLoadingPb)
		{
			if (HonamiStoryCustomLoadingPb == null)
			{
				HonamiStoryCustomLoadingPb = new HonamiStoryCustomLoadingPb();
			}
			HonamiStoryCustomLoadingPb.MergeFrom(other.HonamiStoryCustomLoadingPb);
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
			HonamiStoryCustomLoadingPb honamiStoryCustomLoadingPb = new HonamiStoryCustomLoadingPb();
			if (loadingTypeCase_ == LoadingTypeOneofCase.HonamiStoryCustomLoadingPb)
			{
				honamiStoryCustomLoadingPb.MergeFrom(HonamiStoryCustomLoadingPb);
			}
			input.ReadMessage((IMessage)(object)honamiStoryCustomLoadingPb);
			HonamiStoryCustomLoadingPb = honamiStoryCustomLoadingPb;
		}
	}
}
