using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlowSeqSetPlayerPosRequest)]
public sealed class FlowSeqSetPlayerPosRequest : IMessage<FlowSeqSetPlayerPosRequest>, IMessage, IEquatable<FlowSeqSetPlayerPosRequest>, IDeepCloneable<FlowSeqSetPlayerPosRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FlowIncIdFieldNumber = 15;

	private long flowIncId_;

	public const int TalkActionIdFieldNumber = 14;

	private int talkActionId_;

	public const int TalkIdFieldNumber = 2;

	private int talkId_;

	public const int XFieldNumber = 12;

	private float x_;

	public const int YFieldNumber = 7;

	private float y_;

	public const int ZFieldNumber = 4;

	private float z_;

	public const int AFieldNumber = 5;

	private float a_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FlowIncId
	{
		get
		{
			return flowIncId_;
		}
		set
		{
			flowIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TalkActionId
	{
		get
		{
			return talkActionId_;
		}
		set
		{
			talkActionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TalkId
	{
		get
		{
			return talkId_;
		}
		set
		{
			talkId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float X
	{
		get
		{
			return x_;
		}
		set
		{
			x_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Y
	{
		get
		{
			return y_;
		}
		set
		{
			y_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Z
	{
		get
		{
			return z_;
		}
		set
		{
			z_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float A
	{
		get
		{
			return a_;
		}
		set
		{
			a_ = value;
		}
	}

	public static FlowSeqSetPlayerPosRequest Create()
	{
		return new FlowSeqSetPlayerPosRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowSeqSetPlayerPosRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowSeqSetPlayerPosRequest(FlowSeqSetPlayerPosRequest other)
		: this()
	{
		flowIncId_ = other.flowIncId_;
		talkActionId_ = other.talkActionId_;
		talkId_ = other.talkId_;
		x_ = other.x_;
		y_ = other.y_;
		z_ = other.z_;
		a_ = other.a_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowSeqSetPlayerPosRequest Clone()
	{
		return new FlowSeqSetPlayerPosRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowSeqSetPlayerPosRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowSeqSetPlayerPosRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FlowIncId != other.FlowIncId)
		{
			return false;
		}
		if (TalkActionId != other.TalkActionId)
		{
			return false;
		}
		if (TalkId != other.TalkId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(X, other.X))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Y, other.Y))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Z, other.Z))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(A, other.A))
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
		if (FlowIncId != 0L)
		{
			num ^= FlowIncId.GetHashCode();
		}
		if (TalkActionId != 0)
		{
			num ^= TalkActionId.GetHashCode();
		}
		if (TalkId != 0)
		{
			num ^= TalkId.GetHashCode();
		}
		if (X != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(X);
		}
		if (Y != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Y);
		}
		if (Z != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Z);
		}
		if (A != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(A);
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
		if (TalkId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TalkId);
		}
		if (Z != 0f)
		{
			output.WriteRawTag((byte)37);
			output.WriteFloat(Z);
		}
		if (A != 0f)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(A);
		}
		if (Y != 0f)
		{
			output.WriteRawTag((byte)61);
			output.WriteFloat(Y);
		}
		if (X != 0f)
		{
			output.WriteRawTag((byte)101);
			output.WriteFloat(X);
		}
		if (TalkActionId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(TalkActionId);
		}
		if (FlowIncId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(FlowIncId);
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
		if (FlowIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FlowIncId);
		}
		if (TalkActionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalkActionId);
		}
		if (TalkId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalkId);
		}
		if (X != 0f)
		{
			num += 5;
		}
		if (Y != 0f)
		{
			num += 5;
		}
		if (Z != 0f)
		{
			num += 5;
		}
		if (A != 0f)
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
	public void MergeFrom(FlowSeqSetPlayerPosRequest other)
	{
		if (other != null)
		{
			if (other.FlowIncId != 0L)
			{
				FlowIncId = other.FlowIncId;
			}
			if (other.TalkActionId != 0)
			{
				TalkActionId = other.TalkActionId;
			}
			if (other.TalkId != 0)
			{
				TalkId = other.TalkId;
			}
			if (other.X != 0f)
			{
				X = other.X;
			}
			if (other.Y != 0f)
			{
				Y = other.Y;
			}
			if (other.Z != 0f)
			{
				Z = other.Z;
			}
			if (other.A != 0f)
			{
				A = other.A;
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
				TalkId = input.ReadInt32();
				break;
			case 37u:
				Z = input.ReadFloat();
				break;
			case 45u:
				A = input.ReadFloat();
				break;
			case 61u:
				Y = input.ReadFloat();
				break;
			case 101u:
				X = input.ReadFloat();
				break;
			case 112u:
				TalkActionId = input.ReadInt32();
				break;
			case 120u:
				FlowIncId = input.ReadInt64();
				break;
			}
		}
	}
}
