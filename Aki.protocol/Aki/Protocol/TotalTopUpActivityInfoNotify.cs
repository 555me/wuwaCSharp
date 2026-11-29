using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TotalTopUpActivityInfoNotify)]
public sealed class TotalTopUpActivityInfoNotify : IMessage<TotalTopUpActivityInfoNotify>, IMessage, IEquatable<TotalTopUpActivityInfoNotify>, IDeepCloneable<TotalTopUpActivityInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TotalTopUpActivityInfoFieldNumber = 5;

	private TotalTopUpActivityInfo totalTopUpActivityInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpActivityInfo TotalTopUpActivityInfo
	{
		get
		{
			return totalTopUpActivityInfo_;
		}
		set
		{
			totalTopUpActivityInfo_ = value;
		}
	}

	public static TotalTopUpActivityInfoNotify Create()
	{
		return new TotalTopUpActivityInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpActivityInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpActivityInfoNotify(TotalTopUpActivityInfoNotify other)
		: this()
	{
		totalTopUpActivityInfo_ = ((other.totalTopUpActivityInfo_ != null) ? other.totalTopUpActivityInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpActivityInfoNotify Clone()
	{
		return new TotalTopUpActivityInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TotalTopUpActivityInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TotalTopUpActivityInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TotalTopUpActivityInfo, other.TotalTopUpActivityInfo))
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
		if (totalTopUpActivityInfo_ != null)
		{
			num ^= TotalTopUpActivityInfo.GetHashCode();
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
		if (totalTopUpActivityInfo_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)TotalTopUpActivityInfo);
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
		if (totalTopUpActivityInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TotalTopUpActivityInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TotalTopUpActivityInfoNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.totalTopUpActivityInfo_ != null)
		{
			if (totalTopUpActivityInfo_ == null)
			{
				TotalTopUpActivityInfo = new TotalTopUpActivityInfo();
			}
			TotalTopUpActivityInfo.MergeFrom(other.TotalTopUpActivityInfo);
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
			if (num != 42)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (totalTopUpActivityInfo_ == null)
			{
				TotalTopUpActivityInfo = new TotalTopUpActivityInfo();
			}
			input.ReadMessage((IMessage)(object)TotalTopUpActivityInfo);
		}
	}
}
