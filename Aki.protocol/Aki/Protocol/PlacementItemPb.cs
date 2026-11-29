using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PlacementItemPb : IMessage<PlacementItemPb>, IMessage, IEquatable<PlacementItemPb>, IDeepCloneable<PlacementItemPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LocatedBoardEntityConfigIdFieldNumber = 1;

	private int locatedBoardEntityConfigId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LocatedBoardEntityConfigId
	{
		get
		{
			return locatedBoardEntityConfigId_;
		}
		set
		{
			locatedBoardEntityConfigId_ = value;
		}
	}

	public static PlacementItemPb Create()
	{
		return new PlacementItemPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlacementItemPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlacementItemPb(PlacementItemPb other)
		: this()
	{
		locatedBoardEntityConfigId_ = other.locatedBoardEntityConfigId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlacementItemPb Clone()
	{
		return new PlacementItemPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlacementItemPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlacementItemPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LocatedBoardEntityConfigId != other.LocatedBoardEntityConfigId)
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
		if (LocatedBoardEntityConfigId != 0)
		{
			num ^= LocatedBoardEntityConfigId.GetHashCode();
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
		if (LocatedBoardEntityConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LocatedBoardEntityConfigId);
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
		if (LocatedBoardEntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LocatedBoardEntityConfigId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlacementItemPb other)
	{
		if (other != null)
		{
			if (other.LocatedBoardEntityConfigId != 0)
			{
				LocatedBoardEntityConfigId = other.LocatedBoardEntityConfigId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				LocatedBoardEntityConfigId = input.ReadInt32();
			}
		}
	}
}
