using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EntrustInfo : IMessage<EntrustInfo>, IMessage, IEquatable<EntrustInfo>, IDeepCloneable<EntrustInfo>, IBufferMessage
{
	private static readonly MessageParser<EntrustInfo> _parser = new MessageParser<EntrustInfo>((Func<EntrustInfo>)(() => new EntrustInfo()));

	private UnknownFieldSet _unknownFields;

	public const int EntrustIdFieldNumber = 1;

	private int entrustId_;

	public const int IsVisiableFieldNumber = 2;

	private bool isVisiable_;

	public const int HistoryLevelFieldNumber = 3;

	private int historyLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EntrustInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntrustId
	{
		get
		{
			return entrustId_;
		}
		set
		{
			entrustId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsVisiable
	{
		get
		{
			return isVisiable_;
		}
		set
		{
			isVisiable_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HistoryLevel
	{
		get
		{
			return historyLevel_;
		}
		set
		{
			historyLevel_ = value;
		}
	}

	public static EntrustInfo Create()
	{
		return new EntrustInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntrustInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntrustInfo(EntrustInfo other)
		: this()
	{
		entrustId_ = other.entrustId_;
		isVisiable_ = other.isVisiable_;
		historyLevel_ = other.historyLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntrustInfo Clone()
	{
		return new EntrustInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntrustInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntrustInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntrustId != other.EntrustId)
		{
			return false;
		}
		if (IsVisiable != other.IsVisiable)
		{
			return false;
		}
		if (HistoryLevel != other.HistoryLevel)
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
		if (EntrustId != 0)
		{
			num ^= EntrustId.GetHashCode();
		}
		if (IsVisiable)
		{
			num ^= IsVisiable.GetHashCode();
		}
		if (HistoryLevel != 0)
		{
			num ^= HistoryLevel.GetHashCode();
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
		if (EntrustId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(EntrustId);
		}
		if (IsVisiable)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsVisiable);
		}
		if (HistoryLevel != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(HistoryLevel);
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
		if (EntrustId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntrustId);
		}
		if (IsVisiable)
		{
			num += 2;
		}
		if (HistoryLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HistoryLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntrustInfo other)
	{
		if (other != null)
		{
			if (other.EntrustId != 0)
			{
				EntrustId = other.EntrustId;
			}
			if (other.IsVisiable)
			{
				IsVisiable = other.IsVisiable;
			}
			if (other.HistoryLevel != 0)
			{
				HistoryLevel = other.HistoryLevel;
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
				EntrustId = input.ReadInt32();
				break;
			case 16u:
				IsVisiable = input.ReadBool();
				break;
			case 24u:
				HistoryLevel = input.ReadInt32();
				break;
			}
		}
	}
}
