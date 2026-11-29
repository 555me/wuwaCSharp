using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlBenchItemInfo : IMessage<DangoBrawlBenchItemInfo>, IMessage, IEquatable<DangoBrawlBenchItemInfo>, IDeepCloneable<DangoBrawlBenchItemInfo>, IBufferMessage
{
	private static readonly MessageParser<DangoBrawlBenchItemInfo> _parser = new MessageParser<DangoBrawlBenchItemInfo>((Func<DangoBrawlBenchItemInfo>)(() => new DangoBrawlBenchItemInfo()));

	private UnknownFieldSet _unknownFields;

	public const int InstFieldNumber = 1;

	private DangoBrawlBaseItemInfo inst_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DangoBrawlBenchItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBaseItemInfo Inst
	{
		get
		{
			return inst_;
		}
		set
		{
			inst_ = value;
		}
	}

	public static DangoBrawlBenchItemInfo Create()
	{
		return new DangoBrawlBenchItemInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBenchItemInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBenchItemInfo(DangoBrawlBenchItemInfo other)
		: this()
	{
		inst_ = ((other.inst_ != null) ? other.inst_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBenchItemInfo Clone()
	{
		return new DangoBrawlBenchItemInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlBenchItemInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlBenchItemInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Inst, other.Inst))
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
		if (inst_ != null)
		{
			num ^= Inst.GetHashCode();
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
		if (inst_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Inst);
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
		if (inst_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Inst);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlBenchItemInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.inst_ != null)
		{
			if (inst_ == null)
			{
				Inst = new DangoBrawlBaseItemInfo();
			}
			Inst.MergeFrom(other.Inst);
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
			if (inst_ == null)
			{
				Inst = new DangoBrawlBaseItemInfo();
			}
			input.ReadMessage((IMessage)(object)Inst);
		}
	}
}
