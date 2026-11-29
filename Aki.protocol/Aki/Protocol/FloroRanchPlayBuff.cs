using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchPlayBuff : IMessage<FloroRanchPlayBuff>, IMessage, IEquatable<FloroRanchPlayBuff>, IDeepCloneable<FloroRanchPlayBuff>, IBufferMessage
{
	private static readonly MessageParser<FloroRanchPlayBuff> _parser = new MessageParser<FloroRanchPlayBuff>((Func<FloroRanchPlayBuff>)(() => new FloroRanchPlayBuff()));

	private UnknownFieldSet _unknownFields;

	public const int PlayIncIdFieldNumber = 1;

	private int playIncId_;

	public const int IdFieldNumber = 2;

	private int id_;

	public const int PointFieldNumber = 3;

	private int point_;

	public const int DayFieldNumber = 4;

	private int day_;

	public const int PliesFieldNumber = 5;

	private int plies_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FloroRanchPlayBuff> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayIncId
	{
		get
		{
			return playIncId_;
		}
		set
		{
			playIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Point
	{
		get
		{
			return point_;
		}
		set
		{
			point_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Day
	{
		get
		{
			return day_;
		}
		set
		{
			day_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Plies
	{
		get
		{
			return plies_;
		}
		set
		{
			plies_ = value;
		}
	}

	public static FloroRanchPlayBuff Create()
	{
		return new FloroRanchPlayBuff();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayBuff()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayBuff(FloroRanchPlayBuff other)
		: this()
	{
		playIncId_ = other.playIncId_;
		id_ = other.id_;
		point_ = other.point_;
		day_ = other.day_;
		plies_ = other.plies_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayBuff Clone()
	{
		return new FloroRanchPlayBuff(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlayBuff);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlayBuff other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayIncId != other.PlayIncId)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Point != other.Point)
		{
			return false;
		}
		if (Day != other.Day)
		{
			return false;
		}
		if (Plies != other.Plies)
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
		if (PlayIncId != 0)
		{
			num ^= PlayIncId.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Point != 0)
		{
			num ^= Point.GetHashCode();
		}
		if (Day != 0)
		{
			num ^= Day.GetHashCode();
		}
		if (Plies != 0)
		{
			num ^= Plies.GetHashCode();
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
		if (PlayIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PlayIncId);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Id);
		}
		if (Point != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Point);
		}
		if (Day != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Day);
		}
		if (Plies != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Plies);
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
		if (PlayIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayIncId);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Point != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Point);
		}
		if (Day != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Day);
		}
		if (Plies != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Plies);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlayBuff other)
	{
		if (other != null)
		{
			if (other.PlayIncId != 0)
			{
				PlayIncId = other.PlayIncId;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.Point != 0)
			{
				Point = other.Point;
			}
			if (other.Day != 0)
			{
				Day = other.Day;
			}
			if (other.Plies != 0)
			{
				Plies = other.Plies;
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
				PlayIncId = input.ReadInt32();
				break;
			case 16u:
				Id = input.ReadInt32();
				break;
			case 24u:
				Point = input.ReadInt32();
				break;
			case 32u:
				Day = input.ReadInt32();
				break;
			case 40u:
				Plies = input.ReadInt32();
				break;
			}
		}
	}
}
