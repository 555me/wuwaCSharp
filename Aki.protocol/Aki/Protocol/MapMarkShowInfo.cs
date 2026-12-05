using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MapMarkShowInfo : IMessage<MapMarkShowInfo>, IMessage, IEquatable<MapMarkShowInfo>, IDeepCloneable<MapMarkShowInfo>, IBufferMessage
{
	private static readonly MessageParser<MapMarkShowInfo> _parser = new MessageParser<MapMarkShowInfo>((Func<MapMarkShowInfo>)(() => new MapMarkShowInfo()));

	private UnknownFieldSet _unknownFields;

	public const int MarkIdFieldNumber = 1;

	private int markId_;

	public const int ShowFlagFieldNumber = 2;

	private uint showFlag_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MapMarkShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MarkId
	{
		get
		{
			return markId_;
		}
		set
		{
			markId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ShowFlag
	{
		get
		{
			return showFlag_;
		}
		set
		{
			showFlag_ = value;
		}
	}

	public static MapMarkShowInfo Create()
	{
		return new MapMarkShowInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapMarkShowInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapMarkShowInfo(MapMarkShowInfo other)
		: this()
	{
		markId_ = other.markId_;
		showFlag_ = other.showFlag_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapMarkShowInfo Clone()
	{
		return new MapMarkShowInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MapMarkShowInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MapMarkShowInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MarkId != other.MarkId)
		{
			return false;
		}
		if (ShowFlag != other.ShowFlag)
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
		if (MarkId != 0)
		{
			num ^= MarkId.GetHashCode();
		}
		if (ShowFlag != 0)
		{
			num ^= ShowFlag.GetHashCode();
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
		if (MarkId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MarkId);
		}
		if (ShowFlag != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteUInt32(ShowFlag);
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
		if (MarkId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MarkId);
		}
		if (ShowFlag != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ShowFlag);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MapMarkShowInfo other)
	{
		if (other != null)
		{
			if (other.MarkId != 0)
			{
				MarkId = other.MarkId;
			}
			if (other.ShowFlag != 0)
			{
				ShowFlag = other.ShowFlag;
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
				MarkId = input.ReadInt32();
				break;
			case 16u:
				ShowFlag = input.ReadUInt32();
				break;
			}
		}
	}
}
