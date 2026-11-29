using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ComboParamInfo : IMessage<ComboParamInfo>, IMessage, IEquatable<ComboParamInfo>, IDeepCloneable<ComboParamInfo>, IBufferMessage
{
	private static readonly MessageParser<ComboParamInfo> _parser = new MessageParser<ComboParamInfo>((Func<ComboParamInfo>)(() => new ComboParamInfo()));

	private UnknownFieldSet _unknownFields;

	public const int KeepTimeFieldNumber = 1;

	private int keepTime_;

	public const int AddTimeFieldNumber = 2;

	private int addTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ComboParamInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KeepTime
	{
		get
		{
			return keepTime_;
		}
		set
		{
			keepTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AddTime
	{
		get
		{
			return addTime_;
		}
		set
		{
			addTime_ = value;
		}
	}

	public static ComboParamInfo Create()
	{
		return new ComboParamInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ComboParamInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ComboParamInfo(ComboParamInfo other)
		: this()
	{
		keepTime_ = other.keepTime_;
		addTime_ = other.addTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ComboParamInfo Clone()
	{
		return new ComboParamInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ComboParamInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ComboParamInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (KeepTime != other.KeepTime)
		{
			return false;
		}
		if (AddTime != other.AddTime)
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
		if (KeepTime != 0)
		{
			num ^= KeepTime.GetHashCode();
		}
		if (AddTime != 0)
		{
			num ^= AddTime.GetHashCode();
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
		if (KeepTime != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(KeepTime);
		}
		if (AddTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(AddTime);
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
		if (KeepTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KeepTime);
		}
		if (AddTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ComboParamInfo other)
	{
		if (other != null)
		{
			if (other.KeepTime != 0)
			{
				KeepTime = other.KeepTime;
			}
			if (other.AddTime != 0)
			{
				AddTime = other.AddTime;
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
				KeepTime = input.ReadInt32();
				break;
			case 16u:
				AddTime = input.ReadInt32();
				break;
			}
		}
	}
}
