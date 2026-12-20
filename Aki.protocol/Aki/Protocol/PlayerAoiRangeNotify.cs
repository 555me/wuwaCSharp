using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerAoiRangeNotify)]
public sealed class PlayerAoiRangeNotify : IMessage<PlayerAoiRangeNotify>, IMessage, IEquatable<PlayerAoiRangeNotify>, IDeepCloneable<PlayerAoiRangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MinXFieldNumber = 2;

	private int minX_;

	public const int MaxXFieldNumber = 15;

	private int maxX_;

	public const int MinYFieldNumber = 12;

	private int minY_;

	public const int MaxYFieldNumber = 11;

	private int maxY_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinX
	{
		get
		{
			return minX_;
		}
		set
		{
			minX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxX
	{
		get
		{
			return maxX_;
		}
		set
		{
			maxX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinY
	{
		get
		{
			return minY_;
		}
		set
		{
			minY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxY
	{
		get
		{
			return maxY_;
		}
		set
		{
			maxY_ = value;
		}
	}

	public static PlayerAoiRangeNotify Create()
	{
		return new PlayerAoiRangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAoiRangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAoiRangeNotify(PlayerAoiRangeNotify other)
		: this()
	{
		minX_ = other.minX_;
		maxX_ = other.maxX_;
		minY_ = other.minY_;
		maxY_ = other.maxY_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAoiRangeNotify Clone()
	{
		return new PlayerAoiRangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerAoiRangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerAoiRangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MinX != other.MinX)
		{
			return false;
		}
		if (MaxX != other.MaxX)
		{
			return false;
		}
		if (MinY != other.MinY)
		{
			return false;
		}
		if (MaxY != other.MaxY)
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
		if (MinX != 0)
		{
			num ^= MinX.GetHashCode();
		}
		if (MaxX != 0)
		{
			num ^= MaxX.GetHashCode();
		}
		if (MinY != 0)
		{
			num ^= MinY.GetHashCode();
		}
		if (MaxY != 0)
		{
			num ^= MaxY.GetHashCode();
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
		if (MinX != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MinX);
		}
		if (MaxY != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(MaxY);
		}
		if (MinY != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(MinY);
		}
		if (MaxX != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(MaxX);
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
		if (MinX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinX);
		}
		if (MaxX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxX);
		}
		if (MinY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinY);
		}
		if (MaxY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxY);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerAoiRangeNotify other)
	{
		if (other != null)
		{
			if (other.MinX != 0)
			{
				MinX = other.MinX;
			}
			if (other.MaxX != 0)
			{
				MaxX = other.MaxX;
			}
			if (other.MinY != 0)
			{
				MinY = other.MinY;
			}
			if (other.MaxY != 0)
			{
				MaxY = other.MaxY;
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
			case 16u:
				MinX = input.ReadInt32();
				break;
			case 88u:
				MaxY = input.ReadInt32();
				break;
			case 96u:
				MinY = input.ReadInt32();
				break;
			case 120u:
				MaxX = input.ReadInt32();
				break;
			}
		}
	}
}
