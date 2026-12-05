using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoverRogueSubLevelNotify)]
public sealed class RoverRogueSubLevelNotify : IMessage<RoverRogueSubLevelNotify>, IMessage, IEquatable<RoverRogueSubLevelNotify>, IDeepCloneable<RoverRogueSubLevelNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LoadSubLevelsFieldNumber = 14;

	private static readonly FieldCodec<string> _repeated_loadSubLevels_codec = FieldCodec.ForString(114u);

	private readonly RepeatedField<string> loadSubLevels_ = new RepeatedField<string>();

	public const int UnLoadSubLevelsFieldNumber = 11;

	private static readonly FieldCodec<string> _repeated_unLoadSubLevels_codec = FieldCodec.ForString(90u);

	private readonly RepeatedField<string> unLoadSubLevels_ = new RepeatedField<string>();

	public const int XFieldNumber = 1;

	private float x_;

	public const int YFieldNumber = 3;

	private float y_;

	public const int ZFieldNumber = 7;

	private float z_;

	public const int AFieldNumber = 5;

	private float a_;

	public const int LayerFieldNumber = 4;

	private int layer_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> LoadSubLevels => loadSubLevels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> UnLoadSubLevels => unLoadSubLevels_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Layer
	{
		get
		{
			return layer_;
		}
		set
		{
			layer_ = value;
		}
	}

	public static RoverRogueSubLevelNotify Create()
	{
		return new RoverRogueSubLevelNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueSubLevelNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueSubLevelNotify(RoverRogueSubLevelNotify other)
		: this()
	{
		loadSubLevels_ = other.loadSubLevels_.Clone();
		unLoadSubLevels_ = other.unLoadSubLevels_.Clone();
		x_ = other.x_;
		y_ = other.y_;
		z_ = other.z_;
		a_ = other.a_;
		layer_ = other.layer_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueSubLevelNotify Clone()
	{
		return new RoverRogueSubLevelNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueSubLevelNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueSubLevelNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!loadSubLevels_.Equals(other.loadSubLevels_))
		{
			return false;
		}
		if (!unLoadSubLevels_.Equals(other.unLoadSubLevels_))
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
		if (Layer != other.Layer)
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
		num ^= ((object)loadSubLevels_).GetHashCode();
		num ^= ((object)unLoadSubLevels_).GetHashCode();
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
		if (Layer != 0)
		{
			num ^= Layer.GetHashCode();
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
		if (X != 0f)
		{
			output.WriteRawTag((byte)13);
			output.WriteFloat(X);
		}
		if (Y != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(Y);
		}
		if (Layer != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Layer);
		}
		if (A != 0f)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(A);
		}
		if (Z != 0f)
		{
			output.WriteRawTag((byte)61);
			output.WriteFloat(Z);
		}
		unLoadSubLevels_.WriteTo(ref output, _repeated_unLoadSubLevels_codec);
		loadSubLevels_.WriteTo(ref output, _repeated_loadSubLevels_codec);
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
		num += loadSubLevels_.CalculateSize(_repeated_loadSubLevels_codec);
		num += unLoadSubLevels_.CalculateSize(_repeated_unLoadSubLevels_codec);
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
		if (Layer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Layer);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueSubLevelNotify other)
	{
		if (other != null)
		{
			loadSubLevels_.Add((IEnumerable<string>)other.loadSubLevels_);
			unLoadSubLevels_.Add((IEnumerable<string>)other.unLoadSubLevels_);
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
			if (other.Layer != 0)
			{
				Layer = other.Layer;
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
			case 13u:
				X = input.ReadFloat();
				break;
			case 29u:
				Y = input.ReadFloat();
				break;
			case 32u:
				Layer = input.ReadInt32();
				break;
			case 45u:
				A = input.ReadFloat();
				break;
			case 61u:
				Z = input.ReadFloat();
				break;
			case 90u:
				unLoadSubLevels_.AddEntriesFrom(ref input, _repeated_unLoadSubLevels_codec);
				break;
			case 114u:
				loadSubLevels_.AddEntriesFrom(ref input, _repeated_loadSubLevels_codec);
				break;
			}
		}
	}
}
