using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FsmCustomBlackboardNotify)]
public sealed class FsmCustomBlackboardNotify : IMessage<FsmCustomBlackboardNotify>, IMessage, IEquatable<FsmCustomBlackboardNotify>, IDeepCloneable<FsmCustomBlackboardNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FsmCustomBlackboardDatasFieldNumber = 11;

	private FsmCustomBlackboardDatas fsmCustomBlackboardDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmCustomBlackboardDatas FsmCustomBlackboardDatas
	{
		get
		{
			return fsmCustomBlackboardDatas_;
		}
		set
		{
			fsmCustomBlackboardDatas_ = value;
		}
	}

	public static FsmCustomBlackboardNotify Create()
	{
		return new FsmCustomBlackboardNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmCustomBlackboardNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmCustomBlackboardNotify(FsmCustomBlackboardNotify other)
		: this()
	{
		fsmCustomBlackboardDatas_ = ((other.fsmCustomBlackboardDatas_ != null) ? other.fsmCustomBlackboardDatas_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmCustomBlackboardNotify Clone()
	{
		return new FsmCustomBlackboardNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FsmCustomBlackboardNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FsmCustomBlackboardNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(FsmCustomBlackboardDatas, other.FsmCustomBlackboardDatas))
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
		if (fsmCustomBlackboardDatas_ != null)
		{
			num ^= FsmCustomBlackboardDatas.GetHashCode();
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
		if (fsmCustomBlackboardDatas_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)FsmCustomBlackboardDatas);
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
		if (fsmCustomBlackboardDatas_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FsmCustomBlackboardDatas);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FsmCustomBlackboardNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.fsmCustomBlackboardDatas_ != null)
		{
			if (fsmCustomBlackboardDatas_ == null)
			{
				FsmCustomBlackboardDatas = new FsmCustomBlackboardDatas();
			}
			FsmCustomBlackboardDatas.MergeFrom(other.FsmCustomBlackboardDatas);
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
			if (fsmCustomBlackboardDatas_ == null)
			{
				FsmCustomBlackboardDatas = new FsmCustomBlackboardDatas();
			}
			input.ReadMessage((IMessage)(object)FsmCustomBlackboardDatas);
		}
	}
}
