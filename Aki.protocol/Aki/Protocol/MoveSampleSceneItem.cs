using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MoveSampleSceneItem : IMessage<MoveSampleSceneItem>, IMessage, IEquatable<MoveSampleSceneItem>, IDeepCloneable<MoveSampleSceneItem>, IBufferMessage
{
	private static readonly MessageParser<MoveSampleSceneItem> _parser = new MessageParser<MoveSampleSceneItem>((Func<MoveSampleSceneItem>)(() => new MoveSampleSceneItem()));

	private UnknownFieldSet _unknownFields;

	public const int LinearVelocityFieldNumber = 1;

	private Vector linearVelocity_;

	public const int LocationFieldNumber = 2;

	private Vector location_;

	public const int RotationFieldNumber = 3;

	private Rotator rotation_;

	public const int TimeStampFieldNumber = 4;

	private float timeStamp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MoveSampleSceneItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector LinearVelocity
	{
		get
		{
			return linearVelocity_;
		}
		set
		{
			linearVelocity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Location
	{
		get
		{
			return location_;
		}
		set
		{
			location_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator Rotation
	{
		get
		{
			return rotation_;
		}
		set
		{
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float TimeStamp
	{
		get
		{
			return timeStamp_;
		}
		set
		{
			timeStamp_ = value;
		}
	}

	public static MoveSampleSceneItem Create()
	{
		return new MoveSampleSceneItem();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveSampleSceneItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveSampleSceneItem(MoveSampleSceneItem other)
		: this()
	{
		linearVelocity_ = ((other.linearVelocity_ != null) ? other.linearVelocity_.Clone() : null);
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		timeStamp_ = other.timeStamp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveSampleSceneItem Clone()
	{
		return new MoveSampleSceneItem(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MoveSampleSceneItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MoveSampleSceneItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(LinearVelocity, other.LinearVelocity))
		{
			return false;
		}
		if (!object.Equals(Location, other.Location))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TimeStamp, other.TimeStamp))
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
		if (linearVelocity_ != null)
		{
			num ^= LinearVelocity.GetHashCode();
		}
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
		}
		if (TimeStamp != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TimeStamp);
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
		if (linearVelocity_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)LinearVelocity);
		}
		if (location_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (TimeStamp != 0f)
		{
			output.WriteRawTag((byte)37);
			output.WriteFloat(TimeStamp);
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
		if (linearVelocity_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LinearVelocity);
		}
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (TimeStamp != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MoveSampleSceneItem other)
	{
		if (other == null)
		{
			return;
		}
		if (other.linearVelocity_ != null)
		{
			if (linearVelocity_ == null)
			{
				LinearVelocity = new Vector();
			}
			LinearVelocity.MergeFrom(other.LinearVelocity);
		}
		if (other.location_ != null)
		{
			if (location_ == null)
			{
				Location = new Vector();
			}
			Location.MergeFrom(other.Location);
		}
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Rotator();
			}
			Rotation.MergeFrom(other.Rotation);
		}
		if (other.TimeStamp != 0f)
		{
			TimeStamp = other.TimeStamp;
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
			case 10u:
				if (linearVelocity_ == null)
				{
					LinearVelocity = new Vector();
				}
				input.ReadMessage((IMessage)(object)LinearVelocity);
				break;
			case 18u:
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 26u:
				if (rotation_ == null)
				{
					Rotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 37u:
				TimeStamp = input.ReadFloat();
				break;
			}
		}
	}
}
