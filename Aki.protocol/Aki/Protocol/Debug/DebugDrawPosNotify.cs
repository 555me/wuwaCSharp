using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Debug;

[NetMessage(EMessageId.DebugDrawPosNotify)]
public sealed class DebugDrawPosNotify : IMessage<DebugDrawPosNotify>, IMessage, IEquatable<DebugDrawPosNotify>, IDeepCloneable<DebugDrawPosNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PosListFieldNumber = 4;

	private static readonly FieldCodec<Vector> _repeated_posList_codec = FieldCodec.ForMessage<Vector>(34u, Vector.Parser);

	private readonly RepeatedField<Vector> posList_ = new RepeatedField<Vector>();

	public const int DurationFieldNumber = 11;

	private int duration_;

	public const int RadiusFieldNumber = 2;

	private int radius_;

	public const int MapIdFieldNumber = 15;

	private int mapId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Vector> PosList => posList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Duration
	{
		get
		{
			return duration_;
		}
		set
		{
			duration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Radius
	{
		get
		{
			return radius_;
		}
		set
		{
			radius_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MapId
	{
		get
		{
			return mapId_;
		}
		set
		{
			mapId_ = value;
		}
	}

	public static DebugDrawPosNotify Create()
	{
		return new DebugDrawPosNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DebugDrawPosNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DebugDrawPosNotify(DebugDrawPosNotify other)
		: this()
	{
		posList_ = other.posList_.Clone();
		duration_ = other.duration_;
		radius_ = other.radius_;
		mapId_ = other.mapId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DebugDrawPosNotify Clone()
	{
		return new DebugDrawPosNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DebugDrawPosNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DebugDrawPosNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!posList_.Equals(other.posList_))
		{
			return false;
		}
		if (Duration != other.Duration)
		{
			return false;
		}
		if (Radius != other.Radius)
		{
			return false;
		}
		if (MapId != other.MapId)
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
		num ^= ((object)posList_).GetHashCode();
		if (Duration != 0)
		{
			num ^= Duration.GetHashCode();
		}
		if (Radius != 0)
		{
			num ^= Radius.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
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
		if (Radius != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Radius);
		}
		posList_.WriteTo(ref output, _repeated_posList_codec);
		if (Duration != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(Duration);
		}
		if (MapId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(MapId);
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
		num += posList_.CalculateSize(_repeated_posList_codec);
		if (Duration != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Duration);
		}
		if (Radius != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Radius);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DebugDrawPosNotify other)
	{
		if (other != null)
		{
			posList_.Add((IEnumerable<Vector>)other.posList_);
			if (other.Duration != 0)
			{
				Duration = other.Duration;
			}
			if (other.Radius != 0)
			{
				Radius = other.Radius;
			}
			if (other.MapId != 0)
			{
				MapId = other.MapId;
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
				Radius = input.ReadInt32();
				break;
			case 34u:
				posList_.AddEntriesFrom(ref input, _repeated_posList_codec);
				break;
			case 88u:
				Duration = input.ReadInt32();
				break;
			case 120u:
				MapId = input.ReadInt32();
				break;
			}
		}
	}
}
