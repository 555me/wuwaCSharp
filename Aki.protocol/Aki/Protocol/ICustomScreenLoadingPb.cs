using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ICustomScreenLoadingPb : IMessage<ICustomScreenLoadingPb>, IMessage, IEquatable<ICustomScreenLoadingPb>, IDeepCloneable<ICustomScreenLoadingPb>, IBufferMessage
{
	public enum LoadingTypeOneofCase
	{
		None,
		ICustomScreenLoadingCyberpunkPb
	}

	private UnknownFieldSet _unknownFields;

	public const int ICustomScreenLoadingCyberpunkPbFieldNumber = 1;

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
	public ICustomScreenLoadingCyberpunkPb ICustomScreenLoadingCyberpunkPb
	{
		get
		{
			if (loadingTypeCase_ != LoadingTypeOneofCase.ICustomScreenLoadingCyberpunkPb)
			{
				return null;
			}
			return (ICustomScreenLoadingCyberpunkPb)loadingType_;
		}
		set
		{
			loadingType_ = value;
			loadingTypeCase_ = ((value != null) ? LoadingTypeOneofCase.ICustomScreenLoadingCyberpunkPb : LoadingTypeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadingTypeOneofCase LoadingTypeCase => loadingTypeCase_;

	public static ICustomScreenLoadingPb Create()
	{
		return new ICustomScreenLoadingPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenLoadingPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenLoadingPb(ICustomScreenLoadingPb other)
		: this()
	{
		if (other.LoadingTypeCase == LoadingTypeOneofCase.ICustomScreenLoadingCyberpunkPb)
		{
			ICustomScreenLoadingCyberpunkPb = other.ICustomScreenLoadingCyberpunkPb.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenLoadingPb Clone()
	{
		return new ICustomScreenLoadingPb(this);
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
		return Equals(other as ICustomScreenLoadingPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ICustomScreenLoadingPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ICustomScreenLoadingCyberpunkPb, other.ICustomScreenLoadingCyberpunkPb))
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
		if (loadingTypeCase_ == LoadingTypeOneofCase.ICustomScreenLoadingCyberpunkPb)
		{
			num ^= ICustomScreenLoadingCyberpunkPb.GetHashCode();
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
		if (loadingTypeCase_ == LoadingTypeOneofCase.ICustomScreenLoadingCyberpunkPb)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)ICustomScreenLoadingCyberpunkPb);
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
		if (loadingTypeCase_ == LoadingTypeOneofCase.ICustomScreenLoadingCyberpunkPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ICustomScreenLoadingCyberpunkPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ICustomScreenLoadingPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.LoadingTypeCase == LoadingTypeOneofCase.ICustomScreenLoadingCyberpunkPb)
		{
			if (ICustomScreenLoadingCyberpunkPb == null)
			{
				ICustomScreenLoadingCyberpunkPb = new ICustomScreenLoadingCyberpunkPb();
			}
			ICustomScreenLoadingCyberpunkPb.MergeFrom(other.ICustomScreenLoadingCyberpunkPb);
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
			ICustomScreenLoadingCyberpunkPb customScreenLoadingCyberpunkPb = new ICustomScreenLoadingCyberpunkPb();
			if (loadingTypeCase_ == LoadingTypeOneofCase.ICustomScreenLoadingCyberpunkPb)
			{
				customScreenLoadingCyberpunkPb.MergeFrom(ICustomScreenLoadingCyberpunkPb);
			}
			input.ReadMessage((IMessage)(object)customScreenLoadingCyberpunkPb);
			ICustomScreenLoadingCyberpunkPb = customScreenLoadingCyberpunkPb;
		}
	}
}
