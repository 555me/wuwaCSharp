using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Debug;

[NetMessage(EMessageId.GmIsOverlapNotify)]
public sealed class GmIsOverlapNotify : IMessage<GmIsOverlapNotify>, IMessage, IEquatable<GmIsOverlapNotify>, IDeepCloneable<GmIsOverlapNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CellSizeFieldNumber = 12;

	private float cellSize_;

	public const int BoxFieldNumber = 15;

	private VoxelSpan box_;

	public const int IsOverlapFieldNumber = 8;

	private bool isOverlap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float CellSize
	{
		get
		{
			return cellSize_;
		}
		set
		{
			cellSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VoxelSpan Box
	{
		get
		{
			return box_;
		}
		set
		{
			box_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsOverlap
	{
		get
		{
			return isOverlap_;
		}
		set
		{
			isOverlap_ = value;
		}
	}

	public static GmIsOverlapNotify Create()
	{
		return new GmIsOverlapNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmIsOverlapNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmIsOverlapNotify(GmIsOverlapNotify other)
		: this()
	{
		cellSize_ = other.cellSize_;
		box_ = ((other.box_ != null) ? other.box_.Clone() : null);
		isOverlap_ = other.isOverlap_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmIsOverlapNotify Clone()
	{
		return new GmIsOverlapNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GmIsOverlapNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GmIsOverlapNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(CellSize, other.CellSize))
		{
			return false;
		}
		if (!object.Equals(Box, other.Box))
		{
			return false;
		}
		if (IsOverlap != other.IsOverlap)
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
		if (CellSize != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(CellSize);
		}
		if (box_ != null)
		{
			num ^= Box.GetHashCode();
		}
		if (IsOverlap)
		{
			num ^= IsOverlap.GetHashCode();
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
		if (IsOverlap)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsOverlap);
		}
		if (CellSize != 0f)
		{
			output.WriteRawTag((byte)101);
			output.WriteFloat(CellSize);
		}
		if (box_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)Box);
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
		if (CellSize != 0f)
		{
			num += 5;
		}
		if (box_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Box);
		}
		if (IsOverlap)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GmIsOverlapNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.CellSize != 0f)
		{
			CellSize = other.CellSize;
		}
		if (other.box_ != null)
		{
			if (box_ == null)
			{
				Box = new VoxelSpan();
			}
			Box.MergeFrom(other.Box);
		}
		if (other.IsOverlap)
		{
			IsOverlap = other.IsOverlap;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 64u:
				IsOverlap = input.ReadBool();
				break;
			case 101u:
				CellSize = input.ReadFloat();
				break;
			case 122u:
				if (box_ == null)
				{
					Box = new VoxelSpan();
				}
				input.ReadMessage((IMessage)(object)Box);
				break;
			}
		}
	}
}
